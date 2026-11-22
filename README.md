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

## Roles

- **Admin**: everything, including deleting records and viewing the audit log.
- **Staff**: can view, issue and return equipment, and log maintenance, but cannot delete records or view the audit log.
