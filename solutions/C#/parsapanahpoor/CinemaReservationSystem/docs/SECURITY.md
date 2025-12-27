# Security Best Practices Implementation

This document details all security measures implemented in the Cinema Reservation System.

## 🔐 Authentication & Authorization

### 1. JWT Token Security

#### Token Generation
- **Algorithm**: HS256 (HMAC-SHA256)
- **Secret Key**: 256+ bits (validated at startup)
- **Claims**: sub, role, scope, iat, exp, iss, aud, jti
- **Expiration**: 60 minutes (configurable)

#### Token Validation
```csharp
ValidateIssuerSigningKey = true,      // ✅ Signature verification
ValidateIssuer = true,                // ✅ Issuer validation
ValidateAudience = true,              // ✅ Audience validation
ValidateLifetime = true,              // ✅ Expiration check
ClockSkew = TimeSpan.Zero             // ✅ No tolerance for expired tokens
```

### 2. Password Security

#### BCrypt Hashing
- **Algorithm**: BCrypt with salt
- **Work Factor**: 11 (2048 iterations)
- **Never Store Plaintext**: All passwords hashed before storage

```csharp
public string HashPassword(string password)
{
    return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);
}
```

### 3. Refresh Token Security

#### Token Rotation
- Each refresh generates new access token AND new refresh token
- Old refresh token is revoked immediately
- Prevents token replay attacks

#### Storage
- Refresh tokens stored in database with:
  - UserId
  - Token hash
  - Expiration date
  - IsRevoked flag
  - CreatedAt timestamp

---

## 🛡️ Authorization

### Role-Based Access Control (RBAC)

**Roles:**
- `User`: Can reserve tickets
- `Admin`: Can reserve tickets + manage screenings

**Implementation:**
```csharp
[Authorize(Policy = "AdminOnly")]
public async Task<IActionResult> CreateScreening()
```

### Scope-Based Access Control

**Scopes:**
- `tickets:reserve`: Required to reserve tickets
- `screenings:write`: Required to create screenings

**Implementation:**
```csharp
policy.RequireAssertion(context =>
{
    var scopeClaim = context.User.FindFirst("scope")?.Value;
    return scopeClaim?.Split(' ').Contains("screenings:write") == true;
});
```

---

## 🚫 Rate Limiting

### IP-Based Rate Limiting

**Configuration:**
```json
{
  "IpRateLimiting": {
    "GeneralRules": [
      {
        "Endpoint": "*",
        "Period": "1m",
        "Limit": 60
      },
      {
        "Endpoint": "*:/api/auth/*",
        "Period": "1m",
        "Limit": 5
      }
    ]
  }
}
```

**Protection Against:**
- Brute force attacks on login
- API abuse
- DDoS attacks

---

## 🔒 Input Validation

### FluentValidation

**Example - Login Request:**
```csharp
public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(50);
            
        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8);
    }
}
```

**Benefits:**
- Prevents SQL injection
- Prevents XSS attacks
- Ensures data integrity

---

## 🚨 Error Handling

### Consistent Error Responses

**Principle:** Never leak sensitive information

**Bad Example (Leaks Info):**
```json
{
  "message": "User 'john@example.com' not found"
}
```

**Good Example (Our Implementation):**
```json
{
  "message": "Invalid username or password"
}
```

### Exception Handling Middleware

```csharp
catch (UnauthorizedException ex)
{
    code = HttpStatusCode.Unauthorized;
    message = "Authentication failed";  // ← Generic message
}
```

**Never expose:**
- Stack traces
- Database connection strings
- Internal paths
- User existence

---

## 🌐 CORS Configuration

### Secure CORS Policy

```csharp
options.AddPolicy("AllowAll", policy =>
{
    policy.AllowAnyOrigin()          // ⚠️ For development only
          .AllowAnyMethod()
          .AllowAnyHeader();
});
```

**Production Recommendation:**
```csharp
options.AddPolicy("Production", policy =>
{
    policy.WithOrigins("https://yourdomain.com")
          .WithMethods("GET", "POST", "PUT", "DELETE")
          .WithHeaders("Content-Type", "Authorization")
          .AllowCredentials();
});
```

---

## 📝 Audit Logging

### Structured Logging with Serilog

**What We Log:**
- Authentication attempts (success/failure)
- Authorization failures
- Admin actions (screening creation)
- API requests/responses

**What We DON'T Log:**
- Passwords (even hashed)
- JWT tokens
- Sensitive user data

**Example:**
```csharp
_logger.LogInformation("User {UserId} logged in successfully", userId);
_logger.LogWarning("Failed login attempt for username: {Username}", request.Username);
```

