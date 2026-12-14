using StockLab.Api.Data;
using StockLab.Api.Dtos;
using StockLab.Api.Models;

namespace StockLab.Api.Services;

public class ProductoService {

    private readonly StockLabDbContext _context;

    private static readonly Guid EmpresaDemoId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    public ProductoService(StockLabDbContext context) { _context = context; }

    public async Task<Producto> CrearAsync(CrearProductoDto dto, CancellationToken cancellationToken) {
        
        ArgumentNullException.ThrowIfNull(dto);
        
        var producto = new Producto {

            EmpresaId = EmpresaDemoId,
            Nombre = dto.NombreValor,
            Precio = dto.PrecioValor,
            Stock = dto.StockValor
        
        };

        _context.Productos.Add(producto);

        await _context.SaveChangesAsync(cancellationToken);

        return producto;
    }
}