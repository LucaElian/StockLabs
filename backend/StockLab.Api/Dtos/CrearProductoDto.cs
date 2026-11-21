using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StockLab.Api.Dtos;

public class CrearProductoDto : IValidatableObject {

    public JsonElement Nombre { get; set; }
    public JsonElement Precio { get; set; }
    public JsonElement Stock { get; set; }

    [JsonIgnore]
    [ValidateNever]
    public string NombreValor => 
        Nombre.GetString()!.Trim();

    [JsonIgnore]
    [ValidateNever]
    public decimal PrecioValor => 
        Precio.ValueKind == JsonValueKind.Number
        ? Precio.GetDecimal()
        : 0m;

    [JsonIgnore]
    [ValidateNever]
    public int StockValor =>
        Stock.ValueKind == JsonValueKind.Number
        ? Stock.GetInt32()
        : 0;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) {
        
        // Nombre
        if (Nombre.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null) {

            yield return new ValidationResult(
                "El nombre es obligatorio.",
                new[] { nameof(Nombre) });

        } else if (Nombre.ValueKind != JsonValueKind.String) {

            yield return new ValidationResult(
                "El nombre debe ser texto.",
                new [] { nameof(Nombre) });
            
        } else if (string.IsNullOrWhiteSpace(Nombre.GetString())) {
            
            yield return new ValidationResult(
                "El nombre es obligatorio.",
                new[] { nameof(Nombre) });

        } else if (Nombre.GetString()!.Trim().Length > 120) {
            
            yield return new ValidationResult(
                "El nombre admite hasta 120 caracteres.",
                new[] { nameof(Nombre) });

        }

        // Precio
        if (Precio.ValueKind != JsonValueKind.Undefined &&
            Precio.ValueKind != JsonValueKind.Null) {

            if (Precio.ValueKind != JsonValueKind.Number) {

                yield return new ValidationResult(
                    "El precio debe ser un número válido.",
                    new[] { nameof(Precio) });

            } else if (!Precio.TryGetDecimal(out decimal precio)) {

                yield return new ValidationResult(
                    "El precio está fuera del rango permitido.",
                    new[] { nameof(Precio) });

            } else if (precio < 0m || precio > 9999999999.99m) {

                yield return new ValidationResult(
                    "El precio debe estar entre 0 y 9999999999,99.",
                    new[] { nameof(Precio) });

            } else if (precio != decimal.Round(precio, 2)) {

                yield return new ValidationResult(
                    "El precio admite hasta 2 decimales.",
                    new[] { nameof(Precio) });
            }
        }

        // Stock
        if (Stock.ValueKind != JsonValueKind.Undefined &&
            Stock.ValueKind != JsonValueKind.Null) {

            if (Stock.ValueKind != JsonValueKind.Number ||
                !Stock.TryGetInt32(out int stock)) {

                yield return new ValidationResult(
                    "El stock debe ser un número entero válido.",
                    new[] { nameof(Stock) });

            } else if (stock < 0) {
                
                yield return new ValidationResult(
                    "El stock no puede ser negativo.",
                    new[] { nameof(Stock) });

            }
        }
    }
}