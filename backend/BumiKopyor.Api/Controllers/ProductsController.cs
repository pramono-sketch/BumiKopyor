using Microsoft.AspNetCore.Mvc;

namespace BumiKopyor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetProducts()
    {
        var products = new[]
        {
            new
            {
                id=1,
                Name="Kelapa Kopyor",
                price=2500
            },
            new
            {
                id=2,
                Name="kelapa Hijau",
                Price=1200
            }
        };


        return Ok(products);
    }

}
