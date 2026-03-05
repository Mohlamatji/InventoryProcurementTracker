# Inventory & Procurement Tracker

This is a skeleton ASP.NET MVC project that demonstrates the structure of an Inventory and Procurement Tracking system.  
It is designed to showcase knowledge of the MVC pattern, Entity Framework Core, and clean project organization.

## 📂 Project Structure
- **Models/** → Entity classes (Asset, Stock, Procurement, User)
- **Controllers/** → MVC controllers (AssetsController, StockController, ProcurementController, UsersController)
- **Views/** → Razor views (Index pages + Shared layout)
- **Data/** → ApplicationDbContext for Entity Framework Core
- **Services/** → Business logic (EmailService, StockAlertService)
- **Startup.cs / Program.cs** → Application configuration
- **appsettings.json** → Database and app settings

## 🚀 Features (Skeleton Only)
- CRUD structure for Assets, Stock