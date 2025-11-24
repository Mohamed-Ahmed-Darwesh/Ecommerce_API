using Ecommerce.Shared.CommonExceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Presentaion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiBaseController : ControllerBase
    {
        protected ActionResult<T> HandleResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
                return Ok(result.Value);
            else
                return HandleProblem(result.Errors);

        }
        protected IActionResult HandleResult(Result result)
        {
            if (result.IsSuccess)
                return NoContent();
            else
                return HandleProblem(result.Errors);
        }

        private ActionResult HandleProblem(IReadOnlyList<Error> errors)
        {

            if (errors.Count == 0)
            {
                return Problem(
                    title: "Unexpected Error"
                    , detail: "An unexpected error occurred."
                    , type: "Failure"
                    , statusCode: StatusCodes.Status500InternalServerError);
            }
            else if (errors.All(e => e.ErrorType == ErrorType.Validation))
            {
                return HandleValidationProblems(errors);
            }
            return HandleSingleError(errors[0]);
            
        }
        private ActionResult HandleSingleError(Error error)
        {
            return Problem(
                title: error.Code
                , detail: error.Description
                , type: error.ErrorType.ToString()
                , statusCode: GetStatusCodeForErrors(error.ErrorType));
        }
        private static int GetStatusCodeForErrors(ErrorType error) => error switch
        {
            ErrorType.Failure => StatusCodes.Status500InternalServerError,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.InvalidCredentials => StatusCodes.Status401Unauthorized,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status500InternalServerError
        };
        private ActionResult HandleValidationProblems(IReadOnlyList<Error> errors)
        {
            var modelState = new ModelStateDictionary();
            foreach(var error in errors)
            {
                modelState.AddModelError(error.Code, error.Description);
            }
            return ValidationProblem(modelState);
        }
    } 
}
