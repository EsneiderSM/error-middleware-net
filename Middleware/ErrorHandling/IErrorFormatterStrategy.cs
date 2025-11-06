using Microsoft.AspNetCore.Mvc;

namespace Middleware.ErrorHandling
{
    public interface IErrorFormatterStrategy
    {
        string ClientType { get; }
        IActionResult Format(Exception ex);
    }
}
