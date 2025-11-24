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
using Ecommerce.Persistence.IdentityData.DbContexts;
using Ecommerce.Domain.Entities.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Ecommerce.Persistence.IdentityData.DataSeeding;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;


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


            builder.Services.AddDbContext<StoreIdentityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
            });
            builder.Services.AddSingleton<IConnectionMultiplexer>(SP =>
            {
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection")!);
            });
            builder.Services.AddSwaggerGen();
            builder.Services.AddKeyedScoped<IDataInitializer,DataInitializer>("Default");
            builder.Services.AddKeyedScoped<IDataInitializer,IdentityDataSeeder>("Identity");
            builder.Services.AddScoped<IProductService,ProductService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            MapsterRegister.RegisterMappings(builder.Configuration.GetSection("URLs")["BaseUrl"]);
            builder.Services.AddSingleton(TypeAdapterConfig.GlobalSettings);
            builder.Services.AddScoped<IMapper, ServiceMapper>();
            builder.Services.AddScoped<IBasketRepo, BasketRepo>();
            builder.Services.AddScoped<IBasketService, BasketService>();
            builder.Services.AddScoped<ICachingService, CachingService>();
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = ApiResponseFactory.CreateApiValueResponse;
            });
            builder.Services.AddIdentityCore<ApplicationUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<StoreIdentityDbContext>();
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["JWTOptions:issuer"],
                    ValidAudience = builder.Configuration["JWTOptions:audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
                };
            });
            var app = builder.Build();

            app.UseMiddleware<ExceptionHandlerMiddleWare>();


            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            await using var scope = app.Services.CreateAsyncScope();
                var DataInitializer = scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Default");
                await DataInitializer.Initialize();
                var IdentityDataInitializer = scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Identity");
                await IdentityDataInitializer.Initialize();
            
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseStaticFiles();

            app.MapControllers();

            app.Run();
        }
    }
}
