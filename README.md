# Livestock Management System (LMS) Group Project

A cross-platform **Livestock Management System** desktop/mobile application built with **.NET MAUI** and **C#** for COMP609 Application Development (Assignment Two).

The app connects to a SQLite database (`FarmData.db`) to manage farm livestock (`Cow` and `Sheep`), calculate daily income/costs/taxes/profits, filter records, forecast future investment profits, and perform full CRUD operations through a GUI.

## Features
- **Display All Livestock:** Loads `Cow` and `Sheep` records from `FarmData.db` into object models and displays them in a structured columnar GUI table/grid.
- **Query & Filter:** Filter livestock by type (`All`, `Cow`, `Sheep`) and colour (`All`, `Black`, `Red`, `White`) with input validation. Displays count, percentage, daily tax, profit/loss, average weight, and total produce (milk/wool).
- **Farm Statistics:**
  - Monthly (30-day) government tax
  - Total daily farm profit/loss
  - Average weight of all livestock
  - Average daily profit per cow vs. per sheep and profitability comparison
- **Profit Forecast:** Estimates additional daily profit based on user-specified quantity and livestock type (`Cow` / `Sheep`).
- **CRUD Operations:**
  - **Insert:** Add new `Cow` or `Sheep` records (auto-generated `Id`) synced to both database and GUI.
  - **Update:** Load existing record values by `Id`, validate edits, and update both database and GUI.
  - **Delete:** Remove livestock records by `Id` from both database and GUI.

### Optional Challenges Implemented
*(Remove any items you did not implement)*
- [ ] **Async/Await:** Asynchronous database operations for responsive UI
- [ ] **Data Visualisation:** Charts (bar/pie/line) for livestock overview
- [ ] **Advanced Sorting:** Descending sort by weight, colour, cost, or profit
- [ ] **Data Export:** Export query results, stats, or forecasts to `.txt`
- [ ] **Custom Popups:** Styled dialog popups instead of default `DisplayAlert`
- [ ] **MVVM Pattern:** Separation of View and ViewModel (e.g., `CommunityToolkit.Mvvm`)

## Business Logic & Calculations
| Item | Value / Formula |
|---|---|
| **Cow milk selling price** | \$9.40 / kg |
| **Sheep wool selling price** | \$6.20 / kg |
| **Government tax** | \$0.02 / kg per day |
| **Income (daily)** | Produce amount (milk or wool) × selling price |
| **Cost (daily)** | Daily expense + government tax |
| **Profit / Loss (daily)** | Income − Cost |

## Database Schema (`FarmData.db`)
- **Cow:** `Id`, `Expense`, `Weight`, `Colour`, `Milk`
- **Sheep:** `Id`, `Expense`, `Weight`, `Colour`, `Wool`

## Tech Stack & Architecture
- **Framework:** .NET MAUI
- **Language:** C#
- **Database:** SQLite (`FarmData.db`)
- **Design Principles:** Abstract base class (`Animal` / `Livestock`), polymorphism (`CalculateIncome()`, `CalculateProduce()`, etc.), input validation, and clean/DRY code.

