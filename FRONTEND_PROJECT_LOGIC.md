# 🎨 Admin Portal Frontend - Project Logic Guide

## Project Name: `admin-portal-ui`

**Framework:** Angular 17 | **Language:** TypeScript | **Styling:** SCSS | **State Management:** RxJS

---

## 📋 1. Project Structure & Architecture

```
admin-portal-ui/
├── src/
│   ├── app/
│   │   ├── core/                          # Singleton services & interceptors
│   │   │   ├── services/
│   │   │   │   ├── auth.service.ts        # Authentication & JWT management
│   │   │   │   ├── api.service.ts         # Centralized HTTP API calls
│   │   │   │   ├── signalr.service.ts     # Real-time WebSocket connection
│   │   │   │   └── draft-storage.service.ts # Local & server-side draft sync
│   │   │   ├── interceptors/
│   │   │   │   └── auth.interceptor.ts    # Inject JWT token to all requests
│   │   │   ├── guards/
│   │   │   │   └── auth.guard.ts          # Route protection
│   │   │   └── models/
│   │   │       ├── user.model.ts
│   │   │       ├── customer.model.ts
│   │   │       └── draft.model.ts
│   │   │
│   │   ├── shared/                        # Reusable components & pipes
│   │   │   ├── components/
│   │   │   │   ├── navbar/
│   │   │   │   ├── sidebar/
│   │   │   │   ├── breadcrumb/
│   │   │   │   └── loading-spinner/
│   │   │   ├── pipes/
│   │   │   │   └── safe.pipe.ts
│   │   │   └── shared.module.ts
│   │   │
│   │   ├── pages/                         # Feature pages (lazy-loaded)
│   │   │   ├── login/
│   │   │   │   ├── login.component.ts
│   │   │   │   ├── login.component.html
│   │   │   │   └── login.component.scss
│   │   │   ├── dashboard/
│   │   │   │   ├── dashboard.component.ts
│   │   │   │   ├── dashboard.component.html
│   │   │   │   └── dashboard.component.scss
│   │   │   ├── customers/
│   │   │   │   ├── customer-list.component.ts
│   │   │   │   ├── customer-detail.component.ts
│   │   │   │   └── customer-form.component.ts
│   │   │   ├── drafts/
│   │   │   │   ├── draft-editor.component.ts
│   │   │   │   ├── draft-list.component.ts
│   │   │   │   └── draft-sync.component.ts
│   │   │   └── reports/
│   │   │       ├── customer-report.component.ts
│   │   │       └── export.component.ts
│   │   │
│   │   ├── app.component.ts
│   │   ├── app.module.ts
│   │   └── app-routing.module.ts
│   │
│   ├── environments/
│   │   ├── environment.ts                 # Development config
│   │   └── environment.prod.ts            # Production config
│   │
│   ├── assets/
│   ├── styles/
│   │   ├── _variables.scss                # Color, spacing, typography
│   │   ├── _mixins.scss                   # Reusable style mixins
│   │   ├── _globals.scss                  # Global styles
│   │   └── styles.scss                    # Main stylesheet
│   │
│   ├── index.html
│   └── main.ts
│
├── angular.json
├── tsconfig.json
├── package.json
└── README.md
```

---

## 🔑 2. Core Services Architecture

### 2.1 AuthService - Authentication & JWT Management

**Location:** `src/app/core/services/auth.service.ts`

**Responsibilities:**
- User login/logout
- JWT token storage & retrieval
- User state management
- Token expiration handling

**Key Methods:**
```typescript
- login(email, password): Observable<LoginResponse>
- logout(): void
- getToken(): string | null
- isLoggedIn(): boolean
- getCurrentUser(): Observable<User>
- refreshToken(): Observable<string>
```

**Data Flow:**
```
Login Form 
  ↓
AuthService.login(email, password) 
  ↓
POST /api/auth/login 
  ↓
JWT Token Received 
  ↓
Save to localStorage 
  ↓
BehaviorSubject emits currentUser$ 
  ↓
Route to Dashboard
```

---

### 2.2 SignalRService - Real-Time Communication

**Location:** `src/app/core/services/signalr.service.ts`

**Responsibilities:**
- Establish WebSocket connection to SignalR hub
- Listen for real-time notifications
- Handle connection state & reconnection
- Broadcast messages across app

