using BL_Comparator.Entities;
using BL_Comparator.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace BL_Comparator.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            await context.Database.MigrateAsync();

            // 2. Seed Brands
            if (!await context.Brands.AnyAsync())
            {
                var brands = new List<Brand>
                {
                    new()
                    {
                        Name = "Dell Technologies",
                        Slug = "dell-technologies",
                        Country = "USA",
                        WebsiteUrl = "https://www.dell.com/fr-be",
                        AverageLeadTimeDays = 3
                    },
                    new()
                    {
                        Name = "Lenovo Enterprise",
                        Slug = "lenovo-enterprise",
                        Country = "China",
                        WebsiteUrl = "https://www.lenovo.com/be/fr/",
                        AverageLeadTimeDays = 4
                    },
                    new()
                    {
                        Name = "HP Business",
                        Slug = "hp-business",
                        Country = "USA",
                        WebsiteUrl = "https://www.hp.com/be-fr/home.html",
                        AverageLeadTimeDays = 2
                    },
                    new()
                    {
                        Name = "LG Commercial",
                        Slug = "lg-commercial",
                        Country = "South Korea",
                        WebsiteUrl = "https://www.lg.com/be_fr/",
                        AverageLeadTimeDays = 5
                    }
                };

                context.Brands.AddRange(brands);
                await context.SaveChangesAsync();
            }

            // 3. Seed Categories with inline SVGs & AttributeDefinitions
            if (!await context.Categories.AnyAsync())
            {
                var laptopsCategory = new Category
                {
                    Name = "Business Laptops",
                    Slug = "business-laptops",
                    Description = "Enterprise-grade laptops for developers, executives, and mobile teams.",
                    IconSvg = """<svg xmlns="http://w3.org" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="3" width="20" height="14" rx="2" ry="2"></rect><line x1="2" y1="20" x2="22" y2="20"></line></svg>""",
                    AttributeDefinitions =
                    [
                        new AttributeDefinition { Name = "RAM", Unit = "GB", DataType = AttributeDataType.Number, IsFilterable = true, HigherIsBetter = true, DisplayOrder = 1 },
                        new AttributeDefinition { Name = "Storage", Unit = "GB", DataType = AttributeDataType.Number, IsFilterable = true, HigherIsBetter = true, DisplayOrder = 2 },
                        new AttributeDefinition { Name = "Weight", Unit = "kg", DataType = AttributeDataType.Decimal, IsFilterable = true, HigherIsBetter = false, DisplayOrder = 3 },
                        new AttributeDefinition { Name = "Battery Life", Unit = "hours", DataType = AttributeDataType.Number, IsFilterable = true, HigherIsBetter = true, DisplayOrder = 4 },
                        new AttributeDefinition { Name = "Processor", Unit = null, DataType = AttributeDataType.Text, IsFilterable = true, HigherIsBetter = null, DisplayOrder = 5 },
                        new AttributeDefinition { Name = "Thunderbolt 4", Unit = null, DataType = AttributeDataType.Boolean, IsFilterable = true, HigherIsBetter = true, DisplayOrder = 6 }
                    ]
                };

                var monitorsCategory = new Category
                {
                    Name = "4K Office Monitors",
                    Slug = "4k-office-monitors",
                    Description = "High-resolution ergonomic displays with USB-C docking for workstations.",
                    IconSvg = """<svg xmlns="http://w3.org" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="3" width="20" height="14" rx="2" ry="2"></rect><line x1="8" y1="21" x2="16" y2="21"></line><line x1="12" y1="17" x2="12" y2="21"></line></svg>""",
                    AttributeDefinitions =
                    [
                        new AttributeDefinition { Name = "Screen Size", Unit = "inch", DataType = AttributeDataType.Decimal, IsFilterable = true, HigherIsBetter = true, DisplayOrder = 1 },
                        new AttributeDefinition { Name = "Refresh Rate", Unit = "Hz", DataType = AttributeDataType.Number, IsFilterable = true, HigherIsBetter = true, DisplayOrder = 2 },
                        new AttributeDefinition { Name = "USB-C Power Delivery", Unit = "W", DataType = AttributeDataType.Number, IsFilterable = true, HigherIsBetter = true, DisplayOrder = 3 },
                        new AttributeDefinition { Name = "Panel Type", Unit = null, DataType = AttributeDataType.Text, IsFilterable = true, HigherIsBetter = null, DisplayOrder = 4 },
                        new AttributeDefinition { Name = "Height Adjustable", Unit = null, DataType = AttributeDataType.Boolean, IsFilterable = true, HigherIsBetter = true, DisplayOrder = 5 }
                    ]
                };

                context.Categories.AddRange(laptopsCategory, monitorsCategory);
                await context.SaveChangesAsync();
            }

            // 4. Seed B2B Products with AttributeValues & PriceTiers
            if (!await context.Products.AnyAsync())
            {
                var dell = await context.Brands.FirstAsync(b => b.Slug == "dell-technologies");
                var lenovo = await context.Brands.FirstAsync(b => b.Slug == "lenovo-enterprise");
                var hp = await context.Brands.FirstAsync(b => b.Slug == "hp-business");
                var lg = await context.Brands.FirstAsync(b => b.Slug == "lg-commercial");

                var laptopCat = await context.Categories
                    .Include(c => c.AttributeDefinitions)
                    .FirstAsync(c => c.Slug == "business-laptops");

                var monitorCat = await context.Categories
                    .Include(c => c.AttributeDefinitions)
                    .FirstAsync(c => c.Slug == "4k-office-monitors");

                int GetAttrId(Category cat, string name) =>
                    cat.AttributeDefinitions.First(a => a.Name == name).Id;

                var products = new List<Product>
                {
                    new()
                    {
                        Sku = "DELL-LAT-7450",
                        Name = "Dell Latitude 7450 Ultralight",
                        Model = "7450-U7-32",
                        ShortDescription = "Ultra-light 14-inch business laptop with Intel Core Ultra 7 and vPro security.",
                        BasePrice = 1690.00m,
                        DiscountPrice = 1590.00m,
                        MinOrderQuantity = 1,
                        StockQuantity = 85,
                        Rating = 4.7m,
                        IsFeatured = true,
                        CategoryId = laptopCat.Id,
                        BrandId = dell.Id,
                        AttributeValues =
                        [
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "RAM"), Value = "32" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Storage"), Value = "1024" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Weight"), Value = "1.05" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Battery Life"), Value = "14" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Processor"), Value = "Intel Core Ultra 7 165U" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Thunderbolt 4"), Value = "true" }
                        ],
                        PriceTiers =
                        [
                            new() { MinQuantity = 5, MaxQuantity = 19, UnitPrice = 1510.00m },
                            new() { MinQuantity = 20, MaxQuantity = 49, UnitPrice = 1430.00m },
                            new() { MinQuantity = 50, MaxQuantity = null, UnitPrice = 1350.00m }
                        ]
                    },
                    new()
                    {
                        Sku = "LEN-TP-X1C12",
                        Name = "Lenovo ThinkPad X1 Carbon Gen 12",
                        Model = "21KC0012",
                        ShortDescription = "Flagship carbon-fiber enterprise laptop built for durability and all-day productivity.",
                        BasePrice = 1850.00m,
                        DiscountPrice = null,
                        MinOrderQuantity = 1,
                        StockQuantity = 42,
                        Rating = 4.9m,
                        IsFeatured = true,
                        CategoryId = laptopCat.Id,
                        BrandId = lenovo.Id,
                        AttributeValues =
                        [
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "RAM"), Value = "32" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Storage"), Value = "1024" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Weight"), Value = "1.09" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Battery Life"), Value = "16" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Processor"), Value = "Intel Core Ultra 7 155H" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Thunderbolt 4"), Value = "true" }
                            ],
                            PriceTiers =
                            [
                            new() { MinQuantity = 5, MaxQuantity = 19, UnitPrice = 1720.00m },
                            new() { MinQuantity = 20, MaxQuantity = null, UnitPrice = 1590.00m }
                            ]
                            },
                            new()
                            {
                            Sku = "HP-EB-840G11",
                            Name = "HP EliteBook 840 G11",
                            Model = "840G11-16",
                            ShortDescription = "Cost-effective corporate fleet laptop with Wolf Pro Security and easy maintenance.",
                            BasePrice = 1320.00m,
                            DiscountPrice = 1250.00m,
                            MinOrderQuantity = 5,
                            StockQuantity = 150,
                            Rating = 4.5m,
                            IsFeatured = false,
                            CategoryId = laptopCat.Id,
                            BrandId = hp.Id,
                            AttributeValues =
                            [
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "RAM"), Value = "16" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Storage"), Value = "512" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Weight"), Value = "1.36" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Battery Life"), Value = "12" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Processor"), Value = "Intel Core Ultra 5 135U" },
                            new() { AttributeDefinitionId = GetAttrId(laptopCat, "Thunderbolt 4"), Value = "true" }
                            ],
                            PriceTiers =
                            [
                            new() { MinQuantity = 10, MaxQuantity = 29, UnitPrice = 1180.00m },
                            new() { MinQuantity = 30, MaxQuantity = null, UnitPrice = 1090.00m }
                            ]
                            },
                            new()
                            {
                            Sku = "DELL-U2723QE",
                            Name = "Dell UltraSharp 27 4K USB-C Hub Monitor",
                            Model = "U2723QE",
                            ShortDescription = "27-inch IPS Black 4K monitor with 90W USB-C power delivery and RJ45 Ethernet.",
                            BasePrice = 540.00m,
                            DiscountPrice = 499.00m,
                            MinOrderQuantity = 1,
                            StockQuantity = 60,
                            Rating = 4.8m,
                            IsFeatured = true,
                            CategoryId = monitorCat.Id,
                            BrandId = dell.Id,
                            AttributeValues =
                            [
                            new() { AttributeDefinitionId = GetAttrId(monitorCat, "Screen Size"), Value = "27.0" },
                            new() { AttributeDefinitionId = GetAttrId(monitorCat, "Refresh Rate"), Value = "60" },
                            new() { AttributeDefinitionId = GetAttrId(monitorCat, "USB-C Power Delivery"), Value = "90" },
                            new() { AttributeDefinitionId = GetAttrId(monitorCat, "Panel Type"), Value = "IPS Black" },
                            new() { AttributeDefinitionId = GetAttrId(monitorCat, "Height Adjustable"), Value = "true" }
                            ],
                            PriceTiers =
                            [
                            new() { MinQuantity = 5, MaxQuantity = 19, UnitPrice = 475.00m },
                            new() { MinQuantity = 20, MaxQuantity = null, UnitPrice = 440.00m }
                            ]
                            },
                            new()
                            {
                            Sku = "LG-27UQ850V",
                            Name = "LG UltraFine 27 4K Ergo Display",
                            Model = "27UQ850V-W",
                            ShortDescription = "27-inch Nano IPS 4K workstation monitor with ergonomic C-clamp stand.",
                            BasePrice = 480.00m,
                            DiscountPrice = null,
                            MinOrderQuantity = 2,
                            StockQuantity = 35,
                            Rating = 4.6m,
                            IsFeatured = false,
                            CategoryId = monitorCat.Id,
                            BrandId = lg.Id,
                            AttributeValues =
                            [
                            new() { AttributeDefinitionId = GetAttrId(monitorCat, "Screen Size"), Value = "27.0" },
                            new() { AttributeDefinitionId = GetAttrId(monitorCat, "Refresh Rate"), Value = "60" },
                            new() { AttributeDefinitionId = GetAttrId(monitorCat, "USB-C Power Delivery"), Value = "90" },
                            new() { AttributeDefinitionId = GetAttrId(monitorCat, "Panel Type"), Value = "Nano IPS" },
                            new() { AttributeDefinitionId = GetAttrId(monitorCat, "Height Adjustable"), Value = "true" }
                            ],
                            PriceTiers =
                            [
                            new() { MinQuantity = 10, MaxQuantity = 24, UnitPrice = 445.00m },
                            new() { MinQuantity = 25, MaxQuantity = null, UnitPrice = 415.00m }
                            ]
                            }
                            };
                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }
        }
    }
}