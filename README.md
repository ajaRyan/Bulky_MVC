# Bulky Book Store (ASP.NET Core MVC)

An e-commerce bookstore web application built with ASP.NET Core MVC and Entity Framework Core using an N-tier Repository and Unit of Work architecture. It separates customer storefront, cart/checkout, and admin inventory, company, user role, and order workflows.

> Note on origin: The core storefront and N-tier CRUD structure were built following a guided .NET MVC course, then upgraded to .NET 10 LTS and extended independently (see "Self-Added Extensions & Fixes" below).

## Verified Features

- Customer catalog home page with book search (title, author, ISBN) and category filtering
- Product details view and session-backed shopping cart (increment, decrement, remove, checkout summary)
- ASP.NET Core Identity authentication with seeded roles (`Admin`, `Employee`, `Company`, `Customer`) and optional Facebook OAuth login
- Admin management for Categories, Products (with image upload), Companies, and Orders (`InProcess`, `Shipped`, `Cancelled`, `Printable Invoice`)
- Completed User Management (role/company assignment via `UserManager` and lock/unlock toggle with anti-self-lockout protection)

### Self-Added Extensions & Fixes

- Catalog search & category filter (`HomeCatalogVM`, `HomeController.Index`)
- Printable Order Invoice view (`/Admin/Order/Invoice/{id}`) with owner/staff authorization guard
- Completed `UserManagement.ManageUserRole` POST workflow, company conditional dropdown, and anti-self-lockout protection
- Fixed cart persistence on existing item increment, cart cleanup on checkout, `UpdateOrder` redirect bug, and optional image replacement on `ProductController.Upsert`
- Externalized third-party secrets (Facebook OAuth, TinyMCE) out of source files into configuration/User Secrets
- Added `Bulky.Tests` integration and controller test suite (9 tests)

## Tech Stack

- Runtime & SDK: `.NET 10.0` (LTS)
- Web Framework: ASP.NET Core MVC & Razor Pages
- ORM & Identity: Entity Framework Core `10.0.16`, ASP.NET Core Identity `10.0.16`
- Database: Microsoft SQL Server / LocalDB (`MSSQLLocalDB`)
- Frontend Assets: Bootstrap, DataTables, Toastr, SweetAlert2
- Testing: `xUnit 2.9.3`, `Microsoft.AspNetCore.Mvc.Testing 10.0.16`, `Microsoft.EntityFrameworkCore.Sqlite 10.0.16`

## Screenshots

Screenshots are not yet included in this branch. Capture and place them under `docs/screenshots/`:

- `docs/screenshots/home-catalog.png` - Customer catalog with search and category filter
- `docs/screenshots/cart-summary.png` - Shopping cart and checkout summary
- `docs/screenshots/admin-orders.png` - Admin order management table and order details
- `docs/screenshots/order-invoice.png` - Printable order invoice view
- `docs/screenshots/user-management.png` - Admin user lock/unlock and role management

```markdown
![Catalog Home](docs/screenshots/home-catalog.png)
![Order Invoice](docs/screenshots/order-invoice.png)
```

## Prerequisites & Setup

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (tested on `10.0.401`)
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) or SQL Server Express

### Installation

```bash
git clone <your-repo-url>
cd Bulky_MVC
dotnet restore Bulky.sln
```

### Configuration

Copy `BulkyWeb/appsettings.Example.json` (or `.env.example`) as a reference. By default, `BulkyWeb/appsettings.json` points to local SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=Bulky_MVC_Dev;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Optional third-party integrations (only needed if you want Facebook login or TinyMCE rich text editor):

```bash
cd BulkyWeb
dotnet user-secrets set "Authentication:Facebook:AppId" "YOUR_APP_ID"
dotnet user-secrets set "Authentication:Facebook:AppSecret" "YOUR_APP_SECRET"
dotnet user-secrets set "ExternalServices:TinyMceApiKey" "YOUR_TINYMCE_KEY"
```

### Database Setup & Running

EF Core migrations and seed data (`DbInitializer`) run automatically on startup against the configured `DefaultConnection`. To run locally:

```bash
dotnet run --project BulkyWeb/BulkyWeb.csproj
```

*(A separate `BulkyWebRazor_Temp` Razor Pages practice project is also included in the repository and upgraded to `.NET 10.0`.)*

## Folder Structure

```text
.
├── Bulky.Models/           # Domain entities, Identity extensions, ViewModels
├── Bulky.Utility/          # Constants (SD) and EmailSender stub
├── Bulky.DataAccess/       # ApplicationDbContext, Migrations, Repository, UnitOfWork, DbInitializer
├── BulkyWeb/               # ASP.NET Core MVC web app (Admin & Customer areas, Identity UI)
├── Bulky.Tests/            # xUnit integration & controller tests (SQLite in-memory)
├── BulkyWebRazor_Temp/     # Standalone Razor Pages category exercise (not in Bulky.sln)
├── .env.example            # Example environment variable configuration
└── Bulky.sln               # Main solution file
```

## Running Tests

The automated test suite uses `WebApplicationFactory` and an isolated in-memory SQLite database (no local SQL Server required):

```bash
dotnet test Bulky.sln
```
