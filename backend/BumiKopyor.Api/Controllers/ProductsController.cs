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
        // PRODUK 1
        new Product
        {
            Id = 1,
            Name = "Kelapa Kopyor Segar Utuh Grade A",
            Description = "Daging tebal pulen alami, air manis segar bergaransi sensor akustik lolos seleksi lab sentra.",
            Price = 45000,
            PriceLabel = "Harga Petani",
            Unit = "/butir",
            UnitDetail = "Tersisa 45 butir",
            Rating = 4.9,
            Reviews = 142,
            Badges = new()
            {
                new ProductBadge { Label = "Panen Hari Ini", Variant = "green" },
                new ProductBadge { Label = "Grade A", Variant = "white" }
            },
            Farmer = "Kebun Pak Joko",
            Location = "Dukuhseti, Pati",
            Category = "Kelapa Kopyor Segar",
            Tags = new() { "Grade A Super", "Siap Kirim" },
            Wishlist = false,
            StockStatus = "available",
            ImageLabel = "Kelapa Kopyor Segar Belah"
        },

        // PRODUK 2
        new Product
        {
            Id = 2,
            Name = "Daging Kopyor Beku Vakum 500g",
            Description = "Daging kopyor murni dibekukan seketika (-18°C) tanpa pemanis buatan, siap olah hotel & resto.",
            Price = 58000,
            PriceLabel = "Kemasan 500g",
            Unit = "/pack",
            UnitDetail = "Stok Melimpah",
            Rating = 5.0,
            Reviews = 312,
            Badges = new()
            {
                new ProductBadge { Label = "Best Seller", Variant = "orange" },
                new ProductBadge { Label = "100% Tanpa Air", Variant = "white" }
            },
            Farmer = "Mitra Tani Berkah",
            Location = "Tayu, Pati",
            Category = "Bahan Baku B2B",
            Tags = new() { "Grade A Super", "Siap Kirim" },
            Wishlist = false,
            StockStatus = "available",
            ImageLabel = "Daging Kopyor Beku Vakum"
        },

        // PRODUK 3
        new Product
        {
            Id = 3,
            Name = "Es Kopyor Sirup Cocopandan Botol 350ml",
            Description = "Daging kopyor melimpah dengan sirup gula aren asli dan sari kopyor segar asli Pati.",
            Price = 22000,
            PriceLabel = "Siap Saji 350ml",
            Unit = "/botol",
            UnitDetail = "Cold Bottled",
            Rating = 4.8,
            Reviews = 89,
            Badges = new()
            {
                new ProductBadge { Label = "Siap Minum", Variant = "cyan" }
            },
            Farmer = "UMKM Ny. Wardani",
            Location = "Margoyoso, Pati",
            Category = "Olahan Dingin",
            Tags = new() { "Siap Kirim" },
            Wishlist = false,
            StockStatus = "available",
            ImageLabel = "Es Kopyor Sirup Cocopandan"
        },

        // PRODUK 4
        new Product
        {
            Id = 4,
            Name = "Extra Virgin Coconut Oil (VCO) 250ml",
            Description = "Fermentasi dingin alami kaya asam laurat, tanpa pemanasan kimiawi untuk daya tahan tubuh & kulit.",
            Price = 75000,
            PriceLabel = "Kemasan 250ml",
            Unit = "/botol",
            UnitDetail = "Asam Laurat 53%",
            Rating = 4.9,
            Reviews = 64,
            Badges = new()
            {
                new ProductBadge { Label = "Cold Pressed", Variant = "cyan" },
                new ProductBadge { Label = "Organik", Variant = "green" }
            },
            Farmer = "Koperasi Makmur",
            Location = "Gembong, Pati",
            Category = "Bahan Baku B2B",
            Tags = new() { "Grade A Super" },
            Wishlist = false,
            StockStatus = "available",
            ImageLabel = "VCO Extra Virgin 250ml"
        },

        // PRODUK 5
        new Product
        {
            Id = 5,
            Name = "Kelapa Kopyor Wulung Super (Kulit Merah)",
            Description = "Khasiat herbal tinggi dan tekstur lembut premium favorit kolektor buah & pecinta kopyor nusantara.",
            Price = 55000,
            PriceLabel = "Varietas Khusus",
            Unit = "/butir",
            UnitDetail = "Panen 3 Hari",
            Rating = 4.9,
            Reviews = 42,
            Badges = new()
            {
                new ProductBadge { Label = "Pre-Order", Variant = "amber" },
                new ProductBadge { Label = "Varietas Langka", Variant = "white" }
            },
            Farmer = "Kebun Pak Toni",
            Location = "Tayu, Pati",
            Category = "Kelapa Kopyor Segar",
            Tags = new() { "Pre-Order" },
            Wishlist = false,
            StockStatus = "preorder",
            ImageLabel = "Kelapa Kopyor Wulung Kulit Merah"
        },

        // PRODUK 6
        new Product
        {
            Id = 6,
            Name = "Daging Kopyor Flakes Grade B (500g)",
            Description = "Potongan daging kopyor praktis untuk campuran kafe, dessert, es teler, dan pastry artisan.",
            Price = 38000,
            PriceLabel = "Kemasan 500g",
            Unit = "/pack",
            UnitDetail = "Ideal Kafe & Es",
            Rating = 4.7,
            Reviews = 76,
            Badges = new()
            {
                new ProductBadge { Label = "Hemat", Variant = "teal" }
            },
            Farmer = "Sentra Tayu",
            Location = "Tayu, Pati",
            Category = "Bahan Baku B2B",
            Tags = new() { "Siap Kirim" },
            Wishlist = false,
            StockStatus = "available",
            ImageLabel = "Daging Kopyor Flakes"
        }
    };

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetProducts()
    {
        return Ok(products);
    }
}
