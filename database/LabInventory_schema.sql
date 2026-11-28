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

-- Laboratories: each one is also a row in locations, so its equipment shows a Location
CREATE TABLE laboratories (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    location_id INT          NOT NULL UNIQUE,
    tag_prefix  VARCHAR(10)  NOT NULL UNIQUE,      -- start of the asset tags of this lab's units, for example LAB1
    description VARCHAR(255) NULL,
    FOREIGN KEY (location_id) REFERENCES locations(id)
);

-- Basic equipment types of every laboratory
INSERT INTO categories (name) VALUES ('Desktop'), ('Monitor'), ('Keyboard'), ('Mouse');

-- Six starting laboratories
INSERT INTO locations (name) VALUES ('Laboratory 1');
INSERT INTO laboratories (location_id, tag_prefix) VALUES (LAST_INSERT_ID(), 'LAB1');
INSERT INTO locations (name) VALUES ('Laboratory 2');
INSERT INTO laboratories (location_id, tag_prefix) VALUES (LAST_INSERT_ID(), 'LAB2');
INSERT INTO locations (name) VALUES ('Laboratory 3');
INSERT INTO laboratories (location_id, tag_prefix) VALUES (LAST_INSERT_ID(), 'LAB3');
INSERT INTO locations (name) VALUES ('Laboratory 4');
INSERT INTO laboratories (location_id, tag_prefix) VALUES (LAST_INSERT_ID(), 'LAB4');
INSERT INTO locations (name) VALUES ('Laboratory 5');
INSERT INTO laboratories (location_id, tag_prefix) VALUES (LAST_INSERT_ID(), 'LAB5');
INSERT INTO locations (name) VALUES ('Laboratory 6');
INSERT INTO laboratories (location_id, tag_prefix) VALUES (LAST_INSERT_ID(), 'LAB6');

-- Every move of a unit between locations (who, when, why)
CREATE TABLE IF NOT EXISTS unit_moves (
    id               INT AUTO_INCREMENT PRIMARY KEY,
    equipment_id     INT NOT NULL,
    from_location_id INT NULL,
    to_location_id   INT NOT NULL,
    moved_by         INT NOT NULL,
    moved_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    reason           VARCHAR(255) NULL,
    FOREIGN KEY (equipment_id)     REFERENCES equipment(id) ON DELETE CASCADE,
    FOREIGN KEY (from_location_id) REFERENCES locations(id),
    FOREIGN KEY (to_location_id)   REFERENCES locations(id),
    FOREIGN KEY (moved_by)         REFERENCES users(id)
);

-- Transfers of units to another institute (with the supporting document)
ALTER TABLE equipment MODIFY status ENUM('Available','Borrowed','Under Repair','Damaged','Disposed','Transferred') NOT NULL DEFAULT 'Available';
CREATE TABLE IF NOT EXISTS transfers (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    institute     VARCHAR(120) NOT NULL,
    transfer_date DATE         NOT NULL,
    reference     VARCHAR(60)  NULL,
    reason        VARCHAR(255) NULL,
    transferred_by INT         NOT NULL,
    created_at    DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    doc_name      VARCHAR(255) NULL,
    doc_type      VARCHAR(100) NULL,
    doc_data      MEDIUMBLOB   NULL,
    FOREIGN KEY (transferred_by) REFERENCES users(id)
);
CREATE TABLE IF NOT EXISTS transfer_units (
    id                 INT AUTO_INCREMENT PRIMARY KEY,
    transfer_id        INT NOT NULL,
    equipment_id       INT NOT NULL,
    from_location_id   INT NULL,
    returned_at        DATETIME NULL,
    returned_to_location_id INT NULL,
    FOREIGN KEY (transfer_id)  REFERENCES transfers(id),
    FOREIGN KEY (equipment_id) REFERENCES equipment(id),
    FOREIGN KEY (from_location_id) REFERENCES locations(id),
    FOREIGN KEY (returned_to_location_id) REFERENCES locations(id)
);
-- Also set max_allowed_packet=16M in my.ini so documents up to a few MB can be saved
