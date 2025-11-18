using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

namespace PlasticHouseWebAPI
{
    public class ValidationFilter
    {
        
            private readonly ILogger<ValidationFilter> _logger;

            public ValidationFilter(ILogger<ValidationFilter> logger)
            {
                _logger = logger;
            }

            public void OnActionExecuting(ActionExecutingContext context)
            {
                // Verifica si el estado del modelo es inválido 
                if (!context.ModelState.IsValid)
                {
                    // MÉTRICA DE ERRORES DE VALIDACIÓN
                    _logger.LogWarning(
                        "BUSINESS METRIC: Validation Error. Path: {Path}, Errors: {@Errors}",
                        context.HttpContext.Request.Path,
                        context.ModelState.Values.SelectMany(v => v.Errors)
                                                 .Select(e => e.ErrorMessage)
                    );

                    // Devuelve una respuesta 400 Bad Request estandarizada
                    context.Result = new BadRequestObjectResult(context.ModelState);
                }
            }

            public void OnActionExecuted(ActionExecutedContext context) { } // No hace nada después
        
    }
}
