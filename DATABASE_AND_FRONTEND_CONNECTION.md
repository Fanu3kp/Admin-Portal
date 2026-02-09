# 🗄️ Database & Frontend Connection Guide

## Part 1: Database Setup (Completed ✅)

### Current Status
- ✅ **Database Created:** AdminPortalDb
- ✅ **SQL Server:** (localdb)\mssqllocaldb
- ✅ **Tables Created:** Users, Customers
- ✅ **Migrations Applied:** InitialCreate

### Connection String (appsettings.json)
```json
{
  "ConnectionStrings": {
    "Default": "Server=(localdb)\\mssqllocaldb;Database=AdminPortalDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

### Database Schema

**Users Table:**
```sql
CREATE TABLE [Users] (
    [Id] uniqueidentifier NOT NULL PRIMARY KEY,
    [Email] nvarchar(max) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Role] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL
);
```

**Customers Table:**
```sql
CREATE TABLE [Customers] (
    [Id] int NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [Name] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max),
    [CreatedAt] datetime2 NOT NULL
);
```

---

## Part 2: Connect Frontend to Backend

### Quick Start (5 minutes)

#### Step 1: Create Angular Project
```bash
cd "C:\Users\HomePC\Desktop\ALL FOLDER"
ng new admin-portal-ui --routing --style=scss
cd admin-portal-ui
npm install @microsoft/signalr @angular/material @angular/cdk rxjs uuid
```

#### Step 2: Configure Environment
**File:** `src/environments/environment.ts`
```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7028/api',
  hubUrl: 'https://localhost:7028/hubs',
  tokenKey: 'admin_portal_token'
};
```

#### Step 3: Create Auth Service
**File:** `src/app/core/services/auth.service.ts`
```typescript
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import { environment } from 'src/environments/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private currentUserSubject = new BehaviorSubject<any>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {
    this.loadStoredToken();
  }

  login(email: string, password: string): Observable<any> {
    return this.http.post(`${environment.apiUrl}/auth/login`, { email, password })
      .pipe(
        tap(response => {
          localStorage.setItem(environment.tokenKey, response.token);
          localStorage.setItem('user_email', email);
          this.currentUserSubject.next(response);
        })
      );
  }

  logout(): void {
    localStorage.removeItem(environment.tokenKey);
    localStorage.removeItem('user_email');
    this.currentUserSubject.next(null);
  }

  getToken(): string | null {
    return localStorage.getItem(environment.tokenKey);
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  private loadStoredToken(): void {
    const token = this.getToken();
    if (token) {
      const email = localStorage.getItem('user_email');
      this.currentUserSubject.next({ token, email });
    }
  }
}
```

#### Step 4: Create Auth Interceptor
**File:** `src/app/core/interceptors/auth.interceptor.ts`
```typescript
import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent } from '@angular/common/http';
import { Observable } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AuthService } from '../services/auth.service';
import { Router } from '@angular/router';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  constructor(private authService: AuthService, private router: Router) {}

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    const token = this.authService.getToken();
    
    if (token) {
      req = req.clone({
        setHeaders: { Authorization: `Bearer ${token}` }
      });
    }

    return next.handle(req).pipe(
      catchError((error: any) => {
        if (error.status === 401) {
          this.authService.logout();
          this.router.navigate(['/login']);
        }
        throw error;
      })
    );
  }
}
```

#### Step 5: Configure App Module
**File:** `src/app/app.module.ts`
```typescript
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { ReactiveFormsModule } from '@angular/forms';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';

import { AppComponent } from './app.component';
import { AppRoutingModule } from './app-routing.module';
import { AuthInterceptor } from './core/interceptors/auth.interceptor';

