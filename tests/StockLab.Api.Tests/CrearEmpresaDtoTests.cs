using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using StockLab.Api.Dtos;

namespace StockLab.Api.Tests;

public class CrearEmpresaDtoTests {
    private static CrearEmpresaDto DesdeJson(string json) {

        return JsonSerializer.Deserialize<CrearEmpresaDto>(
            json,
            new JsonSerializerOptions(JsonSerializerDefaults.Web)
        ) ?? throw new InvalidOperationException(
            "No se pudo deserializar el DTO."
        );
    }

    private static List<ValidationResult> Validar(CrearEmpresaDto dto) {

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
    public void EmpresaValida_NormalizaNombreYMoneda() {

        var dto = DesdeJson(
            """{"nombre":"  ElectroTech  ","codigoMoneda":" ars "}"""
        );

        var errores = Validar(dto);

        Assert.Empty(errores);
        Assert.Equal("ElectroTech", dto.NombreValor);
        Assert.Equal("ARS", dto.CodigoMonedaValor);
    }

    [Theory]
    [InlineData(
        """{"codigoMoneda":"ARS"}""",
        "Nombre"
    )]
    [InlineData(
        """{"nombre":"   ","codigoMoneda":"ARS"}""",
        "Nombre"
    )]
    [InlineData(
        """{"nombre":123,"codigoMoneda":"ARS"}""",
        "Nombre"
    )]
    [InlineData(
        """{"nombre":"ElectroTech"}""",
        "CodigoMoneda"
    )]
    [InlineData(
        """{"nombre":"ElectroTech","codigoMoneda":"AR1"}""",
        "CodigoMoneda"
    )]
    [InlineData(
        """{"nombre":"ElectroTech","codigoMoneda":123}""",
        "CodigoMoneda"
    )]
    [InlineData(
        """{"nombre":"ElectroTech","codigoMoneda":null}""",
        "CodigoMoneda"
    )]

    public void EmpresaInvalida_RechazaCampo(string json, string campo) {

        var dto = DesdeJson(json);

        var errores = Validar(dto);

        Assert.Contains(
            errores,
            error => error.MemberNames.Contains(campo)
        );
    }

    [Fact]
    public void Empresa_RechazaFechaEnviadaPorCliente() {

        var json = """
        {
            "nombre": "ElectroTech",
            "codigoMoneda": "ARS",
            "fechaCreacionUtc": "2000-01-01T00:00:00Z"
        }
        """;

        Assert.Throws<JsonException>(() => DesdeJson(json));
    }
}