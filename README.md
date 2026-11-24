# Laboratory Equipment Inventory

A Windows desktop system (C#, Windows Forms, Guna.UI2) for tracking laboratory equipment:
equipment records, borrowing and returning, maintenance and calibration, borrowers, and reports.
Data is stored in MySQL/MariaDB (XAMPP).

## Requirements

- Windows 10 or 11
- Visual Studio 2022 with the ".NET desktop development" workload
- .NET 9 SDK
- XAMPP (Apache is optional, MySQL/MariaDB is required)

## Database setup

1. Start **MySQL** in the XAMPP Control Panel.
2. Create the database and tables by running the script in `database/LabInventory_schema.sql`
   (phpMyAdmin > Import, or `mysql -u root < database/LabInventory_schema.sql`).
   It also adds the starter categories and locations.
3. Create a limited account for the app (use your own password):

   ```sql
   CREATE USER 'lab_app'@'localhost' IDENTIFIED BY 'your-own-password';
   GRANT SELECT, INSERT, UPDATE, DELETE ON lab_inventory.* TO 'lab_app'@'localhost';
   FLUSH PRIVILEGES;
   ```

4. In `WinFormsApp2/`, copy `dbsettings.example.json` to `dbsettings.json` and put that password in it.
   `dbsettings.json` is ignored by Git on purpose, so it is never uploaded.

## First login

The script does not create any users (no passwords are stored in this repository).
Add the first Admin yourself: generate a password hash and insert a row into the `users` table
(set `role = 'Admin'`, `is_active = 1` and `approved_at = NOW()`).
Passwords use PBKDF2-SHA256 in the format `PBKDF2-SHA256$iterations$salt$hash`
(see `WinFormsApp2/Security.cs`).

## Accounts

- There is no self-service sign-up: accounts are created by whoever manages the database.
- Admins get a **Users** screen to disable or re-enable accounts, change roles, and set a new password.
  The last active Admin can't be disabled or demoted.
- Staff accounts can't delete records, open the Users screen, or view the audit log.

## Run

Open `WinFormsApp2.sln` in Visual Studio and press **F5**.

## Borrower IDs

Each type of borrower has its own ID format, checked when saving: **Student** `SD-<school number>` (for example
`SD-2025-0101`), **Teacher** `TCH-<number>` (for example `TCH-1001`), **Staff** `ADM-<number>` (for example `ADM-2001`).
Picking a type on the Borrowers screen fills in the prefix.

## Categories and locations

On the **Equipment** screen, click **Categories / Locations** to add, rename and delete them. A category or location
that equipment still uses can't be deleted (change those items first), and only an Admin can delete.

## Importing equipment from a CSV file

On the **Equipment** screen, click **Template** and save the Excel template (`.xlsx`). Excel itself stops bad entries
in it: `purchase_date` accepts real dates only (1950 up to today), `status` and `condition` are drop-down lists,
`category` and `location` offer what is already in the system, and `quantity` and `purchase_cost` accept numbers only.
Fill it in, save, then click **Import file** and choose the `.xlsx` (a `.csv` file works too).
A preview shows how many rows are ready and lists any problems before anything is saved.

- Required columns: `asset_tag`, `name`, `category`. Optional: `location`, `status`, `condition`, `brand`, `model`,
  `serial_no`, `quantity`, `purchase_date`, `purchase_cost`, `supplier`, `notes`.
- Rows with problems (empty required values, unknown status, duplicate `asset_tag`, bad dates or numbers) are skipped
  and listed; the good rows are saved together, or not at all if something goes wrong.
- `purchase_date` must be a real date written as `yyyy-MM-dd` (for example `2024-06-15`) and not in the future.
  Ambiguous dates such as `6/15/2024`, Excel date numbers, and dates with a time are refused, and the preview
  explains how to fix them. The preview also explains problems with the file itself (an `.xlsx` saved instead of CSV,
  missing or unknown columns, wrong text encoding).
- Unknown categories and locations are created automatically.

## Roles

- **Admin**: everything, including deleting records and viewing the audit log.
- **Staff**: can view, issue and return equipment, and log maintenance, but cannot delete records or view the audit log.
