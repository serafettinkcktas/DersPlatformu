using Application.Abstractions.Persistence;
using Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public sealed class ApplicationDbContext : DbContext, IUnitOfWork
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Bolum> Bolumler => Set<Bolum>();
    public DbSet<Fakulte> Fakulteler => Set<Fakulte>();
    public DbSet<AkademikDonem> AkademikDonemler => Set<AkademikDonem>();
    public DbSet<Ders> Dersler => Set<Ders>();
    public DbSet<DersAcilisi> DersAcilislari => Set<DersAcilisi>();
    public DbSet<DersKatilimci> DersKatilimcilari => Set<DersKatilimci>();
    public DbSet<DersModul> DersModulleri => Set<DersModul>();
    public DbSet<EgitimKaynagi> EgitimKaynaklari => Set<EgitimKaynagi>();
    public DbSet<Odev> Odevler => Set<Odev>();
    public DbSet<OdevCalismasi> OdevCalismalari => Set<OdevCalismasi>();
    public DbSet<OdevGrubu> OdevGruplari => Set<OdevGrubu>();
    public DbSet<OdevGrupUyesi> OdevGrupUyeleri => Set<OdevGrupUyesi>();
    public DbSet<Teslim> Teslimler => Set<Teslim>();
    public DbSet<TeslimDosyasi> TeslimDosyalari => Set<TeslimDosyasi>();
    public DbSet<Notlandirma> Notlandirmalar => Set<Notlandirma>();
    public DbSet<SohbetOdasi> SohbetOdalari => Set<SohbetOdasi>();
    public DbSet<SohbetUyesi> SohbetUyeleri => Set<SohbetUyesi>();
    public DbSet<Mesaj> Mesajlar => Set<Mesaj>();
    public DbSet<MesajEki> MesajEkleri => Set<MesajEki>();
    public DbSet<Bildirim> Bildirimler => Set<Bildirim>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
