using Microsoft.AspNetCore.Mvc;

namespace Middleware.ErrorHandling
{
    public class ErrorFormatterContext
    {
        private readonly IEnumerable<IErrorFormatterStrategy> _strategies;


        public ErrorFormatterContext(IEnumerable<IErrorFormatterStrategy> strategies)
        {
            _strategies = strategies;
        }


        public IActionResult Format(Exception ex, string clientType)
        {
            var strategy = _strategies.FirstOrDefault(s =>
            s.ClientType.Equals(clientType, StringComparison.OrdinalIgnoreCase))
            ?? _strategies.First(s => s.ClientType == "Mobile"); // default


            return strategy.Format(ex);
        }
    }
}
