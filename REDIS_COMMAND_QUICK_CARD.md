## ?? REDIS DOCKER - COMMAND QUICK CARD

**Copy & Paste Ready** | **For PowerShell** | **Windows Machine**

---

## ? DEPLOYMENT (3 Minutes)

```powershell
# 1. Go to project
cd "C:\Users\Anika\source\repos\Medhasya.Smriti"

# 2. Start Redis
docker-compose -f docker-compose.redis.yml up -d

# 3. Test connection (expect: PONG)
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping

# 4. Build app
dotnet build

# 5. Run app
dotnet run --project Medhasya.Smriti.Api
```

---

## ?? VERIFICATION

```powershell
# Check if Redis is running and healthy
docker ps | findstr medhasya-redis

# Should show: "Up (healthy)"
```

---

## ?? STOP/START

```powershell
# Start Redis
docker-compose -f docker-compose.redis.yml up -d

# Stop Redis
docker-compose -f docker-compose.redis.yml down

# Stop and clean up data
docker-compose -f docker-compose.redis.yml down -v
```

---

## ?? MONITORING

```powershell
# View logs
docker logs medhasya-redis

# Follow logs live
docker logs -f medhasya-redis

# Real-time stats (CPU, Memory)
docker stats medhasya-redis

# See cache keys
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev KEYS "*"

# App keys only
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev KEYS "MedhasyaSmriti:*"

# Clear cache (CAREFUL!)
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev FLUSHDB
```

---

## ?? STATS

```powershell
# Server info
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO server

# Memory stats
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO memory

# Client connections
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO clients

# Performance stats
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO stats

# Watch commands in real-time
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev MONITOR
```

---

## ?? TROUBLESHOOTING

```powershell
# Is Redis container running?
docker ps | findstr medhasya-redis

# View error logs
docker logs medhasya-redis

# Restart Redis
docker-compose -f docker-compose.redis.yml restart

# Remove and recreate
docker-compose -f docker-compose.redis.yml down
docker-compose -f docker-compose.redis.yml up -d

# Check if port 6379 is free
netstat -ano | findstr :6379

# Kill process using port (replace 12345 with actual PID)
taskkill /PID 12345 /F
```

---

## ?? REDIS CLI (Interactive)

```powershell
# Enter Redis CLI
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev

# Inside CLI, try:
PING            # Test connection
INFO          # Server info
KEYS *    # All keys
KEYS MedhasyaSmriti:*      # App keys only
GET key_name                  # Get value
SET key_name "value"         # Set value
DBSIZE       # Number of keys
FLUSHDB     # Clear database
SAVE          # Manual save
SHUTDOWN  # Stop Redis gracefully
```

---

## ?? DOCKER INFO

```powershell
# Docker version
docker --version

# List all containers
docker ps -a

# List images
docker images | findstr redis

# Inspect container
docker inspect medhasya-redis

# Volume info
docker volume ls | findstr redis
```

---

## ?? QUICK REFERENCE

| Action | Command |
|--------|---------|
| **Start** | `docker-compose -f docker-compose.redis.yml up -d` |
| **Stop** | `docker-compose -f docker-compose.redis.yml down` |
| **Status** | `docker ps \| findstr medhasya-redis` |
| **Test** | `docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping` |
| **Logs** | `docker logs medhasya-redis` |
| **Live Logs** | `docker logs -f medhasya-redis` |
| **Stats** | `docker stats medhasya-redis` |
| **Keys** | `docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev KEYS "*"` |
| **Clean** | `docker-compose -f docker-compose.redis.yml down -v` |

---

## ? SUCCESS INDICATORS

? `docker ps` shows "Up (healthy)"  
? `ping` returns "PONG"  
? App logs show "Redis Cache Connected"  
? `KEYS` shows MedhasyaSmriti:* entries  

---

## ?? KEY INFO

- **Port**: 6379
- **Password**: medhasya_redis_password_dev
- **Container Name**: medhasya-redis
- **Image**: redis:7-alpine
- **Memory**: 256MB
- **Volume**: redis_data (persistent)
- **Network**: medhasya-network

---

## ?? MOST USED COMMANDS

```powershell
# Deploy (copy entire block and paste)
cd "C:\Users\Anika\source\repos\Medhasya.Smriti"
docker-compose -f docker-compose.redis.yml up -d
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping

# Check status
docker ps | findstr medhasya-redis

# View logs
docker logs -f medhasya-redis

# Stop
docker-compose -f docker-compose.redis.yml down
```

---

## ?? PRO TIPS

1. **Always use `-d` flag** for background mode: `up -d`
2. **Check logs first** when troubleshooting: `docker logs medhasya-redis`
3. **Use `docker stats`** to monitor resource usage
4. **Backup before cleanup**: `docker volume ls` shows volumes
5. **Test connection early**: `ping` immediately after start

---

## ?? FOR MORE DETAILS

- Quick Start: `REDIS_EXECUTE_NOW.md`
- Visual Guide: `REDIS_VISUAL_SETUP_GUIDE.md`
- Full Reference: `REDIS_DOCKER_DEPLOYMENT_GUIDE.md`
- Master Index: `REDIS_DEPLOYMENT_MASTER_INDEX.md`

---

**Save this card for quick reference!** ??

