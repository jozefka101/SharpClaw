using System.Text.Json;
using SharpClaw.Contracts.Providers;

namespace SharpClaw.Modules.Providers.ElevenLabs.Clients;

public sealed class ElevenLabsApiClient(string? apiEndpoint = null) : IProviderApiClient
{
    public const string DefaultApiEndpoint = "https://api.elevenlabs.io";
    public const string ScribeV2ModelId = "scribe_v2";

    public string ApiEndpoint { get; } =
        string.IsNullOrWhiteSpace(apiEndpoint)
            ? DefaultApiEndpoint
            : apiEndpoint.TrimEnd('/');

    public string ProviderKey => "elevenlabs";

    public Task<IReadOnlyList<string>> ListModelIdsAsync(
        HttpClient httpClient,
        string apiKey,
        CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<string>>([ScribeV2ModelId]);

    public Task<ChatCompletionResult> ChatCompletionAsync(
        HttpClient httpClient,
        string apiKey,
        string model,
        string? systemPrompt,
        IReadOnlyList<ChatCompletionMessage> messages,
        int? maxCompletionTokens = null,
        Dictionary<string, JsonElement>? providerParameters = null,
        CompletionParameters? completionParameters = null,
        CancellationToken ct = default)
        => throw new NotSupportedException(
            "ElevenLabs is registered for transcription model discovery only; chat completions are not supported.");
}
