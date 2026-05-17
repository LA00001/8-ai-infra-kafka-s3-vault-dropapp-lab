using System.Text.Json;
using AiInfraLab.Models;

namespace AiInfraLab.Services;

public sealed class DocumentWorkflowService
{
    private readonly InfraOptions _options;
    private readonly S3StorageService _storage;
    private readonly KafkaEventPublisher _events;
    private readonly VaultSecretService _vault;
    private readonly ILogger<DocumentWorkflowService> _logger;

    public DocumentWorkflowService(
        InfraOptions options,
        S3StorageService storage,
        KafkaEventPublisher events,
        VaultSecretService vault,
        ILogger<DocumentWorkflowService> logger)
    {
        _options = options;
        _storage = storage;
        _events = events;
        _vault = vault;
        _logger = logger;
    }

    public async Task<object> GenerateAsync(GenerateDocumentRequest request, CancellationToken cancellationToken)
    {
        var topic = string.IsNullOrWhiteSpace(request.Topic) ? "101" : request.Topic!.Trim();
        var format = string.IsNullOrWhiteSpace(request.Format) ? "json" : request.Format!.Trim().ToLowerInvariant();

        // In real systems the secret would be created by platform/infrastructure team.
        // For demo reproducibility we create it if it is absent.
        Dictionary<string, string> secrets;
        try
        {
            secrets = await _vault.ReadSecretAsync(cancellationToken);
        }
        catch
        {
            await _vault.WriteDemoSecretAsync(cancellationToken);
            secrets = await _vault.ReadSecretAsync(cancellationToken);
        }

        var documentId = $"doc-{topic}-{DateTime.UtcNow:yyyyMMddHHmmss}";
        var objectName = $"documents/{documentId}.{format}";

        var generatedDocument = new
        {
            documentId,
            topic,
            title = $"Operational instruction {topic}",
            generatedBy = "ai-infra-kafka-s3-vault-dropapp-lab",
            secretSource = "HashiCorp Vault",
            llmProvider = secrets.GetValueOrDefault("llm_provider", "unknown"),
            createdAtUtc = DateTime.UtcNow,
            steps = new[]
            {
                "Receive input topic",
                "Read AI/LLM configuration from Vault",
                "Generate structured document payload",
                "Store generated file in S3-compatible storage",
                "Publish document-generated event to Kafka"
            }
        };

        var content = JsonSerializer.Serialize(generatedDocument, new JsonSerializerOptions { WriteIndented = true });
        var storageUri = await _storage.UploadTextAsync(objectName, content, "application/json", cancellationToken);

        var documentEvent = new DocumentGeneratedEvent(
            EventId: Guid.NewGuid().ToString("N"),
            DocumentId: documentId,
            Topic: topic,
            Format: format,
            StorageProvider: "S3-compatible MinIO",
            Bucket: _options.S3Bucket,
            ObjectName: objectName,
            Status: "generated",
            CreatedAtUtc: DateTime.UtcNow);

        var kafkaOffset = await _events.PublishAsync(documentEvent, cancellationToken);

        _logger.LogInformation("Workflow finished for {DocumentId}", documentId);

        return new
        {
            status = "ok",
            documentId,
            storageUri,
            kafkaTopic = _options.KafkaTopic,
            kafkaOffset,
            vaultPath = _options.VaultSecretPath,
            eventPayload = documentEvent
        };
    }
}
