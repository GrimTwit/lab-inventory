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

## Laboratories

The **Laboratories** tab sets up the laboratories (Laboratory 1 to 6 to start with; add, rename or delete more).
Each laboratory has a tag prefix (for example `LAB1`) and holds its basic equipment: desktop, monitor, keyboard and mouse.
**Add units...** creates any number of units of one type, each with its own tag such as `LAB1-PC-001`, `LAB1-MON-001`,
`LAB1-KB-001`, `LAB1-MS-001`. Units are ordinary equipment records (location = the laboratory), so they can be
borrowed and sent for maintenance like anything else. Only Admins can delete laboratories or units; a laboratory
must be empty first, and units with loan or maintenance history should be set to Disposed instead.

Two search boxes filter as you type: one above the laboratory list (name, tag prefix, description) and one above
the unit list (tag, type, status, condition). Several words must all match, for example `mouse available`.

### Moving units

To move named items (for example `LAB2-MS-001`), pick the laboratory, leave the unit list with nothing selected and
click **Move...**: choose the destination, then tick the units by tag. The quantity boxes (for example 2 monitors,
2 keyboards, 1 mouse) are a shortcut that ticks the first units of a type, and you can then tick or untick any
specific unit. You can also select units in the list itself and click **Move...** to move exactly those. The
confirmation and the history name every unit that moved. Staff and Admins can both move units. Borrowed units can't be moved (return them first),
and if any selected unit can't move, none do. The unit's location updates straight away, so both laboratories'
counts change, and every move is recorded (who, when, from, to, why). **History** shows the moves of the selected
unit, or of the whole laboratory when no unit is selected. A unit keeps its original tag after moving.

### Transfers to another institute

An Admin selects a laboratory and clicks **Transfer out...**, ticks the units by tag, and enters the institute, the
date, an optional reference number and reason, and an optional supporting document (PDF, PNG or JPG). The units get the
status **Transferred**, leave the laboratory counts and are locked on the Equipment screen, but their records stay.
The document is stored in the database with the transfer. **Transfers...** lists every transfer (flagged "no document"
when none was attached), opens its document, and lets an Admin **Receive back** units into any location. Borrowed units
can't be transferred.

Documents are limited by MySQL's `max_allowed_packet`. This project's XAMPP `my.ini` sets it to 16M (the default of 1M
is too small for scans); the app accepts documents up to 8 MB or that limit, whichever is smaller.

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