---

## 🔍 Security Headers

### Recommended Headers (not implemented yet, but easy to add)

```csharp
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Add("Referrer-Policy", "no-referrer");
    await next();
});
```

---

## ✅ Security Checklist

### Implemented ✅

- [x] JWT signature validation
- [x] Token expiration check
- [x] Issuer/Audience validation
- [x] BCrypt password hashing (never plaintext)
- [x] Refresh token rotation
- [x] Rate limiting (IP-based, endpoint-specific)
- [x] Role-based authorization
- [x] Scope-based authorization
- [x] Input validation (FluentValidation)
- [x] Consistent error responses
- [x] No sensitive data in JWT
- [x] Audit logging
- [x] CORS configuration
- [x] Exception handling middleware
- [x] Health checks
- [x] Secret key validation (min 256 bits)

### Future Enhancements 🔮

- [ ] Security headers (X-Content-Type-Options, etc.)
- [ ] Account lockout after N failed attempts
- [ ] Two-factor authentication (2FA)
- [ ] IP whitelisting for admin endpoints
- [ ] API versioning
- [ ] Request/Response encryption at rest
- [ ] Certificate pinning
- [ ] Content Security Policy (CSP)

---

## 🧪 Security Testing

### Tests Implemented

1. **Authentication Tests**
   - Valid credentials → 200
   - Invalid credentials → 401
   - Expired token → 401
   - Invalid signature → 401

2. **Authorization Tests**
   - User on admin endpoint → 403
   - Missing scope → 403
   - Valid admin token → 201

3. **Input Validation Tests**
   - Invalid email format → 400
   - Short password → 400
   - Missing required fields → 400

### Manual Security Testing

```bash
# 1. Test with expired token
curl -X POST https://localhost:7001/api/tickets/reserve \
  -H "Authorization: Bearer EXPIRED_TOKEN" \
  -d '{"screeningId":1,"seatNumber":"A1"}'

# Expected: 401 Unauthorized

# 2. Test with invalid signature
curl -X POST https://localhost:7001/api/screenings \
  -H "Authorization: Bearer TAMPERED_TOKEN" \
  -d '{"movieTitle":"Test","startsAt":"2025-12-20T20:00:00Z","hall":"Hall 1"}'

# Expected: 401 Unauthorized

# 3. Test rate limiting
for i in {1..10}; do
  curl -X POST https://localhost:7001/api/auth/login \
    -d '{"username":"test","password":"test"}'
done

# Expected: 429 Too Many Requests (after 5 attempts)
```

---

## 📚 Security Resources

### Standards Followed
- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
- [OAuth 2.0 RFC 6749](https://tools.ietf.org/html/rfc6749)
- [JWT Best Practices RFC 8725](https://tools.ietf.org/html/rfc8725)
- [NIST Password Guidelines](https://pages.nist.gov/800-63-3/)

### Tools for Security Testing
- **OWASP ZAP**: Web application security scanner
- **Burp Suite**: Security testing platform
- **Postman**: API testing with security scenarios
- **jwt.io**: JWT debugger and validator

---

## 🎓 Security by Design

### Defense in Depth

Our security is layered:

```
┌─────────────────────────────────────────┐
│ 1. Rate Limiting (Prevent Brute Force)  │
├─────────────────────────────────────────┤
│ 2. Input Validation (SQL Injection)     │
├─────────────────────────────────────────┤
│ 3. JWT Validation (Authentication)      │
├─────────────────────────────────────────┤
│ 4. Authorization (Role + Scope)         │
├─────────────────────────────────────────┤
│ 5. BCrypt (Password Security)           │
├─────────────────────────────────────────┤
│ 6. Exception Handling (Info Leakage)    │
└─────────────────────────────────────────┘
```

**Principle:** If one layer fails, others provide protection.

---

## 🚀 Production Deployment Security

### Environment Variables

**Never commit to source control:**
- JWT Secret Key
- Database connection strings
- API keys
- Certificates

**Use:**
- Azure Key Vault
- AWS Secrets Manager
- Environment Variables
- .NET User Secrets (development only)

### HTTPS Only

```csharp
app.UseHttpsRedirection();  // ✅ Enforce HTTPS
```

### Database Security

```csharp
options.UseSqlServer(connectionString, sqlOptions =>
{
    sqlOptions.EnableRetryOnFailure(
        maxRetryCount: 3,
        maxRetryDelay: TimeSpan.FromSeconds(5),
        errorNumbersToAdd: null);
});
```

---

## 📞 Security Contact

If you discover a security vulnerability, please email: security@example.com

**Do NOT open a public issue for security vulnerabilities.**
