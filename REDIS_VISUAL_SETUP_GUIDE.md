## ?? REDIS DOCKER DEPLOYMENT - VISUAL SETUP GUIDE

**Goal**: Deploy Redis in Docker in 3 minutes  
**Status**: ? All systems ready  

---

## ?? ARCHITECTURE DIAGRAM

```
???????????????????????????????????????????????????????????????
?         Your Application           ?
?    (Medhasya.Smriti.Api on .NET 9)       ?
???????????????????????????????????????????????????????????????
           ?
   ? IQueryCacheService
  ?
???????????????????????????????????????????????????????????????
?           CachingServiceFactory          ?
?   (Auto-selects Redis or In-Memory based on config)         ?
??????????????????????????????????????????????????????????????
   ?     ?
        Redis Enabled?     No
        ? YES    ?
       ?     ?
?               ?
    ????????????????????   ???????????????????????
    ? Redis Service    ?   ? In-Memory Cache     ?
    ? (Production)     ?   ? (Testing/Fallback)  ?
    ????????????????????   ???????????????????????
             ?
      Docker Network
   ?
         ?
    ????????????????????????????????????????
    ?   Docker Container: medhasya-redis   ?
    ?   ????????????????????????????????????
?   ?  Redis 7 Alpine      ??
    ?   ?  Port: 6379                 ??
    ?   ?  Password: medhasya_r..._dev    ??
    ?   ?  Memory: 256MB       ??
    ?   ?  Persistence: AOF enabled       ??
    ?   ????????????????????????????????????
  ?  Volume: redis_data (persistent)     ?
    ????????????????????????????????????????
```

---

## ? STEP-BY-STEP DEPLOYMENT

### Step 1: Verify Docker Desktop is Running
```
Open Windows Start Menu
    ?
Search "Docker Desktop"
    ?
Click to launch (if not running)
    ?
Wait ~30 seconds for startup
    ?
? Docker is ready
```

### Step 2: Open PowerShell Terminal
```
Press: Windows Key + X
Click: Windows PowerShell (Admin) OR Terminal
```

### Step 3: Navigate to Project
```
Command:
  cd "C:\Users\Anika\source\repos\Medhasya.Smriti"

Expected:
  ? Prompt shows: C:\Users\Anika\source\repos\Medhasya.Smriti>
```

### Step 4: Deploy Redis Container
```
Command:
  docker-compose -f docker-compose.redis.yml up -d

Expected Output:
  ? Creating medhasya-redis ... done

What's happening:
  • Docker pulls Redis 7 Alpine image
• Creates container named "medhasya-redis"
  • Exposes port 6379
  • Mounts persistent volume
  • Sets up health checks
  • Starts in background mode (-d)
```

### Step 5: Verify Redis is Running
```
Command:
  docker ps | findstr medhasya-redis

Expected Output:
  ? medhasya-redis   redis:7-alpine   ...   Up (healthy)   0.0.0.0:6379->6379/tcp

Indicators:
  ? Status shows "Up"
  ? Health shows "(healthy)"
  ? Port shows 6379
```

### Step 6: Test Redis Connection
```
Command:
  docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping

Expected Output:
  ? PONG

What this means:
  ? Redis is running
  ? Password is correct
  ? Network connection works
  ? Ready to use
```

### Step 7: Build Application
```
Command:
  dotnet build

Expected Output:
  ? Build succeeded (0 errors)

What's happening:
  • Compiles all projects
  • Resolves dependencies
  • Validates Redis services are registered
```

### Step 8: Run Application
```
Command:
  dotnet run --project Medhasya.Smriti.Api

Expected Output:
  ? Application starting
  ? Port showing: https://localhost:5001 or http://localhost:5000
  ? Look for: "info: Medhasya.Smriti.Infrastructure.Caching.RedisQueryCacheService"
    "Redis Cache Connected"
```

### Step 9: Verify Cache is Working
```
In browser or PowerShell:
Command:
  Invoke-WebRequest -Uri "https://localhost:5001/api/connections" -SkipCertificateCheck

Then check Redis:
Command:
  docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev KEYS MedhasyaSmriti:*

Expected Output:
  ? Shows keys like:
     "MedhasyaSmriti:UserConnections:user123"
     "MedhasyaSmriti:Feed:user456"
```

? **SUCCESS! Redis is deployed and working!**

---

## ?? QUICK COMMAND REFERENCE

### Essential Commands
```powershell
# Start Redis
docker-compose -f docker-compose.redis.yml up -d

# Stop Redis
docker-compose -f docker-compose.redis.yml down

# Check status (must show "Up (healthy)")
docker ps | findstr medhasya-redis

# Test connection (must show "PONG")
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping

# View logs
docker logs medhasya-redis

# View live logs
docker logs -f medhasya-redis

# Enter Redis CLI
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev

# See cache keys
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev KEYS "*"

# Clear cache (careful!)
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev FLUSHDB
```

---

## ?? TROUBLESHOOTING VISUAL GUIDE

### Problem: Docker isn't found
```
Error message:
  "docker: command not found"

Visual flow:
  1. Windows Key ? Search "Docker"
  2. Open "Docker Desktop"
  3. Wait for startup (shown in taskbar)
  4. Retry command

? Docker Desktop running
```

