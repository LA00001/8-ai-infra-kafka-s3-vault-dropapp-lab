# AI Infra Kafka / S3 / Vault / Dropapp Lab

Portfolio lab for a DevOps / AI infrastructure vacancy.

The project demonstrates how an ASP.NET Core service can work with infrastructure commonly used around AI/LLM services:

- **Kafka-compatible broker**: Redpanda, used as local Kafka API for `document-generated` events
- **S3-compatible object storage**: MinIO, used for generated document files
- **HashiCorp Vault**: used for demo secrets such as LLM provider config / API key placeholder
- **Dropapp-style deployment scaffold**: example deployment manifest and operational notes for an internal platform style
- **CI/CD proof**: Dockerfile, docker-compose, Jenkinsfile, GitHub Actions

> This is a lab project, not a claim of production administration experience. It is intended to prove practical understanding and local integration of Kafka/S3/Vault-style infrastructure.

## Architecture

```text
POST /api/workflow/generate
        |
        v
ASP.NET Core workflow service
        |
        |-- reads configuration/secret from Vault
        |-- generates structured document JSON
        |-- uploads generated object to S3-compatible MinIO
        |-- publishes document-generated event to Kafka-compatible Redpanda
        v
returns document id, storage uri, Kafka topic/offset and event payload
```

## Run with Docker Compose

From the repository root:

```bash
docker compose up --build
```

Open:

```text
http://localhost:8088/swagger
http://localhost:8088/healthz
http://localhost:8088/readyz
```

MinIO console:

```text
http://localhost:9001
login: minioadmin
password: minioadmin
```

Vault:

```text
http://localhost:8200
root token: root
```

## Test the workflow

After `docker compose up --build`, call:

```bash
curl -X POST http://localhost:8088/api/workflow/generate \
  -H "Content-Type: application/json" \
  -d '{"topic":"101","format":"json"}'
```

Expected result:

- generated JSON document is uploaded to MinIO bucket `generated-documents`
- event is published to Kafka topic `document-generated-events`
- demo secret is read from Vault path `secret/data/ai-workflow`
- API returns document id, S3 URI, Kafka topic/offset and event payload

## Useful endpoints

```text
GET  /healthz
GET  /readyz
GET  /api/devops/sample-event
GET  /api/vault/secret-status
POST /api/vault/write-demo-secret
POST /api/workflow/generate
```

## Direct answer for recruiter

```text
Полноценного коммерческого опыта администрирования Kafka, S3, dropapp и HashiCorp Vault в production у меня пока нет.

Но для подтверждения практического понимания я подготовил infra-lab проект: ASP.NET Core сервис поднимается через Docker Compose вместе с Kafka-compatible брокером Redpanda, S3-compatible хранилищем MinIO и HashiCorp Vault.

В проекте сервис генерирует документ, читает конфигурацию/секрет из Vault, сохраняет результат в S3-compatible storage и публикует событие document-generated в Kafka topic. Также добавлены health/readiness endpoints, Dockerfile, Jenkinsfile, GitHub Actions и dropapp-style deployment manifest.

Моя роль в этом lab-проекте: спроектировал схему взаимодействия сервисов, настроил локальную инфраструктуру через docker-compose, реализовал .NET API, интеграцию с Vault, загрузку generated-файлов в S3-compatible storage и публикацию событий в Kafka-compatible broker.

Результат: получился воспроизводимый demo-проект, который показывает базовое понимание Kafka/S3/Vault-подхода, event-driven workflow, хранения артефактов, работы с секретами и подготовки сервиса к DevOps/CI/CD-сценариям.
```

## Notes about Dropapp

Dropapp is an internal platform name in the vacancy context. This public lab cannot include real internal Sber Dropapp access. Therefore, the repository includes a **dropapp-style deployment scaffold** in `/dropapp`, showing how this service could be described for an internal application platform: image, environment variables, secret references, health checks, readiness checks and external dependencies.

## ИСТОРИЯ
### 1 ai-operations-ui-demo.zip — простой Blazor UI
### 2 topic-knowledge-base-demo.zip — справочник тем 101–115
### 3 docx-generator-demo.zip — отдельная генерация DOCX
### 4 workflow-pipeline-demo.zip — конвейер в консольном варианте
### 5 generated-files-api-demo.zip — API для выдачи файлов
### 6 ai-document-workflow-demo.zip — главный полный MVP с UI + конвейером
### 7 ai-document-workflow-devops-lab.zip — расширенная версия MVP с DevOps-обвязкой: health-check endpoints, Docker, Jenkinsfile, GitHub Actions CI и примеры AI infrastructure lab
### 8 ai-infra-kafka-s3-vault-dropapp-lab.zip — отдельный инфраструктурный lab: ASP.NET Core API + Redpanda/Kafka-compatible broker + MinIO/S3-compatible storage + HashiCorp Vault + dropapp-style manifest
### 9 ai-document-workflow-kafka-s3-vault-lab.zip — связка логики AI Document Workflow из проекта 6 с инфраструктурой Kafka/S3/Vault
### 10 ai-document-workflow-devops-ops-lab.zip — DevOps/Ops версия под Jenkins, Ansible, Groovy, Kafka, S3, Vault, Istio, dropapp-style, ИФТ/ПСИ и production-сопровождение


## License

Copyright (c) 2026 Андрей / LA00001

All rights reserved.

This repository is provided for portfolio and demonstration purposes only.
Copying, redistribution, modification, sublicensing, commercial use, or publication
of the source code is not permitted without prior written permission from the author.

---

Авторское право (c) 2026 Андрей / LA00001

Все права защищены.

Данный репозиторий предоставлен только для демонстрации в портфолио.
Копирование, распространение, изменение, сублицензирование, коммерческое использование
или публикация исходного кода не допускаются без предварительного письменного разрешения автора.
