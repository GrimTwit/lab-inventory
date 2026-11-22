-- Laboratory Equipment Inventory - MySQL (XAMPP) schema  (design draft)
CREATE DATABASE IF NOT EXISTS lab_inventory CHARACTER SET utf8mb4;
USE lab_inventory;

CREATE TABLE users (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    username      VARCHAR(50)  NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,              -- hashed (PBKDF2-SHA256), never plain text
    full_name     VARCHAR(100) NOT NULL,
    role          ENUM('Admin','Staff') NOT NULL DEFAULT 'Staff',
    is_active     TINYINT(1)   NOT NULL DEFAULT 1,
    approved_at   DATETIME     NULL,                  -- when an Admin approved the account
    approved_by   INT          NULL,
    created_at    DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (approved_by) REFERENCES users(id)
);

CREATE TABLE categories (            -- e.g. Microscope, Balance, Glassware, Centrifuge
    id   INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(80) NOT NULL UNIQUE
);

CREATE TABLE locations (             -- e.g. Biology Lab, Cabinet A
    id   INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(80) NOT NULL UNIQUE
);

CREATE TABLE equipment (
    id                      INT AUTO_INCREMENT PRIMARY KEY,
    asset_tag               VARCHAR(40)  NOT NULL UNIQUE,   -- printed label / barcode
    name                    VARCHAR(120) NOT NULL,
    category_id             INT NOT NULL,
    location_id             INT NULL,
    brand                   VARCHAR(80),
    model                   VARCHAR(80),
    serial_no               VARCHAR(80),
    quantity                INT NOT NULL DEFAULT 1,         -- for consumables/glassware sets
    status                  ENUM('Available','Borrowed','Under Repair','Damaged','Disposed')
                            NOT NULL DEFAULT 'Available',
    item_condition          ENUM('Good','Fair','Poor') NOT NULL DEFAULT 'Good',
    purchase_date           DATE,
    purchase_cost           DECIMAL(12,2),
    supplier                VARCHAR(120),
    needs_calibration       TINYINT(1) NOT NULL DEFAULT 0,
    service_interval_days   INT NULL,                       -- how often maintenance/calibration is due
    notes                   TEXT,
    created_at              DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (category_id) REFERENCES categories(id),
    FOREIGN KEY (location_id) REFERENCES locations(id)
);

CREATE TABLE borrowers (             -- students / teachers / staff
    id          INT AUTO_INCREMENT PRIMARY KEY,
    id_number   VARCHAR(40)  NOT NULL UNIQUE,               -- student / employee ID
    full_name   VARCHAR(120) NOT NULL,
    type        ENUM('Student','Teacher','Staff') NOT NULL,
    department  VARCHAR(100),
    contact     VARCHAR(60)
);

CREATE TABLE borrow_records (
    id               INT AUTO_INCREMENT PRIMARY KEY,
    equipment_id     INT NOT NULL,
    borrower_id      INT NOT NULL,
    issued_by        INT NOT NULL,                          -- user who released it
    borrowed_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    due_at           DATETIME NOT NULL,
    returned_at      DATETIME NULL,                         -- NULL = still out
    received_by      INT NULL,                              -- user who received it back
    return_condition ENUM('Good','Fair','Poor','Damaged') NULL,
    remarks          VARCHAR(255),
    FOREIGN KEY (equipment_id) REFERENCES equipment(id),
    FOREIGN KEY (borrower_id)  REFERENCES borrowers(id),
    FOREIGN KEY (issued_by)    REFERENCES users(id),
    FOREIGN KEY (received_by)  REFERENCES users(id)
);

CREATE TABLE maintenance_logs (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    equipment_id  INT NOT NULL,
    log_type      ENUM('Maintenance','Calibration','Repair') NOT NULL,
    service_date  DATE NOT NULL,
    next_due_date DATE NULL,                                -- drives the "due soon" alert
    performed_by  VARCHAR(120),                             -- technician / vendor
    cost          DECIMAL(12,2),
    notes         VARCHAR(255),
    logged_by     INT NOT NULL,
    FOREIGN KEY (equipment_id) REFERENCES equipment(id),
    FOREIGN KEY (logged_by)    REFERENCES users(id)
);

CREATE TABLE audit_log (             -- who changed what (accountability)
    id         INT AUTO_INCREMENT PRIMARY KEY,
    user_id    INT NOT NULL,
    action     VARCHAR(40)  NOT NULL,                       -- Add / Edit / Delete / Borrow / Return
    entity     VARCHAR(40)  NOT NULL,
    entity_id  INT,
    details    VARCHAR(255),
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Helpful indexes
CREATE INDEX idx_equipment_status   ON equipment(status);
CREATE INDEX idx_borrow_open        ON borrow_records(returned_at, due_at);
CREATE INDEX idx_maint_next_due     ON maintenance_logs(next_due_date);

-- Starting lookup lists (add more from the app or phpMyAdmin)
INSERT INTO categories (name) VALUES ('Optics'), ('Measuring'), ('Prep'), ('Heating'), ('Glassware'), ('Sterilizing');
INSERT INTO locations (name) VALUES ('Bio lab'), ('Chem lab'), ('Store A'), ('Cabinet B');
