using FootballManager.Application.Interfaces;
using FootballManager.Infrastructure.Clients;
using FootballManager.Infrastructure.Mappings;
using FootballManager.Infrastructure.Settings;
using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace FootballManager.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        InfrastructureSettings settings)
    {
        services.AddSingleton(settings);

        services.AddHttpClient(GameBridge.HttpClientName, client =>
        {
            client.BaseAddress = new Uri(settings.GameBridgeBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);

            if (!string.IsNullOrWhiteSpace(settings.GameBridgeHostHeader))
            {
                client.DefaultRequestHeaders.Host = settings.GameBridgeHostHeader;
            }
        });

        services.AddScoped<GameBridge>();
        services.AddSingleton<RemovedFocusLog>();
        services.AddSingleton<SearchPositions>();
        services.AddSingleton<SearchedRecords>();
        services.AddSingleton<CompetitionPlaces>();
        services.AddScoped<GameVocabulary>();
        services.AddScoped<TeamInstructionReader>();
        services.AddScoped<PlayerInstructionReader>();
        services.AddScoped<ISquadGameClient, SquadBridgeClient>();
        services.AddScoped<ITacticsGameClient, TacticsBridgeClient>();
        services.AddScoped<ITacticEditorGameClient, TacticEditorBridgeClient>();
        services.AddScoped<IMatchesGameClient, MatchesBridgeClient>();
        services.AddScoped<ILiveMatchGameClient, LiveMatchBridgeClient>();
        services.AddScoped<IMatchControlsGameClient, MatchControlsBridgeClient>();
        services.AddScoped<TeamsBridgeClient>();
        services.AddScoped<ITeamsGameClient>(provider => provider.GetRequiredService<TeamsBridgeClient>());
        services.AddScoped<IStatusGameClient, StatusBridgeClient>();
        services.AddScoped<IFitnessGameClient, FitnessBridgeClient>();
        services.AddScoped<IFinancesGameClient, FinancesBridgeClient>();
        services.AddScoped<IScoutingGameClient, ScoutingBridgeClient>();
        services.AddScoped<IScoutingEditorGameClient, ScoutingEditorBridgeClient>();
        services.AddScoped<IPlayerSearchGameClient, PlayerSearchBridgeClient>();
        services.AddScoped<IInboxGameClient, InboxBridgeClient>();
        services.AddScoped<ITrainingGameClient, TrainingBridgeClient>();
        services.AddScoped<ICompetitionsGameClient, CompetitionsBridgeClient>();
        services.AddScoped<IStaffGameClient, StaffBridgeClient>();
        services.AddScoped<IPlayerGameClient, PlayerProfileBridgeClient>();
        services.AddScoped<DatabaseSearchBridgeClient>();
        services.AddScoped<IDatabaseSearchGameClient>(provider => provider.GetRequiredService<DatabaseSearchBridgeClient>());

        var mappingConfig = new MappingConfig();
        mappingConfig.Register(TypeAdapterConfig.GlobalSettings);

        return services;
    }
}
