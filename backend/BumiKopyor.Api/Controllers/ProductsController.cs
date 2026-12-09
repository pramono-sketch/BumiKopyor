// backend/BumiKopyor.Api/Controllers/ProductsController.cs
using Microsoft.AspNetCore.Mvc;
using BumiKopyor.Api.Models;

namespace BumiKopyor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> products = new()
    {
        new Product
        {
            Id = 1,
            Name = "Kelapa Kopyor Segar Utuh Grade A",
            Description = "Daging tebal pulen alami, air manis segar.",
            Price = 45000,
            PriceLabel = "Harga Petani",
            Unit = "/butir",
            UnitDetail = "Tersisa 45 butir",
            Rating = 4.9,
            Reviews = 142,
            Farmer = "Kebun Pak Joko",
            Location = "Dukuhseti, Pati",
            Category = "Kelapa Kopyor Segar",
            Badges = new()
            {
                new ProductBadge { Label = "Panen Hari Ini", Variant = "green" },
                new ProductBadge { Label = "Grade A", Variant = "white" }
            },
            Tags = new() { "Grade A Super", "Siap Kirim" },
            Wishlist = false,
            StockStatus = "available",
            ImageLabel = "Kelapa Kopyor Segar Belah"
        },

        new Product
        {
            Id = 2,
            Name = "Daging Kopyor Beku Vakum 500g",
            Description = "Daging kopyor murni dibekukan tanpa pemanis buatan.",
            Price = 58000,
            PriceLabel = "Kemasan 500g",
            Unit = "/pack",
            UnitDetail = "Stok Melimpah",
            Rating = 5.0,
            Reviews = 312,
            Farmer = "Mitra Tani Berkah",
            Location = "Tayu, Pati",
            Category = "Bahan Baku B2B",
            Badges = new()
            {
                new ProductBadge { Label = "Best Seller", Variant = "orange" },
                new ProductBadge { Label = "100% Tanpa Air", Variant = "white" }
            },
            Tags = new() { "Grade A Super", "Siap Kirim" },
            Wishlist = false,
            StockStatus = "available",
            ImageLabel = "Daging Kopyor Beku Vakum"
        }
    };

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetProducts()
    {
        return Ok(products);
    }
}
