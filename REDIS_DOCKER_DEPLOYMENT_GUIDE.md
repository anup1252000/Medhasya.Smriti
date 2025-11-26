## ?? REDIS DOCKER DEPLOYMENT - COMPLETE SETUP GUIDE

**Status**: ? **READY FOR DEPLOYMENT**  
**Target**: Docker Redis for local development & Azure Redis for production  
**Time**: 5 minutes to deploy  

---

## ?? QUICK DEPLOYMENT STEPS

### Step 1: Ensure Docker Desktop is Running
```bash
# Check Docker is running
docker --version
docker ps

# If Docker isn't running, start Docker Desktop on Windows
```

### Step 2: Deploy Redis Container
```bash
# Navigate to project directory
cd C:\Users\Anika\source\repos\Medhasya.Smriti

# Deploy Redis using docker-compose
docker-compose -f docker-compose.redis.yml up -d

# Verify Redis is running
docker ps | findstr redis
```

### Step 3: Verify Redis Connection
```bash
# Test Redis connection
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping

# Expected output: PONG
```

### Step 4: Check Redis Data
```bash
# Connect to Redis CLI
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev

# Inside Redis CLI:
# Check keys: KEYS *
# See stats: INFO stats
# Exit: exit
```

### Step 5: Build and Run Application
```bash
# Build application
dotnet build

# Run application
dotnet run --project Medhasya.Smriti.Api

# Check logs for Redis connection message
```

---

## ?? DOCKER COMPOSE CONFIGURATION

The `docker-compose.redis.yml` file includes:

```yaml
version: '3.8'

services:
  redis:
    image: redis:7-alpine
    container_name: medhasya-redis
    ports:
      - "6379:6379"
    command: >
  redis-server 
    --appendonly yes
  --requirepass medhasya_redis_password_dev
      --maxmemory 256mb
      --maxmemory-policy allkeys-lru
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
    deploy:
      resources:
        limits:
     cpus: '0.5'
          memory: 256M

volumes:
redis_data:
    driver: local

networks:
  medhasya-network:
    driver: bridge
```

**Key Features:**
- ? Redis 7 Alpine (lightweight)
- ? Persistence enabled (AOF)
- ? Password protected
- ? Memory limit: 256MB
- ? Health checks
- ? Auto-restart

---

## ?? CONFIGURATION STATUS

### Current `appsettings.json` (Development)
```json
"Redis": {
  "Enabled": true,
  "ConnectionString": "localhost:6379,password=medhasya_redis_password_dev,allowAdmin=false",
  "InstanceName": "MedhasyaSmriti:",
  "UseSsl": false,
  "ConnectionTimeout": 5000,
  "SyncTimeout": 5000,
  "AbortOnConnectFail": true,
  "AllowAdmin": false,
  "ClientName": "MedhasyaSmriti",
  "DefaultDatabase": 0
}
```

? **Already configured for Docker Redis!**

---

## ?? REDIS COMMANDS REFERENCE

### Start/Stop Redis
```bash
# Start Redis
docker-compose -f docker-compose.redis.yml up -d

# Stop Redis
docker-compose -f docker-compose.redis.yml down

# Stop and remove data
docker-compose -f docker-compose.redis.yml down -v

# View logs
docker logs medhasya-redis

# Follow logs in real-time
docker logs -f medhasya-redis
```

### Connect to Redis CLI
```bash
# Open Redis CLI
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev

# Commands inside Redis CLI:
PING  # Test connection
INFO   # Server info
DBSIZE         # Number of keys
KEYS *     # All keys
KEYS MedhasyaSmriti:*  # App-specific keys
GET key_name        # Get value
FLUSHDB      # Clear database
MONITOR       # Watch commands
```

### Monitor Redis
```bash
# View real-time commands
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev MONITOR

# View memory usage
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO memory

# View client connections
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO clients

# View performance stats
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO stats
```

### Docker Management
```bash
# View running containers
docker ps

# View all containers
docker ps -a

# View container stats (CPU, memory)
docker stats medhasya-redis

# View volumes
docker volume ls

# Inspect container
docker inspect medhasya-redis

# Clean up unused resources
docker system prune
```

---

## ?? TROUBLESHOOTING

