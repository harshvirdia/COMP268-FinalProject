# Inventory Management Dashboard – Wide World Importers

## About WWI-API

This project is an Inventory Management Dashboard for Wide World Importers. It is developed as part of COMP268 – Enterprise Application Development 2 at Saskatchewan Polytechnic.

The application uses ASP.NET Core Web API and SQL Server to retrieve inventory information.

## The Development Team

- Harsh Viradiya – Developer
- Deep Patel – Operations Specialist

**Team Name:** Digital Duo


## Project Vision

The main goal of this project is to help warehouse managers check available products, view stock quantities, and identify products that are running low.

The dashboard will make inventory information easier to access and help warehouse managers make better stock-related decisions.

## Current Features

### View Current Stock Levels

The Stock Items API currently supports:

- Displaying stock item IDs.
- Displaying stock item names.
- Showing quantities available on hand.
- Searching stock items by ID.
- Searching stock items by product name.

### API Endpoints

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/StockItems` | Get all stock items |
| GET | `/api/StockItems/search/{searchTerm}` | Search by ID or product name |
| GET | `/dbtest` | Check database connection |

## Database

The project uses the Wide World Importers sample database from Microsoft SQL Server.

The stock information comes from:

- `Warehouse.StockItems`
- `Warehouse.StockItemHoldings`

The application retrieves the product name and quantity on hand using the stock item ID.

## Technologies Used

- C#
- ASP.NET Core Web API
- .NET 9
- SQL Server
- Entity Framework Core
- Swagger
- GitHub
- GitHub Actions

## Branching Convention

- `main` – Main project branch.
- `feature/<feature-name>` – Used for developing new features.
- Pull requests are used to review changes before merging into the main branch.

## How to Run the Project

1. Clone the GitHub repository.
2. Open `WWI.WebAPI.sln` in Visual Studio 2022.
3. Make sure SQL Server and the Wide World Importers database are installed.
4. Update the database connection string in `appsettings.json` for your local SQL Server.
5. Restore NuGet packages.
6. Build and run the project.
7. Open `/swagger` in your browser to test the API endpoints.

## Testing Results

The Stock Items API was tested successfully using Swagger.

- GET /api/StockItems – Successfully retrieves stock items.
- GET /api/StockItems/search/106 – Successfully searches by StockItemID.
- GET /api/StockItems/search/Alien officer hoodie – Successfully searches by product name.
- GET /dbtest – Database connection confirmed.
- Manual GitHub Actions workflow trigger tested successfully on the main branch.

GitHub Actions completed successfully, including the build and formatting checks.

## Project Status

The View Current Stock Levels API has been implemented and tested successfully.

Additional inventory features can be developed in future iterations.
