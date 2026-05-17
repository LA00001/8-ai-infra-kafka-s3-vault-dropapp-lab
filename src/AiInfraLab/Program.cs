using AiInfraLab.Models;
using AiInfraLab.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var infraOptions = new InfraOptions();
builder.Services.AddSingleton(infraOptions);
builder.Services.AddHttpClient<VaultSecretService>();
builder.Services.AddSingleton<S3StorageService>();
builder.Services.AddSingleton<KafkaEventPublisher>();
builder.Services.AddSingleton<DocumentWorkflowService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/healthz", () => Results.Ok(new
{
    status = "ok",
    service = "ai-infra-kafka-s3-vault-dropapp-lab",
    component = "aspnetcore-minimal-api",
    timeUtc = DateTime.UtcNow
}));

app.MapGet("/readyz", async (
    KafkaEventPublisher kafka,
    S3StorageService s3,
    VaultSecretService vault,
    CancellationToken ct) =>
{
    var checks = new[]
    {
        new ServiceCheckResult("kafka/redpanda", await kafka.CheckAsync(ct), "Kafka API broker availability"),
        new ServiceCheckResult("s3/minio", await s3.CheckAsync(ct), "S3-compatible object storage availability"),
        new ServiceCheckResult("vault", await vault.CheckAsync(ct), "HashiCorp Vault API availability")
    };

    var isReady = checks.All(x => x.Ok);
    return isReady
        ? Results.Ok(new { status = "ready", checks })
        : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
});

app.MapPost("/api/workflow/generate", async (
    GenerateDocumentRequest request,
    DocumentWorkflowService workflow,
    CancellationToken ct) => Results.Ok(await workflow.GenerateAsync(request, ct)));

app.MapPost("/api/vault/write-demo-secret", async (VaultSecretService vault, CancellationToken ct) =>
{
    await vault.WriteDemoSecretAsync(ct);
    return Results.Ok(new { status = "ok", message = "Demo secret written to Vault" });
});

app.MapGet("/api/vault/secret-status", async (VaultSecretService vault, CancellationToken ct) =>
{
    var secret = await vault.ReadSecretAsync(ct);
    return Results.Ok(new
    {
        status = "ok",
        source = "HashiCorp Vault",
        keys = secret.Keys,
        // Do not return secret values in real production systems.
        warning = "Demo endpoint returns only secret keys, not values."
    });
});

app.MapGet("/api/devops/sample-event", () => Results.Ok(new DocumentGeneratedEvent(
    EventId: Guid.NewGuid().ToString("N"),
    DocumentId: "doc-101-demo",
    Topic: "101",
    Format: "json",
    StorageProvider: "S3-compatible MinIO",
    Bucket: infraOptions.S3Bucket,
    ObjectName: "documents/doc-101-demo.json",
    Status: "generated",
    CreatedAtUtc: DateTime.UtcNow)));

app.Run();
