<h1 align="center">🚀 .NET 10 + React Full-Stack Template</h1>
<p align="center">Auth wired. Docker ready. Just clone and build.</p>
<p align="center">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet">
  <img src="https://img.shields.io/badge/React-19-61DAFB?logo=react">
  <img src="https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker">
</p>

<h2>⚡ Quick Start</h2>
<pre><code>git clone https://github.com/YOUR_USERNAME/WebApiReact.git
cd WebApiReact
docker compose up --build</code></pre>

<table>
<tr><th>Service</th><th>URL</th></tr>
<tr><td>Frontend</td><td>http://localhost:3000 (Docker) / :5173 (dev)</td></tr>
<tr><td>API</td><td>http://localhost:5000</td></tr>
<tr><td>Swagger</td><td>http://localhost:5000/swagger</td></tr>
<tr><td>Health</td><td>http://localhost:5000/health</td></tr>
</table>

<h2>✅ Pre-Built</h2>
<table>
<tr><td><b>Backend</b></td><td><b>Frontend</b></td></tr>
<tr><td>JWT Auth (register/login/refresh/me)</td><td>Login/Register/Dashboard pages</td></tr>
<tr><td>Global exception middleware + traceId</td><td>Protected routes + auth guards</td></tr>
<tr><td>Request logging (method/path/status/duration/IP)</td><td>Zustand auth state management</td></tr>
<tr><td>Serilog (console + daily file rotation)</td><td>Axios with JWT auto-refresh on 401</td></tr>
<tr><td>EF Core auto-migrations on startup</td><td>Tailwind CSS v4 + reusable components</td></tr>
<tr><td>CORS, Health checks, Swagger, Docker</td><td>TypeScript throughout</td></tr>
</table>

<h2>🏗️ Architecture</h2>
<pre>
Frontend (:5173) — React 19 + Vite 6 + Tailwind v4
    │ HTTP (JWT Bearer)
Backend (:5000) — .NET 10 Clean Architecture
    │
    ├── API (Controllers + Middleware)
    ├── Application (Interfaces + DTOs)
    ├── Domain (Entities)
    └── Infrastructure (EF Core + JWT)
    │
Database (:1433) — MS SQL Server 2022
</pre>

<h2>📁 Key Files</h2>
<pre>
<b>Backend/src/</b>
├── <b>API/</b>
│   ├── Controllers/<b>AuthController.cs</b>     ← register, login, refresh, me
│   ├── Middleware/<b>ExceptionMiddleware.cs</b>  ← catches all → {status, detail, traceId}
│   ├── Middleware/<b>RequestLoggingMiddleware.cs</b> ← logs every request
│   └── <b>Program.cs</b>                         ← pipeline: Exception → Logging → CORS → Auth
├── <b>Application/</b>
│   ├── Interfaces/IApplicationDbContext.cs
│   ├── Interfaces/ITokenService.cs
│   └── DTOs/Auth/AuthDtos.cs
├── <b>Domain/Entities/</b>
│   ├── User.cs        ← IdentityUser&lt;Guid&gt; + ISoftDeletable
│   ├── Role.cs        ← IdentityRole&lt;Guid&gt;
│   └── UserRole.cs    ← join table
└── <b>Infrastructure/</b>
    ├── Data/<b>ApplicationDbContext.cs</b>
    ├── Authentication/<b>JwtTokenService.cs</b>  ← HS256, 15min access, refresh rotation
    └── Services/CurrentUserService.cs

<b>Frontend/src/</b>
├── api/<b>client.ts</b>           ← Axios + JWT interceptor + auto-refresh on 401
├── store/<b>authStore.ts</b>      ← Zustand: user, isAuthenticated, loading
├── components/
│   ├── Button.tsx, Input.tsx
│   └── <b>Layout.tsx</b>           ← Nav bar + Outlet
├── pages/
│   ├── Login.tsx, Register.tsx
│   └── Dashboard.tsx
└── <b>App.tsx</b>                ← Router + ProtectedRoute + PublicRoute
</pre>

<h2>🔧 How to Add Your Feature</h2>
<ol>
<li>Add Entity → <code>Backend/src/Domain/Entities/</code></li>
<li>Add DTO → <code>Backend/src/Application/DTOs/</code></li>
<li>Add Controller → <code>Backend/src/API/Controllers/</code></li>
<li>Add Page → <code>Frontend/src/pages/</code></li>
<li>Add Route → <code>Frontend/src/App.tsx</code></li>
</ol>

<details>
<summary><b>🤖 AI CONTEXT — Copy-paste this for any AI</b></summary>
<pre>
=== FULL PROJECT CONTEXT: WebApiReact (.NET 10 + React 19) ===

<b>BACKEND KEY FILES:</b>
- AuthController.cs: POST /api/auth/register, /login, /refresh, GET /api/auth/me
- ExceptionMiddleware.cs: Catches all exceptions → {status, detail, traceId}
- RequestLoggingMiddleware.cs: Logs method/path/status/duration/IP/user
- Program.cs: Pipeline = ExceptionHandler → RequestLogging → CORS → Auth → Controllers
- User.cs: IdentityUser&lt;Guid&gt; + FirstName, LastName, RefreshToken, RefreshTokenExpiry, Provider, IsActive, IsDeleted
- ApplicationDbContext.cs: IdentityDbContext&lt;User, Role, Guid&gt;, soft-delete on User
- JwtTokenService.cs: HS256, 15min access token, 64-byte refresh token, ValidateToken()

<b>FRONTEND KEY FILES:</b>
- client.ts: Axios instance at VITE_API_URL (default http://localhost:5000), JWT interceptor + auto-refresh
- authStore.ts: Zustand store (user, isAuthenticated, loading, login, register, logout, checkAuth)
- App.tsx: BrowserRouter, ProtectedRoute (redirects /login), PublicRoute (redirects /)
- Layout.tsx: Nav bar with user email + logout, &lt;Outlet&gt;

<b>PACKAGES:</b>
Backend: MediatR, FluentValidation, EF Core SqlServer, Identity, JwtBearer, Serilog, Swagger, HealthChecks
Frontend: react-router-dom, zustand, axios, tailwindcss v4, lucide-react, clsx, tailwind-merge

<b>CONFIG:</b>
appsettings.json: ConnectionStrings:DefaultConnection (LocalDB), Jwt:Secret/Issuer/Audience
.env: VITE_API_URL=http://localhost:5000
docker-compose.yml: sqlserver(:1433) + api(:5000→8080) + frontend(:3000→80)

<b>ALREADY BUILT (DO NOT REBUILD):</b>
Auth endpoints, global exception handler, request logger, Serilog, auto-migrations, CORS, health checks, Swagger, Docker, protected routes, Zustand auth, Axios interceptors

<b>MY REQUEST:</b> [Describe your issue or feature here]
</pre>
</details>

<h2>🐳 Docker</h2>
<pre><code>docker compose up --build</code></pre>
<table>
<tr><th>Service</th><th>Image</th><th>Port</th></tr>
<tr><td>Database</td><td>mssql/server:2022-latest</td><td>1433</td></tr>
<tr><td>API</td><td>.NET 10 ASP.NET</td><td>5000</td></tr>
<tr><td>Frontend</td><td>nginx:alpine</td><td>3000</td></tr>
</table>
