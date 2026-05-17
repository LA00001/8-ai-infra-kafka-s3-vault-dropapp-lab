using System.Text.Json;
using AiInfraLab.Models;
using Confluent.Kafka;

namespace AiInfraLab.Services;

public sealed class KafkaEventPublisher
{
    private readonly InfraOptions _options;
    private readonly ILogger<KafkaEventPublisher> _logger;

    public KafkaEventPublisher(InfraOptions options, ILogger<KafkaEventPublisher> logger)
    {
        _options = options;
        _logger = logger;
    }

    public async Task<string> PublishAsync(DocumentGeneratedEvent documentEvent, CancellationToken cancellationToken)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = _options.KafkaBootstrapServers,
            ClientId = "ai-infra-lab-producer",
            Acks = Acks.All,
            MessageTimeoutMs = 5000
        };

        using var producer = new ProducerBuilder<string, string>(config).Build();
        var payload = JsonSerializer.Serialize(documentEvent, new JsonSerializerOptions { WriteIndented = false });

        var deliveryResult = await producer.ProduceAsync(
            _options.KafkaTopic,
            new Message<string, string> { Key = documentEvent.DocumentId, Value = payload },
            cancellationToken);

        _logger.LogInformation("Published event {EventId} to Kafka topic {Topic} at {Offset}",
            documentEvent.EventId,
            _options.KafkaTopic,
            deliveryResult.TopicPartitionOffset);

        return deliveryResult.TopicPartitionOffset.ToString();
    }

    public Task<bool> CheckAsync(CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            var config = new AdminClientConfig
            {
                BootstrapServers = _options.KafkaBootstrapServers,
                ClientId = "ai-infra-lab-healthcheck"
            };

            using var adminClient = new AdminClientBuilder(config).Build();
            var metadata = adminClient.GetMetadata(TimeSpan.FromSeconds(3));
            return Task.FromResult(metadata.Brokers.Count > 0);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }
}
