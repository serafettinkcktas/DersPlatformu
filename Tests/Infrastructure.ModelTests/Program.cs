using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

// Yalnız gerçek SQL Server sağlayıcısının modeli ve DDL üretimi; bağlantı yok.
using var context = new ApplicationDbContext(
    new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer().Options);
var model = context.GetService<IDesignTimeModel>().Model;
var entities = model.GetEntityTypes().OrderBy(e => e.ClrType.Name, StringComparer.Ordinal).ToArray();
var semantics = JsonSerializer.Serialize(entities.Select(e => new
{
    Entity = e.ClrType.Name,
    Properties = e.GetProperties().OrderBy(p => p.Name, StringComparer.Ordinal).Select(p => new
    {
        p.Name, Type = p.ClrType.FullName, p.IsNullable, MaxLength = p.GetMaxLength(),
        Precision = p.GetPrecision(), Scale = p.GetScale(), p.IsConcurrencyToken,
        Generated = p.ValueGenerated.ToString(), IsShadowProperty = p.IsShadowProperty(),
        BeforeSave = p.GetBeforeSaveBehavior().ToString(), AfterSave = p.GetAfterSaveBehavior().ToString()
    }),
    Keys = e.GetKeys().Select(k => $"{k.IsPrimaryKey()}:{Names(k.Properties)}").Order(StringComparer.Ordinal),
    Indexes = e.GetIndexes().Select(i => $"{i.IsUnique}:{Names(i.Properties)}").Order(StringComparer.Ordinal),
    ForeignKeys = e.GetForeignKeys().Select(f =>
        $"{Names(f.Properties)}->{f.PrincipalEntityType.ClrType.Name}({Names(f.PrincipalKey.Properties)}):{f.DeleteBehavior}:{f.IsUnique}:{f.IsRequired}:{f.IsRequiredDependent}:{f.DependentToPrincipal?.Name}:{f.PrincipalToDependent?.Name}")
        .Order(StringComparer.Ordinal)
}), new JsonSerializerOptions { WriteIndented = true });
var failures = new List<string>();
var assertions = 0;
void Check(bool condition, string message)
{
    assertions++;
    if (!condition) failures.Add(message);
}
void Equal<T>(T expected, T actual, string message) =>
    Check(EqualityComparer<T>.Default.Equals(expected, actual), $"{message}: beklenen={expected}, gerçek={actual}");

var expectedTables = new Dictionary<string, string>(StringComparer.Ordinal)
{
    ["AkademikDonem"] = "akademik_donem", ["Bildirim"] = "bildirim", ["Bolum"] = "bolum",
    ["BolumKullanici"] = "bolum_kullanici", ["Ders"] = "ders", ["DersAcilisi"] = "ders_acilisi",
    ["DersHafta"] = "ders_hafta", ["DersKatilimTalebi"] = "ders_katilim_talebi",
    ["DersOgrenci"] = "ders_ogrenci", ["DersOgretmen"] = "ders_ogretmen",
    ["EgitimKaynagi"] = "egitim_kaynagi", ["Kullanici"] = "kullanici", ["KullaniciRol"] = "kullanici_rol",
    ["Mesaj"] = "mesaj", ["MesajEki"] = "mesaj_eki", ["Notlandirma"] = "notlandirma",
    ["Odev"] = "odev", ["OdevCalismasi"] = "odev_calismasi", ["OdevGrubu"] = "odev_grubu",
    ["OdevGrupUyesi"] = "odev_grup_uyesi", ["Rol"] = "rol", ["SohbetOdasi"] = "sohbet_odasi",
    ["SohbetUyesi"] = "sohbet_uyesi", ["Teslim"] = "teslim", ["TeslimDosyasi"] = "teslim_dosyasi"
};
Equal(25, entities.Length, "Entity sayısı");
Check(expectedTables.Keys.Order(StringComparer.Ordinal).SequenceEqual(entities.Select(e => e.ClrType.Name)), "25 entity kümesi");
var sql = context.Database.GenerateCreateScript();
Equal(25, Regex.Matches(sql, @"CREATE TABLE \[").Count, "DDL tablo sayısı");
var enumCount = 0;
var propertyCount = 0;
foreach (var entity in entities)
{
    var name = entity.ClrType.Name;
    if (!expectedTables.TryGetValue(name, out var table)) continue;
    Equal(table, entity.GetTableName(), $"Tablo {name}");
    Check(sql.Contains($"CREATE TABLE [{table}] (", StringComparison.Ordinal), $"DDL tablo {table}");
    var actualTable = StoreObjectIdentifier.Table(entity.GetTableName()!, entity.GetSchema());
    var ddlMatch = Regex.Match(sql, $@"CREATE TABLE \[{Regex.Escape(table)}\] \((.*?)\r?\n\);", RegexOptions.Singleline);
    foreach (var property in entity.GetProperties())
    {
        propertyCount++;
        var column = SnakeCase(property.Name);
        Equal(column, property.GetColumnName(actualTable), $"Kolon {name}.{property.Name}");
        Check(ddlMatch.Success && ddlMatch.Groups[1].Value.Contains($"[{column}] {property.GetColumnType()}", StringComparison.Ordinal), $"DDL kolon {table}.{column}");
        var enumType = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
        if (!enumType.IsEnum) continue;
        enumCount++;
        var converter = property.GetTypeMapping().Converter;
        Equal(typeof(string), converter?.ProviderClrType, $"Enum provider {name}.{property.Name}");
        // HasConversion<string>() provider türünü açıkça ayarlar; converter type mapping'de çözülür.
        Equal(typeof(string), property.GetProviderClrType(), $"Açık enum provider yapılandırması {name}.{property.Name}");
        Equal(30, property.GetMaxLength(), $"Enum uzunluğu {name}.{property.Name}");
        Check(property.GetColumnType().StartsWith("nvarchar(30)", StringComparison.Ordinal), $"Enum SQL tipi {name}.{property.Name}");
        foreach (var value in Enum.GetValues(enumType))
        {
            var text = Enum.GetName(enumType, value)!;
            try
            {
                Equal<object?>(text, converter?.ConvertToProvider(value), $"Enum yazma {name}.{property.Name}.{text}");
                Equal<object?>(value, converter?.ConvertFromProvider(text), $"Enum okuma {name}.{property.Name}.{text}");
            }
            catch (Exception ex) when (ex is FormatException or InvalidCastException or ArgumentException)
            {
                Check(false, $"Enum roundtrip {name}.{property.Name}.{text}: {ex.GetType().Name}");
            }
        }
    }
    foreach (var foreignKey in entity.GetForeignKeys())
        Equal(DeleteBehavior.NoAction, foreignKey.DeleteBehavior, $"NoAction {name}.{Names(foreignKey.Properties)}");
    foreach (var rowVersion in entity.GetProperties().Where(p => p.Name == "SatirSurumu"))
    {
        Check(rowVersion.IsConcurrencyToken, $"Concurrency {name}");
        Equal(ValueGenerated.OnAddOrUpdate, rowVersion.ValueGenerated, $"Rowversion generation {name}");
        Equal("rowversion", rowVersion.GetColumnType(), $"Rowversion SQL tipi {name}");
    }
}
Equal(14, enumCount, "Enum property sayısı");

