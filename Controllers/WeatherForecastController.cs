using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var products = new[]
        {
            new
            {
                Id = 1,
                Name = "Laptop",
                Price = 50000,
                Quantity = 10
            },
            new
            {
                Id = 2,
                Name = "Mobile",
                Price = 20000,
                Quantity = 15
            },
            new
            {
                Id = 3,
                Name = "Smart TV",
                Price = 70000,
                Quantity = 20
            }
        };

        return Ok(products);
    }
}
