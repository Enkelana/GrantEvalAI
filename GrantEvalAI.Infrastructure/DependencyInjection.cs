using GrantEvalAI.Application.Interfaces;
using GrantEvalAI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GrantEvalAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection is not configured.");

        services.AddDbContext<GrantEvalAIDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IAuthService, Services.AuthService>();
        services.AddScoped<IGrantApplicationService, Services.GrantApplicationService>();

        return services;
    }
}
