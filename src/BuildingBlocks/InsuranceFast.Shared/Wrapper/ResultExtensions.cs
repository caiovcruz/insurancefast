using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceFast.Shared.Wrapper
{
    public static class ResultExtensions
    {
        public static IActionResult ToActionResult<T>(this Result<T> result)
        {
            if (result.IsSuccess)
            {
                return result.Status switch
                {
                    ResultStatus.Created =>
                        new CreatedResult(string.Empty, result.Data),

                    ResultStatus.NoContent =>
                        new NoContentResult(),

                    _ =>
                        new OkObjectResult(result.Data)
                };
            }

            return BuildFailure(result);
        }

        public static IActionResult ToActionResult(this Result result)
        {
            if (result.IsSuccess)
            {
                return result.Status switch
                {
                    ResultStatus.Created => new StatusCodeResult(201),
                    ResultStatus.NoContent => new NoContentResult(),
                    _ => new OkResult()
                };
            }

            return BuildFailure(result);
        }

        private static IActionResult BuildFailure(Result result)
        {
            return result.Status switch
            {
                ResultStatus.BadRequest =>
                    new BadRequestObjectResult(result.Errors),

                ResultStatus.NotFound =>
                    new NotFoundObjectResult(result.Errors),

                ResultStatus.Conflict =>
                    new ConflictObjectResult(result.Errors),

                ResultStatus.Unauthorized =>
                    new UnauthorizedObjectResult(result.Errors),

                ResultStatus.Forbidden =>
                    new ObjectResult(result.Errors)
                    {
                        StatusCode = StatusCodes.Status403Forbidden
                    },

                _ =>
                    new ObjectResult(result.Errors)
                    {
                        StatusCode = StatusCodes.Status500InternalServerError
                    }
            };
        }
    }
}
