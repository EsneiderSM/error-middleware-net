using Microsoft.AspNetCore.Mvc;
using Middleware.Models;

namespace Middleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("throw")]
        public IActionResult ThrowError()
        {
            throw new ArgumentException("This is a test validation error.");
        }


        [HttpGet("success")]
        public IActionResult Success()
        {
            var response = new ApiResponseModel<string>
            {
                Header = new HeaderModel
                {
                    ReponseCode = 200,
                    Message = "<ul><li>Success</li></ul>",
                    Success = true,
                    ErrorList = null
                },
                Data = "Successful result"
            };


            return Ok(response);
        }
    }
}
