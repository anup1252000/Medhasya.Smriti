## ?? REDIS DOCKER DEPLOYMENT - EXECUTE NOW

**Status**: ? **READY TO DEPLOY**  
**Estimated Time**: 3 minutes
**Prerequisites**: Docker Desktop running  

---

## ? COPY & PASTE COMMANDS

Execute these commands one by one in PowerShell:

### Step 1: Navigate to Project Directory
```powershell
cd "C:\Users\Anika\source\repos\Medhasya.Smriti"
```

### Step 2: Start Redis with Docker Compose
```powershell
docker-compose -f docker-compose.redis.yml up -d
```

**Expected Output:**
```
Creating medhasya-redis ... done
```

### Step 3: Verify Redis is Running
```powershell
docker ps | findstr medhasya-redis
```

**Expected Output:**
```
medhasya-redis   redis:7-alpine   "docker-entrypoint.s…"   ...   Up (healthy)   0.0.0.0:6379->6379/tcp
```

### Step 4: Test Redis Connection
```powershell
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping
```

**Expected Output:**
```
PONG
```

### Step 5: Build Application
```powershell
dotnet build
```

### Step 6: Run Application
```powershell
dotnet run --project Medhasya.Smriti.Api
```

### Step 7: Verify Redis is Connected
Look for this log message:
```
info: Medhasya.Smriti.Infrastructure.Caching.RedisQueryCacheService[0]
      Redis Cache Connected - Instance: MedhasyaSmriti:, Type: Docker Redis
```

---

## ?? QUICK COMMAND REFERENCE

| Command | Purpose |
|---------|---------|
| `docker-compose -f docker-compose.redis.yml up -d` | Start Redis |
| `docker-compose -f docker-compose.redis.yml down` | Stop Redis |
| `docker ps \| findstr redis` | Check if Redis is running |
| `docker logs medhasya-redis` | View Redis logs |
| `docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping` | Test connection |
| `docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev KEYS MedhasyaSmriti:*` | See cached keys |

---

## ?? VERIFICATION STEPS

### Step 1: Check Docker is Running
```powershell
docker --version
```
Should return version number (e.g., Docker version 24.0.0)

### Step 2: Check Redis Container Status
```powershell
docker ps -a | findstr medhasya-redis
```
Should show container as **Up (healthy)**

### Step 3: Check Redis Connection
```powershell
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO server
```
Should show Redis server info

### Step 4: Check Application Cache
```powershell
# Make an API request to trigger caching
Invoke-WebRequest -Uri "https://localhost:5001/api/connections" -SkipCertificateCheck

# Check Redis keys
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev KEYS "*"
```
Should show keys starting with `MedhasyaSmriti:`

---

## ?? TROUBLESHOOTING QUICK FIXES

### Problem: "Cannot connect to Docker daemon"
```powershell
# Solution: Start Docker Desktop
# 1. Click Windows Start Menu
# 2. Type "Docker"
# 3. Click "Docker Desktop"
# 4. Wait for Docker to start (usually 30 seconds)
# 5. Retry the command
```

### Problem: "Error response from daemon: Conflict"
```powershell
# Solution: Remove existing container
docker rm medhasya-redis
docker-compose -f docker-compose.redis.yml up -d
```

### Problem: "Connection refused at localhost:6379"
```powershell
# Solution: Check if Redis is running
docker ps | findstr medhasya-redis

# If not running, start it
docker-compose -f docker-compose.redis.yml up -d

# Check logs for errors
docker logs medhasya-redis
```

### Problem: "Authentication failed"
```powershell
# Solution: Verify password in appsettings.json
# Should be: "localhost:6379,password=medhasya_redis_password_dev"

# Test with correct password
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping
```

### Problem: "Port 6379 already in use"
```powershell
# Find what's using port 6379
netstat -ano | findstr :6379

# Kill the process (replace PID with actual number)
taskkill /PID 12345 /F

# Or change port in docker-compose.redis.yml (line 7)
# From: "6379:6379"
# To: "6380:6379"
# Then update appsettings.json to "localhost:6380"
```

---

## ? SUCCESS INDICATORS

You'll know Redis is working when you see:

1. ? `docker ps | findstr medhasya-redis` shows **Up (healthy)**
2. ? `docker exec ... ping` returns **PONG**
3. ? Application starts without errors
4. ? Application logs show **"Redis Cache Connected"**
5. ? `docker exec ... KEYS MedhasyaSmriti:*` shows cached keys

