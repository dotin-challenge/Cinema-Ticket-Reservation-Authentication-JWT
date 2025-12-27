# 🎬 Cinema Ticket Reservation API

## Base URL
```
/api
```

---

## 🔐 Authentication
This API uses **JWT Bearer Authentication**.

After successful login, include the token in all protected requests:
```
Authorization: Bearer <JWT_TOKEN>
```

---

# 1️⃣ Auth Controller
**Base Route:** `/api/auth`

---

## 1.1 Login
**POST** `/api/auth/login`  
**Access:** Public

### Description
Authenticate a user and receive a JWT token.

### Request Body
```json
{
  "username": "string",
  "password": "string"
}
```

### Success Response — `200 OK`
```json
{
  "accessToken": "jwt_token",
  "expiresAt": "2025-01-01T12:00:00Z",
  "role": "User | Admin"
}
```

### Error Responses
- `401 Unauthorized` → Invalid credentials
- `500 Internal Server Error`

---

## 1.2 Register
**POST** `/api/auth/register`  
**Access:** Public

### Description
Register a new user account.

### Request Body
```json
{
  "username": "string",
  "email": "string",
  "password": "string",
  "role": "User | Admin (optional)"
}
```

### Success Response — `200 OK`

### Error Responses
- `409 Conflict` → User already exists
- `403 Forbidden` → Unauthorized role assignment
- `500 Internal Server Error`

---

## 1.3 Get Current User
**GET** `/api/auth/me`  
**Access:** Authenticated Users

### Description
Retrieve information about the currently authenticated user.

### Headers
```
Authorization: Bearer <JWT_TOKEN>
```

### Success Response — `200 OK`
```json
{
  "id": "guid",
  "username": "string",
  "email": "string",
  "role": "User | Admin",
  "createdAt": "2025-01-01T10:00:00Z"
}
```

### Error Responses
- `401 Unauthorized`
- `404 Not Found`

---

# 2️⃣ Tickets Controller
**Base Route:** `/api/tickets`  
**Authorization:** Required

---

## 2.1 Reserve Ticket
**POST** `/api/tickets/reserve`  
**Access:** Authenticated Users (**UserPolicy**)

### Description
Reserve a seat for a specific screening.

### Headers
```
Authorization: Bearer <JWT_TOKEN>
```

### Request Body
```json
{
  "screeningId": "guid",
  "seatNumber": 12
}
```

### Success Response — `200 OK`
```json
{
  "reservationId": "guid",
  "status": "Reserved",
  "reservedAt": "2025-01-01T11:00:00Z"
}
```

### Error Responses
- `400 Bad Request` → Screening not found / already started
- `409 Conflict` → Seat already reserved
- `401 Unauthorized`
- `500 Internal Server Error`

---

## 2.2 Get My Reservations
**GET** `/api/tickets/my-reservations`  
**Access:** Authenticated Users

### Description
Retrieve all reservations for the current user.

### Headers
```
Authorization: Bearer <JWT_TOKEN>
```

### Success Response — `200 OK`
```json
[
  {
    "id": "guid",
    "movieTitle": "Inception",
    "hall": "Hall 1",
    "startsAt": "2025-01-01T18:00:00Z",
    "seatNumber": 12,
    "status": "Reserved",
    "reservedAt": "2025-01-01T11:00:00Z"
  }
]
```

### Error Responses
- `401 Unauthorized`

---

# 3️⃣ Screenings Controller
**Base Route:** `/api/screenings`

---

## 3.1 Get Screenings
**GET** `/api/screenings`  
**Access:** Public

### Query Parameters (optional)
- `fromDate` — DateTime (UTC)

### Success Response — `200 OK`
```json
[
  {
    "id": "guid",
    "movieTitle": "Interstellar",
    "hall": "Hall 2",
    "startsAt": "2025-01-02T20:00:00Z",
    "totalSeats": 100,
    "availableSeats": 80,
    "createdAt": "2024-12-30T09:00:00Z"
  }
]
```

---

## 3.2 Add Screening
**POST** `/api/screenings`  
**Access:** Admin Only (**AdminPolicy**)

### Headers
```
Authorization: Bearer <JWT_TOKEN>
```

### Request Body
```json
{
  "movieTitle": "string",
  "hall": "string",
  "startsAt": "2025-01-02T20:00:00Z",
  "totalSeats": 100
}
```

### Success Response — `201 Created`

### Error Responses
- `400 Bad Request` → Invalid start time
- `409 Conflict` → Hall already booked
- `401 Unauthorized`
- `403 Forbidden`
- `500 Internal Server Error`

---

## 🧪 Test Seed Data

The following data is automatically seeded into the database for testing purposes when the application starts and the database is empty.

---

### 👤 Test Users

#### Regular User
```
Username : amin
Email    : amin@example.com
Password : Am!n123
Role     : User
```

#### Admin User
```
Username : admin
Email    : admin@example.com
Password : Adm!n123
Role     : Admin
```

> 💡 Passwords are hashed using **BCrypt** and stored securely in the database.

---

### 🎥 Test Screenings

| Movie Title   | Hall   | Starts At (UTC)        | Total Seats | Created By |
|--------------|--------|------------------------|-------------|------------|
| Interstellar | Hall 1 | Now + 1 day + 20 hours | 100         | admin      |
| The Matrix   | Hall 2 | Now + 2 days + 18 hrs  | 80          | admin      |
| Inception    | Hall 1 | Now + 3 days + 21 hrs  | 100         | admin      |

---

### 🧭 Usage Flow (Recommended)
1. Login using **admin** account
2. Call `POST /api/screenings` to add new screenings
3. Login using **amin** account
4. Browse screenings using `GET /api/screenings`
5. Reserve a seat using `POST /api/tickets/reserve`
6. View reservations via `GET /api/tickets/my-reservations`

---

## 📝 Notes
- All `DateTime` values are handled in **UTC**
- Seed data is inserted only if no users or screenings exist
- JWT token must include:
  - `NameIdentifier` (UserId)
  - `Role`
  - Required scopes / claims
- Role-based access is enforced using policies:
  - **UserPolicy**
  - **AdminPolicy**

