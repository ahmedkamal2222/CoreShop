
using CoreShop.API.Errors;
using CoreShop.API.Extensions;
using CoreShop.API.Helpers;
using CoreShop.API.Middleware;
using CoreShop.Domain.Entities.Identity;
using CoreShop.Domain.Interfaces.Repositories;
using CoreShop.Infrastructure.Data;
using CoreShop.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;


namespace CoreShop.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Description = "Enter your JWT access token."
                });
                options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            //builder.Services.AddScoped<IDbInitializer, DbInitializer>();


            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddSingleton<IConnectionMultiplexer>((serviceProvider) =>
            {
                var connectionString = builder.Configuration.GetConnectionString("Redis");

                return ConnectionMultiplexer.Connect(connectionString);
            });
            builder.Services.AddApplicationServices();
            builder.Services.AddIdentityServices(builder.Configuration);

                

            var app = builder.Build();

            var redis = app.Services.GetRequiredService<IConnectionMultiplexer>();

            Console.WriteLine($"Redis Connected : {redis.IsConnected}");

            using var scopre = app.Services.CreateScope();

            var service = scopre.ServiceProvider;

            var _dbcontect = service.GetRequiredService<AppDbContext>();

            var loggerFactory = service.GetRequiredService<ILoggerFactory>();

            try
            {
                await _dbcontect.Database.MigrateAsync();
                await AppContextSeed.SeedAsync(_dbcontect);

                var roleManager = service.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
                await IdentitySeed.SeedRolesAsync(roleManager);
            }
            catch (Exception ex)
            {

                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, "error ocurred");
            }

            app.ConfigureMiddleware();

            app.Run();
        }
    }
}
