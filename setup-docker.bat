@echo off
REM Docker Redis and PostgreSQL Setup Script for Windows
REM This script starts Docker containers for Medhasya.Smriti

echo.
echo ========================================
echo    Docker Redis ^& PostgreSQL Setup
echo ========================================
echo.

REM Check if Docker is installed
echo Checking if Docker is installed...
docker --version >nul 2>&1
if errorlevel 1 (
    echo X Docker not found. Please install Docker Desktop.
    echo   Download from: https://www.docker.com/products/docker-desktop
    pause
    exit /b 1
)
echo. ^& OK Docker is installed

REM Check if Docker Desktop is running
echo Checking if Docker Desktop is running...
docker info >nul 2>&1
if errorlevel 1 (
    echo X Docker Desktop is not running.
    echo Please start Docker Desktop and try again.
    pause
    exit /b 1
)
echo. ^& OK Docker Desktop is running

REM Start containers
echo.
echo Starting Docker containers...
echo This may take 10-30 seconds...
echo.

docker-compose up -d
if errorlevel 1 (
    echo X Failed to start containers
    pause
    exit /b 1
)

echo. ^& OK Containers started
echo.

REM Show running containers
echo Running containers:
docker ps --format "table {{.Names}}\t{{.Image}}\t{{.Ports}}\t{{.Status}}"

echo.
echo Testing Redis connection...
docker exec medhasya-redis redis-cli -a medhasya_redis_password_dev PING >nul 2>&1
if errorlevel 1 (
    echo Note: Redis may still be starting up
) else (
    echo. ^& OK Redis is working
)

echo.
echo Testing PostgreSQL connection...
docker exec medhasya-postgres pg_isready -U postgres >nul 2>&1
if errorlevel 1 (
    echo Note: PostgreSQL may still be starting up
) else (
    echo. ^& OK PostgreSQL is working
)

echo.
echo ========================================
echo    Setup Complete!
echo ========================================
echo.
echo Configuration:
echo.
echo   Redis:
echo     Host:     localhost:6379
echo     Password: medhasya_redis_password_dev
echo.
echo   PostgreSQL:
echo     Host:     localhost:5432
echo     Username: postgres
echo     Password: postgres
echo     Database: MedhasyaSmritiDb
echo.
echo Next steps:
echo   1. Start API:   cd Medhasya.Smriti.Api ^&^& dotnet run
echo   2. Start Web:   cd Medhasya.Smriti.Web ^&^& dotnet run
echo   3. Open:        https://localhost:7188/Account/Register
echo.
echo Common commands:
echo   Stop:   docker-compose down
echo   Logs:   docker logs medhasya-redis
echo   Status: docker ps
echo.
pause
