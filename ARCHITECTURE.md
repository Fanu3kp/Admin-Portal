# Architecture & Logic Flow Diagrams

## System Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                        Angular 17 Frontend                      │
│                    (Any HTTP Client)                            │
└────────────────────────────┬────────────────────────────────────┘
                             │
                    HTTP Requests (REST API)
                    WebSocket (SignalR)
                             │
┌────────────────────────────▼────────────────────────────────────┐
│                     AdminPortal.API (.NET 10)                  │
│  ┌──────────────────────────────────────────────────────────┐ │
│  │                    Controllers                            │ │
│  │  • AuthController (JWT login)                           │ │
│  │  • CustomersController (CRUD operations)                │ │
│  │  • ReportsController (PDF generation)                   │ │
│  └──────────────────────────────────────────────────────────┘ │
│  ┌──────────────────────────────────────────────────────────┐ │
│  │                    SignalR Hubs                          │ │
│  │  • NotificationHub (Real-time broadcasts)               │ │
│  └──────────────────────────────────────────────────────────┘ │
│  ┌──────────────────────────────────────────────────────────┐ │
│  │                   Middleware & Services                  │ │
│  │  • JWT Authentication                                    │ │
│  │  • CORS Configuration                                    │ │
│  │  • Dependency Injection                                  │ │
│  │  • AutoMapper (DTO ↔ Entity)                            │ │
│  │  • QuestPDF (Report Generation)                         │ │
│  └──────────────────────────────────────────────────────────┘ │
└────────────────┬───────────────────────────────────┬───────────┘
                 │                                   │
         EF Core Queries                    SignalR Connections
                 │                                   │
┌────────────────▼──────────────────────┐  ┌────────▼────────────┐
│  AdminPortal.Infrastructure (Data)    │  │  Connected Clients  │
│  ┌─────────────────────────────────┐  │  │                    │
│  │    AppDbContext (EF Core)       │  │  │  Real-time         │
│  │  • DbSet<User>                  │  │  │  Notifications     │
│  │  • DbSet<Customer>              │  │  │                    │
│  │  • DbSet<YourFutureEntities>    │  │  └────────────────────┘
│  └─────────────────────────────────┘  │
│                                        │
│  SQL Server Provider                   │
└────────────────┬──────────────────────┘
                 │
                 │ SQL Queries
                 │
┌────────────────▼──────────────────────┐
│          SQL Server Database           │
│  ┌─────────────────────────────────┐  │
│  │  AdminPortalDb                  │  │
│  │  • dbo.Users                    │  │
│  │  • dbo.Customers               │  │
│  │  • __EFMigrationsHistory        │  │
│  └─────────────────────────────────┘  │
└────────────────────────────────────────┘

┌────────────────────────────────────────┐
│    AdminPortal.Core (Business Logic)   │
│  ┌─────────────────────────────────┐  │
│  │         Entities                │  │
│  │  • User (Id, Email, Password)   │  │
│  │  • Customer (Id, Name, Email)   │  │
│  └─────────────────────────────────┘  │
│                                        │
│  (Pure business models, no EF refs)   │
└────────────────────────────────────────┘
```

---

## Request-Response Flow: Login

```
┌─────────────────────────────────────────────────────────────────────────┐
│ 1. CLIENT SENDS LOGIN REQUEST                                           │
│ ┌─────────────────────────────────────────────────────────────────────┐ │
│ │ POST /api/auth/login                                                │ │
│ │ Content-Type: application/json                                      │ │
│ │                                                                     │ │
│ │ {                                                                   │ │
│ │   "email": "admin@example.com",                                     │ │
│ │   "password": "mypassword123"                                       │ │
│ │ }                                                                   │ │
│ └─────────────────────────────────────────────────────────────────────┘ │
└────────────────────────────────┬────────────────────────────────────────┘
                                 │
┌────────────────────────────────▼────────────────────────────────────────┐
│ 2. API RECEIVES & VALIDATES REQUEST                                     │
│ ┌─────────────────────────────────────────────────────────────────────┐ │
│ │ AuthController.Login(LoginDto dto)                                  │ │
│ │ {                                                                   │ │
│ │   // Validate DTO                                                   │ │
│ │   // In production: hash password & check against DB                │ │
│ │ }                                                                   │ │
│ └─────────────────────────────────────────────────────────────────────┘ │
└────────────────────────────────┬────────────────────────────────────────┘
                                 │
