using Microsoft.EntityFrameworkCore;
using StockLab.Api.Models;

namespace StockLab.Api.Data;

public class StockLabDbContext : DbContext {
    
    public StockLabDbContext(DbContextOptions<StockLabDbContext> options) : base(options) { }

    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Deposito> Depositos => Set<Deposito>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) {

        modelBuilder.Entity<Producto>(entity => {

            entity.ToTable("productos");

            entity.HasKey(p => p.Id);

            entity.HasIndex(p => p.EmpresaId);

            entity.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(p => p.Precio)
                .HasPrecision(12, 2)
                .HasDefaultValue(0m);
            
            entity.Property(p => p.Stock)
                .HasDefaultValue(0);

            entity.ToTable(t => {
                t.HasCheckConstraint("CK_Productos_Nombre", "length(btrim(\"Nombre\")) > 0");

                t.HasCheckConstraint("CK_Productos_Precio", "\"Precio\" >= 0");

                t.HasCheckConstraint("CK_Productos_Stock", "\"Stock\" >= 0");
            });
        });


        modelBuilder.Entity<Empresa>(entity => {

            entity.ToTable("empresas");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(e => e.CodigoMoneda)
                .IsRequired()
                .HasMaxLength(3);

            entity.Property(e => e.FechaCreacionUtc)
                .IsRequired();

            entity.ToTable(t => {
                t.HasCheckConstraint("CK_Empresas_Nombre", "length(btrim(\"Nombre\")) > 0");

                t.HasCheckConstraint("CK_Empresas_CodigoMoneda", "\"CodigoMoneda\" ~ '^[A-Z]{3}$'");
            });
        });


        modelBuilder.Entity<Deposito>(entity => {
            
            entity.ToTable("depositos");

            entity.HasKey(d => d.Id);

            // RELACION 1:N
            entity.HasOne(d => d.Empresa)
                .WithMany(e => e.Depositos)
                .HasForeignKey(d => d.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(d => d.Nombre)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(d => d.Activo)
                .IsRequired()
                .HasDefaultValue(true);

            entity.Property(d => d.FechaCreacionUtc)
                .IsRequired();

            entity.ToTable(t => {
                t.HasCheckConstraint("CK_Depositos_Nombre", "length(btrim(\"Nombre\")) > 0");
            });
        });
    }
}