@NgModule({
  declarations: [AppComponent],
  imports: [
    BrowserModule,
    BrowserAnimationsModule,
    AppRoutingModule,
    HttpClientModule,
    ReactiveFormsModule
  ],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: AuthInterceptor,
      multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
```

#### Step 6: Create Login Component
**File:** `src/app/pages/login/login.component.ts`
```typescript
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from 'src/app/core/services/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  loginForm: FormGroup;
  loading = false;
  error = '';

  constructor(private fb: FormBuilder, private authService: AuthService, private router: Router) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  onLogin(): void {
    if (this.loginForm.invalid) return;

    this.loading = true;
    this.error = '';

    const { email, password } = this.loginForm.value;
    this.authService.login(email, password).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: (err) => {
        this.error = 'Invalid email or password';
        this.loading = false;
      }
    });
  }
}
```

**File:** `src/app/pages/login/login.component.html`
```html
<div class="login-container">
  <div class="login-card">
    <h1>Admin Portal</h1>
    <form [formGroup]="loginForm" (ngSubmit)="onLogin()">
      <input 
        type="email" 
        formControlName="email" 
        placeholder="Email"
        required />
      
      <input 
        type="password" 
        formControlName="password" 
        placeholder="Password"
        required />
      
      <div *ngIf="error" class="error">{{ error }}</div>
      
      <button 
        type="submit" 
        [disabled]="loginForm.invalid || loading">
        {{ loading ? 'Signing in...' : 'Sign In' }}
      </button>
    </form>
  </div>
</div>
```

**File:** `src/app/pages/login/login.component.scss`
```scss
.login-container {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);

  .login-card {
    background: white;
    padding: 40px;
    border-radius: 8px;
    box-shadow: 0 8px 32px rgba(0, 0, 0, 0.1);
    width: 100%;
    max-width: 400px;

    h1 {
      text-align: center;
      margin-bottom: 30px;
      color: #333;
    }

    form {
      display: flex;
      flex-direction: column;
      gap: 16px;

      input {
        padding: 12px;
        border: 1px solid #ddd;
        border-radius: 4px;
        font-size: 14px;

        &:focus {
          outline: none;
          border-color: #667eea;
          box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
        }
      }

      .error {
        color: #f44336;
        font-size: 12px;
        margin-top: -8px;
      }

      button {
        padding: 12px;
        background: #667eea;
        color: white;
        border: none;
        border-radius: 4px;
        font-weight: 600;
        cursor: pointer;
        transition: background 0.3s;

        &:hover:not(:disabled) {
          background: #764ba2;
        }

        &:disabled {
          background: #ccc;
          cursor: not-allowed;
        }
      }
    }
  }
}
```

#### Step 7: Create Auth Guard
**File:** `src/app/core/guards/auth.guard.ts`
```typescript
import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
  constructor(private authService: AuthService, private router: Router) {}

  canActivate(): boolean {
    if (this.authService.isLoggedIn()) {
      return true;
    }
    this.router.navigate(['/login']);
    return false;
  }
}
```

#### Step 8: Configure Routing
**File:** `src/app/app-routing.module.ts`
```typescript
import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';

const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent }, // Create LoginComponent
  { path: 'dashboard', canActivate: [AuthGuard], component: DashboardComponent } // Create DashboardComponent
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
```

#### Step 9: Run Both Backend & Frontend

**Terminal 1 - Backend:**
```bash
cd "C:\Users\HomePC\Desktop\ALL FOLDER\Admin Portal"
# Press F5 or:
dotnet run
# Runs at https://localhost:7028
```

**Terminal 2 - Frontend:**
```bash
cd "C:\Users\HomePC\Desktop\ALL FOLDER\admin-portal-ui"
ng serve
# Runs at http://localhost:4200
```

#### Step 10: Test the Connection

1. **Open browser:** `http://localhost:4200`
2. **Login page loads** (redirected by AuthGuard)
3. **Enter credentials:**
   - Email: `admin@example.com`
   - Password: `password123`
4. **Click "Sign In":**
   - ✅ Frontend sends POST to `https://localhost:7028/api/auth/login`
   - ✅ Backend validates credentials
   - ✅ Backend returns JWT token
   - ✅ Token stored in localStorage
   - ✅ AuthInterceptor injects token to all requests
   - ✅ Redirected to dashboard
5. **Dashboard loads:**
   - ✅ Protected route accessible (AuthGuard allowed navigation)
   - ✅ User is authenticated
   - ✅ Can make API calls with JWT token

