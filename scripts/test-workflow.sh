#!/usr/bin/env bash
set -euo pipefail
curl -X POST http://localhost:8088/api/workflow/generate \
  -H "Content-Type: application/json" \
  -d '{"topic":"101","format":"json"}'
