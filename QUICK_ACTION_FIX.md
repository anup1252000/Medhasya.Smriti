# ? QUICK FIX - DO THIS NOW

**Status**: Code Fixed ?  
**Action**: Apply fix ? Restart ? Test  
**Time**: 1 minute  

---

## ?? APPLY THE FIX

### Option 1: Hot Reload (5 sec) ? FASTEST

```
Visual Studio Menu:
  Debug ? Hot Reload

Or Press: Ctrl+Alt+F10
```

### Option 2: Restart App (30 sec)

```bash
# Terminal
Ctrl+C

dotnet run --project Medhasya.Smriti.Api
```

---

## ?? TEST IMMEDIATELY

1. Go to: `https://localhost:5001/swagger`
2. Click: "Authorize" button
3. You should see: OAuth2 dialog (NOT error page!)
4. Click: "Authorize"
5. Should redirect to: B2C login page
6. Sign in with: B2C credentials
7. Return to: Swagger (now authenticated!)

---

## ? SUCCESS

When working:
- ? No "resource not found" error
- ? B2C login page loads
- ? Can sign in
- ? Returns to Swagger

---

## ?? WHAT WAS FIXED

The OAuth2 endpoint URL was wrong:

```
? Before: .../{domain}/oauth2/v2.0/authorize?p=policy
? After:  .../oauth2/v2.0/authorize (with policy as param)
```

---

**Go test it! ??**

