using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Diagnostics;

namespace Pedidos360.Controllers
{
    [AllowAnonymous]
    public class ErrorController : Controller
    {
        private readonly ILogger<ErrorController> _logger;
        public ErrorController(ILogger<ErrorController> logger) => _logger = logger;

        [Route("Error/{codigo:int}")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Index(int codigo)
        {
            Response.StatusCode = codigo is >= 400 and <= 599 ? codigo : 500;
            var error = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            if (error != null)
                _logger.LogError(error.Error, "Error en solicitud {TraceId}", HttpContext.TraceIdentifier);
            if (error?.Path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase) == true)
                return Problem(statusCode: 500, title: "Error interno del servidor");
            if (codigo == 404)
            {
                return View("NoEncontrado");
            }

            return View("~/Views/Error/general.cshtml");
        }
    }
}