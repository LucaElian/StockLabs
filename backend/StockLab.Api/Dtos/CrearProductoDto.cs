using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StockLab.Api.Dtos;

public class CrearProductoDto : IValidatableObject {

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120, ErrorMessage = "El nombre admite hasta 120 caracteres.")]
    public string? Nombre { get; set; }

    [Range(typeof(decimal), "0", "9999999999.99",
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "El precio esta fuera del rango permitido.")]
    [JsonNumberHandling(JsonNumberHandling.Strict)]
    public decimal? Precio { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    [JsonNumberHandling(JsonNumberHandling.Strict)]
    public int? Stock { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
    {
        if (Precio is decimal precio && precio != decimal.Round(precio, 2))
        {
            yield return new ValidationResult("El precio admite hasta 2 decimales.",
                new[] { nameof(Precio) }
            );
        }
    }
}