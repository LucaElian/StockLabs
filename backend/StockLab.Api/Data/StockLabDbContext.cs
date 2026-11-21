using Microsoft.EntityFrameworkCore;
using StockLab.Api.Models;

namespace StockLab.Api.Data;

public class StockLabDbContext : DbContext {
    
    public StockLabDbContext(DbContextOptions<StockLabDbContext> options) : base(options) { }

    public DbSet<Producto> Productos => Set<Producto>();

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
    }
}