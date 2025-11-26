## ?? REDIS DOCKER DEPLOYMENT - STEP-BY-STEP MANUAL GUIDE

**Status**: ? **READY FOR MANUAL DEPLOYMENT**  
**Time**: 5-10 minutes  
**Prerequisites**: Docker Desktop running  

---

## ?? STEP-BY-STEP DEPLOYMENT

### STEP 1: Open PowerShell
```
Press: Windows Key + X
Select: Windows PowerShell (Administrator) OR Terminal
```

### STEP 2: Navigate to Project
```powershell
cd "C:\Users\Anika\source\repos\Medhasya.Smriti"
```

### STEP 3: Create docker-compose.redis.yml File

**Copy-paste this entire block:**

```powershell
$yaml = @"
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

$yaml | Out-File -FilePath "docker-compose.redis.yml" -Encoding UTF8 -Force
Write-Host "? docker-compose.redis.yml created" -ForegroundColor Green
```

### STEP 4: Deploy Redis Container

```powershell
docker-compose -f docker-compose.redis.yml up -d
```

**Expected Output:**
```
Creating medhasya-redis ... done
```

### STEP 5: Verify Redis is Running

```powershell
docker ps | findstr medhasya-redis
```

**Expected Output:**
```
medhasya-redis   redis:7-alpine   ...   Up (healthy)   0.0.0.0:6379->6379/tcp
```

### STEP 6: Test Redis Connection

```powershell
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping
```

**Expected Output:**
```
PONG
```

### STEP 7: Build Application

```powershell
dotnet build
```

### STEP 8: Run Application

```powershell
dotnet run --project Medhasya.Smriti.Api
```

### STEP 9: Verify in Logs

Look for this message in the application logs:
```
info: Medhasya.Smriti.Infrastructure.Caching.RedisQueryCacheService[0]
      Redis Cache Connected - Instance: MedhasyaSmriti:, Type: Docker Redis
```

---

## ? CONFIGURATION STATUS

Your `appsettings.json` is already configured:

```json
{
  "Redis": {
    "Enabled": true,
"ConnectionString": "localhost:6379,password=medhasya_redis_password_dev,allowAdmin=false",
    "InstanceName": "MedhasyaSmriti:",
    "UseSsl": false,
    "ClientName": "MedhasyaSmriti",
    "DefaultDatabase": 0
  }
}
```

? **No configuration changes needed!**

---

## ?? QUICK COMMANDS REFERENCE

### Check Redis Status
```powershell
docker ps | findstr medhasya-redis
```

### View Redis Logs
```powershell
docker logs medhasya-redis
docker logs -f medhasya-redis  # Live logs
```

### View Cached Keys
```powershell
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev KEYS MedhasyaSmriti:*
```

### Test Connection
```powershell
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping
```

### Stop Redis
```powershell
docker-compose -f docker-compose.redis.yml down
```

### Clear Cache
```powershell
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev FLUSHDB
```

### View Memory Usage
```powershell
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO memory
```

---

## ?? COMPLETE EXECUTION (Copy-Paste All at Once)

If you want to deploy everything at once, copy-paste this entire block:

```powershell
# Navigate to project
cd "C:\Users\Anika\source\repos\Medhasya.Smriti"

# Create docker-compose file
$yaml = @"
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
$yaml | Out-File -FilePath "docker-compose.redis.yml" -Encoding UTF8 -Force

# Deploy Redis
docker-compose -f docker-compose.redis.yml up -d

# Wait 3 seconds
Start-Sleep -Seconds 3

# Verify
Write-Host "Redis Status:" -ForegroundColor Cyan
docker ps | findstr medhasya-redis

Write-Host ""
Write-Host "Testing connection..." -ForegroundColor Cyan
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping

Write-Host ""
Write-Host "? Deployment complete!" -ForegroundColor Green
Write-Host ""
Write-Host "Next: Build and run application" -ForegroundColor Yellow
Write-Host "  dotnet build" -ForegroundColor White
Write-Host "  dotnet run --project Medhasya.Smriti.Api" -ForegroundColor White
```

---

## ?? TROUBLESHOOTING

### Error: "Docker daemon not running"
```
Solution: Start Docker Desktop
- Windows: Click Start Menu ? Search "Docker" ? Click Docker Desktop
- Wait 30-60 seconds for startup
- Retry the commands
```

### Error: "Port 6379 already in use"
```powershell
# Find what's using port 6379
netstat -ano | findstr :6379

# Kill the process (replace PID with actual number)
taskkill /PID 12345 /F

# Retry deployment
docker-compose -f docker-compose.redis.yml up -d
```

### Error: "Connection refused"
```powershell
# Check if Redis is running
docker ps | findstr medhasya-redis

# If not showing, check logs
docker logs medhasya-redis

# Retry deployment
docker-compose -f docker-compose.redis.yml up -d
```

### Error: "Authentication failed"
```
Solution: Verify password in appsettings.json
Should be: medhasya_redis_password_dev
```

---

## ? SUCCESS CHECKLIST

- [ ] Docker Desktop is running
- [ ] Navigated to: C:\Users\Anika\source\repos\Medhasya.Smriti
- [ ] docker-compose.redis.yml created
- [ ] `docker-compose up -d` executed successfully
- [ ] `docker ps | findstr medhasya-redis` shows "Up (healthy)"
- [ ] `docker exec ... ping` returns "PONG"
- [ ] `dotnet build` succeeded
- [ ] `dotnet run ...` started
- [ ] Logs show "Redis Cache Connected"
- [ ] API calls create cache keys in Redis

---

## ?? MONITORING

### Real-Time Monitoring
```powershell
# Watch commands flowing through Redis
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev MONITOR
```

### Performance Stats
```powershell
# View statistics
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO stats
```

### Docker Stats
```powershell
# CPU and memory usage
docker stats medhasya-redis
```

---

## ?? SUMMARY

**Status**: ? **READY FOR DEPLOYMENT**

Follow the step-by-step guide above or copy-paste the complete execution block to deploy Redis in seconds.

Your application is already configured for Docker Redis - no configuration changes needed!

