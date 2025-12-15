# API Usage Examples

Complete guide with curl examples for all endpoints.

## Table of Contents
- [Authentication](#authentication)
- [Screenings](#screenings)
- [Tickets](#tickets)
- [Negative Scenarios](#negative-scenarios)

---

## Authentication

### Register New User

```bash
curl -X POST https://localhost:7001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "username": "john",
    "email": "john@example.com",
    "password": "John@123!",
    "fullName": "John Doe"
  }'
```

**Response (200 OK):**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer",
  "expiresInSeconds": 3600,
  "refreshToken": "P26lqtGFKvIBeuMwkUp6v7Nyo6Xp93BD..."
}
```

### Login - User

```bash
curl -X POST https://localhost:7001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "alice",
    "password": "P@ssw0rd!"
  }'
```

### Login - Admin

```bash
curl -X POST https://localhost:7001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "admin",
    "password": "Admin@123!"
  }'
```

### Refresh Token

```bash
curl -X POST https://localhost:7001/api/auth/refresh \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "YOUR_REFRESH_TOKEN"
  }'
```

---

## Screenings

### Get All Screenings (Public - No Auth Required)

```bash
curl -X GET https://localhost:7001/api/screenings
```

**Response:**
```json
[
  {
    "id": 1,
    "movieId": 1,
    "movieTitle": "Interstellar",
    "hallId": 1,
    "hallName": "Hall 1",
    "showTime": "2025-12-20T20:00:00Z",
    "price": 15.00,
    "createdAt": "2025-12-14T10:00:00Z"
  }
]
```

### Get Screening by ID

```bash
curl -X GET https://localhost:7001/api/screenings/1
```

### Create Screening (Admin Only)

```bash
# First, login as admin and save the token
TOKEN="YOUR_ADMIN_ACCESS_TOKEN"

curl -X POST https://localhost:7001/api/screenings \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "movieTitle": "Interstellar",
    "startsAt": "2025-12-25T20:00:00Z",
    "hall": "Hall 1"
  }'
```

**Response (201 Created):**
```json
{
  "id": 5,
  "movieId": 1,
  "movieTitle": "Interstellar",
  "hallId": 1,
  "hallName": "Hall 1",
  "showTime": "2025-12-25T20:00:00Z",
  "price": 10.00,
  "createdAt": "2025-12-14T15:30:00Z"
}
```

---

## Tickets

### Reserve Ticket (Authenticated User)

```bash
# First, login and save the token
TOKEN="YOUR_USER_ACCESS_TOKEN"

curl -X POST https://localhost:7001/api/tickets/reserve \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "screeningId": 1,
    "seatNumber": "E12"
  }'
```

**Response (200 OK):**
```json
{
  "reservationId": "c93a1d9c-3e9c-4c5b-8a59-57f0f7f9c5a2",
  "status": "Reserved"
}
```

### Get My Reservations

```bash
curl -X GET https://localhost:7001/api/tickets/my-reservations \
  -H "Authorization: Bearer $TOKEN"
```

**Response:**
```json
[
  {
    "id": 1,
    "showId": 1,
    "movieTitle": "Interstellar",
    "showTime": "2025-12-20T20:00:00Z",
    "seatNumber": "E12",
    "status": "Reserved",
    "reservedAt": "2025-12-14T15:45:00Z"
  }
]
```

---

## Negative Scenarios

### 1. Access Protected Endpoint Without Token → 401

```bash
curl -X POST https://localhost:7001/api/tickets/reserve \
  -H "Content-Type: application/json" \
  -d '{
    "screeningId": 1,
    "seatNumber": "A1"
  }'
```

**Response (401 Unauthorized):**
```json
{
  "message": "Authentication failed"
}
```

### 2. User Tries to Create Screening → 403

```bash
# Login as regular user
TOKEN="USER_ACCESS_TOKEN"

curl -X POST https://localhost:7001/api/screenings \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "movieTitle": "The Matrix",
    "startsAt": "2025-12-26T19:00:00Z",
    "hall": "Hall 2"
  }'
```

**Response (403 Forbidden):**
```json
{
  "message": "Forbidden"
}
```

### 3. Invalid Token → 401

```bash
curl -X POST https://localhost:7001/api/tickets/reserve \
  -H "Authorization: Bearer invalid.token.here" \
  -H "Content-Type: application/json" \
  -d '{
    "screeningId": 1,
    "seatNumber": "B5"
  }'
```

**Response (401 Unauthorized):**
```json
{
  "message": "Authentication failed"
}
```

### 4. Login with Wrong Password → 401

```bash
curl -X POST https://localhost:7001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "alice",
    "password": "WrongPassword!"
  }'
```

**Response (401 Unauthorized):**
```json
{
  "message": "Invalid username or password"
}
```

---

## JWT Token Inspection

### Decode JWT (using jwt.io or jwt-cli)

```bash
# Install jwt-cli
cargo install jwt-cli

# Decode token
jwt decode YOUR_ACCESS_TOKEN
```

**Example Decoded Token:**
```json
{
  "sub": "3",
  "role": "User",
  "scope": "tickets:reserve",
  "iat": 1765670400,
  "exp": 1765674000,
  "jti": "a7b2c3d4-e5f6-4g7h-8i9j-0k1l2m3n4o5p",
  "nbf": 1765670400,
  "iss": "cinema-auth",
  "aud": "cinema-api"
}
```

---

## Health Check

```bash
curl -X GET https://localhost:7001/health
```

**Response:**
```json
{
  "status": "Healthy",
  "checks": {
    "database": "Healthy"
  }
}
```

---

## PowerShell Examples

### Login and Save Token

```powershell
$response = Invoke-RestMethod -Uri "https://localhost:7001/api/auth/login" `
  -Method POST `
  -ContentType "application/json" `
  -Body '{"username":"alice","password":"P@ssw0rd!"}'

$token = $response.accessToken
Write-Host "Token: $token"
```

### Reserve Ticket with Token

```powershell
$headers = @{
    "Authorization" = "Bearer $token"
    "Content-Type" = "application/json"
}

$body = @{
    screeningId = 1
    seatNumber = "E12"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7001/api/tickets/reserve" `
  -Method POST `
  -Headers $headers `
  -Body $body
```

---

## Testing Workflow

### Complete Test Scenario

```bash
# 1. Login as Admin
ADMIN_TOKEN=$(curl -s -X POST https://localhost:7001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Admin@123!"}' \
  | jq -r '.accessToken')

# 2. Create Screening
curl -X POST https://localhost:7001/api/screenings \
  -H "Authorization: Bearer $ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "movieTitle": "Inception",
    "startsAt": "2025-12-28T21:00:00Z",
    "hall": "Hall 3"
  }'

# 3. Login as User
USER_TOKEN=$(curl -s -X POST https://localhost:7001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"alice","password":"P@ssw0rd!"}' \
  | jq -r '.accessToken')

# 4. Reserve Ticket
curl -X POST https://localhost:7001/api/tickets/reserve \
  -H "Authorization: Bearer $USER_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "screeningId": 1,
    "seatNumber": "F15"
  }'

# 5. Get My Reservations
curl -X GET https://localhost:7001/api/tickets/my-reservations \
  -H "Authorization: Bearer $USER_TOKEN"
```

---

## Notes

- **HTTPS**: The API uses HTTPS by default. For development, you may need to trust the self-signed certificate.
- **Token Expiry**: Access tokens expire in 60 minutes. Use the refresh token endpoint to get a new one.
- **Rate Limiting**: The API has rate limiting enabled (60 requests per minute).
