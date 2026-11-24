using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Common;

namespace PowerFitnes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseContrllers : ControllerBase
    {
        public static ActionResult<T> ToActionResult<T>(Result<T> result)
        {
     
        
            if (result.Succes)
                return new OkObjectResult(result.Value);

            var statusCode = result.Kind switch
            {
                ResultKind.NotFound => StatusCodes.Status404NotFound,
                ResultKind.ValidationFailed => StatusCodes.Status400BadRequest,
                ResultKind.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest
            };

            return new ObjectResult(new
            {
                message = result.Message,
                errors = result.Errors
            })
            {
                StatusCode = statusCode
            };
        }

        public static ActionResult<T> ToActionResult<T>(Result result)
        {
            if (result.Succes)
                return new OkResult();

            return new BadRequestObjectResult(new
            {
                message = result.Error
            });
        }

        public static ActionResult ToActionResult(Result result)
        {
            if (result.Succes)
                return new OkResult();

            return new BadRequestObjectResult(new
            {
                message = result.Error
            });
        }
    }
}
