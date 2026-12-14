using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using StockLab.Api.Dtos;

namespace StockLab.Api.Tests;

public class CrearProductoDtoTests {
    private static CrearProductoDto DesdeJson(string json) {

        return JsonSerializer.Deserialize<CrearProductoDto>(
            json,
            new JsonSerializerOptions(JsonSerializerDefaults.Web)
        ) ?? throw new InvalidOperationException(
            "No se pudo deserializar el DTO."
        );
    }

    private static List<ValidationResult> Validar(CrearProductoDto dto) {

        var resultados = new List<ValidationResult>();

        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            resultados,
            validateAllProperties: true
        );

        return resultados;
    }

    [Fact]
    public void ProductoValido_NoGeneraErrores()
    {
        var dto = DesdeJson(
            """{"nombre":"Mouse","precio":10.5,"stock":2}"""
        );

        var errores = Validar(dto);

        Assert.Empty(errores);
    }

    [Theory]
    [InlineData(
        """{"nombre":" ","precio":10,"stock":2}""",
        "Nombre"
    )]
    [InlineData(
        """{"nombre":"Mouse","precio":-1,"stock":2}""",
        "Precio"
    )]
    [InlineData(
        """{"nombre":"Mouse","precio":10,"stock":-1}""",
        "Stock"
    )]
    
    public void ProductoInvalido_RechazaCampo(string json, string campo) {
        
        var dto = DesdeJson(json);

        var errores = Validar(dto);

        Assert.Contains(
            errores,
            error => error.MemberNames.Contains(campo)
        );
    }
}