using Microsoft.AspNetCore.Mvc;

namespace StockLab.Api.Validation;

public static class RespuestasValidacion {
    private const string MensajeSolicitudInvalida = "No pudimos leer los datos enviados.";

    public static IActionResult Crear(ActionContext context) {

        var errores = new Dictionary<string, string[]>();

        foreach (var entrada in context.ModelState) {

            if (entrada.Key == "dto")
                continue;

            if (entrada.Value == null ||
                entrada.Value.Errors.Count == 0)
                continue;

            var esErrorJson = entrada.Key.StartsWith("$");

            var campo = entrada.Key
                .TrimStart('$', '.')
                .Split('.')
                .Last()
                .ToLowerInvariant();

            if (string.IsNullOrEmpty(campo))
                campo = "solicitud";

            var mensajes = entrada.Value.Errors.Select(error => {

                if (esErrorJson) {
                    return campo switch
                    {
                        "precio" => "El precio debe ser un número válido.",
                        "stock" => "El stock debe ser un número entero válido.",
                        "nombre" => "El nombre debe ser texto.",
                        _ => MensajeSolicitudInvalida
                    };
                }

                if (campo == "solicitud")
                    return MensajeSolicitudInvalida;

                return string.IsNullOrWhiteSpace(error.ErrorMessage)
                    ? "El valor ingresado no es válido."
                    : error.ErrorMessage;

            }).ToArray();

            errores[campo] = mensajes;
        }

        if (errores.Count == 0) {
            errores["solicitud"] = [MensajeSolicitudInvalida];
        }

        return new BadRequestObjectResult(
            new ValidationProblemDetails(errores)
            {
                Title = "Datos inválidos",
                Status = 400
            }
        );
    }
}