**Key Methods:**
```typescript
- startConnection(): Promise<void>
- setupMessageListener(): void
- sendNotification(message): Promise<void>
- stopConnection(): Promise<void>
```

**Hub Connection Flow:**
```
App Launch 
  ↓
SignalRService.startConnection() 
  ↓
Connect to /hubs/notifications 
  ↓
setupMessageListener() 
  ↓
Listen for 'ReceiveMessage' events 
  ↓
Emit to notificationReceived$ 
  ↓
Components subscribe & display
```

---

### 2.3 DraftStorageService - Hybrid Draft Management

**Location:** `src/app/core/services/draft-storage.service.ts`

**Responsibilities:**
- Save drafts locally (IndexedDB or localStorage)
- Sync drafts with backend server
- Track draft status (unsaved, saving, synced)
- Conflict resolution

**Key Methods:**
```typescript
- saveDraftLocally(draftId, content): Promise<void>
- updateDraft(draftId, content): void
- saveDraftToServer(draft): Observable<Draft>
- syncDrafts(): Observable<SyncResult>
- deleteDraft(draftId): Promise<void>
- getDraft(draftId): Observable<Draft>
```

**Sync Flow:**
```
User Creates/Edits Draft 
  ↓
saveDraftLocally() (immediate) 
  ↓
Every 5 minutes OR manual sync 
  ↓
syncDrafts() → POST /api/drafts/sync 
  ↓
Server returns status 
  ↓
Update local sync metadata 
  ↓
Emit syncStatus$ Observable
```

---

### 2.4 APIService - Centralized HTTP Communication

**Location:** `src/app/core/services/api.service.ts`

**Responsibilities:**
- Centralized HTTP request/response handling
- Error handling & user feedback
- Request/response transformations

**Key Methods:**
```typescript
- get<T>(endpoint): Observable<T>
- post<T>(endpoint, body): Observable<T>
- put<T>(endpoint, body): Observable<T>
- delete(endpoint): Observable<void>
```

**API Endpoints Consumed:**
```typescript
POST   /api/auth/login
GET    /api/customers
POST   /api/customers
PUT    /api/customers/:id
DELETE /api/customers/:id
GET    /api/drafts
POST   /api/drafts
POST   /api/drafts/sync
GET    /api/reports/customer
```

---

## 🔐 3. Authentication & Security Flow

### 3.1 Auth Interceptor

**Location:** `src/app/core/interceptors/auth.interceptor.ts`

**Function:** Automatically inject JWT token into all HTTP requests

```typescript
// Every HTTP request:
1. Get token from AuthService
2. Add to Authorization header: 'Bearer <token>'
3. Pass request to backend
4. On 401 response: 
   - Clear token
   - Redirect to login
   - Emit logout event
```

### 3.2 Auth Guard

**Location:** `src/app/core/guards/auth.guard.ts`

**Function:** Protect routes from unauthorized access

```typescript
// Routing Guard Logic:
1. Route activation attempted
2. Check AuthService.isLoggedIn()
3. If true: Allow navigation
4. If false: Redirect to /login
```

### 3.3 Login Flow - Complete User Journey

```
┌─────────────────────────────────────────────────────────────┐
│                    LOGIN FLOW (Detailed)                     │
└─────────────────────────────────────────────────────────────┘

1. User lands on /login
   ↓
2. LoginComponent displayed
   ↓
3. User enters email & password
   ↓
4. Click "Sign In" → LoginComponent calls AuthService.login()
   ↓
5. AuthService.login() POST /api/auth/login
   ↓
6. Backend (AuthController) validates credentials
   ↓
7. Backend generates JWT token with:
   - userId (Guid)
   - email (string)
   - role (user, admin, etc)
   - expiration (2 hours)
   - signing algorithm (HS256)
   ↓
8. Frontend receives token in response
   ↓
9. AuthService stores token in localStorage
   ↓
10. AuthService updates currentUser$ Observable
   ↓
11. AppComponent/Navbar updates with user info
   ↓
12. Route to /dashboard
   ↓
13. AuthInterceptor now injects token in all requests
   ↓
14. Backend validates token on each request
   ↓
15. User can access protected resources
```

---

## 📱 4. Page Components & User Workflows

