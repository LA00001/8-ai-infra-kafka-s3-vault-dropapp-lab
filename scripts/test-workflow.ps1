$body = @{ topic = "101"; format = "json" } | ConvertTo-Json
Invoke-RestMethod -Uri "http://localhost:8088/api/workflow/generate" -Method Post -Body $body -ContentType "application/json"
