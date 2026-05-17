using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AiInfraLab.Services;

public sealed class VaultSecretService
{
    private readonly InfraOptions _options;
    private readonly HttpClient _httpClient;
    private readonly ILogger<VaultSecretService> _logger;

    public VaultSecretService(InfraOptions options, HttpClient httpClient, ILogger<VaultSecretService> logger)
    {
        _options = options;
        _httpClient = httpClient;
        _logger = logger;
        _httpClient.BaseAddress = new Uri(_options.VaultAddress.TrimEnd('/') + "/");
        _httpClient.DefaultRequestHeaders.Add("X-Vault-Token", _options.VaultToken);
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task WriteDemoSecretAsync(CancellationToken cancellationToken)
    {
        var payload = new
        {
            data = new
            {
                llm_provider = "demo",
                llm_api_key = "demo-key-from-vault",
                connection_string = "Data Source=workflow.db"
            }
        };

        var json = JsonSerializer.Serialize(payload);
        using var response = await _httpClient.PostAsync(
            $"v1/{_options.VaultSecretPath}",
            new StringContent(json, Encoding.UTF8, "application/json"),
            cancellationToken);

        response.EnsureSuccessStatusCode();
        _logger.LogInformation("Wrote demo secret to Vault path {Path}", _options.VaultSecretPath);
    }

    public async Task<Dictionary<string, string>> ReadSecretAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"v1/{_options.VaultSecretPath}", cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        using var document = JsonDocument.Parse(json);

        var result = new Dictionary<string, string>();
        var dataElement = document.RootElement.GetProperty("data").GetProperty("data");

        foreach (var property in dataElement.EnumerateObject())
        {
            result[property.Name] = property.Value.GetString() ?? string.Empty;
        }

        return result;
    }

    public async Task<bool> CheckAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _httpClient.GetAsync("v1/sys/health", cancellationToken);
            return response.IsSuccessStatusCode || (int)response.StatusCode == 429;
        }
        catch
        {
            return false;
        }
    }
}
