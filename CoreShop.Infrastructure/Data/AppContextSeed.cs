using CoreShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CoreShop.Infrastructure.Data
{
    public class AppContextSeed
    {
        public static async Task SeedAsync(AppDbContext _dbContext)
        {
            //if (_dbContext.ProductBrands.Count() == 0)
            //{
            //    var brandsData = File.ReadAllText("../CoreShop.Infrastructure/Data/DataSeed/brands.json");
            //    var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);

            //    if (brands?.Count() > 0)
            //    {
            //        foreach (var brand in brands)
            //        {
            //            _dbContext.Set<ProductBrand>().Add(brand);
            //        }

            //        await _dbContext.SaveChangesAsync();
            //    }
            //}
            //if (_dbContext.ProductCategories.Count() == 0)
            //{
            //    var categoriesData = File.ReadAllText("../CoreShop.Infrastructure/Data/DataSeed/categories.json");
            //    var categories = JsonSerializer.Deserialize<List<ProductCategory>>(categoriesData);

            //    if (categories?.Count() > 0)
            //    {
            //        foreach (var category in categories)
            //        {
            //            _dbContext.Set<ProductCategory>().Add(category);
            //        }

            //        await _dbContext.SaveChangesAsync();
            //    }
            //}
            //if (_dbContext.Products.Count() == 0)
            //{
            //    var productsData = File.ReadAllText("../CoreShop.Infrastructure/Data/DataSeed/products.json");
            //    var products = JsonSerializer.Deserialize<List<Product>>(productsData);

            //    if (products?.Count() > 0)
            //    {
            //        foreach (var product in products)
            //        {
            //            _dbContext.Set<Product>().Add(product);
            //        }

            //        await _dbContext.SaveChangesAsync();
            //    }
            //}

            if (!_dbContext.ProductBrands.Any())
            {
                var brandsData =
                    await File.ReadAllTextAsync("../CoreShop.Infrastructure/Data/DataSeed/brands.json");

                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);

                if (brands != null)
                {
                    await _dbContext.ProductBrands.AddRangeAsync(brands);
                }
            }

            if (!_dbContext.ProductCategories.Any())
            {
                var categoriesData =
                    await File.ReadAllTextAsync("../CoreShop.Infrastructure/Data/DataSeed/categories.json");

                var categories = JsonSerializer.Deserialize<List<ProductCategory>>(categoriesData);

                if (categories != null)
                {
                    await _dbContext.ProductCategories.AddRangeAsync(categories);
                }
            }

            if (!_dbContext.Products.Any())
            {
                var productsData =
                    await File.ReadAllTextAsync("../CoreShop.Infrastructure/Data/DataSeed/products.json");

                var products = JsonSerializer.Deserialize<List<Product>>(productsData);

                if (products != null)
                {
                    await _dbContext.Products.AddRangeAsync(products);
                }
            }

            if (_dbContext.ChangeTracker.HasChanges())
            {
                await _dbContext.SaveChangesAsync();
            }

        }
    }
}
