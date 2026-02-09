# Quick Start Guide

## 5-Minute Setup

### 1. Open Project
```bash
cd "c:\Users\HomePC\Desktop\ALL FOLDER\Admin Portal"
```

### 2. Update Database Connection
Edit `AdminPortal.API/appsettings.json`:
```json
"ConnectionStrings": {
  "Default": "Server=YOUR_SERVER;Database=AdminPortalDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### 3. Create Database
```bash
cd AdminPortal.Infrastructure
dotnet ef migrations add InitialMigration
dotnet ef database update
cd ..
```

### 4. Run API
```bash
cd AdminPortal.API
dotnet run
```

### 5. Test in Browser
- **Swagger UI:** https://localhost:7001/swagger
- **Login API:** POST `/api/auth/login`
- **SignalR Hub:** ws://localhost:7001/hubs/notifications

---

## Available Endpoints

### Authentication
```bash
# Login
curl -X POST https://localhost:7001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"password"}'
```

### Real-time (SignalR)
```javascript
// JavaScript Client
const connection = new signalR.HubConnectionBuilder()
  .withUrl("https://localhost:7001/hubs/notifications")
  .withAutomaticReconnect()
  .build();

connection.on("ReceiveMessage", (message) => {
  console.log("Message:", message);
});

connection.start();
```

---

## Project Structure

```
AdminPortal/
├── AdminPortal.Core/           # Business entities
│   └── Entities/
│       ├── User.cs
│       └── Customer.cs
├── AdminPortal.Infrastructure/ # Data access
│   └── Data/
│       └── AppDbContext.cs
└── AdminPortal.API/           # Web API
    ├── Controllers/
    │   └── AuthController.cs
    ├── DTOs/
    │   └── LoginDto.cs
    ├── Hubs/
    │   └── NotificationHub.cs
    ├── Services/
    │   └── CustomerReport.cs
    ├── Program.cs
    └── appsettings.json
```

---

## Common Tasks

### Add New Entity
1. Create in `AdminPortal.Core/Entities/YourEntity.cs`
2. Add to `AppDbContext.cs`: `public DbSet<YourEntity> YourEntities => Set<YourEntity>();`
3. Run migration:
   ```bash
   dotnet ef migrations add Add{YourEntity}
   dotnet ef database update
   ```

### Add New Controller
1. Create in `AdminPortal.API/Controllers/YourController.cs`
2. Inject `AppDbContext`
3. Add your endpoints

### Send Real-time Notification
```csharp
// In your controller
[Inject] private IHubContext<NotificationHub> _hubContext;

await _hubContext.Clients.All.SendAsync("ReceiveMessage", "Your message");
```

### Generate PDF Report
```csharp
var customers = await _dbContext.Customers.ToListAsync();
var report = new CustomerReport(customers);
var pdf = report.GenerateDocument();
return File(pdf, "application/pdf", "report.pdf");
```

---

## Troubleshooting

| Issue               | Solution                                      |
| ------------------- | --------------------------------------------- |
| Connection timeout  | Check connection string in `appsettings.json` |
| JWT errors          | Verify `Jwt:Key` matches in `Program.cs`      |
| CORS errors         | Check `AddCors` policy allows your origin     |
| Database not found  | Run `dotnet ef database update`               |
| Port already in use | Change port in `launchSettings.json`          |

---

## Development Commands

```bash
# Build solution
dotnet build

# Build for production
dotnet build --configuration Release

# Run API
dotnet run

# Run tests
dotnet test

# Create migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Remove last migration
dotnet ef migrations remove

# View migrations
dotnet ef migrations list

# Clean solution
dotnet clean
```

---

## Angular 17 Integration Example

```typescript
// login.service.ts
import { HttpClient } from '@angular/common/http';

@Injectable()
export class LoginService {
  constructor(private http: HttpClient) {}

  login(email: string, password: string) {
    return this.http.post('/api/auth/login', { email, password });
  }
}

// app.component.ts
export class AppComponent implements OnInit {
  constructor(private hubConnection: SignalRService) {}

  ngOnInit() {
    this.hubConnection.startConnection();
    
    this.hubConnection.addReceiveMessageListener((message) => {
      console.log('Real-time message:', message);
    });
  }
}

// signalr.service.ts
import * as signalR from '@microsoft/signalr';

@Injectable()
export class SignalRService {
  private hubConnection: signalR.HubConnection;

  startConnection() {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('https://localhost:7001/hubs/notifications')
      .withAutomaticReconnect()
      .build();

    this.hubConnection.start().catch(err => console.error(err));
  }

  addReceiveMessageListener(callback: (message: string) => void) {
    this.hubConnection.on('ReceiveMessage', callback);
  }
}
```

---

## Production Checklist

- [ ] Change JWT key to secure value
- [ ] Use secrets manager for sensitive data
- [ ] Configure CORS for specific domains
- [ ] Enable HTTPS only
- [ ] Set up logging (Application Insights)
- [ ] Configure database backups
- [ ] Set up monitoring & alerts
- [ ] Implement rate limiting
- [ ] Add input validation
- [ ] Hash passwords with BCrypt
- [ ] Add unit tests
- [ ] Performance testing
- [ ] Security testing

---

**Next Steps:**
1. Read [README.md](README.md) for full project overview
2. Check [ARCHITECTURE.md](ARCHITECTURE.md) for detailed diagrams
3. Start developing your features!

---

**Questions?** See the main README.md or create an issue on GitHub.
