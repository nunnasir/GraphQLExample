using Microsoft.AspNetCore.Mvc;

namespace GraphQLExample.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}



/*
 GET, POST, PUT, DELETE
 
GET         /api/products
GET/1 --->  /api/products/"ss"
POST        /api/products   

/graphql


{  products {
    id
    name
    price
  }
}
 

// OrderId
// 

{
    "id": 4,
    "name": "New Product",
    "price": 99.99
}

{
    "name": "New Product",
}

{
    "name": "New Product",
    "price": 99.99
}


 */
