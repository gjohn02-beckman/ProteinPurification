# Quick Setup Script for Protein Purification RAG Expert
# Run this script to check prerequisites and start the application

Write-Host "=================================" -ForegroundColor Cyan
Write-Host "Protein Purification RAG Expert" -ForegroundColor Green
Write-Host "Quick Setup & Launch Script" -ForegroundColor Green
Write-Host "=================================" -ForegroundColor Cyan
Write-Host ""

# Function to check if command exists
function Test-CommandExists {
    param($command)
    $null = Get-Command $command -ErrorAction SilentlyContinue
    return $?
}

# 1. Check .NET SDK
Write-Host "Checking .NET SDK..." -ForegroundColor Yellow
if (Test-CommandExists dotnet) {
    $dotnetVersion = dotnet --version
    Write-Host "  .NET SDK found: $dotnetVersion" -ForegroundColor Green
} else {
    Write-Host "  .NET SDK not found!" -ForegroundColor Red
    Write-Host "  Please install from: https://dotnet.microsoft.com/download" -ForegroundColor Red
    exit 1
}

# 2. Check Ollama
Write-Host "`nChecking Ollama..." -ForegroundColor Yellow
if (Test-CommandExists ollama) {
    $ollamaVersion = ollama --version
    Write-Host "  Ollama found: $ollamaVersion" -ForegroundColor Green
    
    # Check if Ollama server is running
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:11434" -UseBasicParsing -TimeoutSec 2 -ErrorAction SilentlyContinue
        Write-Host "  Ollama server is running" -ForegroundColor Green
    } catch {
        Write-Host "  Ollama is installed but not running" -ForegroundColor Yellow
        Write-Host "  Starting Ollama..." -ForegroundColor Yellow
        Start-Process -FilePath "ollama" -ArgumentList "serve" -WindowStyle Hidden
        Start-Sleep -Seconds 3
        Write-Host "  Ollama server started" -ForegroundColor Green
    }
    
    # Check for models
    Write-Host "`n  Checking for installed models..." -ForegroundColor Yellow
    $models = ollama list 2>$null
    if ($models -match "llama3.2|mistral|phi|llama2") {
        Write-Host "  LLM model found" -ForegroundColor Green
    } else {
        Write-Host "  No models found. Installing llama3.2..." -ForegroundColor Yellow
        Write-Host "  This may take a few minutes..." -ForegroundColor Yellow
        ollama pull llama3.2
        Write-Host "  Model installed successfully" -ForegroundColor Green
    }
} else {
    Write-Host "  Ollama not found!" -ForegroundColor Red
    Write-Host "  Please install from: https://ollama.ai/" -ForegroundColor Red
    Write-Host "  Then run: ollama pull llama3.2" -ForegroundColor Red
    exit 1
}

# 3. Check PDF Documents folder
Write-Host "`nChecking PDF Documents..." -ForegroundColor Yellow
$pdfFolder = Join-Path $PSScriptRoot "PDFDocuments"
if (Test-Path $pdfFolder) {
    $pdfFiles = Get-ChildItem -Path $pdfFolder -Filter "*.pdf"
    $pdfCount = $pdfFiles.Count
    
    if ($pdfCount -gt 0) {
        Write-Host "  Found $pdfCount PDF file(s)" -ForegroundColor Green
        foreach ($pdf in $pdfFiles) {
            Write-Host "    - $($pdf.Name)" -ForegroundColor Cyan
        }
    } else {
        Write-Host "  No PDF files found in PDFDocuments folder" -ForegroundColor Yellow
        Write-Host "  The app will work but won't have document context" -ForegroundColor Yellow
        Write-Host "  Add PDFs to: $pdfFolder" -ForegroundColor Yellow
    }
} else {
    Write-Host "  PDFDocuments folder not found!" -ForegroundColor Red
    exit 1
}

# 4. Restore NuGet packages
Write-Host "`nRestoring NuGet packages..." -ForegroundColor Yellow
dotnet restore --nologo --verbosity quiet
if ($LASTEXITCODE -eq 0) {
    Write-Host "  Packages restored successfully" -ForegroundColor Green
} else {
    Write-Host "  Package restore failed!" -ForegroundColor Red
    exit 1
}

# 5. Build project
Write-Host "`nBuilding project..." -ForegroundColor Yellow
dotnet build --nologo --verbosity quiet --no-restore
if ($LASTEXITCODE -eq 0) {
    Write-Host "  Build successful" -ForegroundColor Green
} else {
    Write-Host "  Build failed! Check errors above" -ForegroundColor Red
    exit 1
}

# 6. Summary
Write-Host "`n=================================" -ForegroundColor Cyan
Write-Host "Setup Complete!" -ForegroundColor Green
Write-Host "=================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "System Status:" -ForegroundColor White
Write-Host "  .NET SDK: Ready" -ForegroundColor Green
Write-Host "  Ollama: Running" -ForegroundColor Green
Write-Host "  PDFs: $pdfCount loaded" -ForegroundColor Green
Write-Host "  Build: Successful" -ForegroundColor Green
Write-Host ""

# 7. Ask to launch
Write-Host "Ready to launch the application!" -ForegroundColor Yellow
Write-Host ""
$launch = Read-Host "Start the application now? (Y/N)"

if ($launch -eq 'Y' -or $launch -eq 'y') {
    Write-Host "`nStarting Protein Purification RAG Expert..." -ForegroundColor Green
    Write-Host "The application will open in your browser shortly." -ForegroundColor Green
    Write-Host ""
    Write-Host "Press Ctrl+C to stop the server when done." -ForegroundColor Yellow
    Write-Host ""
    
    # Run the application
    dotnet run
} else {
    Write-Host "`nTo start the application manually, run:" -ForegroundColor Yellow
    Write-Host "  dotnet run" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Then open your browser to:" -ForegroundColor Yellow
    Write-Host "  https://localhost:5001" -ForegroundColor Cyan
    Write-Host ""
}