---

## ?? MONITORING REDIS

### View Real-Time Activity
```powershell
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev MONITOR
```

### Check Memory Usage
```powershell
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO memory
```

### View Statistics
```powershell
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO stats
```

### View All Cache Keys
```powershell
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev KEYS MedhasyaSmriti:*
```

---

## ?? DEPLOYMENT CHECKLIST

- [ ] Docker Desktop is running (`docker ps` works)
- [ ] Navigated to project directory
- [ ] Redis started: `docker-compose -f docker-compose.redis.yml up -d`
- [ ] Redis is healthy: `docker ps | findstr medhasya-redis` shows "Up (healthy)"
- [ ] Connection verified: `docker exec ... ping` returns PONG
- [ ] Application built: `dotnet build` succeeded
- [ ] Application started: `dotnet run ...` shows no errors
- [ ] Redis logs show connection: Look for "Redis Cache Connected"
- [ ] Cache working: API requests create Redis keys

---

## ?? ENVIRONMENT-SPECIFIC SETUP

### Development (Docker - Current Setup) ?
```json
{
  "Redis": {
    "Enabled": true,
    "ConnectionString": "localhost:6379,password=medhasya_redis_password_dev"
  }
}
```

### Production (Azure Redis - Future) 
When ready to deploy to Azure:
1. Create Azure Redis Cache resource
2. Get connection string from Azure Portal
3. Update `appsettings.Production.json`:
```json
{
  "Redis": {
    "Enabled": true,
    "ConnectionString": "your-redis.redis.cache.windows.net:6380,password=YOUR_KEY,ssl=true",
"UseSsl": true
  }
}
```
4. **NO CODE CHANGES NEEDED** - Just redeploy!

### Testing (In-Memory Fallback)
```json
{
  "Redis": {
    "Enabled": false
  }
}
```

---

## ?? DOCKER STATS

Monitor Redis resource usage:
```powershell
# View real-time stats
docker stats medhasya-redis

# View detailed info
docker inspect medhasya-redis
```

Expected stats:
- Memory: ~30-50MB (baseline)
- CPU: <1% (idle)
- Network: Minimal (depends on traffic)

---

## ?? NEXT STEPS AFTER DEPLOYMENT

1. ? **Verify Deployment** - Use commands above to confirm Redis is running
2. ? **Build Application** - Run `dotnet build`
3. ? **Start Application** - Run `dotnet run --project Medhasya.Smriti.Api`
4. ? **Test Caching** - Make API requests and check Redis keys
5. ? **Monitor Performance** - Use Redis commands to view stats
6. ? **Load Testing** - Test with concurrent requests
7. ? **Production Migration** - Deploy to Azure when ready

---

## ?? COMMON ISSUES & SOLUTIONS

| Issue | Quick Fix |
|-------|-----------|
| Docker not found | Install Docker Desktop |
| Redis won't start | Check `docker logs medhasya-redis` |
| Can't connect | Verify port 6379 is free |
| Authentication error | Check password in appsettings.json |
| Memory issues | Increase maxmemory in docker-compose |
| Port conflicts | Change port or kill process |

---

## ?? SECURITY NOTES

### Development (Current Setup)
- ? Password: `medhasya_redis_password_dev`
- ? Port: 6379 (local only)
- ? SSL: Disabled (not needed for local)
- ? Safe for development

### Production (Azure Redis)
- ? SSL/TLS: Enabled
- ? Complex password: Auto-generated by Azure
- ? Firewall: Restricted access
- ? Monitoring: Azure built-in
- ? Backups: Azure managed

---

## ?? WHAT'S DEPLOYED

**Redis Container:**
- Image: redis:7-alpine
- Port: 6379
- Volume: redis_data (persistent storage)
- Memory: 256MB max
- Persistence: AOF (Append Only File)

**Application Configuration:**
- Service: RedisQueryCacheService
- Auto-detection: Uses Redis if available
- Fallback: In-memory if Redis unavailable
- Zero breaking changes: Existing code works unchanged

---

## ?? READY TO GO!

```
Docker Desktop Running ?
    ?
Redis Container ?
    ?
Application Connected ?
    ?
Distributed Caching ?
    ?
Ready for Production ?
```

**Execute the commands above and you'll have Redis running in 3 minutes!** ??

