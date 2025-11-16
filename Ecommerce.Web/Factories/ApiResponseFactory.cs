using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Web.Factories
{
    public static class ApiResponseFactory
    {
        public static IActionResult CreateApiValueResponse(ActionContext actionContext)
        {
                var errors = actionContext.ModelState.Where(X => X.Value.Errors.Count > 0)
                .ToDictionary(X => X.Key
                , X => X.Value.Errors.Select(X => X.ErrorMessage).ToList());
                var problemDetails = new ProblemDetails()
                {
                    Title = "One or more validation errors occurred.",
                    Status = StatusCodes.Status400BadRequest,
                    Extensions =
                        {
                            { "errors", errors }
                        }
                };
                return new BadRequestObjectResult(problemDetails);
        }
    }
}
