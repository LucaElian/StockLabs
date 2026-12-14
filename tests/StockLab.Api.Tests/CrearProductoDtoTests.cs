using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using StockLab.Api.Dtos;

namespace StockLab.Api.Tests;

public class CrearProductoDtoTests {
    private static CrearProductoDto DesdeJson(string json) {

        return JsonSerializer.Deserialize<CrearProductoDto>(
            json,
            new JsonSerializerOptions(JsonSerializerDefaults.Web)
        )!;
    }

    [Fact]
    public void ProductoValido_NoGeneraErrores()
    {
        var dto = DesdeJson(
            """{"nombre":"Mouse","precio":10.5,"stock":2}"""
        );

        var resultados = new List<ValidationResult>();

        var esValido = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            resultados,
            validateAllProperties: true
        );

        Assert.True(esValido);
        Assert.Empty(resultados);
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
    
    public void ProductoInvalido_RechazaCampo(
        string json,
        string campo
    )
    {
        var dto = DesdeJson(json);
        var resultados = new List<ValidationResult>();

        var esValido = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            resultados,
            validateAllProperties: true
        );

        Assert.False(esValido);

        Assert.Contains(
            resultados,
            resultado => resultado.MemberNames.Contains(campo)
        );
    }
}