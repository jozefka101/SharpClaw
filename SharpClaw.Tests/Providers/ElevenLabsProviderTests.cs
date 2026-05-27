using Microsoft.Extensions.DependencyInjection;
using SharpClaw.Application.Core.Clients;
using SharpClaw.Application.Services;
using SharpClaw.Contracts.Providers;
using SharpClaw.Modules.Providers.ElevenLabs;
using SharpClaw.Modules.Providers.ElevenLabs.Clients;
using SharpClaw.Providers.Common;

namespace SharpClaw.Tests.Providers;

[TestFixture]
public sealed class ElevenLabsProviderTests
{
    private const string Transcription = "transcription";

    [Test]
    public async Task ClientListsScribeV2WithoutCallingExternalApi()
    {
        var client = new ElevenLabsApiClient();

        var models = await client.ListModelIdsAsync(new HttpClient(), "test-key");

        models.Should().Equal(ElevenLabsApiClient.ScribeV2ModelId);
        client.ApiEndpoint.Should().Be(ElevenLabsApiClient.DefaultApiEndpoint);
    }

    [Test]
    public void ClientUsesOptionalConfiguredEndpoint()
    {
        var client = new ElevenLabsApiClient("https://enterprise.example.elevenlabs.io/");

        client.ApiEndpoint.Should().Be("https://enterprise.example.elevenlabs.io");
    }

    [Test]
    public void ModuleRegistersElevenLabsProvider()
    {
        var services = new ServiceCollection();
        new ElevenLabsProviderModule().ConfigureServices(services);

        using var serviceProvider = services.BuildServiceProvider();
        var plugin = serviceProvider.GetServices<IProviderPlugin>().Single();

        plugin.ProviderKey.Should().Be("elevenlabs");
        plugin.DisplayName.Should().Be("ElevenLabs");
        plugin.OwnerModuleId.Should().Be("sharpclaw_providers_elevenlabs");
        plugin.RequiresEndpoint.Should().BeFalse();
        plugin.SupportsAutomaticEndpointDiscovery.Should().BeTrue();
        plugin.RequiresApiKey.Should().BeTrue();
        plugin.CreateClient(null).Should().BeOfType<ElevenLabsApiClient>();
        plugin.Capabilities.Resolve(ElevenLabsApiClient.ScribeV2ModelId)
            .Should().BeEquivalentTo([Transcription]);
    }

    [Test]
    public void ProviderTypesAreDerivedFromRegisteredPlugin()
    {
        var services = new ServiceCollection();
        new ElevenLabsProviderModule().ConfigureServices(services);

        using var serviceProvider = services.BuildServiceProvider();
        var factory = new ProviderApiClientFactory(serviceProvider.GetServices<IProviderPlugin>());
        var svc = new ProviderService(null!, null!, factory, null!, null!);

        var types = svc.ListAvailableTypes();

        types.Should().ContainSingle(t =>
            t.ProviderKey == "elevenlabs"
            && t.DisplayName == "ElevenLabs"
            && !t.RequiresEndpoint
            && t.RequiresApiKey
            && !t.SupportsDeviceCodeAuth);
    }

    [TestCase("scribe_v2", new[] { Transcription })]
    [TestCase("scribe_v1", new string[0])]
    public void CapabilityResolverTagsOnlyScribeV2(string model, string[] expected)
        => ProviderCapabilityHeuristics.ForElevenLabs(model).Should().BeEquivalentTo(expected);
}
