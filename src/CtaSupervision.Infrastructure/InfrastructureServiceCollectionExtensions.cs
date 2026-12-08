using CtaSupervision.Application.Abstractions;
using CtaSupervision.Infrastructure.Configuration;
using CtaSupervision.Infrastructure.Modbus;
using CtaSupervision.Infrastructure.Persistence;
using CtaSupervision.Infrastructure.Persistence.Repositories;
using CtaSupervision.Infrastructure.Security;
using CtaSupervision.Infrastructure.Simulation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CtaSupervision.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public const string ConnectionStringName = "Supervision";

    /// <summary>Enregistre la persistance et le pilote d'automate choisis dans la configuration.</summary>
    public static IServiceCollection AddSupervisionInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        return services
            .AddPersistence(configuration)
            .AddSecurity(configuration)
            .AddPlantDriver(configuration);
    }

    private static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(DatabaseOptions.SectionName).Get<DatabaseOptions>() ?? new DatabaseOptions();
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"La chaîne de connexion « {ConnectionStringName} » est absente de la configuration.");

        services.AddDbContext<SupervisionDbContext>(builder => _ = options.Provider switch
        {
            DatabaseProvider.Sqlite => builder.UseSqlite(connectionString),
            _ => throw new NotSupportedException($"Fournisseur de base de données non pris en charge : {options.Provider}."),
        });

        services.AddScoped<IMeasurementRepository, EfMeasurementRepository>();
        services.AddScoped<IAlarmRepository, EfAlarmRepository>();
        services.AddScoped<IAuditLog, EfAuditLog>();
        services.AddScoped<IUserAccountRepository, EfUserAccountRepository>();
        services.AddScoped<IScheduleRepository, EfScheduleRepository>();

        return services;
    }

    private static IServiceCollection AddSecurity(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<UserSeedingOptions>(configuration.GetSection(UserSeedingOptions.SectionName));
        services.AddSingleton<IPasswordHasher, AspNetPasswordHasher>();

        return services;
    }

    private static IServiceCollection AddPlantDriver(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(PlantOptions.SectionName).Get<PlantOptions>() ?? new PlantOptions();

        return options.Driver switch
        {
            PlantDriverKind.Simulation => services.AddSimulatedPlant(configuration),
            PlantDriverKind.Modbus => services.AddModbusPlant(configuration),
            _ => throw new NotSupportedException($"Pilote d'automate non pris en charge : {options.Driver}."),
        };
    }

    private static IServiceCollection AddSimulatedPlant(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SimulationOptions>(configuration.GetSection(SimulationOptions.SectionName));
        services.AddSingleton(provider => new SimulatedAirHandlingUnit(provider.GetRequiredService<IOptions<SimulationOptions>>().Value));
        services.AddSingleton<ISimulationControl>(provider => provider.GetRequiredService<SimulatedAirHandlingUnit>());
        services.AddSingleton<IPlantDriver, SimulatedPlantDriver>();
        services.AddHostedService<SimulationEngine>();

        return services;
    }

    private static IServiceCollection AddModbusPlant(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ModbusOptions>(configuration.GetSection(ModbusOptions.SectionName));
        services.AddSingleton(provider => provider.GetRequiredService<IOptions<ModbusOptions>>().Value);
        services.AddSingleton<IModbusClient, ModbusTcpClient>();
        services.AddSingleton<IPlantDriver, ModbusPlantDriver>();

        return services;
    }
}
