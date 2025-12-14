#!/usr/bin/env pwsh
# Docker Redis and PostgreSQL Setup Script
# This script starts and verifies Docker containers for Medhasya.Smriti

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "   Docker Redis & PostgreSQL Setup" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if Docker is installed
Write-Host "Checking if Docker is installed..." -ForegroundColor Yellow
try {
    $dockerVersion = docker --version
    Write-Host "? Docker found: $dockerVersion" -ForegroundColor Green
} catch {
    Write-Host "? Docker not found. Please install Docker Desktop." -ForegroundColor Red
    exit 1
}

Write-Host ""

# Check if Docker Desktop is running
Write-Host "Checking if Docker Desktop is running..." -ForegroundColor Yellow
try {
    docker info | Out-Null
    Write-Host "? Docker Desktop is running" -ForegroundColor Green
} catch {
    Write-Host "? Docker Desktop is not running. Please start Docker Desktop." -ForegroundColor Red
    exit 1
}

Write-Host ""

# Get project root
$projectRoot = Get-Location
Write-Host "Project Root: $projectRoot" -ForegroundColor Cyan
Write-Host ""

# Start containers
Write-Host "Starting Docker containers..." -ForegroundColor Yellow
Write-Host "(This may take 10-30 seconds)" -ForegroundColor Gray
Write-Host ""

docker-compose up -d

if ($LASTEXITCODE -ne 0) {
    Write-Host "? Failed to start containers" -ForegroundColor Red
    exit 1
}

Write-Host "? Containers started" -ForegroundColor Green
Write-Host ""

# Wait for containers to be healthy
Write-Host "Waiting for containers to be healthy..." -ForegroundColor Yellow
$maxAttempts = 30
$attempt = 0

while ($attempt -lt $maxAttempts) {
    $redisHealth = docker inspect --format='{{.State.Health.Status}}' medhasya-redis 2>$null
    $postgresHealth = docker inspect --format='{{.State.Health.Status}}' medhasya-postgres 2>$null
    
    if ($redisHealth -eq "healthy" -and $postgresHealth -eq "healthy") {
        Write-Host "? All containers are healthy" -ForegroundColor Green
        break
    }
    
    $attempt++
    if ($attempt -lt $maxAttempts) {
        Write-Host "  Waiting... ($attempt/$maxAttempts)" -ForegroundColor Gray
        Start-Sleep -Seconds 1
    }
}

if ($attempt -ge $maxAttempts) {
    Write-Host "? Containers may still be starting up" -ForegroundColor Yellow
}

Write-Host ""

# Show running containers
Write-Host "Running containers:" -ForegroundColor Cyan
docker ps --format "table {{.Names}}\t{{.Image}}\t{{.Ports}}\t{{.Status}}"

Write-Host ""

# Test Redis
Write-Host "Testing Redis connection..." -ForegroundColor Yellow
try {
    $redisTest = docker exec medhasya-redis redis-cli -a medhasya_redis_password_dev PING 2>&1
    if ($redisTest -like "*PONG*") {
        Write-Host "? Redis is working" -ForegroundColor Green
    } else {
        Write-Host "? Redis responded: $redisTest" -ForegroundColor Yellow
    }
} catch {
    Write-Host "? Could not verify Redis (may still be starting)" -ForegroundColor Yellow
}

Write-Host ""

# Test PostgreSQL
Write-Host "Testing PostgreSQL connection..." -ForegroundColor Yellow
try {
    $postgresTest = docker exec medhasya-postgres pg_isready -U postgres 2>&1
    if ($postgresTest -like "*accepting*") {
        Write-Host "? PostgreSQL is working" -ForegroundColor Green
    } else {
        Write-Host "? PostgreSQL responded: $postgresTest" -ForegroundColor Yellow
    }
} catch {
    Write-Host "? Could not verify PostgreSQL (may still be starting)" -ForegroundColor Yellow
}

Write-Host ""

# Show configuration
Write-Host "Configuration:" -ForegroundColor Cyan
Write-Host ""
Write-Host "  Redis:" -ForegroundColor Gray
Write-Host "    Host:     localhost:6379" -ForegroundColor Gray
Write-Host "    Password: medhasya_redis_password_dev" -ForegroundColor Gray
Write-Host "    Database: 0" -ForegroundColor Gray
Write-Host ""
Write-Host "  PostgreSQL:" -ForegroundColor Gray
Write-Host "    Host:     localhost:5432" -ForegroundColor Gray
Write-Host "    Username: postgres" -ForegroundColor Gray
Write-Host "    Password: postgres" -ForegroundColor Gray
Write-Host "    Database: MedhasyaSmritiDb" -ForegroundColor Gray
Write-Host ""

# Next steps
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "   Setup Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "  1. Start API:   cd Medhasya.Smriti.Api && dotnet run" -ForegroundColor White
Write-Host "  2. Start Web:   cd Medhasya.Smriti.Web && dotnet run" -ForegroundColor White
Write-Host "  3. Open:        https://localhost:7188/Account/Register" -ForegroundColor White
Write-Host ""
Write-Host "To stop containers:  docker-compose down" -ForegroundColor Gray
Write-Host "To view logs:        docker logs medhasya-redis" -ForegroundColor Gray
Write-Host ""
