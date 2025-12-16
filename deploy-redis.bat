@echo off
REM Redis Docker Deployment Script for Medhasya.Smriti
REM This script deploys Redis in Docker with proper configuration

setlocal enabledelayedexpansion

echo.
echo ========================================
echo Redis Docker Deployment Script
echo ========================================
echo.

REM Step 1: Check Docker is running
echo Step 1: Checking Docker...
docker --version >nul 2>&1
if errorlevel 1 (
    echo ERROR: Docker is not installed or not running!
    echo Please install Docker Desktop and try again.
    exit /b 1
)
echo ? Docker is running

REM Step 2: Navigate to project directory
cd /d "C:\Users\Anika\source\repos\Medhasya.Smriti"
echo ? Changed to project directory

REM Step 3: Stop any existing Redis container
echo Step 2: Stopping any existing Redis containers...
docker stop medhasya-redis >nul 2>&1
docker rm medhasya-redis >nul 2>&1
echo ? Cleaned up old containers

REM Step 4: Create docker-compose.redis.yml
echo Step 3: Creating docker-compose.redis.yml...
(
echo version: '3.8'
echo.
echo services:
echo   redis:
echo     image: redis:7-alpine
echo  container_name: medhasya-redis
echo     ports:
echo       - "6379:6379"
echo     command: redis-server --appendonly yes --requirepass medhasya_redis_password_dev --maxmemory 256mb --maxmemory-policy allkeys-lru
echo     volumes:
echo       - redis_data:/data
echo   healthcheck:
echotest: ["CMD", "redis-cli", "-a", "medhasya_redis_password_dev", "ping"]
echo interval: 5s
echo       timeout: 3s
echo       retries: 5
echo     networks:
echo   - medhasya-network
echo     restart: unless-stopped
echo.
echo volumes:
echo   redis_data:
echo     driver: local
echo.
echo networks:
echo   medhasya-network:
echo     driver: bridge
) > docker-compose.redis.yml
echo ? Created docker-compose.redis.yml

REM Step 5: Deploy Redis
echo Step 4: Deploying Redis container...
docker-compose -f docker-compose.redis.yml up -d
if errorlevel 1 (
    echo ERROR: Failed to deploy Redis!
    exit /b 1
)
echo ? Redis container deployed

REM Step 6: Wait for Redis to be healthy
echo Step 5: Waiting for Redis to be healthy...
timeout /t 3 /nobreak >nul
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping >nul 2>&1
if errorlevel 1 (
    echo WARNING: Redis may still be starting up
) else (
    echo ? Redis is healthy and responding to pings
)

REM Step 7: Display status
echo.
echo ========================================
echo Deployment Status
echo ========================================
docker ps | findstr medhasya-redis
echo.
echo ? Redis deployment completed successfully!
echo.
echo Next steps:
echo 1. Build application: dotnet build
echo 2. Run application: dotnet run --project Medhasya.Smriti.Api
echo 3. Check logs for "Redis Cache Connected" message
echo.
echo To view Redis cache:
echo   docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev KEYS MedhasyaSmriti:*
echo.
echo To stop Redis:
echo   docker-compose -f docker-compose.redis.yml down
echo.

endlocal
