using Ecommerce.Domain.Contracts;
using Ecommerce.Persistence.Data.DataSeeding;
using Ecommerce.Persistence.Data.DbContexts;
using Ecommerce.Persistence.Repos;
using Ecommerce.Services.MappingProfiles;
using Ecommerce.ServicesAbstraction.Services;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ecommerce.Services.Services;
using Ecommerce.Services.MappingProfiles;
using StackExchange.Redis;
using Ecommerce.Persistence.Caching;
using Ecommerce.Web.MiddleWare;
using Microsoft.AspNetCore.Mvc;
using Ecommerce.Web.Factories;


namespace Ecommerce.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            


            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped<IDataInitializer,DataInitializer>();
            builder.Services.AddScoped<IProductService,ProductService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            MapsterRegister.RegisterMappings(builder.Configuration.GetSection("URLs")["BaseUrl"]);
            builder.Services.AddSingleton(TypeAdapterConfig.GlobalSettings);
            builder.Services.AddScoped<IMapper, ServiceMapper>();

            builder.Services.AddSingleton<IConnectionMultiplexer>(SP =>
            {
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection")!);
            });

            builder.Services.AddScoped<IBasketRepo, BasketRepo>();
            builder.Services.AddScoped<IBasketService, BasketService>();
            builder.Services.AddScoped<ICachingService, CachingService>();
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = ApiResponseFactory.CreateApiValueResponse;
            });

            var app = builder.Build();

            app.UseMiddleware<ExceptionHandlerMiddleWare>();


            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            await using var scope = app.Services.CreateAsyncScope();
                var DataInitializer = scope.ServiceProvider.GetRequiredService<IDataInitializer>();
                await DataInitializer.Initialize();
            
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }
            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseStaticFiles();

            app.MapControllers();

            app.Run();
        }
    }
}
