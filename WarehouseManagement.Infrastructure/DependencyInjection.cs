using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WarehouseManagement.Infrastructure.Persistence;
using WarehouseManagement.Infrastructure.Repositories;
using WarehouseManagement.Domain.Interfaces;
using WarehouseManagement.Infrastructure.Authentication;
using WarehouseManagement.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace WarehouseManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration config)
    {
        // DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("DefaultConnection")));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

        // Authentication
        var section = config.GetSection("Jwt");
        var settings = section.Get<JwtSettings>() ?? new JwtSettings();
        services.Configure<JwtSettings>(section);
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false; // No auto change claim name "sub", "email"...
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = settings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = settings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Secret)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    RoleClaimType = "role"
                };
            });
        services.AddAuthentication();

        // Repository
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IWarehouseRepository, WarehouseRepository>();
        services.AddScoped<IInventoryRepository, InventoryRepository>();

        return services;
    }

    // public static IServiceCollection AddCustomMapper(this IServiceCollection services)
    // {
    //     var config = new MapperConfiguration();
    //
    //     var profiles = Assembly.GetExecutingAssembly()
    //         .GetTypes()
    //         .Where(t => typeof(IMappingProfile).IsAssignableFrom(t) && !t.IsInterface);
    //
    //     services.AddSingleton(profiles);
    //     return services;
    // }
}
