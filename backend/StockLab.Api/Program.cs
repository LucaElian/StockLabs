using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

using StockLab.Api.Data;
using StockLab.Api.Services;
using StockLab.Api.Validation;

var builder = WebApplication.CreateBuilder(args);

// Registrar controladores y OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Servicios
builder.Services.AddScoped<ProductoService>();
builder.Services.AddScoped<EmpresaService>();

// Respuestas para errores de validación
builder.Services.Configure<ApiBehaviorOptions>(options => {

    options.InvalidModelStateResponseFactory =
        RespuestasValidacion.Crear;

});

// Obtener la cadena de conexion desde la configuracion
var connectionString = builder.Configuration.GetConnectionString("StockLabDb") ?? 
    throw new InvalidOperationException(
        "No se encontro StockLabDb."
);

// Registrar PostgreSQL con Entity Framework Core
builder.Services.AddDbContext<StockLabDbContext>(options =>
    options.UseNpgsql(connectionString)
);

// Construir la app
var app = builder.Build();

// Herramientas disponibles durante el desarollo
if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
}

app.MapControllers();

// Middleware
app.UseHttpsRedirection();
app.UseAuthorization();

// Iniciar el servidor
app.Run();