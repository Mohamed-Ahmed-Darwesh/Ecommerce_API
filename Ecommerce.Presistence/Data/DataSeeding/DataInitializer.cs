using Ecommerce.Domain.Contracts;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Entities.ProductEntites;
using Ecommerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ecommerce.Persistence.Data.DataSeeding
{
    public class DataInitializer : IDataInitializer
    {
        private readonly StoreDbContext dbContext;

        public DataInitializer(StoreDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task Initialize()
        {
            try
            {
                var HasProducts = await dbContext.Products.AnyAsync();
                var HasProductBrands = await dbContext.ProductBrands.AnyAsync();
                var HasProductTypes = await dbContext.ProductTypes.AnyAsync();
                if (HasProducts && HasProductBrands && HasProductTypes)
                    return;
                if (!HasProductBrands)
                    await SeedDataAsync<ProductBrand, int>("brands.json", dbContext.ProductBrands);
                if (!HasProductTypes)
                    await SeedDataAsync<ProductType, int>("types.json", dbContext.ProductTypes);
                await dbContext.SaveChangesAsync();


                if (!HasProducts)
                    await SeedDataAsync<Product, int>("products.json", dbContext.Products);
                await dbContext.SaveChangesAsync();


            } catch(Exception ex)
            {
                Console.WriteLine($"Error occured during data seeding ,err {ex.InnerException}");
            }
        }
        
        private async Task SeedDataAsync<T,TKey>(string fileName , DbSet<T> Dbset) where T : BaseEntity<TKey>
        {
            var FilePath = Path.Combine(
                Directory.GetParent(Directory.GetCurrentDirectory())!.FullName,
                "Ecommerce.Presistence",
                "Data",
                "DataSeeding",
                "JSON_Files",
                fileName);
            if (!File.Exists(FilePath))
                Console.WriteLine($"the filePath: {FilePath} isn't valid for {fileName}");

            try
            {
                using var DataStream = File.OpenRead(FilePath);
                var reader = await JsonSerializer.DeserializeAsync<List<T>>(DataStream);
                if (reader is not null)
                {
                    await Dbset.AddRangeAsync(reader);
                } 
            }
            catch 
            {
                Console.WriteLine($"Error occured while seeding data from {fileName}");
            }

        }
    }
}
