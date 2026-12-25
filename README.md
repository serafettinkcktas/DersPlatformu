# DersPlatformu

Akademik ders yönetim platformu. Öğretmenler ders dönem içerisindeki derslerine öğrenci ekler, modüller oluşturur, ödev verir; öğrenciler ödevlerini teslim eder ve ders, modül ve proje sohbetlerine katılır.


## Mimari

Clean Architecture, .NET 9.

- `Domain`: Entity ve enum tanımları. Hiçbir katmana bağımlı değildir.
- `Application`: İş akışları ve soyutlamalar (MediatR, AutoMapper).
- `Infrastructure`: EF Core (SQL Server), `ApplicationDbContext`, entity yapılandırmaları ve migration'lar.
- `Api`: ASP.NET Core giriş noktası.
- `Tests`: Model testleri (eski modele göre, güncellenmesi bekliyor).

## Temel kavramlar

- `Kullanici`: Tek rolü olan kullanıcı (`OGRENCI`, `OGRETMEN`, `YONETICI`, `BOLUM_YONETICISI`) ve varsa bağlı olduğu `Bolum`. Kayıt olan kullanıcı `OGRENCI` olur, bölümü boştur.
- `Ders` ve `DersAcilisi`: Bir dersin dönem ve şube bazlı açılışı.
- `DersKatilimci`: Açılışa katılan öğretmen veya öğrenci. Öğretmen öğrenciyi doğrudan ekler, öğrenci başvuru yapamaz.
- `DersModul`: Açılışa serbestçe eklenen ders modülleri; kaynaklar, ödevler ve modül sohbeti buna bağlanır.
- `Odev`, `OdevCalismasi`, `Teslim`, `Notlandirma`: Ödev tanımı, öğrenci veya grup bazlı çalışma, teslim revizyonları ve isteğe bağlı notlandırma.
- `SohbetOdasi`, `Mesaj`, `Bildirim`: Ders, modül ve proje sohbetleri ile bildirimler.

Ödev ve sohbet odasındaki öğretmen bağlantısı, veritabanında bileşik yabancı anahtarla yalnızca aynı açılışın öğretmen kaydına izin verecek şekilde kısıtlanmıştır.

## Çalıştırma

Gereksinimler: .NET 9 SDK, SQL Server, `dotnet-ef` aracı.

Bağlantı dizesi repoya konmaz, user-secrets ile verilir:

```
dotnet user-secrets set "ConnectionStrings:SqlServer" "Server=localhost;Database=DersPlatformuDb;User Id=sa;Password=<sifre>;TrustServerCertificate=True;" --project Infrastructure
```

Giriş için kullanılan JWT ayarları da user-secrets ile verilir; `Jwt:Key`, `Jwt:Issuer` ve `Jwt:Audience` olmadan uygulama açılmaz. `Jwt:Key` en az 32 karakter olmalıdır, örneğin `openssl rand -base64 48` ile üretilebilir.

```
dotnet user-secrets set "Jwt:Key" "<en-az-32-karakterlik-anahtar>" --project Infrastructure
dotnet user-secrets set "Jwt:Issuer" "<issuer>" --project Infrastructure
dotnet user-secrets set "Jwt:Audience" "<audience>" --project Infrastructure
```

Token süresi isteğe bağlı olarak saat cinsinden değiştirilebilir (varsayılan 8):

```
dotnet user-secrets set "Jwt:SureSaat" "<saat>" --project Infrastructure
```

İsteğe bağlı: hiç yönetici yoksa, uygulama açılırken aşağıdaki bilgilerle ilk yönetici oluşturulur. Dördünden biri eksikse bu adım atlanır.

```
dotnet user-secrets set "IlkYonetici:Ad" "<ad>" --project Infrastructure
dotnet user-secrets set "IlkYonetici:Soyad" "<soyad>" --project Infrastructure
dotnet user-secrets set "IlkYonetici:Eposta" "<eposta>" --project Infrastructure
dotnet user-secrets set "IlkYonetici:Parola" "<parola>" --project Infrastructure
```

Veritabanını oluşturmak veya güncellemek için:

```
dotnet ef database update --project Infrastructure --startup-project Api
```

API'yi başlatmak için:

```
dotnet run --project Api
```

Not: User-secrets yalnızca `Development` ortamında yüklenir.
