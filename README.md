# 📦 StockMate — Smart Inventory Management System

A full-stack inventory management solution built with **C# (.NET 8)**, featuring a **REST API**, **WinForms desktop UI**, **SQL Server** database, and **Docker** deployment.

---

## 🏗️ Architecture

```
StockMate/
├── StockMateAPI/          ← ASP.NET Core Web API (Backend)
│   ├── Controllers/       ← Auth, Products, Stock, Suppliers
│   ├── Models/            ← OOP class hierarchy
│   ├── Services/          ← Business logic layer
│   ├── DTOs/              ← Request/Response models
│   ├── Data/              ← EF Core DbContext
│   ├── Dockerfile         ← API container definition
│   └── appsettings.json
├── StockMateUI/           ← WinForms Desktop Client
│   ├── Forms/             ← Login, Dashboard, Products, Stock, Suppliers
│   ├── Services/          ← ApiClient (HttpClient wrapper)
│   └── Helpers/           ← Session management
├── database/
│   └── setup.sql          ← Manual DB setup script (optional)
├── docker-compose.yml     ← Multi-container: API + SQL Server
└── README.md
```

---

## 🎯 OOP Design Highlights

| Principle     | Implementation |
|---------------|----------------|
| **Abstraction** | `BaseEntity`, `Person` abstract classes |
| **Inheritance** | `User : Person`, `Supplier : Person`, `StockInTransaction : StockTransaction` |
| **Polymorphism** | `StockTransaction.Apply()` overridden in `StockIn`, `StockOut`, `Adjustment` subclasses |
| **Encapsulation** | Business logic in model methods: `IsLowStock()`, `GetTotalValue()`, `Apply()` |

---

## 🚀 Quick Start with Docker

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Run the full stack (API + Database)

```bash
# Clone/extract project
cd StockMate

# Build and start all containers
docker-compose up --build

# API will be available at:
# http://localhost:5000
# Swagger UI: http://localhost:5000/swagger
```

> ⏱️ First run takes ~2 minutes for SQL Server to initialize. The API waits for DB health check automatically.

### Stop containers

```bash
docker-compose down

# To also remove database volume:
docker-compose down -v
```

---

## 🖥️ Running the WinForms UI

> Requires Windows + .NET 8 SDK

```bash
cd StockMateUI
dotnet run
```

**Default Credentials:**
| Field | Value |
|-------|-------|
| Username | `admin` |
| Password | `Admin@123` |

---

## 🔌 API Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/auth/login` | Login, get JWT | ❌ |
| GET | `/api/products` | List all products | ✅ |
| POST | `/api/products` | Create product | Admin |
| PUT | `/api/products/{id}` | Update product | Admin |
| DELETE | `/api/products/{id}` | Soft delete | Admin |
| GET | `/api/suppliers` | List suppliers | ✅ |
| POST | `/api/suppliers` | Add supplier | Admin |
| POST | `/api/stock/transaction` | Process stock in/out | ✅ |
| GET | `/api/stock` | Transaction history | ✅ |
| GET | `/api/stock/dashboard` | Dashboard stats | ✅ |

Full documentation: **http://localhost:5000/swagger**

---

## 🐳 Docker Details

### Single container (API only)

```bash
cd StockMateAPI
docker build -t stockmate-api .
docker run -p 5000:5000 \
  -e ConnectionStrings__DefaultConnection="Server=host.docker.internal,1433;..." \
  stockmate-api
```

### Multi-container (Recommended)

```bash
docker-compose up --build
```

The `docker-compose.yml` defines:
- **`db`** service: SQL Server 2022 Express with persistent volume
- **`api`** service: ASP.NET Core API, waits for DB health check

---

## 🗃️ Database

EF Core handles migrations automatically on startup. If you prefer manual setup, run `database/setup.sql` against your SQL Server instance.

**Tables:** `Users`, `Suppliers`, `Products`, `StockTransactions`

---

## ✅ Features

- 🔐 JWT Authentication (Admin / Staff roles)
- 📦 Full Product CRUD with categories & supplier linking
- 🔄 Stock In / Stock Out / Adjustment transactions (polymorphic)
- ⚠️ Low stock & out-of-stock alerts on dashboard
- 🏭 Supplier management with product count
- 📊 Dashboard with inventory stats and total value
- 🐳 Dockerized deployment with Docker Compose
- 📖 Swagger UI for API testing

---

## 👨‍💻 Developer

**Taimoor Arshad** — BSCS 6th Semester, KICSIT  
Open-Ended Lab: Containerized Full-Stack Application (C# + Docker)
