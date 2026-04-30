-- ============================================================
-- HBYS - Proje gerekliliklerini tamamlayan ek script
-- İçerik:
--   1) 3 adet FUNCTION
--   2) 3 adet PROCEDURE (cursor kullanımı dahil)
--   3) 3 adet iş kuralı trigger'ı
--   4) ID alanları için sequence tabanlı BEFORE INSERT trigger'ları
-- ============================================================

-- =========================
-- FUNCTIONS (en az 3)
-- =========================

CREATE OR REPLACE FUNCTION fn_get_patient_visit_count (
    p_patient_id IN NUMBER
) RETURN NUMBER
IS
    v_count NUMBER;
BEGIN
    SELECT COUNT(*)
      INTO v_count
      FROM appointments
     WHERE patient_id = p_patient_id
       AND status <> 'CANCELLED';

    RETURN NVL(v_count, 0);
END;
/

CREATE OR REPLACE FUNCTION fn_get_doctor_daily_appointment_count (
    p_doctor_id IN NUMBER,
    p_appointment_date IN DATE
) RETURN NUMBER
IS
    v_count NUMBER;
BEGIN
    SELECT COUNT(*)
      INTO v_count
      FROM appointments
     WHERE doctor_id = p_doctor_id
       AND appointment_date = TRUNC(p_appointment_date)
       AND status IN ('SCHEDULED', 'COMPLETED');

    RETURN NVL(v_count, 0);
END;
/

CREATE OR REPLACE FUNCTION fn_get_lab_completion_rate (
    p_lab_request_id IN NUMBER
) RETURN NUMBER
IS
    v_total NUMBER;
    v_completed NUMBER;
BEGIN
    SELECT COUNT(*)
      INTO v_total
      FROM lab_request_items
     WHERE lab_request_id = p_lab_request_id;

    IF NVL(v_total, 0) = 0 THEN
        RETURN 0;
    END IF;

    SELECT COUNT(*)
      INTO v_completed
      FROM lab_results lr
      JOIN lab_request_items lri ON lri.id = lr.lab_request_item_id
     WHERE lri.lab_request_id = p_lab_request_id
       AND lr.status = 'COMPLETED';

    RETURN ROUND((NVL(v_completed, 0) / v_total) * 100, 2);
END;
/

-- =========================
-- PROCEDURES (en az 3)
-- =========================

CREATE OR REPLACE PROCEDURE sp_create_patient (
    p_identity_number IN VARCHAR2,
    p_first_name      IN VARCHAR2,
    p_last_name       IN VARCHAR2,
    p_birth_date      IN DATE,
    p_gender          IN VARCHAR2 DEFAULT NULL,
    p_phone           IN VARCHAR2 DEFAULT NULL,
    p_email           IN VARCHAR2 DEFAULT NULL,
    p_address         IN VARCHAR2 DEFAULT NULL,
    p_blood_type      IN VARCHAR2 DEFAULT NULL,
    p_new_id          OUT NUMBER
)
IS
    v_exists NUMBER;
BEGIN
    SELECT COUNT(*)
      INTO v_exists
      FROM patients
     WHERE identity_number = p_identity_number;

    IF v_exists > 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Bu TC kimlik numarasina ait hasta zaten var.');
    END IF;

    INSERT INTO patients (
        id, identity_number, first_name, last_name, birth_date,
        gender, phone, email, address, blood_type
    )
    VALUES (
        seq_patients.NEXTVAL, p_identity_number, p_first_name, p_last_name, p_birth_date,
        p_gender, p_phone, p_email, p_address, p_blood_type
    )
    RETURNING id INTO p_new_id;
END;
/

CREATE OR REPLACE PROCEDURE sp_schedule_appointment (
    p_patient_id       IN NUMBER,
    p_doctor_id        IN NUMBER,
    p_appointment_date IN DATE,
    p_start_time       IN VARCHAR2,
    p_end_time         IN VARCHAR2 DEFAULT NULL,
    p_created_by       IN NUMBER DEFAULT NULL,
    p_notes            IN VARCHAR2 DEFAULT NULL,
    p_new_id           OUT NUMBER
)
IS
    CURSOR c_conflicts IS
        SELECT id
          FROM appointments
         WHERE doctor_id = p_doctor_id
           AND appointment_date = TRUNC(p_appointment_date)
           AND status IN ('SCHEDULED', 'COMPLETED')
           AND p_start_time < NVL(end_time, '23:59')
           AND NVL(p_end_time, '23:59') > start_time;

    v_conflict_id appointments.id%TYPE;
