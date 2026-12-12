-- =============================================================
-- InsurCare — система адміністрування страхової компанії
-- Скрипт створення бази даних (MySQL 8.0)
-- =============================================================

CREATE DATABASE IF NOT EXISTS insurcare
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE insurcare;

-- Облікові записи співробітників (страхові агенти та експерти)
CREATE TABLE IF NOT EXISTS users (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    login        VARCHAR(50)  NOT NULL UNIQUE,
    password     VARCHAR(255) NOT NULL,
    full_name    VARCHAR(150) NOT NULL,
    role         ENUM('agent','expert','admin') NOT NULL DEFAULT 'agent',
    created_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- Клієнти страхової компанії
CREATE TABLE IF NOT EXISTS clients (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    full_name    VARCHAR(150) NOT NULL,
    birth_date   DATE         NOT NULL,
    region       VARCHAR(80)  NOT NULL,
    vin          VARCHAR(17)  NOT NULL UNIQUE,
    phone        VARCHAR(20)
) ENGINE=InnoDB;

-- Страхові поліси
CREATE TABLE IF NOT EXISTS policies (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    number       VARCHAR(30)  NOT NULL UNIQUE,
    client_id    INT NOT NULL,
    type         ENUM('KASKO','OSCPV','MEDICAL') NOT NULL,
    base_rate    DECIMAL(10,2) NOT NULL,
    coefficient  DECIMAL(6,3) NOT NULL DEFAULT 1.000,
    premium      DECIMAL(10,2) NOT NULL,
    franchise    DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    start_date   DATE NOT NULL,
    end_date     DATE NOT NULL,
    status       ENUM('active','closed','blocked') NOT NULL DEFAULT 'active',
    INDEX idx_policies_client (client_id),
    INDEX idx_policies_number (number),
    INDEX idx_policies_date (start_date),
    CONSTRAINT fk_policies_client FOREIGN KEY (client_id) REFERENCES clients(id)
) ENGINE=InnoDB;

-- Страхові випадки (клейми)
CREATE TABLE IF NOT EXISTS claims (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    policy_id     INT NOT NULL,
    client_id     INT NOT NULL,
    accident_date DATE NOT NULL,
    description   TEXT,
    conclusion    TEXT,                 -- розгорнутий висновок експерта (RichTextBox)
    status        ENUM('new','under_review','approved','rejected') NOT NULL DEFAULT 'new',
    payout_amount DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    expert_id     INT,
    created_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_claims_client (client_id),
    CONSTRAINT fk_claims_policy  FOREIGN KEY (policy_id)  REFERENCES policies(id),
    CONSTRAINT fk_claims_client  FOREIGN KEY (client_id)  REFERENCES clients(id),
    CONSTRAINT fk_claims_expert  FOREIGN KEY (expert_id)  REFERENCES users(id)
) ENGINE=InnoDB;

-- Фотографії пошкоджень (BLOB — зберігаються безпосередньо в БД)
CREATE TABLE IF NOT EXISTS claim_photos (
    id         INT AUTO_INCREMENT PRIMARY KEY,
    claim_id   INT NOT NULL,
    caption    VARCHAR(150),
    photo      LONGBLOB NOT NULL,
    CONSTRAINT fk_photos_claim FOREIGN KEY (claim_id) REFERENCES claims(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Журнал виплат
CREATE TABLE IF NOT EXISTS payouts (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    claim_id     INT NOT NULL,
    client_id    INT NOT NULL,
    amount       DECIMAL(10,2) NOT NULL,
    payout_date  DATE NOT NULL,
    type         ENUM('KASKO','OSCPV','MEDICAL') NOT NULL,
    INDEX idx_payouts_date (payout_date),
    INDEX idx_payouts_type (type),
    CONSTRAINT fk_payouts_claim  FOREIGN KEY (claim_id)  REFERENCES claims(id),
    CONSTRAINT fk_payouts_client FOREIGN KEY (client_id) REFERENCES clients(id)
) ENGINE=InnoDB;

-- Демонстраційний користувач (пароль: 1234)
INSERT INTO users (login, password, full_name, role)
VALUES ('agent', '1234', 'Страховий агент', 'agent')
ON DUPLICATE KEY UPDATE login = login;
