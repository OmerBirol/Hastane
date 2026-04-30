-- HBYS - İstatistik ve analitik VIEW'lar
-- SQL Analytic Functions kullanımı

-- Günlük hasta sayısı (randevu bazlı)
CREATE OR REPLACE VIEW v_daily_patient_count AS
SELECT
    TRUNC(appointment_date) AS visit_date,
    COUNT(DISTINCT patient_id) AS patient_count,
    COUNT(*) AS appointment_count
FROM appointments
WHERE status != 'CANCELLED'
GROUP BY TRUNC(appointment_date)
ORDER BY visit_date DESC;

-- Doktor başına düşen hasta sayısı (toplam ve son 30 gün)
CREATE OR REPLACE VIEW v_doctor_patient_stats AS
SELECT
    d.id AS doctor_id,
    d.first_name || ' ' || d.last_name AS doctor_name,
    b.name AS branch_name,
    COUNT(DISTINCT a.patient_id) AS total_patients,
    COUNT(DISTINCT CASE WHEN a.appointment_date >= TRUNC(SYSDATE) - 30 THEN a.patient_id END) AS patients_last_30_days,
    COUNT(*) AS total_appointments,
    COUNT(CASE WHEN a.appointment_date >= TRUNC(SYSDATE) - 30 THEN 1 END) AS appointments_last_30_days
FROM doctors d
JOIN branches b ON d.branch_id = b.id
LEFT JOIN appointments a ON a.doctor_id = d.id AND a.status != 'CANCELLED'
GROUP BY d.id, d.first_name, d.last_name, b.name;

-- Randevu özeti (günlük, branş bazlı) - RANK/DENSE_RANK örneği
CREATE OR REPLACE VIEW v_appointment_summary_by_branch AS
SELECT
    TRUNC(a.appointment_date) AS appt_date,
    b.name AS branch_name,
    COUNT(*) AS appointment_count,
    RANK() OVER (PARTITION BY TRUNC(a.appointment_date) ORDER BY COUNT(*) DESC) AS rank_by_count
FROM appointments a
JOIN doctors d ON a.doctor_id = d.id
JOIN branches b ON d.branch_id = b.id
WHERE a.status != 'CANCELLED'
GROUP BY TRUNC(a.appointment_date), b.name;

-- Hasta randevu geçmişi (son randevu tarihi - analytic)
CREATE OR REPLACE VIEW v_patient_last_visit AS
SELECT
    p.id AS patient_id,
    p.first_name || ' ' || p.last_name AS patient_name,
    p.identity_number,
    MAX(a.appointment_date) KEEP (DENSE_RANK LAST ORDER BY a.appointment_date) AS last_visit_date,
    COUNT(a.id) AS total_visits
FROM patients p
LEFT JOIN appointments a ON a.patient_id = p.id AND a.status != 'CANCELLED'
GROUP BY p.id, p.first_name, p.last_name, p.identity_number;

-- Reçete istatistikleri (doktor bazlı)
CREATE OR REPLACE VIEW v_prescription_stats AS
SELECT
    d.id AS doctor_id,
    d.first_name || ' ' || d.last_name AS doctor_name,
    COUNT(DISTINCT pr.id) AS prescription_count,
    COUNT(pi.id) AS total_drug_items
FROM doctors d
LEFT JOIN prescriptions pr ON pr.doctor_id = d.id
LEFT JOIN prescription_items pi ON pi.prescription_id = pr.id
GROUP BY d.id, d.first_name, d.last_name;

-- Tahlil bekleme/ tamamlanma özeti
CREATE OR REPLACE VIEW v_lab_request_summary AS
SELECT
    lr.id AS request_id,
    lr.patient_id,
    p.first_name || ' ' || p.last_name AS patient_name,
    lr.request_date,
    lr.status AS request_status,
    COUNT(lri.id) AS total_tests,
    SUM(CASE WHEN lres.status = 'COMPLETED' THEN 1 ELSE 0 END) AS completed_tests
FROM lab_requests lr
JOIN patients p ON lr.patient_id = p.id
LEFT JOIN lab_request_items lri ON lri.lab_request_id = lr.id
LEFT JOIN lab_results lres ON lres.lab_request_item_id = lri.id
GROUP BY lr.id, lr.patient_id, p.first_name, p.last_name, lr.request_date, lr.status;

-- Audit log özeti (kullanıcı bazlı erişim sayısı)
CREATE OR REPLACE VIEW v_audit_user_activity AS
SELECT
    user_id,
    username,
    action,
    entity_type,
    COUNT(*) AS action_count,
    MIN(created_at) AS first_activity,
    MAX(created_at) AS last_activity
FROM audit_logs
GROUP BY user_id, username, action, entity_type;

COMMIT;
