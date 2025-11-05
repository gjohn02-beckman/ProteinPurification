# Test Ollama endpoints
Write-Host "Testing Ollama Configuration..." -ForegroundColor Cyan
Write-Host ""

# Test base endpoint
Write-Host "1. Testing Ollama base endpoint (http://localhost:11434)..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "http://localhost:11434" -UseBasicParsing -TimeoutSec 3
    Write-Host "   ✓ Base endpoint responding: $($response.StatusCode)" -ForegroundColor Green
} catch {
    Write-Host "   ✗ Base endpoint not responding" -ForegroundColor Red
}

# Test /v1 endpoint
Write-Host "`n2. Testing Ollama /v1 endpoint (http://localhost:11434/v1)..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "http://localhost:11434/v1" -UseBasicParsing -TimeoutSec 3 -ErrorAction SilentlyContinue
    Write-Host "   ✓ /v1 endpoint responding: $($response.StatusCode)" -ForegroundColor Green
} catch {
    Write-Host "   ⚠ /v1 endpoint: $($_.Exception.Message)" -ForegroundColor Yellow
}

# Test chat completions endpoint
Write-Host "`n3. Testing Ollama chat completions endpoint..." -ForegroundColor Yellow
try {
    $body = @{
        model = "llama3.2"
        messages = @(
            @{
                role = "user"
                content = "Say hello"
            }
        )
    } | ConvertTo-Json
    
    $response = Invoke-RestMethod -Uri "http://localhost:11434/v1/chat/completions" -Method Post -Body $body -ContentType "application/json" -TimeoutSec 10
    Write-Host "   ✓ Chat completions working!" -ForegroundColor Green
    Write-Host "   Response: $($response.choices[0].message.content)" -ForegroundColor Cyan
} catch {
    Write-Host "   ✗ Chat completions failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n4. Testing Ollama generate API (native)..." -ForegroundColor Yellow
try {
    $body = @{
        model = "llama3.2"
        prompt = "Say hello"
        stream = $false
    } | ConvertTo-Json
    
    $response = Invoke-RestMethod -Uri "http://localhost:11434/api/generate" -Method Post -Body $body -ContentType "application/json" -TimeoutSec 10
    Write-Host "   ✓ Native generate API working!" -ForegroundColor Green
    Write-Host "   Response: $($response.response)" -ForegroundColor Cyan
} catch {
    Write-Host "   ✗ Generate API failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n" -NoNewline
Write-Host "Testing complete!" -ForegroundColor Green