### 4.1 Login Page
- **Route:** `/login`
- **Public:** Yes (no auth guard)
- **Template:** Email/password form with Material inputs
- **Logic:** 
  - Form validation (email format, password strength)
  - Call AuthService.login()
  - Show loading spinner
  - Handle errors & display toasts
  - Redirect to dashboard on success
- **Connected Services:** AuthService

### 4.2 Dashboard Page
- **Route:** `/dashboard`
- **Protected:** Yes (AuthGuard)
- **Template:** 
  - Welcome message with user name
  - Quick stats (total customers, pending drafts)
  - Recent activities
  - Action cards
- **Logic:**
  - Load user summary data
  - Subscribe to SignalR notifications
  - Display unsaved drafts count
  - Show draft sync status
- **Connected Services:** AuthService, SignalRService, DraftStorageService

### 4.3 Customers Page
- **Route:** `/customers`
- **Protected:** Yes
- **Sub-routes:**
  - `/customers` (list view)
  - `/customers/new` (create form)
  - `/customers/:id` (detail view)
  - `/customers/:id/edit` (edit form)
- **Components:**
  - CustomerListComponent: Paginated table with search/filter
  - CustomerDetailComponent: Read-only view with action buttons
  - CustomerFormComponent: Form with validation
- **Data Flow:**
  ```
  Load page → APIService.get('/api/customers')
            → Material Table displays results
            → Click customer → Route to detail
            → Click edit → CustomerFormComponent
            → Submit form → APIService.post/put()
            → Success toast → Refresh table
  ```
- **Connected Services:** APIService

### 4.4 Drafts Page
- **Route:** `/drafts`
- **Protected:** Yes
- **Features:**
  - List local drafts (not yet synced)
  - List server drafts (synced)
  - Draft editor with auto-save
  - Manual sync trigger
  - Conflict resolution (local vs server)
- **Components:**
  - DraftListComponent: Show all drafts with sync status badges
  - DraftEditorComponent: Rich text editor with auto-save
  - DraftSyncComponent: Sync progress indicator
- **Auto-Save Logic:**
  ```
  User types in editor
    ↓
  debounce(500ms)
    ↓
  DraftStorageService.saveDraftLocally()
    ↓
  Show "Saved locally" indicator
    ↓
  Every 5 minutes (or manual): syncDrafts()
    ↓
  POST /api/drafts/sync
    ↓
  Update sync status
  ```
- **Connected Services:** DraftStorageService, SignalRService

### 4.5 Reports Page
- **Route:** `/reports`
- **Protected:** Yes
- **Features:**
  - Customer report generation
  - Export to PDF/Excel
  - Date range filtering
  - Custom fields selection
- **Logic:**
  - Select filters
  - Click "Generate Report"
  - APIService.get('/api/reports/customer?...params')
  - Backend (CustomerReport service) generates PDF
  - Download file in browser
- **Connected Services:** APIService

---

## 🎯 5. Data Models & Type Safety

### 5.1 User Model
```typescript
interface User {
  id: string;           // GUID
  email: string;
  role: 'admin' | 'user' | 'viewer';
  createdAt: Date;
  token?: string;       // JWT token (only on login)
}
```

### 5.2 Customer Model
```typescript
interface Customer {
  id: number;
  name: string;
  email: string;
  phone: string;
  createdAt: Date;
  lastModified?: Date;
}
```

### 5.3 Draft Model
```typescript
interface Draft {
  id: string;           // UUID
  title: string;
  content: string;
  status: 'unsaved' | 'saving' | 'synced';
  lastSavedLocal?: Date;
  lastSyncedServer?: Date;
  userId: string;
}
```

### 5.4 LoginRequest & Response
```typescript
interface LoginRequest {
  email: string;
  password: string;
}

interface LoginResponse {
  userId: string;
  email: string;
  token: string;           // JWT
  expiresIn: number;       // seconds (7200 = 2 hours)
  role: string;
}
```

---

## 🌐 6. Environment Configuration

### Development Environment
**File:** `src/environments/environment.ts`
```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7001/api',
  hubUrl: 'https://localhost:7001/hubs',
  tokenKey: 'admin_portal_token',
  logLevel: 'debug'
};
```

### Production Environment
**File:** `src/environments/environment.prod.ts`
```typescript
export const environment = {
  production: true,
  apiUrl: 'https://api.yourdomain.com/api',
  hubUrl: 'https://api.yourdomain.com/hubs',
  tokenKey: 'admin_portal_token',
  logLevel: 'warn'
};
```