### Problem: Container won't start
```
Error message:
  "Error response from daemon: Conflict"

Visual flow:
  docker rm medhasya-redis
  docker-compose -f docker-compose.redis.yml up -d
  docker ps | findstr medhasya-redis

? Check for "Up (healthy)"
```

### Problem: Connection refused
```
Error message:
  "Connection refused at localhost:6379"

Visual flow:
  docker ps | findstr medhasya-redis
  ? (NOT showing or not "Up"?)
  docker logs medhasya-redis
  ? (Check for errors)
  docker-compose -f docker-compose.redis.yml up -d
  ? (Restart)
  docker exec ... ping
  ? (Should show PONG)

? Connection working
```

### Problem: Port already in use
```
Error message:
  "Port 6379 already in use"

Visual flow:
  netstat -ano | findstr :6379
  ? (Shows PID using port)
  taskkill /PID <number> /F
  ? (Kill the process)
  docker-compose -f docker-compose.redis.yml up -d
  ? (Restart)

? Port now available
```

---

## ?? STATUS INDICATORS

### ? All Good (Green)
```
? Docker ps shows: "Up (healthy)"
? Redis ping returns: "PONG"
? Application shows: "Redis Cache Connected"
? KEYS command shows: "MedhasyaSmriti:*"
? Performance is: Fast and responsive
```

### ??  Warning (Yellow)
```
??  Container shows: "Up (starting)"
    ? Wait 10 seconds, recheck
??  Ping returns: Timeout
    ? Check Docker is running
??  Application shows: Fallback to in-memory
    ? Check connection string
```

### ? Error (Red)
```
? Container shows: "Exited"
    ? Check: docker logs medhasya-redis
? Ping fails: "connection refused"
    ? Check: Port 6379 is available
? Authentication fails: "NOAUTH"
    ? Check: Password in appsettings.json
```

---

## ?? PERFORMANCE MONITORING

### Check Memory Usage
```powershell
docker stats medhasya-redis

Output shows:
  CONTAINER CPU %    MEM USAGE / LIMIT
  medhasya-redis   0.1%     35 MiB / 256 MiB
  
? Using ~35MB (of 256MB allocated)
? CPU <1% (at idle)
```

### Monitor Real-Time Activity
```powershell
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev MONITOR

Shows:
  1718892934.123456 [0] "SET" "MedhasyaSmriti:Feed:123" "..."
  1718892935.234567 [0] "GET" "MedhasyaSmriti:Feed:123"
  
? Commands flowing through Redis
```

### View Statistics
```powershell
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO stats

Shows:
  total_connections_received: 42
  total_commands_processed: 1234
  instantaneous_ops_per_sec: 12
  
? Commands being processed
```

---

## ?? CONFIGURATION VISUALIZATION

### Development (Current - Docker)
```
????????????????????????????????????
?appsettings.json      ?
?           ?
?  "Redis": {          ?
?    "Enabled": true ?  ?
?    "ConnectionString":      ?
?      "localhost:6379,      ?
?       password=...dev"         ?
?    "UseSsl": false               ?
?  }         ?
????????????????????????????????????
        ?
   Docker Network
        ?
   localhost:6379
```

### Production (Future - Azure)
```
????????????????????????????????????
?  appsettings.Production.json     ?
?     ?
?  "Redis": {              ?
?    "Enabled": true ?    ?
?    "ConnectionString": ?
?      "*.redis.cache.windows.net  ?
?       :6380,password=..."        ?
?    "UseSsl": true   ?
?  }       ?
????????????????????????????????????
      ?
   Internet (SSL/TLS)
        ?
   Azure Redis Cache
```

**Note**: NO CODE CHANGES needed when switching!

---

## ?? TIMELINE

```
T+0min   ? Start Docker Desktop (if not running)
T+1min   ? docker-compose ... up -d (Redis starts)
T+2min   ? docker ps (verify Redis is healthy)
T+2.5min ? dotnet build (compile application)
T+3min   ? dotnet run (start application)
T+3.5min ? Check logs (see "Redis Cache Connected")
T+4min ? Make API call (test cache working)
T+5min   ? ? DONE! Redis fully operational
```

---

## ?? QUICK HELP

| Need | Command |
|------|---------|
| Start Redis | `docker-compose -f docker-compose.redis.yml up -d` |
| Stop Redis | `docker-compose -f docker-compose.redis.yml down` |
| Check status | `docker ps \| findstr medhasya-redis` |
| Test connection | `docker exec ... ping` |
| View logs | `docker logs medhasya-redis` |
| See cache | `docker exec ... KEYS MedhasyaSmriti:*` |
| Clear cache | `docker exec ... FLUSHDB` |
| Build app | `dotnet build` |
| Run app | `dotnet run --project Medhasya.Smriti.Api` |

---

## ?? YOU'RE ALL SET!

```
? Docker installed
? Configuration ready
? Commands documented
? Troubleshooting guide provided
? Performance monitoring configured

Execute the steps above and Redis will be running in 5 minutes!
```

**Follow the step-by-step visual guide above to deploy Redis now!** ??

