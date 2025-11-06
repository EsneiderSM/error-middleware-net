using Microsoft.AspNetCore.Mvc;
using Middleware.Models;

namespace Middleware.ErrorHandling
{
    public class WebErrorFormatter : IErrorFormatterStrategy
    {
        public string ClientType => "WebApp";


        public IActionResult Format(Exception ex)
        {
            var (statusCode, message, errors) = MapException(ex);


            var response = new ApiResponseModel<object>
            {
                Header = new HeaderModel
                {
                    ReponseCode = statusCode,
                    Message = message,
                    Success = false,
                    ErrorList = errors
                },
                Data = null
            };


            return new ObjectResult(response) { StatusCode = statusCode };
        }


        private (int statusCode, string message, List<string> errors) MapException(Exception ex)
        {
            return ex switch
            {
                UnauthorizedAccessException => (401, FormatHtml("Unauthorized access."), new List<string> { ex.Message }),
                ArgumentException => (400, FormatHtml("Validation error."), new List<string> { ex.Message }),
                _ => (500, FormatHtml("An error has occurred, please try again later"), new List<string> { ex.Message })
            };
        }


        private string FormatHtml(string message)
        {
            return $"<ul><li>{message}</li></ul>";
        }
    }
}