┌────────────────────────────────▼────────────────────────────────────────┐
│ 3. GENERATE JWT TOKEN                                                   │
│ ┌─────────────────────────────────────────────────────────────────────┐ │
│ │ Claims:                                                             │ │
│ │ • ClaimTypes.Email = "admin@example.com"                           │ │
│ │ • ClaimTypes.Role = "Admin"                                        │ │
│ │                                                                     │ │
│ │ Token expires in 2 hours                                            │ │
│ │ Signed with SUPER_SECRET_KEY (HS256)                               │ │
│ └─────────────────────────────────────────────────────────────────────┘ │
└────────────────────────────────┬────────────────────────────────────────┘
                                 │
┌────────────────────────────────▼────────────────────────────────────────┐
│ 4. RETURN TOKEN TO CLIENT                                               │
│ ┌─────────────────────────────────────────────────────────────────────┐ │
│ │ HTTP 200 OK                                                         │ │
│ │ Content-Type: application/json                                      │ │
│ │                                                                     │ │
│ │ {                                                                   │ │
│ │   "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."               │ │
│ │ }                                                                   │ │
│ └─────────────────────────────────────────────────────────────────────┘ │
└────────────────────────────────┬────────────────────────────────────────┘
                                 │
┌────────────────────────────────▼────────────────────────────────────────┐
│ 5. CLIENT STORES TOKEN & USES IN SUBSEQUENT REQUESTS                    │
│ ┌─────────────────────────────────────────────────────────────────────┐ │
│ │ GET /api/customers                                                  │ │
│ │ Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...      │ │
│ │                                                                     │ │
│ │ Server validates token before processing request                    │ │
│ └─────────────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────────┘
```

---

## Database Entity Relationship

```
┌──────────────────────────────────────┐
│            Users                     │
├──────────────────────────────────────┤
│ • Id (Guid) [Primary Key]            │
│ • Email (string)                     │
│ • PasswordHash (string)              │
│ • Role (string)                      │
└──────────────────────────────────────┘
         │                      │
         │ Contains             │ Authenticates
         │                      │
         ▼                      ▼
┌──────────────────────────────────────┐
│         Customers                    │
├──────────────────────────────────────┤
│ • Id (int) [Primary Key]             │
│ • Name (string)                      │
│ • Email (string)                     │
└──────────────────────────────────────┘
         │
         │ Can Generate Reports For
         │
         ▼
┌──────────────────────────────────────┐
│      PDF Reports (QuestPDF)          │
├──────────────────────────────────────┤
│ • Title: "Customer Report"           │
│ • Content: Customer List             │
│ • Format: PDF                        │
└──────────────────────────────────────┘
```

---

## SignalR Real-time Communication Flow

```
┌─────────────────────────────────────────────────────────────────────────┐
│ STEP 1: CLIENT CONNECTS TO SIGNALR HUB                                  │
│ ┌─────────────────────────────────────────────────────────────────────┐ │
│ │ WebSocket Connection Request                                       │ │
│ │ GET /hubs/notifications                                            │ │
│ │ Upgrade: websocket                                                 │ │
│ └─────────────────────────────────────────────────────────────────────┘ │
└────────────────────────────────┬────────────────────────────────────────┘
                                 │
┌────────────────────────────────▼────────────────────────────────────────┐
│ STEP 2: NOTIFICATIONHUB ACCEPTS CONNECTION                              │
│ ┌─────────────────────────────────────────────────────────────────────┐ │
│ │ NotificationHub : Hub                                               │ │
│ │ • OnConnectedAsync() - Handle new connection                       │ │
│ │ • OnDisconnectedAsync() - Clean up                                 │ │
│ │ • Broadcast(message) - Send to all clients                         │ │
│ └─────────────────────────────────────────────────────────────────────┘ │
└────────────────────────────────┬────────────────────────────────────────┘
                                 │
┌────────────────────────────────▼────────────────────────────────────────┐
│ STEP 3: SERVER SENDS BROADCAST MESSAGE                                  │
│ ┌─────────────────────────────────────────────────────────────────────┐ │
│ │ When event occurs (e.g., customer created):                        │ │
│ │                                                                     │ │
│ │ await hubContext.Clients.All.SendAsync(                            │ │
│ │   "ReceiveMessage",                                                 │ │
│ │   "New customer: John Doe"                                         │ │
│ │ );                                                                  │ │
│ └─────────────────────────────────────────────────────────────────────┘ │
└────────────────────────────────┬────────────────────────────────────────┘
                                 │
