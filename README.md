# Exam Project (Desktop & Web)

Mini-project submitted for the December 1 exam assignment, demonstrating a C# Windows Forms desktop application and a web application (PHP, JavaScript, TypeScript, AJAX) backed by a MySQL database.

## Folder Structure

- `DesktopApp/` — C# Windows Forms application
- `WebApp/` — PHP backend, TypeScript/JavaScript frontend, and AJAX requests
- `Database/` — MySQL database export (`.sql`) *(to be added prior to final submission)*

## Tech Stack

- **Database:** MySQL
- **Desktop App:** C# (Windows Forms), `MySql.Data`
- **Web App:** PHP (PDO), TypeScript (compiled to JavaScript), AJAX

## Setup Instructions

1. **Database:**
   - Start MySQL (e.g., via XAMPP).
   - Create database `mini_shop_db` and import the `.sql` file from `Database/` (or run the schema/seed scripts).
   - Default local connection assumes `localhost`, user `root`, and no password.

2. **Desktop App (C#):**
   - Open the solution/project inside `DesktopApp/` in Visual Studio.
   - Restore NuGet packages (`MySql.Data`) if needed and run (`F5`).

3. **Web App (PHP + TypeScript):**
   - Place or serve `WebApp/` through your local PHP/Apache server.
   - Compile TypeScript files (`tsc`) into the JavaScript output folder when making `.ts` changes.

## Progress Notes

- Initial repository and `.gitignore` configured.
- MySQL `mini_shop_db` schema and sample menu items created.
- C# Windows Forms app connected to MySQL (`MySql.Data`) with:
  - Automatic product loading on startup and read-only grid selection
  - Transactional order placement writing to `orders` and `order_items`
  - Menu / Orders view toggle with order controls disabled while inspecting past orders
