using Microsoft.EntityFrameworkCore;
using futbol_api.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<team> teams { get; set; }
    public DbSet<player> players { get; set; }
    public DbSet<match> matches { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------------------
        // 🔥 PLAYER
        // ---------------------
        modelBuilder.Entity<player>(entity =>
        {
            entity.ToTable("players");

            entity.HasKey(e => e.id);
            
            entity.Property(e => e.id).HasColumnName("id");
            entity.Property(e => e.nombre).HasColumnName("nombre");
            entity.Property(e => e.posicion).HasColumnName("posicion");
            entity.Property(e => e.edad).HasColumnName("edad");
            entity.Property(e => e.id_equipo).HasColumnName("id_equipo");

            // ❗ ELIMINAR TODA RELACIÓN
            entity.Ignore(e => e.Equipo);

            // ❗ MUY IMPORTANTE: esto previene propiedades sombra
            entity.Metadata.SetIsTableExcludedFromMigrations(true);
        });

        // ---------------------
        // 🔥 TEAM
        // ---------------------
        modelBuilder.Entity<team>(entity =>
        {
            entity.ToTable("teams");

            entity.HasKey(e => e.id);

            entity.Property(e => e.id).HasColumnName("id");
            entity.Property(e => e.nombre).HasColumnName("nombre");
            entity.Property(e => e.ciudad).HasColumnName("ciudad");
            entity.Property(e => e.estadio).HasColumnName("estadio");
            entity.Property(e => e.anio_fundacion).HasColumnName("anio_fundacion");

            entity.Ignore(e => e.Players);

            entity.Metadata.SetIsTableExcludedFromMigrations(true);
        });

        // ---------------------
        // 🔥 MATCHES
        // ---------------------
        modelBuilder.Entity<match>(entity =>
        {
            entity.ToTable("matches");

            entity.HasKey(e => e.id);

            entity.Property(e => e.id).HasColumnName("id");
            entity.Property(e => e.fecha).HasColumnName("fecha").HasColumnType("timestamp without time zone");
            entity.Property(e => e.id_equipo_local).HasColumnName("id_equipo_local");
            entity.Property(e => e.id_equipo_visitante).HasColumnName("id_equipo_visitante");
            entity.Property(e => e.goles_local).HasColumnName("goles_local");
            entity.Property(e => e.goles_visitante).HasColumnName("goles_visitante");

            entity.Ignore(e => e.EquipoLocal);
            entity.Ignore(e => e.EquipoVisitante);

            entity.Metadata.SetIsTableExcludedFromMigrations(true);
        });

        base.OnModelCreating(modelBuilder);
    }
}
