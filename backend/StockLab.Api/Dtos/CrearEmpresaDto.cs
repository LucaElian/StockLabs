using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StockLab.Api.Dtos;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class CrearEmpresaDto : IValidatableObject {

    public JsonElement Nombre { get; set; }
    public JsonElement CodigoMoneda { get; set; }

    [JsonIgnore]
    [ValidateNever]
    public string NombreValor =>
        Nombre.GetString()!
                    .Trim();

    [JsonIgnore]
    [ValidateNever]
    public string CodigoMonedaValor =>
        CodigoMoneda.GetString()!
                    .Trim()
                    .ToUpperInvariant();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) {
        
        // Nombre
        if (Nombre.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null) {

            yield return new ValidationResult(
                "El nombre de la empresa es obligatorio.",
                new[] { nameof(Nombre) });

        } else if (Nombre.ValueKind != JsonValueKind.String) {

            yield return new ValidationResult(
                "El nombre debe ser texto.",
                new[] { nameof(Nombre) });
        
        } else if (string.IsNullOrWhiteSpace(Nombre.GetString())) {

            yield return new ValidationResult(
                "El nombre de la empresa es obligatorio.",
                new[] { nameof(Nombre) });
        
        } else if (Nombre.GetString()!.Trim().Length > 120) {

            yield return new ValidationResult(
                "El nombre admite hasta 120 caracteres.",
                new[] { nameof(Nombre) });
        }

        // Código de moneda
        if (CodigoMoneda.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null) {

            yield return new ValidationResult(
                "La moneda es obligatoria.",
                new[] { nameof(CodigoMoneda) });
        
        } else if (CodigoMoneda.ValueKind != JsonValueKind.String) {

            yield return new ValidationResult(
                "La moneda debe ser texto.",
                new[] { nameof(CodigoMoneda) });
        
        } else if (string.IsNullOrWhiteSpace(CodigoMoneda.GetString())) {

            yield return new ValidationResult(
                "La moneda es obligatoria.",
                new[] { nameof(CodigoMoneda) });
        
        } else {

            var moneda = CodigoMoneda.GetString()!
                .Trim()
                .ToUpperInvariant();

            if (moneda.Length != 3 ||
                moneda.Any(c => c < 'A' || c > 'Z')) {

                yield return new ValidationResult(
                    "La moneda debe contener tres letras.",
                    new[] { nameof(CodigoMoneda) });
            }
        }
    }
}