**Environment Usage:**
```typescript
import { environment } from 'src/environments/environment';

// In services:
constructor(private http: HttpClient) {
  this.apiUrl = environment.apiUrl;  // Automatically switches dev/prod
}
```

---

## 🎨 7. Styling Architecture (SCSS)

### 7.1 Variables (`src/styles/_variables.scss`)
```scss
// Colors
$primary: #1976d2;
$accent: #ff4081;
$warn: #f44336;
$success: #4caf50;
$dark-gray: #333;
$light-gray: #f5f5f5;

// Spacing
$base-spacing: 8px;
$spacing-sm: $base-spacing * 1;      // 8px
$spacing-md: $base-spacing * 2;      // 16px
$spacing-lg: $base-spacing * 3;      // 24px

// Typography
$font-family: 'Roboto', sans-serif;
$font-size-base: 14px;
$font-size-lg: 16px;
$font-size-xl: 20px;

// Breakpoints
$breakpoint-mobile: 480px;
$breakpoint-tablet: 768px;
$breakpoint-desktop: 1024px;
```

### 7.2 Mixins (`src/styles/_mixins.scss`)
```scss
@mixin flex-center {
  display: flex;
  justify-content: center;
  align-items: center;
}

@mixin button-base {
  padding: $spacing-sm $spacing-md;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-weight: 500;
}

@mixin responsive-grid {
  @media (max-width: $breakpoint-tablet) {
    grid-template-columns: 1fr;
  }
}
```

### 7.3 Global Styles (`src/styles/_globals.scss`)
```scss
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

body {
  font-family: $font-family;
  font-size: $font-size-base;
  color: $dark-gray;
  background-color: $light-gray;
}

button {
  @include button-base;
}
```

---

## 🔄 8. Complete Data Flow Examples

### Example 1: Login & Auto-Authentication

```
USER INTERACTION:
┌──────────────────┐
│  Login Component │
│  Enter: email,   │
│  password        │
└────────┬─────────┘
         ↓
    Click "Sign In"
         ↓
┌──────────────────────────────────────────┐
│  AuthService.login(email, password)      │
│  ↓ HTTP POST to /api/auth/login          │
│  ← Response: { token, userId, role }     │
│  ↓ localStorage.setItem(token)           │
│  ↓ currentUser$ emits new user object    │
└──────────────────────────────────────────┘
         ↓
    [isLoggedIn() = true]
         ↓
┌──────────────────────────────────────────┐
│  Router redirects to /dashboard          │
└──────────────────────────────────────────┘
         ↓
┌──────────────────────────────────────────┐
│  AuthInterceptor intercepts ALL requests │
│  ↓ Add header: Authorization: Bearer jwt │
│  ↓ Send to backend                       │
│  ← Backend validates token               │
│  ← Returns protected data                │
└──────────────────────────────────────────┘
         ↓
    Dashboard loads with user data
```

### Example 2: Draft Auto-Save & Sync

```
USER INTERACTION:
┌──────────────────────────┐
│  Draft Editor Component  │
│  User types in content   │
└────────┬────────────────┘
         ↓
    (debounce 500ms)
         ↓
┌──────────────────────────────────────────┐
│  DraftStorageService.saveDraftLocally()  │
│  ↓ Save to IndexedDB/localStorage        │
│  ↓ draftStatus = 'unsaved'               │
│  ↓ Display: "Saved locally (unsync'd)"   │
└──────────────────────────────────────────┘
         ↓
    [Every 5 minutes OR manual click]
         ↓
┌──────────────────────────────────────────┐
│  DraftStorageService.syncDrafts()        │
│  ↓ POST /api/drafts/sync                 │
│  ↓ Send all local drafts to backend      │
│  ← Backend stores in database            │
│  ↓ draftStatus = 'synced'                │
│  ↓ Display: "✓ Synced"                   │
│  ↓ Emit syncStatus$ = 'success'          │
└──────────────────────────────────────────┘
         ↓
    Other user's devices (via SignalR)
    receive notification: "Draft updated"
```

### Example 3: Real-Time Notifications via SignalR

