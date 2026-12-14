using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using StockLab.Api.Data;
using StockLab.Api.Dtos;
using StockLab.Api.Services;

namespace StockLab.Api.Tests;

public class EmpresaServiceTests {

    [Fact]
    public async Task CrearAsync_GuardaEmpresaConDepositoPrincipal() {

        // Crear una base de datos temporal para esta prueba.
        var opciones = new DbContextOptionsBuilder<StockLabDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        // Crear el contexto y el servicio.
        await using var contexto = new StockLabDbContext(opciones);

        var servicio = new EmpresaService(contexto);

        // Preparar los datos de entrada.
        var dto = JsonSerializer.Deserialize<CrearEmpresaDto>(
            """{"nombre":" ElectroTech ","codigoMoneda":" ars "}""",
            new JsonSerializerOptions(JsonSerializerDefaults.Web)
        ) ?? throw new InvalidOperationException(
            "No se pudo deserializar el DTO."
        );

        // Ejecutar la operación que queremos probar.
        var empresa = await servicio.CrearAsync(dto);

        // Utilizar otro contexto para consultar lo guardado.
        await using var verificador = new StockLabDbContext(opciones);

        var guardada = await verificador.Empresas
            .Include(e => e.Depositos)
            .SingleAsync(e => e.Id == empresa.Id);

        // Comprobar la empresa.
        Assert.Equal("ElectroTech", guardada.Nombre);
        Assert.Equal("ARS", guardada.CodigoMoneda);

        // Comprobar que existe exactamente un depósito.
        var deposito = Assert.Single(guardada.Depositos);

        Assert.Equal("Principal", deposito.Nombre);
        Assert.True(deposito.Activo);
        Assert.Equal(guardada.Id, deposito.EmpresaId);
    }
}