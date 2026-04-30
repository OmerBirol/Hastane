-- HBYS - Hastane Bilgi Yönetim Sistemi
-- Oracle Database Schema (Oracle 11g+ uyumlu: sequence; id uygulama INSERT'te verilir)
-- Tüm tablolar ve ilişkiler

-- ========== SEQUENCES ==========
CREATE SEQUENCE seq_roles START WITH 1 NOCACHE ORDER;
CREATE SEQUENCE seq_users START WITH 1 NOCACHE ORDER;
CREATE SEQUENCE seq_branches START WITH 1 NOCACHE ORDER;
CREATE SEQUENCE seq_doctors START WITH 1 NOCACHE ORDER;
CREATE SEQUENCE seq_patients START WITH 1 NOCACHE ORDER;
CREATE SEQUENCE seq_appointments START WITH 1 NOCACHE ORDER;
CREATE SEQUENCE seq_examination_notes START WITH 1 NOCACHE ORDER;
CREATE SEQUENCE seq_prescriptions START WITH 1 NOCACHE ORDER;
CREATE SEQUENCE seq_prescription_items START WITH 1 NOCACHE ORDER;
CREATE SEQUENCE seq_lab_test_types START WITH 1 NOCACHE ORDER;
CREATE SEQUENCE seq_lab_requests START WITH 1 NOCACHE ORDER;
CREATE SEQUENCE seq_lab_request_items START WITH 1 NOCACHE ORDER;
CREATE SEQUENCE seq_lab_results START WITH 1 NOCACHE ORDER;
CREATE SEQUENCE seq_audit_logs START WITH 1 NOCACHE ORDER;

-- ========== TABLES ==========

-- Roller tablosu
CREATE TABLE roles (
    id          NUMBER PRIMARY KEY,
    name        VARCHAR2(50) NOT NULL UNIQUE,
    description VARCHAR2(200),
    created_at  TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Kullanıcılar tablosu (sistem girişi)
CREATE TABLE users (
    id              NUMBER PRIMARY KEY,
    username        VARCHAR2(100) NOT NULL UNIQUE,
    password_hash   VARCHAR2(500) NOT NULL,
    email           VARCHAR2(200),
    role_id         NUMBER NOT NULL,
    is_active       NUMBER(1) DEFAULT 1,
    last_login_at   TIMESTAMP,
    created_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_users_role FOREIGN KEY (role_id) REFERENCES roles(id)
);

-- Branşlar (Poliklinikler)
CREATE TABLE branches (
    id          NUMBER PRIMARY KEY,
    name        VARCHAR2(100) NOT NULL,
    code        VARCHAR2(20) UNIQUE,
    description VARCHAR2(500),
    is_active   NUMBER(1) DEFAULT 1,
    created_at  TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Doktorlar (users ile ilişkili, branş ile)
CREATE TABLE doctors (
    id              NUMBER PRIMARY KEY,
    user_id         NUMBER NOT NULL UNIQUE,
    branch_id       NUMBER NOT NULL,
    title           VARCHAR2(50),
    first_name      VARCHAR2(100) NOT NULL,
    last_name       VARCHAR2(100) NOT NULL,
    identity_number VARCHAR2(20),
    phone           VARCHAR2(20),
    created_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_doctors_user FOREIGN KEY (user_id) REFERENCES users(id),
    CONSTRAINT fk_doctors_branch FOREIGN KEY (branch_id) REFERENCES branches(id)
);

-- Hastalar
CREATE TABLE patients (
    id              NUMBER PRIMARY KEY,
    identity_number VARCHAR2(20) NOT NULL UNIQUE,
    first_name      VARCHAR2(100) NOT NULL,
    last_name       VARCHAR2(100) NOT NULL,
    birth_date      DATE NOT NULL,
    gender          VARCHAR2(10),
    phone           VARCHAR2(20),
    email           VARCHAR2(200),
    address         VARCHAR2(500),
    blood_type      VARCHAR2(10),
    created_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Randevular
CREATE TABLE appointments (
    id              NUMBER PRIMARY KEY,
    patient_id      NUMBER NOT NULL,
    doctor_id       NUMBER NOT NULL,
    appointment_date DATE NOT NULL,
    start_time      VARCHAR2(5) NOT NULL,
    end_time        VARCHAR2(5),
    status          VARCHAR2(20) DEFAULT 'SCHEDULED',
    notes           VARCHAR2(1000),
    created_by      NUMBER,
    created_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_appt_patient FOREIGN KEY (patient_id) REFERENCES patients(id),
    CONSTRAINT fk_appt_doctor FOREIGN KEY (doctor_id) REFERENCES doctors(id),
    CONSTRAINT fk_appt_created_by FOREIGN KEY (created_by) REFERENCES users(id),
    CONSTRAINT chk_appt_status CHECK (status IN ('SCHEDULED', 'COMPLETED', 'CANCELLED', 'NO_SHOW'))
);

-- Muayene notları (randevu bazlı)
CREATE TABLE examination_notes (
    id              NUMBER PRIMARY KEY,
    appointment_id   NUMBER NOT NULL,
    doctor_id       NUMBER NOT NULL,
    complaint       VARCHAR2(1000),
    diagnosis       VARCHAR2(1000),
    notes           CLOB,
    created_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_exam_appt FOREIGN KEY (appointment_id) REFERENCES appointments(id),
    CONSTRAINT fk_exam_doctor FOREIGN KEY (doctor_id) REFERENCES doctors(id)
);

-- Reçeteler
CREATE TABLE prescriptions (
    id              NUMBER PRIMARY KEY,
    appointment_id  NUMBER NOT NULL,
    patient_id      NUMBER NOT NULL,
    doctor_id       NUMBER NOT NULL,
    prescription_no VARCHAR2(50) UNIQUE,
    notes           VARCHAR2(1000),
    created_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_rx_appt FOREIGN KEY (appointment_id) REFERENCES appointments(id),
    CONSTRAINT fk_rx_patient FOREIGN KEY (patient_id) REFERENCES patients(id),
    CONSTRAINT fk_rx_doctor FOREIGN KEY (doctor_id) REFERENCES doctors(id)
);

-- Reçete detay (ilaç satırları)
CREATE TABLE prescription_items (
    id              NUMBER PRIMARY KEY,
    prescription_id NUMBER NOT NULL,
    drug_name      VARCHAR2(200) NOT NULL,
    dosage         VARCHAR2(100),
    frequency      VARCHAR2(100),
    duration       VARCHAR2(100),
    instructions   VARCHAR2(500),
    CONSTRAINT fk_rx_item_prescription FOREIGN KEY (prescription_id) REFERENCES prescriptions(id) ON DELETE CASCADE
);

-- Tahlil türleri
CREATE TABLE lab_test_types (
    id          NUMBER PRIMARY KEY,
    code        VARCHAR2(50) NOT NULL UNIQUE,
    name        VARCHAR2(200) NOT NULL,
    unit        VARCHAR2(50),
    reference_range VARCHAR2(200),
    is_active   NUMBER(1) DEFAULT 1
);

-- Tahlil istekleri (doktor tarafından)
CREATE TABLE lab_requests (
    id              NUMBER PRIMARY KEY,
    appointment_id  NUMBER NOT NULL,
    patient_id      NUMBER NOT NULL,
    doctor_id       NUMBER NOT NULL,
    request_date    TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    status          VARCHAR2(20) DEFAULT 'PENDING',
    notes           VARCHAR2(500),
    CONSTRAINT fk_lab_req_appt FOREIGN KEY (appointment_id) REFERENCES appointments(id),
    CONSTRAINT fk_lab_req_patient FOREIGN KEY (patient_id) REFERENCES patients(id),
    CONSTRAINT fk_lab_req_doctor FOREIGN KEY (doctor_id) REFERENCES doctors(id),
    CONSTRAINT chk_lab_req_status CHECK (status IN ('PENDING', 'IN_PROGRESS', 'COMPLETED', 'CANCELLED'))
);

-- Tahlil isteği detay (hangi tahliller)
CREATE TABLE lab_request_items (
    id              NUMBER PRIMARY KEY,
    lab_request_id  NUMBER NOT NULL,
    test_type_id    NUMBER NOT NULL,
    CONSTRAINT fk_lri_request FOREIGN KEY (lab_request_id) REFERENCES lab_requests(id) ON DELETE CASCADE,
    CONSTRAINT fk_lri_test_type FOREIGN KEY (test_type_id) REFERENCES lab_test_types(id)
);

-- Tahlil sonuçları (laboratuvar personeli girer)
CREATE TABLE lab_results (
    id                  NUMBER PRIMARY KEY,
    lab_request_item_id NUMBER NOT NULL,
    result_value        VARCHAR2(500),
    result_unit         VARCHAR2(50),
    reference_range     VARCHAR2(200),
    status              VARCHAR2(20) DEFAULT 'PENDING',
    performed_at        TIMESTAMP,
    entered_by          NUMBER,
    notes               VARCHAR2(500),
    created_at          TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_lab_res_item FOREIGN KEY (lab_request_item_id) REFERENCES lab_request_items(id),
    CONSTRAINT fk_lab_res_entered_by FOREIGN KEY (entered_by) REFERENCES users(id),
    CONSTRAINT chk_lab_res_status CHECK (status IN ('PENDING', 'COMPLETED', 'CANCELLED'))
);

-- Audit log (kim, neye, ne zaman erişti)
CREATE TABLE audit_logs (
    id              NUMBER PRIMARY KEY,
    user_id         NUMBER,
    username        VARCHAR2(100),
    action          VARCHAR2(50) NOT NULL,
    entity_type     VARCHAR2(100),
    entity_id       VARCHAR2(50),
    old_value       CLOB,
    new_value       CLOB,
    ip_address      VARCHAR2(50),
    user_agent      VARCHAR2(500),
    created_at      TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_audit_user FOREIGN KEY (user_id) REFERENCES users(id)
);

-- ========== INDEXES ==========
CREATE INDEX idx_audit_user ON audit_logs(user_id);
CREATE INDEX idx_audit_entity ON audit_logs(entity_type, entity_id);
CREATE INDEX idx_audit_created ON audit_logs(created_at);
CREATE INDEX idx_appointments_doctor_date ON appointments(doctor_id, appointment_date);
CREATE INDEX idx_appointments_patient ON appointments(patient_id);
CREATE INDEX idx_lab_requests_patient ON lab_requests(patient_id);
CREATE INDEX idx_prescriptions_patient ON prescriptions(patient_id);

-- ========== Varsayılan roller (id sequence ile) ==========
INSERT INTO roles (id, name, description) VALUES (seq_roles.NEXTVAL, 'Admin', 'Sistem yöneticisi - kullanıcı/rol ve log yönetimi');
INSERT INTO roles (id, name, description) VALUES (seq_roles.NEXTVAL, 'Doctor', 'Doktor - randevu, muayene, reçete, tahlil isteği');
INSERT INTO roles (id, name, description) VALUES (seq_roles.NEXTVAL, 'Secretary', 'Sekreter - hasta kaydı, randevu oluşturma');
INSERT INTO roles (id, name, description) VALUES (seq_roles.NEXTVAL, 'LabPersonnel', 'Laboratuvar personeli - tahlil sonuç girişi');

COMMIT;