```
BACKEND EVENT:
┌──────────────────────────────────────────┐
│  Backend: Customer created by Admin User │
│  ↓ NotificationHub.Broadcast("...")      │
│  ↓ Send: "New customer: John Doe"        │
└──────────────────────────────────────────┘
         ↓
        WS (WebSocket)
         ↓
┌──────────────────────────────────────────┐
│  SignalRService (all connected clients)  │
│  ↓ Listen: hub.on('ReceiveMessage')      │
│  ↓ notificationReceived$ emits message   │
└──────────────────────────────────────────┘
         ↓
┌──────────────────────────────────────────┐
│  Components subscribe:                   │
│  - DashboardComponent shows notification │
│  - CustomerList auto-refreshes           │
│  - Toast displays: "New customer added"  │
└──────────────────────────────────────────┘
```

---

## 📦 9. NPM Dependencies

```json
{
  "dependencies": {
    "@angular/animations": "^17.0.0",
    "@angular/cdk": "^17.0.0",
    "@angular/common": "^17.0.0",
    "@angular/compiler": "^17.0.0",
    "@angular/core": "^17.0.0",
    "@angular/forms": "^17.0.0",
    "@angular/material": "^17.0.0",
    "@angular/platform-browser": "^17.0.0",
    "@angular/platform-browser-dynamic": "^17.0.0",
    "@angular/router": "^17.0.0",
    "@microsoft/signalr": "^8.0.0",
    "rxjs": "^7.8.0",
    "tslib": "^2.6.0",
    "uuid": "^9.0.0",
    "zone.js": "^0.14.0"
  },
  "devDependencies": {
    "@angular-devkit/build-angular": "^17.0.0",
    "@angular/cli": "^17.0.0",
    "@angular/compiler-cli": "^17.0.0",
    "@types/node": "^20.0.0",
    "@types/uuid": "^9.0.0",
    "typescript": "~5.2.0"
  }
}
```

---

## 🚀 10. Getting Started - Complete Setup

### Prerequisites
- Node.js 18+ and npm
- Angular CLI installed: `npm install -g @angular/cli`
- Backend running at https://localhost:7001

### Step 1: Create Project
```bash
cd "C:\Users\HomePC\Desktop\ALL FOLDER"
ng new admin-portal-ui --routing --style=scss
cd admin-portal-ui
```

### Step 2: Install Dependencies
```bash
npm install @microsoft/signalr @angular/material @angular/cdk rxjs uuid
npm install --save-dev @types/uuid
```

### Step 3: Set Up Core Structure
```bash
# Create folders
mkdir -p src/app/core/{services,interceptors,guards,models}
mkdir -p src/app/shared/{components,pipes}
mkdir -p src/app/pages/{login,dashboard,customers,drafts,reports}

# Create core services (copy from FULL_STACK_IMPLEMENTATION.md)
# - auth.service.ts
# - api.service.ts
# - signalr.service.ts
# - draft-storage.service.ts
# - auth.interceptor.ts
# - auth.guard.ts
```

### Step 4: Configure Environments
```bash
# Edit src/environments/environment.ts
# Add API URLs and JWT token key
```

### Step 5: Run Frontend
```bash
ng serve
# App runs at http://localhost:4200
```

### Step 6: Test Integration
- Navigate to login page
- Enter credentials (test with backend)
- Verify JWT token stored in localStorage
- Check SignalR connection in browser console
- Test draft auto-save

---

## 📊 11. Feature Checklist

**Authentication:**
- [ ] Login component with email/password form
- [ ] JWT token storage in localStorage
- [ ] Auth interceptor injects token to all requests
- [ ] Auth guard protects routes
- [ ] Logout functionality
- [ ] Session persistence on page reload
- [ ] Handle 401 token expired errors

**Real-Time Communication:**
- [ ] SignalR hub connection established
- [ ] Listen for notifications
- [ ] Broadcast notifications to UI
- [ ] Display toast notifications
- [ ] Handle connection loss & reconnect

**Draft Management:**
- [ ] Local draft storage (IndexedDB)
- [ ] Auto-save to local storage (debounced)
- [ ] Manual sync to server (POST /api/drafts/sync)
- [ ] Display sync status badges
- [ ] Conflict resolution UI
- [ ] Auto-sync every 5 minutes
- [ ] Delete draft locally & on server

