# What this lab proves

This lab is designed for interview screening questions about Kafka, S3, HashiCorp Vault and platform deployment.

## Kafka / Redpanda

- The app publishes a `DocumentGeneratedEvent` into Kafka-compatible Redpanda.
- The event includes document id, topic, format, S3 object path and status.
- Endpoint: `POST /api/workflow/generate`.

## S3 / MinIO

- The app uploads a generated JSON document into a MinIO bucket.
- MinIO is S3-compatible, so the integration pattern is close to object storage used in real systems.
- Bucket: `generated-documents`.

## HashiCorp Vault

- The app reads demo LLM configuration from Vault.
- If the demo secret is absent, the app writes a reproducible demo secret.
- Endpoint: `GET /api/vault/secret-status`.

## Dropapp-style deployment

- `/dropapp/dropapp-manifest.yaml` describes health/readiness probes, env vars, secret refs and service dependencies.
- This is a scaffold because real Dropapp is internal.

## CI/CD

- `Dockerfile` builds the ASP.NET Core service.
- `docker-compose.yml` runs the service and infra dependencies.
- `Jenkinsfile` shows restore/build/publish/smoke-check stages.
- `.github/workflows/dotnet-ci.yml` builds the project on GitHub Actions.