┌────────────────────────────────▼────────────────────────────────────────┐
│ STEP 4: ALL CONNECTED CLIENTS RECEIVE MESSAGE INSTANTLY                 │
│ ┌─────────────────────────────────────────────────────────────────────┐ │
│ │ Client 1                    Client 2                  Client N     │ │
│ │ ├─ WebSocket Open          ├─ WebSocket Open        ├─ Open      │ │
│ │ ├─ Receives: "New customer" ├─ Receives: "New..."   ├─ Receives  │ │
│ │ └─ Updates UI               └─ Updates UI            └─ Updates UI│ │
│ └─────────────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────────┘
```

---

## Dependency Injection & Configuration

```
Program.cs Configuration Pipeline
│
├─ AddDbContext<AppDbContext>
│  └─ SQL Server connection
│
├─ AddAutoMapper
│  └─ DTO <-> Entity mapping
│
├─ AddAuthentication(JwtBearerDefaults)
│  └─ TokenValidationParameters
│     ├─ ValidateIssuer = false
│     ├─ ValidateAudience = false
│     └─ IssuerSigningKey (SUPER_SECRET_KEY)
│
├─ AddSignalR
│  └─ Real-time communication hubs
│
├─ AddControllers
│  └─ API endpoints
│
└─ AddCors("AllowAngular")
   └─ AllowAnyOrigin, AllowAnyHeader, AllowAnyMethod
```

---

## Data Flow Through Layers

```
Request from Frontend
    │
    ▼
API Layer (Controllers)
    │
    ├─ Receives HTTP request
    ├─ Validates input (ModelState)
    ├─ Injects AppDbContext
    │
    ▼
Core Layer (Business Logic)
    │
    ├─ User.cs (Entity)
    ├─ Customer.cs (Entity)
    └─ Business rules applied
    │
    ▼
Infrastructure Layer (Data Access)
    │
    ├─ AppDbContext (EF Core)
    ├─ Translates LINQ to SQL
    ├─ Manages DB connections
    │
    ▼
SQL Server Database
    │
    ├─ Query execution
    ├─ Data persistence
    ├─ Constraint validation
    │
    ▼
Results returned back through layers
    │
    ▼
API formats response (JSON)
    │
    ▼
Sent to Frontend via HTTP/WebSocket
```

---

## Error Handling Flow

```
Request comes in
    │
    ▼
Try catch blocks at multiple levels
    │
    ├─ Controller level
    ├─ Service level
    └─ DbContext level
    │
    ▼
If error occurs:
    │
    ├─ Logging (built-in logger)
    ├─ Exception handling middleware
    ├─ Custom error response
    │
    ▼
Return HTTP Status Code
    │
    ├─ 200 OK (Success)
    ├─ 400 Bad Request (Validation)
    ├─ 401 Unauthorized (Auth failed)
    ├─ 403 Forbidden (Not authorized)
    ├─ 500 Internal Server Error
    │
    ▼
Client receives error in JSON format
```

---

## Security Layers

```
Request Arrives
    │
    ▼
CORS Middleware
    ├─ Check origin
    ├─ Check headers
    └─ Allow/Deny
    │
    ▼
Authentication Middleware
    ├─ Extract JWT token
    ├─ Validate signature
    ├─ Check expiration
    └─ Extract claims
    │
    ▼
Authorization Middleware
    ├─ Check user role
    ├─ Check required claims
    └─ Verify permissions
    │
    ▼
Request reaches Controller
    ├─ Input validation
    ├─ Business logic
    └─ Data access control
    │
    ▼
Response sent to client
```

---

## Deployment Architecture (Production Ready)

```
┌─────────────────────────┐
│   Internet              │
│  (Clients/Browsers)     │
└────────────┬────────────┘
             │
             ▼
┌─────────────────────────────────────────────┐
│  Azure App Service / IIS                    │
│  ┌─────────────────────────────────────────┐│
│  │ AdminPortal.API (Release build)         ││
│  │ ├─ HTTPS enforced                       ││
│  │ ├─ Environment variables                ││
│  │ └─ Logging configured                   ││
│  └─────────────────────────────────────────┘│
└────────────┬────────────────────────────────┘
             │
             ▼
┌─────────────────────────────────────────────┐
│  Azure SQL Database / SQL Server            │
│  ├─ AdminPortalDb                          │
│  ├─ Backup & Disaster Recovery             │
│  ├─ Transparent Data Encryption            │
│  └─ Firewall rules                         │
└─────────────────────────────────────────────┘
```

---

## Development Workflow

```
Developer starts work
    │
    ├─ Create feature branch (git checkout -b feature/xxx)
    │
    ├─ Make code changes in VS Code
    │
    ├─ Build solution (dotnet build)
    │
    ├─ Run tests (dotnet test)
    │
    ├─ Commit changes (git commit)
    │
    ├─ Push to remote (git push)
    │
    ├─ Create pull request
    │
    ├─ Code review
    │
    ├─ Merge to main
    │
    └─ Deploy to production
```

---

**Document Version:** 1.0  
**Last Updated:** February 2026  
**Framework:** .NET 10  
**Status:** Production Ready
