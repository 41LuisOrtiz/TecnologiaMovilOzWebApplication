using Microsoft.EntityFrameworkCore;
using TecnologiaMovilOzWebApplication.Entidades;

namespace TecnologiaMovilOzWebApplication.Infrastructure.Database
{
    public class MovilesDbContext : DbContext
    {
        public MovilesDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Movil> Moviles => Set<Movil>();
        public DbSet<Marca> Marcas => Set<Marca>();
        public DbSet<Categoria> Categorias => Set<Categoria>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movil>(entity =>
            {
                entity.ToTable("Moviles");
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                    .HasColumnName("Id")
                    .HasColumnType("INT");

                entity.Property(x => x.Modelo)
                    .HasColumnName("Nombre")
                    .HasColumnType("NVARCHAR(100)");

                entity.Property(x => x.IdMarca)
                    .HasColumnName("IdMarca")
                    .HasColumnType("INT");

                entity.Property(x => x.Descripcion)
                    .HasColumnName("Descripcion")
                    .HasColumnType("NVARCHAR(255)");

                entity.Property(x => x.Precio)
                    .HasColumnName("Precio")
                    .HasColumnType("DECIMAL(18,2)");

                entity.Property(x => x.IdCategoria)
                    .HasColumnName("IdCategoria")
                    .HasColumnType("INT");

                entity.Property(x => x.Activo)
                    .HasColumnType("BIT")
                    .HasColumnName("Activo")
                    .HasDefaultValue(true);
            });

            modelBuilder.Entity<Marca>(entity =>
            {
                entity.ToTable("Marca");
                entity.HasKey(x => x.IdMarca);

                entity.Property(x => x.IdMarca)
                    .HasColumnName("Id")
                    .HasColumnType("INT");

                entity.Property(x => x.NombreMarca)
                    .HasColumnName("Nombre")
                    .HasColumnType("NVARCHAR(100)");

                entity.Property(x => x.Activo)
                    .HasColumnName("Activo")
                    .HasColumnType("BIT")
                    .HasDefaultValue(true);
            });

            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.ToTable("Categorias");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id)
                    .HasColumnName("Id")
                    .HasColumnType("INT");

                entity.Property(x => x.Nombre)
                    .HasColumnName("Nombre")
                    .HasColumnType("NVARCHAR(100)");

                entity.Property(x => x.Activo)
                    .HasColumnName("Activo")
                    .HasColumnType("BIT")
                    .HasDefaultValue(true);

            });

        }
    }
}