// Açık filtreler ve SQL Server'ın nullable unique FK için ürettiği filtre dahil.
var expectedFilters = new Dictionary<string, string>(StringComparer.Ordinal)
{
    ["BolumKullanici:BolumId,KullaniciId"] = "[ayrilma_zamani] IS NULL",
    ["DersKatilimTalebi:DersOgretmenId,OgrenciId"] = "[durum] = 'BEKLIYOR'",
    ["DersOgrenci:DersAcilisiId,OgrenciId"] = "[ogrenci_durumu] = 'AKTIF'",
    ["DersOgretmen:DersAcilisiId"] = "[asil_ogretmen_mi] = 1",
    ["Kullanici:OgrenciNumarasi"] = "[ogrenci_numarasi] IS NOT NULL",
    ["OdevCalismasi:OdevId,OgrenciId"] = "[ogrenci_id] IS NOT NULL",
    ["OdevCalismasi:OdevId,GrupId"] = "[grup_id] IS NOT NULL",
    ["SohbetOdasi:OdevCalismasiId"] = "[odev_calismasi_id] IS NOT NULL",
    ["SohbetUyesi:SohbetOdasiId,KullaniciId"] = "[ayrilma_zamani] IS NULL"
};
var filtered = entities.SelectMany(e => e.GetIndexes().Where(i => i.GetFilter() != null)
    .Select(i => (Key: $"{e.ClrType.Name}:{Names(i.Properties)}", Index: i))).ToArray();
Equal(expectedFilters.Count, filtered.Length, "Filtreli index sayısı");
Check(expectedFilters.Keys.Order(StringComparer.Ordinal).SequenceEqual(filtered.Select(f => f.Key).Order(StringComparer.Ordinal)), "Filtreli index kümesi");
foreach (var (key, index) in filtered)
{
    if (!expectedFilters.TryGetValue(key, out var expected)) continue;
    Equal(expected, index.GetFilter(), $"Filtre {key}");
    Check(index.IsUnique, $"Unique filtre {key}");
    var indexSql = $"CREATE UNIQUE INDEX [{index.GetDatabaseName()}] ON [{index.DeclaringEntityType.GetTableName()}] " +
        $"({string.Join(", ", index.Properties.Select(p => $"[{SnakeCase(p.Name)}]"))}) WHERE {expected};";
    Check(sql.Contains(indexSql, StringComparison.Ordinal), $"DDL filtre {key}");
}
const string checkName = "CK_odev_calismasi_tek_sahip";
const string checkSql = "([ogrenci_id] IS NOT NULL AND [grup_id] IS NULL) OR ([ogrenci_id] IS NULL AND [grup_id] IS NOT NULL)";
var checks = entities.SelectMany(e => e.GetCheckConstraints()).ToArray();
Equal(1, checks.Length, "CHECK sayısı");
if (checks.Length == 1)
{
    Equal(checkName, checks[0].Name, "CHECK adı");
    Equal(checkSql, checks[0].Sql, "CHECK ifadesi");
    Check(sql.Contains($"CONSTRAINT [{checkName}] CHECK ({checkSql})", StringComparison.Ordinal), "DDL CHECK");
}
var baseline = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ModelSemantigi.json"));
Check(JsonNode.DeepEquals(JsonNode.Parse(baseline), JsonNode.Parse(semantics)),
    "Mevcut PK/alternate key, birleşik FK, navigation, unique index, nullability, max length, precision, generation ve concurrency semantiği korunmalı");
foreach (var failure in failures) Console.Error.WriteLine($"FAIL: {failure}");
Console.WriteLine($"{(failures.Count == 0 ? "GREEN" : "RED")}: {assertions} assertion, {failures.Count} hata; {entities.Length} entity, {propertyCount} kolon, {enumCount} enum property, {filtered.Length} filtre; gerçek SQL Server modeli + CreateScript (DB bağlantısı yok).");
return failures.Count == 0 ? 0 : 1;

static string Names(IEnumerable<IReadOnlyProperty> properties) => string.Join(",", properties.Select(p => p.Name));
static string SnakeCase(string name) => Regex.Replace(
    Regex.Replace(name, "([A-Z]+)([A-Z][a-z])", "$1_$2"), "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant();
