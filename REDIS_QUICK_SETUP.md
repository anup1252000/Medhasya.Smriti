## ?? REDIS MIGRATION - QUICK START GUIDE

**Objective**: Migrate from in-memory to Redis caching  
**Time**: 5 minutes to get started  
**Status**: ? Ready to use  

---

## ? 5-MINUTE SETUP

### Step 1: Start Redis (Docker)
```bash
cd C:\Users\Anika\source\repos\Medhasya.Smriti
docker-compose -f docker-compose.redis.yml up -d
```

### Step 2: Verify Connection
```bash
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev ping
# Expected: PONG
```

### Step 3: Build Application
```bash
dotnet build
```

### Step 4: Run Application
```bash
dotnet run --project Medhasya.Smriti.Api
```

### Step 5: Test Cache
```bash
# Make an API request
curl -X GET https://localhost:5001/api/connections

# Check Redis cache
docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev
> KEYS MedhasyaSmriti:*
# Should see cached keys!
```

---

## ?? WHAT'S BEEN DONE

? Redis configuration created  
? Redis query cache service implemented  
? Docker Compose file created  
? Dependency injection updated  
? Configuration files updated  
? **ZERO CODE CHANGES required in application!**  

---

## ?? CONFIGURATION

### Development (Docker - Already Set)
```json
"Redis": {
  "Enabled": true,
  "ConnectionString": "localhost:6379,password=medhasya_redis_password_dev"
}
```

### Production (Azure Redis - When Ready)
```json
"Redis": {
  "Enabled": true,
  "ConnectionString": "your-redis.redis.cache.windows.net:6380,password=YOUR_KEY,ssl=true"
}
```

### Testing (In-Memory - If Needed)
```json
"Redis": {
  "Enabled": false
}
```

---

## ?? HELPFUL COMMANDS

| Task | Command |
|------|---------|
| Start Redis | `docker-compose -f docker-compose.redis.yml up -d` |
| Stop Redis | `docker-compose -f docker-compose.redis.yml down` |
| Check Status | `docker ps` |
| View Logs | `docker logs medhasya-redis` |
| Connect CLI | `docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev` |
| See Cache Keys | `docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev KEYS MedhasyaSmriti:*` |
| Clear Cache | `docker exec -it medhasya-redis redis-cli -a medhasya_redis_password_dev FLUSHDB` |

---

## ? VERIFY IT'S WORKING

Look for this log message when application starts:
```
info: Medhasya.Smriti.Infrastructure.Caching.RedisQueryCacheService[0]
      Redis Cache Connected - Instance: MedhasyaSmriti:, Type: Docker Redis
```

If you see this ? **Redis is working!** ?

---

## ?? QUICK TROUBLESHOOTING

**Problem**: Redis not starting  
**Solution**: `docker system prune` then retry

**Problem**: Connection refused  
**Solution**: Check `docker ps` to see if Redis container is running

**Problem**: Authentication failed  
**Solution**: Verify password in appsettings.json matches docker-compose

**Problem**: Application using in-memory cache  
**Solution**: Check that "Redis": { "Enabled": true } in appsettings.json

---

## ?? FOR MORE DETAILS

See: `REDIS_MIGRATION_COMPLETE.md`

---

## ?? YOU'RE DONE!

Your application now uses Redis for distributed caching!

**Development**: Docker Redis ?  
**Production**: Azure Redis (when ready) ?  
**Testing**: In-memory fallback ?  

