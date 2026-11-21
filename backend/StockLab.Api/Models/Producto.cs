namespace StockLab.Api.Models;

public class Producto {

    public Guid Id { get; set; } = Guid.CreateVersion7();

    public Guid EmpresaId { get; set; } 

    public required string Nombre { get; set; }

    public decimal Precio { get; set; }

    public int Stock { get; set; }

}