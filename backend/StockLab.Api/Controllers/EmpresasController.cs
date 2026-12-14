using Microsoft.AspNetCore.Mvc;
using StockLab.Api.Dtos;
using StockLab.Api.Services;

namespace StockLab.Api.Controllers;

[ApiController]
[Route("api/empresas")]
public class EmpresasController : ControllerBase {
    private readonly EmpresaService _empresaService;

    public EmpresasController(EmpresaService empresaService) { _empresaService = empresaService; }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearEmpresaDto dto, CancellationToken cancellationToken) {
        
        var empresa = await _empresaService.CrearAsync(
            dto,
            cancellationToken
        );

        var depositoPrincipal = empresa.Depositos.Single();

        return StatusCode(StatusCodes.Status201Created, new {
            empresa.Id,
            empresa.Nombre,
            empresa.CodigoMoneda,
            empresa.FechaCreacionUtc,

            DepositoPrincipal = new {
                depositoPrincipal.Id,
                depositoPrincipal.Nombre,
                depositoPrincipal.Activo
            }
        });
    }
}