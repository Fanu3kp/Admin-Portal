# Backend & Frontend Integration Guide

## Complete Full-Stack Setup

This document summarizes the complete backend API project creation and Angular 17 frontend integration.

---

## Backend (AdminPortal.API) - .NET 10

### Project Structure
```
AdminPortal/
├── AdminPortal.sln
├── AdminPortal.Core/           # Business entities (User, Customer)
├── AdminPortal.Infrastructure/ # EF Core & database context
└── AdminPortal.API/            # REST API with SignalR & JWT
    ├── Controllers/
    │   └── AuthController.cs   # JWT authentication
    ├── Hubs/
    │   └── NotificationHub.cs  # Real-time notifications
    ├── Services/
    │   └── CustomerReport.cs   # PDF generation
    ├── DTOs/
    │   └── LoginDto.cs
    └── Program.cs              # Full configuration
```

### Key Features
- ✅ Clean Architecture (3-layer)
- ✅ JWT Token Authentication (2-hour expiration)
- ✅ CORS configured for Angular localhost:4200
- ✅ SignalR WebSocket for real-time updates
- ✅ EF Core with SQL Server
- ✅ AutoMapper for DTO mapping
- ✅ QuestPDF for report generation

### Backend API Endpoints

| Method | Endpoint              | Purpose                     |
| ------ | --------------------- | --------------------------- |
| POST   | `/api/auth/login`     | JWT token generation        |
| GET    | `/api/customers`      | Fetch customers (protected) |
| POST   | `/api/customers`      | Create customer (protected) |
| WS     | `/hubs/notifications` | SignalR real-time hub       |
| POST   | `/api/drafts`         | Save draft to server        |
| POST   | `/api/drafts/sync`    | Sync local drafts           |

---

## Frontend (AdminPortalUI) - Angular 17

### Tech Stack
```
Angular 17
├── TypeScript (type-safe)
├── SCSS (modular styling)
├── RxJS (reactive programming)
├── Angular Material (UI components)
├── Angular Router (navigation)
├── @microsoft/signalr (real-time)
└── HTTP Client (API communication)
```

### Folder Structure
```
AdminPortalUI/
├── src/
│   ├── app/
│   │   ├── components/
│   │   ├── pages/
│   │   ├── services/
│   │   │   ├── auth.service.ts           # Login/logout
│   │   │   ├── signalr.service.ts        # Real-time connection
│   │   │   └── draft-storage.service.ts  # Local & server drafts
│   │   ├── interceptors/
│   │   │   └── auth.interceptor.ts       # Inject JWT token
│   │   ├── app.component.ts
│   │   └── app.module.ts
│   ├── environments/
│   │   ├── environment.ts                # Dev config
│   │   └── environment.prod.ts           # Prod config
│   └── main.ts
└── angular.json
```

### Environment Configuration

**Development (localhost:4200)**
```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7001/api',
  hubUrl: 'https://localhost:7001/hubs',
  tokenKey: 'admin_portal_token'
};
```

**Production**
```typescript
export const environment = {
  production: true,
  apiUrl: 'https://api.yourdomain.com/api',
  hubUrl: 'https://api.yourdomain.com/hubs',
  tokenKey: 'admin_portal_token'
};
```

---

## Integration Points

### 1. Authentication Flow
```
Angular Login Form
    ↓
POST /api/auth/login (email, password)
    ↓
Backend: Generate JWT Token
    ↓
Response: { token, expiresIn }
    ↓
Angular: Store token in localStorage
    ↓
AuthInterceptor: Attach token to all requests
    ↓
Backend: Validate JWT in middleware
```

### 2. Real-time Communication
```
Angular App (on init)
    ↓
SignalR Service: Connect to /hubs/notifications
    ↓
Backend: NotificationHub accepts connection
    ↓
Backend: Broadcast message to all clients
    ↓
Angular: Receive via on('ReceiveMessage')
    ↓
Update UI reactively
```

### 3. Draft Storage (Hybrid)
```
User creates draft in Angular
    ↓
DraftStorageService: Save locally (localStorage)
    ↓
Badge shows "Unsaved" on UI
    ↓
User clicks "Save" or auto-sync triggers
    ↓
POST /api/drafts (with JWT token)
    ↓
Backend: Store in database
    ↓
Angular: Mark as isSynced = true
    ↓
Badge changes to "Saved"
```

---

## Installation Checklist

### Backend Setup
- [x] Create .NET 10 solution
- [x] Add Core, Infrastructure, API projects
- [x] Install NuGet packages
- [x] Create User & Customer entities
- [x] Configure DbContext
- [x] Set up JWT authentication
- [x] Configure CORS for localhost:4200
- [x] Create AuthController
- [x] Set up SignalR hub
- [x] Configure Program.cs
- [x] Create migrations
- [x] Run application

