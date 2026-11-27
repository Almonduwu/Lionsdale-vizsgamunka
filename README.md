# Exam Project (Desktop & Web)

Project submitted for the December 1 exam assignment, demonstrating a C# Windows Forms desktop application and a web application (PHP, JavaScript, TypeScript, AJAX) backed by a MySQL database.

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
  - Configure an Apache `Alias` for `/webapp` pointing to `WebApp/` (`Require all granted`) and restart Apache.
  - Compile TypeScript files (`npx tsc` inside `WebApp/`) into `WebApp/js/` when making `.ts` changes.
  - Open `http://localhost/webapp/index.html` in the browser.

## Progress Notes

- Initial repository and `.gitignore` configured.
- MySQL `mini_shop_db` schema and sample menu items created.
- C# Windows Forms app connected to MySQL (`MySql.Data`) with:
  - Automatic product loading on startup and read-only grid selection
  - Transactional order placement writing to `orders` and `order_items`
  - Menu / Orders view toggle with order controls disabled while inspecting past orders
- Web app backend (`db.php`, `get_products.php`, `get_orders.php`, `place_order.php`) implemented using PDO and database transactions.
- TypeScript frontend (`src/app.ts` compiled to `js/app.js`) wired up with AJAX (`fetch`) for menu loading, order creation, and switching between Menu and Orders views (with order controls disabled on the Orders view).
- Verified Apache `/webapp` alias serving and HTTP `200` AJAX/UI behavior in browser DevTools.

## Made by:
- Angeli János
- Darabos Lénárd Dávid