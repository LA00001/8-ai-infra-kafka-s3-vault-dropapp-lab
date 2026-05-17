namespace AiInfraLab.Services;

public sealed class InfraOptions
{
    public string KafkaBootstrapServers { get; init; } = Environment.GetEnvironmentVariable("KAFKA_BOOTSTRAP_SERVERS") ?? "localhost:19092";
    public string KafkaTopic { get; init; } = Environment.GetEnvironmentVariable("KAFKA_TOPIC") ?? "document-generated-events";

    public string S3Endpoint { get; init; } = Environment.GetEnvironmentVariable("S3_ENDPOINT") ?? "localhost:9000";
    public string S3AccessKey { get; init; } = Environment.GetEnvironmentVariable("S3_ACCESS_KEY") ?? "minioadmin";
    public string S3SecretKey { get; init; } = Environment.GetEnvironmentVariable("S3_SECRET_KEY") ?? "minioadmin";
    public string S3Bucket { get; init; } = Environment.GetEnvironmentVariable("S3_BUCKET") ?? "generated-documents";
    public bool S3UseSsl { get; init; } = bool.TryParse(Environment.GetEnvironmentVariable("S3_USE_SSL"), out var useSsl) && useSsl;

    public string VaultAddress { get; init; } = Environment.GetEnvironmentVariable("VAULT_ADDR") ?? "http://localhost:8200";
    public string VaultToken { get; init; } = Environment.GetEnvironmentVariable("VAULT_TOKEN") ?? "root";
    public string VaultSecretPath { get; init; } = Environment.GetEnvironmentVariable("VAULT_SECRET_PATH") ?? "secret/data/ai-workflow";
}