---

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────┐
│                  FRONTEND (Angular 17)                  │
│            http://localhost:4200                        │
├─────────────────────────────────────────────────────────┤
│                                                          │
│  LoginComponent ─→ AuthService.login(email, password)  │
│       ↓                            ↓                     │
│   [Form]                    [POST /api/auth/login]      │
│       ↓                            ↓                     │
│   Routes ←──── AuthGuard ←──── AuthInterceptor         │
│       ↓                  (adds JWT token)               │
│   DashboardComponent                                    │
│       ↓                                                  │
│   [Protected Pages]                                     │
│                                                          │
└─────────────────────────────────────────────────────────┘
                            ↓
                    HTTPS/WebSocket
                            ↓
┌─────────────────────────────────────────────────────────┐
│                 BACKEND (.NET 10 API)                   │
│           https://localhost:7028                        │
├─────────────────────────────────────────────────────────┤
│                                                          │
│  AuthController                                         │
│      ↓                                                   │
│  [POST /api/auth/login]                                │
│      ↓                                                   │
│  Validate credentials                                   │
│      ↓                                                   │
│  Generate JWT token (HS256)                            │
│      ↓                                                   │
│  Return token to frontend                              │
│                                                          │
│  For protected routes:                                  │
│  [Authorization: Bearer <token>]                        │
│      ↓                                                   │
│  JwtBearerAuthentication                               │
│      ↓                                                   │
│  Return data from database                             │
│                                                          │
└─────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────┐
│                   DATABASE (SQL Server)                 │
│            (localdb)\mssqllocaldb                       │
│                  AdminPortalDb                          │
├─────────────────────────────────────────────────────────┤
│                                                          │
│  Users Table:  Id, Email, PasswordHash, Role           │
│  Customers Table: Id, Name, Email, Phone              │
│                                                          │
└─────────────────────────────────────────────────────────┘
```

---

## Complete Flow: User Login

```
1. User opens http://localhost:4200
   ↓
2. AuthGuard checks: isLoggedIn() == false
   ↓
3. Router redirects to /login
   ↓
4. LoginComponent loads
   ↓
5. User enters email & password
   ↓
6. User clicks "Sign In"
   ↓
7. AuthService.login(email, password) called
   ↓
8. HTTP POST to https://localhost:7028/api/auth/login
   ↓
9. AuthInterceptor adds headers (Authorization: Bearer <token> if exists)
   ↓
10. Backend AuthController receives request
    ↓
11. Backend validates email/password
    ↓
12. Backend creates JWT token with:
    - Claims: email, userId, role
    - Expires: 2 hours from now
    - Algorithm: HS256
    - Key: SUPER_SECRET_KEY
    ↓
13. Backend returns { token: "eyJ..." }
    ↓
14. Frontend AuthService receives token
    ↓
15. AuthService stores token in localStorage
    ↓
16. AuthService emits currentUser$ = { token, email }
    ↓
17. Router navigates to /dashboard
    ↓
18. AuthGuard checks: isLoggedIn() == true
    ↓
19. Dashboard component loads
    ↓
20. All API requests now include JWT token
    ↓
21. Backend validates JWT on each request
    ↓
22. User can access protected resources
```

---

## Testing the Connection

### Test 1: Login Success
```bash
curl -X POST https://localhost:7028/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"password123"}' \
  -k
```

**Expected Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

### Test 2: Access Protected Route
```bash
# Replace TOKEN with actual JWT from login
curl -X GET https://localhost:7028/api/customers \
  -H "Authorization: Bearer TOKEN" \
  -k
```

### Test 3: Invalid Token
```bash
curl -X GET https://localhost:7028/api/customers \
  -H "Authorization: Bearer INVALID_TOKEN" \
  -k
```

**Expected Response:** 401 Unauthorized

---

## Troubleshooting

### Issue: "CORS policy: Cross origin requests are only supported for protocol schemes"
**Solution:** Ensure backend CORS is configured for `http://localhost:4200`

### Issue: "401 Unauthorized"
**Solution:** Check JWT token is valid and not expired. Frontend should refresh token before expiration.

### Issue: "Cannot connect to API"
**Solution:** Ensure:
- Backend is running at `https://localhost:7028`
- Frontend environment.ts points to correct API URL
- HTTPS certificates are trusted locally

---

## Next Steps

1. ✅ Create dashboard component to display user data
2. ✅ Create customers CRUD pages
3. ✅ Implement SignalR real-time notifications
4. ✅ Create draft management pages
5. ✅ Add report generation features
6. ✅ Deploy to Azure (backend & frontend)

