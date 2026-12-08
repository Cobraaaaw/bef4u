using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Alarms;
using CtaSupervision.Application.Energy;
using CtaSupervision.Application.History;
using CtaSupervision.Application.Monitoring;
using CtaSupervision.Application.Scheduling;
using CtaSupervision.Application.Security;
using CtaSupervision.Application.Setpoints;
using CtaSupervision.Domain.Alarms;
using CtaSupervision.Domain.Kpis;
using CtaSupervision.Domain.Points;
using CtaSupervision.Web.Formatting;
using CtaSupervision.Web.Realtime;
using CtaSupervision.Web.Security;
using CtaSupervision.Web.Workers;
using Microsoft.Extensions.Options;

namespace CtaSupervision.Web.Composition;

public static class ApplicationServiceCollectionExtensions
{
    /// <summary>Enregistre le domaine, les services applicatifs et les adaptateurs web.</summary>
    public static IServiceCollection AddSupervisionApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MonitoringOptions>(configuration.GetSection(MonitoringOptions.SectionName));
        services.AddSingleton(provider => provider.GetRequiredService<IOptions<MonitoringOptions>>().Value);
        services.AddSingleton(TimeProvider.System);

        AddDomain(services);
        AddMonitoring(services);
        AddScheduling(services);
        AddUseCases(services);
        AddWebAdapters(services);

        return services;
    }

    private static void AddDomain(IServiceCollection services)
    {
        services.AddSingleton<IPointCatalog, DefaultPointCatalog>();
        services.AddSingleton<IAlarmCatalog, DefaultAlarmCatalog>();
        services.AddSingleton<IComputedPoint, HeatRecoveryEfficiency>();
        services.AddSingleton<IComputedPoint, RecoveredPower>();
    }

    private static void AddMonitoring(IServiceCollection services)
    {
        // Composants avec état : une seule instance pour toute l'application.
        services.AddSingleton<AlarmEvaluator>();
        services.AddSingleton<HistorySamplingPolicy>();
        services.AddSingleton<ComputedPointsCalculator>();
        services.AddSingleton<IPlantSnapshotStore, InMemoryPlantSnapshotStore>();

        services.AddScoped<PlantStateReader>();
        services.AddScoped<AlarmProcessor>();
        services.AddScoped<HistoryRecorder>();
        services.AddScoped<IPlantMonitor, PlantMonitor>();

        services.AddHostedService<PlantPollingWorker>();
        services.AddHostedService<HistoryRetentionWorker>();
    }

    private static void AddScheduling(IServiceCollection services)
    {
        services.AddSingleton<ScheduleTracker>();
        services.AddScoped<IScheduleService, ScheduleService>();
        services.AddScoped<IScheduleExecutor, ScheduleExecutor>();
        services.AddHostedService<ScheduleWorker>();
    }

    private static void AddUseCases(IServiceCollection services)
    {
        services.AddScoped<ISetpointService, SetpointService>();
        services.AddScoped<IAlarmService, AlarmService>();
        services.AddScoped<IHistoryService, HistoryService>();
        services.AddScoped<IHistoryRetentionService, HistoryRetentionService>();
        services.AddScoped<IEnergyReportService, EnergyReportService>();
        services.AddScoped<IUserService, UserService>();
    }

    private static void AddWebAdapters(IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpContextCurrentUser>();
        services.AddSingleton<PointValueFormatter>();
        services.AddSingleton<PlantSnapshotDtoMapper>();
        services.AddSingleton<IPlantSnapshotNotifier, SignalRPlantSnapshotNotifier>();
    }
}
