namespace StockLab.Api.Models;

public class Deposito {
    
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public Guid EmpresaId { get; set; }

    public required string Nombre { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacionUtc { get; set; } = DateTime.UtcNow;

    public Empresa Empresa {get; set; } = null!;

}