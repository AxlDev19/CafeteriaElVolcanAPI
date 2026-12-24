using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace CafeteriaElVolcan.Api.Exceptions;

public class InspectorDeErrores : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excepcion, CancellationToken cancelacion)
    {
        var status = excepcion switch
        {
            DatosInvalidosException => StatusCodes.Status400BadRequest,
            RecursoNoEncontradoException => StatusCodes.Status404NotFound,
            ReglaDeNegocioException => StatusCodes.Status409Conflict,
            _ => 0
        };

        if(status == 0)
        {
            return false;
        }
        contexto.Response.StatusCode = status;
        await contexto.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Title = "La inspección encontró un problema",
            Status = status,
            Detail = excepcion.Message
        }, cancelacion);
        return true;
    }
}