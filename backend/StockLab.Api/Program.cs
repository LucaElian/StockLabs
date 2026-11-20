using Microsoft.EntityFrameworkCore;
using StockLab.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Registrar controladores y OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Obtener la cadena de conexion desde la configuracion
var connectionString = builder.Configuration.GetConnectionString("StockLabDb") ?? throw new InvalidOperationException(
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

// Middleware
app.UseHttpsRedirection();
app.UseAuthorization();

// Registrar las rutas de los controladores
app.MapControllers();

// Iniciar el servidor
app.Run();