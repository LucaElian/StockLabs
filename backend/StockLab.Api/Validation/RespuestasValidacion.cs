using Microsoft.AspNetCore.Mvc;

namespace StockLab.Api.Validation;

public static class RespuestasValidacion {
    private const string MensajeSolicitudInvalida = "No pudimos leer los datos enviados.";

    public static IActionResult Crear(ActionContext context) {

        var errores = new Dictionary<string, string[]>();

        foreach (var entrada in context.ModelState) {

            if (entrada.Value is null ||
                entrada.Value.Errors.Count == 0)
                continue;

            var campo = ObtenerCampo(entrada.Key);

            var esErrorJson = entrada.Key.StartsWith(
                "$", StringComparison.Ordinal);

            var mensajes = entrada.Value.Errors.Select(error => {

                if (esErrorJson || campo == "solicitud")
                    return MensajeSolicitudInvalida;

                return string.IsNullOrWhiteSpace(error.ErrorMessage)
                    ? "El valor ingresado no es válido."
                    : error.ErrorMessage;
            
            }).Distinct().ToArray();

            if (errores.TryGetValue(campo, out var anteriores)) {

                errores[campo] = anteriores
                    .Concat(mensajes)
                    .Distinct()
                    .ToArray();
                
            } else
                errores[campo] = mensajes;
        }

        if (errores.Count == 0)
            errores["solicitud"] = [MensajeSolicitudInvalida];

        return new BadRequestObjectResult(
            new ValidationProblemDetails(errores)
            {
                Title = "Datos inválidos",
                Status = 400
            }
        );
    }

    private static string ObtenerCampo(string ruta) {

        var campo = ruta
            .TrimStart('$', '.')
            .Split('.')
            .Last();
        
        if (string.IsNullOrWhiteSpace(campo) ||
            campo.Equals("dto", StringComparison.OrdinalIgnoreCase))
            return "solicitud";

        return campo.ToLowerInvariant();
    }
}