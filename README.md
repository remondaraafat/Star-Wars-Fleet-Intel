# 🌌 Star Wars Fleet Intel

A full-stack app that consumes the [Star Wars API (SWAPI)](https://swapi.dev/) and presents starship intel through a **.NET API** and an **Angular** frontend, built to practise clean architecture and design patterns in a realistic codebase.

🔗 **Live API (Swagger):** http://starwars.runasp.net/index.html

```
Star-Wars-Fleet-Intel/
├── backend/            # .NET API (Domain, Application, Infrastructure, API, Tests)
└── angular-frontend/   # Angular 20 app
```

---

## ⚙️ Backend: .NET API

### Architecture & design patterns
- **Clean / Onion architecture**: separate Domain, Application and Infrastructure layers
- **Facade**: `SwapiFacade` hides the details of talking to SWAPI
- **Chain of Responsibility**: validation and enrichment pipeline for starship data
- **Strategy**: pluggable currency conversion (Galactic Credits 💳)
- **Decorator**: runtime ship modifications (Shield Boost, Targeting Computer)

### Performance & reliability
- **Object pooling** for frequently created objects
- `IHttpClientFactory` for HTTP connection management
- Global exception handling with **ProblemDetails (RFC 7807)**
- Structured logging with **Serilog** and `BeginScope` for request correlation

### Testing & validation
- Unit and integration tests (`StarWars.Application.Tests`)
- Request validation with **FluentValidation**
- Test data from **AutoFixture** and **Bogus**

### Run

```bash
cd backend/API
dotnet restore
dotnet run
```

API at `https://localhost:5001` or `http://localhost:5000`.

---

## 🖥 Frontend: Angular

### Architecture & practices
- Standalone components
- **Angular Signals** for state management
- `ChangeDetectionStrategy.OnPush` for efficient rendering

### Functionality
- Starship list (name, model, manufacturer)
- Reactive search filter
- Detail view / modal for a selected starship

### Styling
- **7-1 SCSS architecture** and **BEM** naming
- Responsive UI

### Testing
- Component tests for user interactions and template rendering

### Run

```bash
cd angular-frontend
npm install
ng serve      # http://localhost:4200
ng test       # runs tests in Chrome
```

---

## 🛠 Tech Stack

`.NET` · `ASP.NET Core Web API` · `Serilog` · `FluentValidation` · `xUnit` · `AutoFixture` · `Bogus` · `Angular 20` · `Signals` · `SCSS` · `TypeScript`
