#!/usr/bin/env pwsh

# Redis Docker Deployment Script for Medhasya.Smriti
# This script deploys Redis in Docker with proper configuration

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Redis Docker Deployment Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Check Docker is running
Write-Host "Step 1: Checking Docker..." -ForegroundColor Yellow
try {
    $dockerVersion = docker --version
    Write-Host "? Docker is running: $dockerVersion" -ForegroundColor Green
} catch {
    Write-Host "? ERROR: Docker is not installed or not running!" -ForegroundColor Red
    Write-Host "Please install Docker Desktop and try again." -ForegroundColor Red
    exit 1
}

# Step 2: Navigate to project directory
Write-Host "Step 2: Navigating to project directory..." -ForegroundColor Yellow
$projectPath = "C:\Users\Anika\source\repos\Medhasya.Smriti"
Push-Location $projectPath
Write-Host "? Changed to: $projectPath" -ForegroundColor Green

# Step 3: Stop any existing Redis container
Write-Host "Step 3: Cleaning up old containers..." -ForegroundColor Yellow
docker stop medhasya-redis 2>$null | Out-Null
docker rm medhasya-redis 2>$null | Out-Null
Write-Host "? Cleaned up old containers" -ForegroundColor Green

# Step 4: Create docker-compose.redis.yml
Write-Host "Step 4: Creating docker-compose.redis.yml..." -ForegroundColor Yellow

$dockerComposeContent = @"
version: '3.8'

services:
  redis:
  image: redis:7-alpine
    container_name: medhasya-redis
    ports:
      - "6379:6379"
    command: redis-server --appendonly yes --requirepass medhasya_redis_password_dev --maxmemory 256mb --maxmemory-policy allkeys-lru
    volumes:
      - redis_data:/data
    healthcheck:
      test: ["CMD", "redis-cli", "-a", "medhasya_redis_password_dev", "ping"]
    interval: 5s
      timeout: 3s
      retries: 5
networks:
      - medhasya-network
    restart: unless-stopped

volumes:
  redis_data:
    driver: local

networks:
  medhasya-network:
    driver: bridge
"@

Set-Content -Path "docker-compose.redis.yml" -Value $dockerComposeContent -Encoding UTF8
Write-Host "? Created docker-compose.redis.yml" -ForegroundColor Green

# Step 5: Deploy Redis
Write-Host "Step 5: Deploying Redis container..." -ForegroundColor Yellow
try {
    docker-compose -f docker-compose.redis.yml up -d
    if ($LASTEXITCODE -ne 0) {
        throw "Docker Compose failed with exit code $LASTEXITCODE"
    }
    Write-Host "? Redis container deployed successfully" -ForegroundColor Green
} catch {
    Write-Host "? ERROR: Failed to deploy Redis!" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    Pop-Location
    exit 1
}

# Step 6: Wait for Redis to be healthy
Write-Host "Step 6: Waiting for Redis to be healthy..." -ForegroundColor Yellow
Start-Sleep -Seconds 3

try {
    $pingResult = docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping
    if ($LASTEXITCODE -eq 0) {
        Write-Host "? Redis is healthy and responding: $pingResult" -ForegroundColor Green
    } else {
        Write-Host "? WARNING: Redis may still be starting up" -ForegroundColor Yellow
    }
} catch {
    Write-Host "? WARNING: Could not verify Redis health yet" -ForegroundColor Yellow
}

# Step 7: Display status
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Deployment Status" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

$containerStatus = docker ps | Select-String "medhasya-redis"
if ($containerStatus) {
    Write-Host $containerStatus -ForegroundColor Green
    Write-Host ""
    Write-Host "? Redis deployment completed successfully!" -ForegroundColor Green
} else {
    Write-Host "? Redis container not found!" -ForegroundColor Red
    Pop-Location
    exit 1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Configuration Updated" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Your appsettings.json is configured for Docker Redis:" -ForegroundColor Green
Write-Host "  - Connection: localhost:6379" -ForegroundColor White
Write-Host "  - Password: medhasya_redis_password_dev" -ForegroundColor White
Write-Host "  - Enabled: true" -ForegroundColor White
Write-Host ""

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Next Steps" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "1. Build application:" -ForegroundColor Yellow
Write-Host "   dotnet build" -ForegroundColor White
Write-Host ""
Write-Host "2. Run application:" -ForegroundColor Yellow
Write-Host "   dotnet run --project Medhasya.Smriti.Api" -ForegroundColor White
Write-Host ""
Write-Host "3. Check logs for 'Redis Cache Connected' message" -ForegroundColor Yellow
Write-Host ""

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Useful Commands" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "View Redis cache keys:" -ForegroundColor Yellow
Write-Host "  docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev KEYS MedhasyaSmriti:*" -ForegroundColor White
Write-Host ""
Write-Host "View all Redis keys:" -ForegroundColor Yellow
Write-Host "  docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev KEYS '*'" -ForegroundColor White
Write-Host ""
Write-Host "Test Redis connection:" -ForegroundColor Yellow
Write-Host "  docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping" -ForegroundColor White
Write-Host ""
Write-Host "View Redis logs:" -ForegroundColor Yellow
Write-Host "  docker logs -f medhasya-redis" -ForegroundColor White
Write-Host ""
Write-Host "Stop Redis:" -ForegroundColor Yellow
Write-Host "  docker-compose -f docker-compose.redis.yml down" -ForegroundColor White
Write-Host ""

Pop-Location
Write-Host "? Deployment script completed!" -ForegroundColor Green
