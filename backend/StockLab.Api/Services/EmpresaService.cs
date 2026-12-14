using StockLab.Api.Data;
using StockLab.Api.Dtos;
using StockLab.Api.Models;

namespace StockLab.Api.Services;

public class EmpresaService {

    private readonly StockLabDbContext _context;

    public EmpresaService(StockLabDbContext context) { _context = context; }

    public async Task<Empresa> CrearAsync(CrearEmpresaDto dto, CancellationToken cancellationToken = default) {
        
        ArgumentNullException.ThrowIfNull(dto);

        var empresa = new Empresa {

            Nombre = dto.NombreValor,
            CodigoMoneda = dto.CodigoMonedaValor
        
        };

        empresa.Depositos.Add(new Deposito {

            Nombre = "Principal",
            Empresa = empresa
        
        });

        _context.Empresas.Add(empresa);

        await _context.SaveChangesAsync(cancellationToken);

        return empresa;
    }
}