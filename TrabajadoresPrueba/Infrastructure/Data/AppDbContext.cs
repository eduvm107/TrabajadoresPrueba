using Microsoft.EntityFrameworkCore;
using TrabajadoresPrueba.Core.Entities;

namespace TrabajadoresPrueba.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Trabajador> Trabajadores { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Trabajador>(entity =>
            {
                entity.ToTable("Trabajadores", t =>
                    t.HasCheckConstraint("CK_Trabajadores_Sexo", "[Sexo] IN ('M', 'F')"));

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Nombres)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Apellidos)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.TipoDocumento)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.NumeroDocumento)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.HasIndex(e => e.NumeroDocumento)
                    .IsUnique()
                    .HasDatabaseName("IX_Trabajadores_NumeroDocumento");

                entity.Property(e => e.Sexo)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsFixedLength();

                entity.Property(e => e.FechaNacimiento)
                    .IsRequired()
                    .HasColumnType("date");

                entity.Property(e => e.Foto)
                    .HasMaxLength(500);

                entity.Property(e => e.Direccion)
                    .HasMaxLength(250);
            });
        }
    }
}