### Issue: "Cannot connect to Docker daemon"
```bash
# Solution: Start Docker Desktop
# For Windows: Open Docker Desktop application
# For Linux: sudo systemctl start docker
# For Mac: open /Applications/Docker.app
```

### Issue: "Connection refused at localhost:6379"
```bash
# Check if Redis is running
docker ps | findstr redis

# If not running, start it
docker-compose -f docker-compose.redis.yml up -d

# Check logs
docker logs medhasya-redis
```

### Issue: "Authentication failed"
```bash
# Verify password is correct
# In appsettings.json:
"ConnectionString": "localhost:6379,password=medhasya_redis_password_dev"

# Test with correct password
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping
```

### Issue: "Memory limit exceeded"
```bash
# Stop Redis
docker-compose -f docker-compose.redis.yml down

# Edit docker-compose.redis.yml
# Change: --maxmemory 256mb to --maxmemory 512mb

# Restart
docker-compose -f docker-compose.redis.yml up -d
```

### Issue: "Port 6379 already in use"
```bash
# Find process using port 6379
netstat -ano | findstr :6379

# Kill the process (replace PID with the actual PID)
taskkill /PID <PID> /F

# Or use different port in docker-compose.redis.yml
# Change ports: ["6379:6379"] to ["6380:6379"]
# And update appsettings.json: "localhost:6380"
```

---

## ? VERIFICATION CHECKLIST

- [ ] Docker Desktop is running
- [ ] Redis container is deployed: `docker ps | findstr redis`
- [ ] Redis is responding: `docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping`
- [ ] Configuration in appsettings.json is correct
- [ ] Application builds successfully: `dotnet build`
- [ ] Application starts: `dotnet run --project Medhasya.Smriti.Api`
- [ ] See Redis connection log in application
- [ ] Cache operations work: Make an API call and check Redis keys

---

## ?? SWITCHING ENVIRONMENTS

### Development (Docker Redis) ?
```json
"Redis": {
  "Enabled": true,
  "ConnectionString": "localhost:6379,password=medhasya_redis_password_dev"
}
```

### Production (Azure Redis) - When Ready
```json
// appsettings.Production.json
"Redis": {
  "Enabled": true,
  "ConnectionString": "medhasya-cache.redis.cache.windows.net:6380,password=YOUR_AZURE_KEY,ssl=true",
  "UseSsl": true
}
```

### Testing (In-Memory)
```json
// appsettings.Testing.json
"Redis": {
  "Enabled": false
}
```

---

## ?? MONITORING REDIS

### Check Redis Status
```bash
# Real-time stats
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO

# Memory usage
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO memory

# Cache hit/miss
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO stats

# Connected clients
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev INFO clients
```

### Check Application Logs
When application starts, look for:
```
info: Medhasya.Smriti.Infrastructure.Caching.RedisQueryCacheService[0]
      Redis Cache Connected - Instance: MedhasyaSmriti:, Type: Docker Redis
```

---

## ?? NEXT STEPS

1. ? **Deploy Redis**: Run `docker-compose -f docker-compose.redis.yml up -d`
2. ? **Verify Connection**: Test with `docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping`
3. ? **Build Application**: Run `dotnet build`
4. ? **Run Application**: Run `dotnet run --project Medhasya.Smriti.Api`
5. ? **Test Caching**: Make API calls and verify Redis keys are created
6. ? **Monitor**: Check Redis stats with provided commands
7. ? **Future**: Migrate to Azure Redis (no code changes needed)

---

## ?? SUPPORT

| Issue | Solution |
|-------|----------|
| Docker not running | Start Docker Desktop |
| Redis won't start | Check `docker logs medhasya-redis` |
| Connection refused | Verify port 6379 is free |
| Wrong password | Check `appsettings.json` configuration |
| Memory exceeded | Increase maxmemory in docker-compose |
| Port conflicts | Change port in docker-compose.redis.yml |

---

## ?? SUMMARY

? **Redis Docker Deployment Ready**

- Docker Compose file: `docker-compose.redis.yml`
- Configuration: `appsettings.json` (already configured)
- Commands: Complete reference provided above
- Troubleshooting: Solutions for common issues

**Start Redis now**: `docker-compose -f docker-compose.redis.yml up -d`

