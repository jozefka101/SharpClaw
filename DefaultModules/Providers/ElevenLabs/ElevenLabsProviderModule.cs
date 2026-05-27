using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using SharpClaw.Contracts.Modules;
using SharpClaw.Contracts.Providers;
using SharpClaw.Modules.Providers.ElevenLabs.Clients;
using SharpClaw.Providers.Common;

namespace SharpClaw.Modules.Providers.ElevenLabs;

public sealed class ElevenLabsProviderModule : ISharpClawModule
{
    public string Id => "sharpclaw_providers_elevenlabs";
    public string DisplayName => "ElevenLabs Provider";
    public string ToolPrefix => "pe";

    public void ConfigureServices(IServiceCollection services)
    {
        var caps = new HeuristicCapabilityResolver(ProviderCapabilityHeuristics.ForElevenLabs);
        services.AddSingleton<IProviderPlugin>(new SimpleProviderPlugin(
            "elevenlabs", "ElevenLabs", false,
            endpoint => new ElevenLabsApiClient(endpoint), caps,
            supportsAutomaticEndpointDiscovery: true,
            ownerModuleId: "sharpclaw_providers_elevenlabs"));
    }

    public IReadOnlyList<ModuleToolDefinition> GetToolDefinitions() => [];

    public Task<string> ExecuteToolAsync(
        string toolName, JsonElement parameters, AgentJobContext job,
        IServiceProvider sp, CancellationToken ct)
        => throw new InvalidOperationException(
            $"Module '{Id}' does not register any tools.");
}
