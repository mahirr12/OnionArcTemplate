using MHS.OnionArcTemplate.Contracts.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MHS.OnionArcTemplate.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomBaseController : ControllerBase
    {
        [NonAction]
        public IActionResult CreateActionResult<T>(ServiceResponseDto<T> response)
        {
            if (response == null)
                return StatusCode(500, "Unexpected null response from service.");

            if (response.StatusCode == 204 || response.Result == null)
            {
                return new ObjectResult(null)
                {
                    StatusCode = response.StatusCode
                };
            }

            return new ObjectResult(response)
            {
                StatusCode = response.StatusCode
            };
        }

        [NonAction]
        protected IActionResult OkResponse<T>(T data, int statusCode = 200)
        {
            return CreateActionResult(ServiceResponseDto<T>.Success(data, statusCode));
        }

        [NonAction]
        protected IActionResult FailResponse<T>(string error, int statusCode = 400)
        {
            return CreateActionResult(ServiceResponseDto<T>.Fail(statusCode, error));
        }
        [NonAction]
        protected IActionResult EmptySuccessResponse<T>()
        {
            return CreateActionResult(ServiceResponseDto<T>.Success(204));
        }
    }
}

