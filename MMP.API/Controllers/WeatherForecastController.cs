using Microsoft.AspNetCore.Mvc;
using MMP.API.Middleware;
using MMP.Core.Exceptions;
using MMP.Core.Interfaces;
using MMP.Logging.Abstractions;
using System.ComponentModel.DataAnnotations;

namespace MMP.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        //private readonly ILogger _logger;
        private readonly IAppLogger<WeatherForecastController> _logger;
        private readonly IExceptionLogger _exceptionLogger;

        public WeatherForecastController(IAppLogger<WeatherForecastController> logger, IExceptionLogger exceptionLogger) //ILogger logger
        {
            _logger = logger;
            _exceptionLogger = exceptionLogger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            //1.
            //throw new KeyNotFoundException("User not found");

            //2.
            //int k = 5/0;

            //3. Authorization Error
            //throw new ForbiddenException("Access denied for this resource");            

            _logger.LogInformation("Starting weather forecast started..");

            try
            {
                _logger.LogInformation("Weather forecast method in progress..");

                return Enumerable.Range(1, 5).Select(index => new WeatherForecast
                {
                    Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    TemperatureC = Random.Shared.Next(-20, 55),
                    Summary = Summaries[Random.Shared.Next(Summaries.Length)]
                })
            .ToArray();

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Weather forecast method failed.");
                //Business Exceptions
                throw new ArgumentException("Email already exists");
                throw new ForbiddenException("Access denied for this resource");
                throw;
            }

        }

        //[HttpGet(Name = "ValidateWeatherForecast")]
        //public async Task ValidateAsync()
        //{
        //    try
        //    {
        //        // Using a List
        //        IEnumerable<string> names = new List<string> { "Alice", "Bob", "Charlie" };

        //        // Using an Array
        //        IEnumerable<string> colors = new string[] { "Red", "Green", "Blue" };

        //        if (colors.Any())
        //            throw new ValidationRuleException(colors);
        //    }
        //    catch (Exception ex) when (ex is not MMPException)
        //    {
        //        // Log unexpected errors from non-API layers too
        //        await _exceptionLogger.LogAsync(ex, "MMP.API");
        //        throw new MMPException("ValidateWeatherForecast failed unexpectedly.", ex);
        //    }
        //}
    }
}
