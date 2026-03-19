using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Infra.Context;
using Domain.Ports.Outbound;
using Adapter.Outbound.AdapterSQL.Repositories;
using System.Data;
using Microsoft.Data.SqlClient; // Cliente para SQL Server

namespace Infra.Configuration.Outbound;

public static class OutboundConfiguration
{
    public static IServiceCollection AddOutboundConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        // Configuração do Entity Framework para SQL Server
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Registro do IDbConnection para o Dapper usando SQL Server
        // Isso resolve o erro de 'Unable to resolve service' no seu repositório
        services.AddScoped<IDbConnection>((sp) => new SqlConnection(connectionString));

        // Registro dos Repositórios
        services.AddScoped<IUbsRepository, UbsRepository>();

        return services;
    }
}