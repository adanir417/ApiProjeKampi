using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ApiProjeKampi.WebApi.Controllers
{
    [ApiController]
    public class ErrorController : ControllerBase
    {
        private readonly ILogger<ErrorController> _logger;

        public ErrorController(ILogger<ErrorController> logger)
        {
            _logger = logger;
        }

        [Route("/error")]
        public IActionResult HandleError()
        {
            //var path = HttpContext.Request.Path;
            //if (path.StartsWithSegments("/openapi") || path.StartsWithSegments("/swagger") || path.StartsWithSegments("/scalar"))
            //{
            //    // İsterseniz özel bir şey dönebilirsiniz, ama bu önerilmez.
            //    return NotFound();
            //}
            var context = HttpContext.Features.Get<IExceptionHandlerFeature>();
            var exception = context?.Error;
            if (exception != null)
            {
                _logger.LogError(exception, "An unhandled exception occurred.");
            }
            return Problem(
                detail: "An unexpected error occurred. Please try again later.",
                statusCode: 500,
                title: "Internal Server Error"
            );
            
        }
    }
}
