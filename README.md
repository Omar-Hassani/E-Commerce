# 🛒 E-Commerce Enterprise Platform

A robust, enterprise-grade E-commerce web application built using the modern **.NET Core MVC** framework. This project demonstrates clean architecture, scalable data management, and decoupled business logic tailored for modern online retail.

---

## 🏗️ Architectural & Design Patterns

To ensure high scalability, loose coupling, and clean code maintenance, the platform is engineered using advanced architectural patterns:

* **Repository Pattern:** Decouples the data access layer from the business logic, creating a clean abstraction for database queries.
* **Unit of Work Pattern:** Manages transactions efficiently across multiple repositories, ensuring atomic database persistence, stable order processing, and shopping cart safety.

---

## ⚙️ Core System Features

### 🛍️ 1. Dynamic Shopping Cart & Order Processing
* **State Management:** Handled dynamically via `CartController` and optimized using a specialized ViewModel `ShoppingCartVM`.
* **Data Persistence:** Cart items are tracked and updated seamlessly in the database, preventing data loss during sessions.

### 📦 2. Product & Inventory Management
* Comprehensive database support for managing multi-category products, pricing models, and direct image uploads.

### 🔐 3. Authentication & Security
* Built-in role-based security using **ASP.NET Core Identity** to isolate customer checkout experiences from the management administration panels.

---

## 💻 Tech Stack

* **Back-End Framework:** .NET Core / ASP.NET Core MVC (C#)
* **Data Access Layer:** Entity Framework Core (Code-First approach with Migrations)
* **Database Engine:** SQL Server
* **Front-End UI:** Razor Pages, Bootstrap 5, HTML5, CSS3, and AJAX for async operations