### Frontend Setup
- [ ] Create Angular 17 project: `ng new AdminPortalUI --routing --style=scss`
- [ ] Install packages: `npm install @microsoft/signalr @angular/material`
- [ ] Create auth service
- [ ] Create SignalR service
- [ ] Create draft storage service
- [ ] Create auth interceptor
- [ ] Configure HTTP_INTERCEPTORS
- [ ] Set up environment configuration
- [ ] Create login component
- [ ] Create dashboard component
- [ ] Add Angular Material styling
- [ ] Run frontend: `ng serve`

---

## CORS Configuration (Both Environments)

**Backend (appsettings.json)**
```json
{
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:4200",
      "https://yourdomain.com"
    ]
  }
}
```

**Backend (Program.cs)**
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularFrontend", policy =>
        policy.WithOrigins(
            builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()!)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});
```

---

## JWT Token Flow

### Token Creation (Backend)
```csharp
var token = new JwtSecurityToken(
    issuer: "AdminPortal",
    audience: "AdminPortalUsers",
    claims: new[] { 
        new Claim(ClaimTypes.Email, email),
        new Claim(ClaimTypes.Role, role)
    },
    expires: DateTime.UtcNow.AddHours(2),
    signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
);
```

### Token Usage (Frontend)
```typescript
// 1. Received from login
{ "token": "eyJhbGciOiJIUzI1NiIs..." }

// 2. Stored in localStorage
localStorage.setItem('admin_portal_token', token);

// 3. Added to requests by interceptor
headers: {
    Authorization: `Bearer ${token}`
}

// 4. Validated by backend before processing
if (!ValidateToken(request.Headers.Authorization)) {
    return 401 Unauthorized;
}
```

---

## Running Both Together

### Terminal 1: Backend
```bash
cd AdminPortal
cd AdminPortal.API
dotnet run
# Listens on: https://localhost:7001
```

### Terminal 2: Frontend
```bash
cd AdminPortalUI
ng serve
# Listens on: http://localhost:4200
```

### Test in Browser
1. Open http://localhost:4200
2. Login with test credentials
3. Angular intercepts requests and adds JWT token
4. Backend validates token and responds
5. SignalR maintains WebSocket connection for real-time updates

---

## Development vs Production

| Aspect       | Development            | Production                 |
| ------------ | ---------------------- | -------------------------- |
| API URL      | https://localhost:7001 | https://api.yourdomain.com |
| Frontend URL | http://localhost:4200  | https://yourdomain.com     |
| JWT Secret   | Simple key             | Strong, random 32+ chars   |
| CORS Origins | localhost:4200         | yourdomain.com only        |
| Database     | LocalDB/Dev Server     | Azure SQL / SQL Server     |
| Logging      | Console                | Application Insights       |
| SSL          | Self-signed            | Valid certificate          |

---

## Deployment

### Backend (Azure App Service)
1. Publish to Azure App Service
2. Configure environment variables for Jwt:Key
3. Set up SQL Database connection string
4. Configure CORS for production domain
5. Set up application insights

### Frontend (Azure Static Web App)
1. Build: `ng build --configuration production`
2. Deploy dist/ folder to Static Web App
3. Configure API URL to point to production API
4. Enable SSL/HTTPS

---

## Security Checklist

### Backend
- [ ] Use strong JWT secret (32+ characters)
- [ ] Validate all inputs
- [ ] Hash passwords with BCrypt
- [ ] Use HTTPS only in production
- [ ] Implement rate limiting
- [ ] Add request validation decorators
- [ ] Configure CORS strictly
- [ ] Enable CORS credentials only when needed

### Frontend
- [ ] Never hardcode sensitive data
- [ ] Use environment files for configuration
- [ ] Clear localStorage on logout
- [ ] Validate JWT before storing
- [ ] Implement token refresh mechanism
- [ ] Add login route guards
- [ ] Validate API responses

---

## Troubleshooting

### CORS Error
```
Access to XMLHttpRequest blocked by CORS policy
```
**Solution:** Verify backend CORS configuration includes frontend origin

### JWT Error
```
401 Unauthorized - Invalid token
```
**Solution:** Verify token is included in Authorization header and not expired

### SignalR Connection Error
```
WebSocket connection failed
```
**Solution:** Ensure backend /hubs/notifications endpoint is accessible and token is valid

### Draft Sync Failing
```
POST /api/drafts 500 Internal Server Error
```
**Solution:** Check backend has drafts endpoint, database is connected, JWT is valid

---

## Next Steps

1. ✅ Set up backend (completed)
2. [ ] Create Angular 17 frontend
3. [ ] Implement auth service & login component
4. [ ] Connect SignalR for real-time updates
5. [ ] Create draft storage service
6. [ ] Build business logic components
7. [ ] Test full integration
8. [ ] Deploy to production

---

**Document Version:** 1.0  
**Updated:** February 5, 2026  
**Backend:** .NET 10  
**Frontend:** Angular 17  
**Status:** Backend Complete, Ready for Frontend
