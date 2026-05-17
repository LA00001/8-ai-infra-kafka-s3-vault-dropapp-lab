using Minio;
using Minio.DataModel.Args;

namespace AiInfraLab.Services;

public sealed class S3StorageService
{
    private readonly InfraOptions _options;
    private readonly ILogger<S3StorageService> _logger;

    public S3StorageService(InfraOptions options, ILogger<S3StorageService> logger)
    {
        _options = options;
        _logger = logger;
    }

    private IMinioClient CreateClient()
    {
        var builder = new MinioClient()
            .WithEndpoint(_options.S3Endpoint)
            .WithCredentials(_options.S3AccessKey, _options.S3SecretKey);

        if (_options.S3UseSsl)
        {
            builder = builder.WithSSL();
        }

        return builder.Build();
    }

    public async Task<string> UploadTextAsync(string objectName, string content, string contentType, CancellationToken cancellationToken)
    {
        using var client = CreateClient();

        var bucketExists = await client.BucketExistsAsync(
            new BucketExistsArgs().WithBucket(_options.S3Bucket),
            cancellationToken);

        if (!bucketExists)
        {
            await client.MakeBucketAsync(new MakeBucketArgs().WithBucket(_options.S3Bucket), cancellationToken);
            _logger.LogInformation("Created S3 bucket {Bucket}", _options.S3Bucket);
        }

        var bytes = System.Text.Encoding.UTF8.GetBytes(content);
        await using var stream = new MemoryStream(bytes);

        await client.PutObjectAsync(
            new PutObjectArgs()
                .WithBucket(_options.S3Bucket)
                .WithObject(objectName)
                .WithStreamData(stream)
                .WithObjectSize(bytes.Length)
                .WithContentType(contentType),
            cancellationToken);

        _logger.LogInformation("Uploaded object {ObjectName} to S3 bucket {Bucket}", objectName, _options.S3Bucket);
        return $"s3://{_options.S3Bucket}/{objectName}";
    }

    public async Task<bool> CheckAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var client = CreateClient();
            await client.ListBucketsAsync(cancellationToken);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