**Customer Management:**
- [ ] List customers with pagination/search
- [ ] Create customer form
- [ ] Edit customer details
- [ ] Delete customer
- [ ] View customer profile

**Reports:**
- [ ] Generate PDF report
- [ ] Download report file
- [ ] Filter by date range
- [ ] Select custom fields

**UI/UX:**
- [ ] Material Design components
- [ ] Loading spinners
- [ ] Error messages & toasts
- [ ] Responsive layout (mobile-friendly)
- [ ] Dark/light theme toggle
- [ ] Accessibility (ARIA labels, keyboard navigation)

---

## 🔗 12. Backend-Frontend Contract

### API Contracts

**POST /api/auth/login**
```typescript
Request:
{
  email: "user@example.com",
  password: "securepassword123"
}

Response (200):
{
  userId: "123e4567-e89b-12d3-a456-426614174000",
  email: "user@example.com",
  token: "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  expiresIn: 7200,  // 2 hours in seconds
  role: "admin"
}

Error (401):
{
  message: "Invalid email or password"
}
```

**GET /api/customers** (Protected)
```typescript
Headers: Authorization: Bearer <jwt_token>

Response (200):
[
  {
    id: 1,
    name: "John Doe",
    email: "john@example.com",
    phone: "+1234567890",
    createdAt: "2024-01-15T10:30:00Z"
  },
  ...
]
```

**POST /api/drafts/sync** (Protected)
```typescript
Request:
{
  drafts: [
    {
      id: "draft-uuid-1",
      title: "Q1 Report",
      content: "Content here...",
      lastModified: "2024-01-15T14:20:00Z"
    }
  ]
}

Response (200):
{
  synced: 1,
  errors: 0,
  lastSyncTime: "2024-01-15T14:20:00Z"
}
```

**WebSocket: /hubs/notifications**
```typescript
Client listens for:
hub.on('ReceiveMessage', (message) => {
  // message = "New customer created: John Doe"
});

Backend sends via:
await Clients.All.SendAsync("ReceiveMessage", "Your message");
```

---

## ⚙️ 13. Development Workflow

### Daily Development

```bash
# Terminal 1: Start Backend API
cd "C:\Users\HomePC\Desktop\ALL FOLDER\Admin Portal"
dotnet run
# API runs at https://localhost:7001

# Terminal 2: Start Frontend
cd "C:\Users\HomePC\Desktop\ALL FOLDER\admin-portal-ui"
ng serve
# App runs at http://localhost:4200
```

### Testing During Development

```bash
# Unit tests
ng test

# E2E tests
ng e2e

# Build for production
ng build --configuration production
```

### Debugging

```typescript
// In services/components:
console.log('Debug info:', data);

// Chrome DevTools:
1. Open F12 → Application tab
2. localStorage → View stored JWT token
3. Network tab → Monitor HTTP requests
4. Console → Check for errors
5. Sources → Set breakpoints

// RxJS debugging:
import { tap } from 'rxjs/operators';
this.authService.login(email, password).pipe(
  tap(response => console.log('Login response:', response))
).subscribe(...);
```

---

## 📝 14. Next Steps

1. **Create Angular project:** `ng new admin-portal-ui --routing --style=scss`
2. **Install packages:** `npm install` (see section 9)
3. **Copy service code:** From FULL_STACK_IMPLEMENTATION.md
4. **Create components:** Login, Dashboard, Customers, Drafts, Reports
5. **Configure routing:** Routes with AuthGuard
6. **Style components:** Using SCSS variables & Material Design
7. **Test integration:** Login → Dashboard → CRUD → Sync → SignalR
8. **Deploy:** To Azure App Service or similar

---

## 📚 Reference Links

- **Backend Documentation:** README.md, ARCHITECTURE.md
- **Full Stack Guide:** FULL_STACK_IMPLEMENTATION.md
- **Integration Guide:** BACKEND_FRONTEND_INTEGRATION.md
- **Angular Docs:** https://angular.io/docs
- **Material Design:** https://material.angular.io
- **RxJS Docs:** https://rxjs.dev
- **SignalR Client:** https://docs.microsoft.com/en-us/aspnet/core/signalr/javascript-client

---

**Created:** 2026-02-05  
**Backend:** .NET 10 (AdminPortal.API)  
**Frontend:** Angular 17 (admin-portal-ui)  
**Status:** ✅ Ready to Build
