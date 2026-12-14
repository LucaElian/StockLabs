namespace StockLab.Api.Models;

public class Empresa {

    public Guid Id { get; set; } = Guid.CreateVersion7();

    public required string Nombre { get; set; }

    public required string CodigoMoneda { get; set; }

    public DateTime FechaCreacionUtc { get; set; } = DateTime.UtcNow;

    public ICollection<Deposito> Depositos { get; set; } = new List<Deposito>();

}