using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers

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

        [HttpDelete("Hello")]

        public IActionResult Hello(int id) => BadRequest(new { id, message = "id not found." });

        [HttpGet("Hello")]
        public IActionResult Hello() => Ok(new { greet = "Hello" });

        [HttpGet("Hello/{name}")]
        public IActionResult Hello(string name) => Ok(new { greetings = "Hello" + name });

        [HttpGet("Hello-again")]
        public IActionResult HelloAgain([FromQuery] string name) => Ok(new { greet = "Hello Again " + name });

        [HttpGet("Student")]
            public IActionResult FirstName() => Ok(new { Surname = "Ardeza", FirstName = "Alexa", Course = "BSIT32E1" });

        [HttpPost("Hello")]
            public IActionResult HelloPost([FromBody] HelloPostRequest greeting)
                => Ok(new { value = greeting });


        [HttpPut("Hello")]
            public IActionResult HelloPut([FromBody] HelloPutRequest greeting)
            {
                return Ok(new
                {
                    greet = greeting,
                    DateNow = DateTime.Now,
                });
            }

        }
    }