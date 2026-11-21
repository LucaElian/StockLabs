using Microsoft.AspNetCore.Mvc;
using StockLab.Api.Dtos;
using StockLab.Api.Services;

namespace StockLab.Api.Controllers;

[ApiController]
[Route("api/productos")]
public class ProductosController : ControllerBase {
    private readonly ProductoService _productoService;

    public ProductosController(ProductoService productoService) { _productoService = productoService; }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearProductoDto dto, CancellationToken cancellationToken) {

        var producto = await _productoService.CrearAsync(
            dto,
            cancellationToken
        );

        return StatusCode(StatusCodes.Status201Created, new {
            producto.Id,
            producto.Nombre,
            producto.Precio,
            producto.Stock
        });
    }
}