BEGIN
    IF p_end_time IS NOT NULL AND p_start_time >= p_end_time THEN
        RAISE_APPLICATION_ERROR(-20002, 'Randevu baslangic saati bitis saatinden kucuk olmalidir.');
    END IF;

    OPEN c_conflicts;
    FETCH c_conflicts INTO v_conflict_id;
    CLOSE c_conflicts;

    IF v_conflict_id IS NOT NULL THEN
        RAISE_APPLICATION_ERROR(-20003, 'Doktor bu saat araliginda baska bir randevuya sahip.');
    END IF;

    INSERT INTO appointments (
        id, patient_id, doctor_id, appointment_date, start_time, end_time, status, notes, created_by
    )
    VALUES (
        seq_appointments.NEXTVAL, p_patient_id, p_doctor_id, TRUNC(p_appointment_date),
        p_start_time, p_end_time, 'SCHEDULED', p_notes, p_created_by
    )
    RETURNING id INTO p_new_id;
END;
/

CREATE OR REPLACE PROCEDURE sp_prepare_lab_results (
    p_lab_request_id IN NUMBER,
    p_user_id        IN NUMBER DEFAULT NULL
)
IS
    CURSOR c_items IS
        SELECT lri.id AS lab_request_item_id,
               ltt.unit,
               ltt.reference_range
          FROM lab_request_items lri
          JOIN lab_test_types ltt ON ltt.id = lri.test_type_id
         WHERE lri.lab_request_id = p_lab_request_id;

    v_exists NUMBER;
    v_rate NUMBER;
BEGIN
    FOR r IN c_items LOOP
        SELECT COUNT(*)
          INTO v_exists
          FROM lab_results
         WHERE lab_request_item_id = r.lab_request_item_id;

        IF v_exists = 0 THEN
            INSERT INTO lab_results (
                id, lab_request_item_id, result_value, result_unit, reference_range,
                status, entered_by, notes
            )
            VALUES (
                seq_lab_results.NEXTVAL, r.lab_request_item_id, NULL, r.unit, r.reference_range,
                'PENDING', p_user_id, 'Otomatik hazirlandi'
            );
        END IF;
    END LOOP;

    v_rate := fn_get_lab_completion_rate(p_lab_request_id);

    UPDATE lab_requests
       SET status = CASE WHEN v_rate >= 100 THEN 'COMPLETED' ELSE 'IN_PROGRESS' END
     WHERE id = p_lab_request_id;
END;
/

-- =========================
-- TRIGGERS (en az 3 - iş kuralı)
-- =========================

CREATE OR REPLACE TRIGGER tr_patients_set_updated_at
BEFORE UPDATE ON patients
FOR EACH ROW
BEGIN
    :NEW.updated_at := CURRENT_TIMESTAMP;
END;
/

CREATE OR REPLACE TRIGGER tr_doctors_set_updated_at
BEFORE UPDATE ON doctors
FOR EACH ROW
BEGIN
    :NEW.updated_at := CURRENT_TIMESTAMP;
END;
/

CREATE OR REPLACE TRIGGER tr_appointments_set_updated_at
BEFORE UPDATE ON appointments
FOR EACH ROW
BEGIN
    :NEW.updated_at := CURRENT_TIMESTAMP;
END;
/

-- =========================
-- ID sequence trigger'ları
-- (id null gönderilirse otomatik doldur)
-- =========================

CREATE OR REPLACE TRIGGER tr_roles_bi
BEFORE INSERT ON roles
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_roles.NEXTVAL;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER tr_users_bi
BEFORE INSERT ON users
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_users.NEXTVAL;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER tr_branches_bi
BEFORE INSERT ON branches
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_branches.NEXTVAL;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER tr_doctors_bi
BEFORE INSERT ON doctors
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_doctors.NEXTVAL;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER tr_patients_bi
BEFORE INSERT ON patients
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_patients.NEXTVAL;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER tr_appointments_bi
BEFORE INSERT ON appointments
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_appointments.NEXTVAL;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER tr_examination_notes_bi
BEFORE INSERT ON examination_notes
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_examination_notes.NEXTVAL;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER tr_prescriptions_bi
BEFORE INSERT ON prescriptions
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_prescriptions.NEXTVAL;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER tr_prescription_items_bi
BEFORE INSERT ON prescription_items
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_prescription_items.NEXTVAL;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER tr_lab_test_types_bi
BEFORE INSERT ON lab_test_types
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_lab_test_types.NEXTVAL;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER tr_lab_requests_bi
BEFORE INSERT ON lab_requests
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_lab_requests.NEXTVAL;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER tr_lab_request_items_bi
BEFORE INSERT ON lab_request_items
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_lab_request_items.NEXTVAL;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER tr_lab_results_bi
BEFORE INSERT ON lab_results
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_lab_results.NEXTVAL;
    END IF;
END;
/

CREATE OR REPLACE TRIGGER tr_audit_logs_bi
BEFORE INSERT ON audit_logs
FOR EACH ROW
BEGIN
    IF :NEW.id IS NULL THEN
        :NEW.id := seq_audit_logs.NEXTVAL;
    END IF;
END;
/

COMMIT;
