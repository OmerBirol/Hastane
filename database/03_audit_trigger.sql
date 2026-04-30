-- HBYS - Audit trigger

CREATE OR REPLACE TRIGGER tr_audit_patients
AFTER INSERT OR UPDATE OR DELETE ON patients
FOR EACH ROW
DECLARE
    v_action VARCHAR2(20);
    v_old_val CLOB;
    v_new_val CLOB;
BEGIN
    IF INSERTING THEN
        v_action := 'INSERT';
        v_new_val := 'ID=' || :NEW.id || ', TC=' || :NEW.identity_number || ', Ad=' || :NEW.first_name || ' ' || :NEW.last_name;
    ELSIF UPDATING THEN
        v_action := 'UPDATE';
        v_old_val := 'ID=' || :OLD.id;
        v_new_val := 'ID=' || :NEW.id || ', TC=' || :NEW.identity_number;
    ELSIF DELETING THEN
        v_action := 'DELETE';
        v_old_val := 'ID=' || :OLD.id || ', TC=' || :OLD.identity_number;
    END IF;

    INSERT INTO audit_logs (id, user_id, action, entity_type, entity_id, old_value, new_value)
    VALUES (seq_audit_logs.NEXTVAL, NULL, v_action, 'Patient', TO_CHAR(NVL(:NEW.id, :OLD.id)), v_old_val, v_new_val);
END;
/

CREATE OR REPLACE TRIGGER tr_audit_appointments
AFTER INSERT OR UPDATE OR DELETE ON appointments
FOR EACH ROW
DECLARE
    v_action VARCHAR2(20);
    v_old_val CLOB;
    v_new_val CLOB;
BEGIN
    IF INSERTING THEN
        v_action := 'INSERT';
        v_new_val := 'ID=' || :NEW.id || ', Patient=' || :NEW.patient_id || ', Doctor=' || :NEW.doctor_id || ', Date=' || TO_CHAR(:NEW.appointment_date, 'YYYY-MM-DD');
    ELSIF UPDATING THEN
        v_action := 'UPDATE';
        v_old_val := 'ID=' || :OLD.id || ', Status=' || :OLD.status;
        v_new_val := 'ID=' || :NEW.id || ', Status=' || :NEW.status;
    ELSIF DELETING THEN
        v_action := 'DELETE';
        v_old_val := 'ID=' || :OLD.id;
    END IF;

    INSERT INTO audit_logs (id, user_id, action, entity_type, entity_id, old_value, new_value)
    VALUES (seq_audit_logs.NEXTVAL, NULL, v_action, 'Appointment', TO_CHAR(NVL(:NEW.id, :OLD.id)), v_old_val, v_new_val);
END;
/

CREATE OR REPLACE TRIGGER tr_audit_prescriptions
AFTER INSERT OR UPDATE OR DELETE ON prescriptions
FOR EACH ROW
DECLARE
    v_action VARCHAR2(20);
    v_old_val CLOB;
    v_new_val CLOB;
BEGIN
    IF INSERTING THEN
        v_action := 'INSERT';
        v_new_val := 'ID=' || :NEW.id || ', No=' || :NEW.prescription_no;
    ELSIF UPDATING THEN
        v_action := 'UPDATE';
        v_old_val := 'ID=' || :OLD.id;
        v_new_val := 'ID=' || :NEW.id;
    ELSIF DELETING THEN
        v_action := 'DELETE';
        v_old_val := 'ID=' || :OLD.id;
    END IF;

    INSERT INTO audit_logs (id, user_id, action, entity_type, entity_id, old_value, new_value)
    VALUES (seq_audit_logs.NEXTVAL, NULL, v_action, 'Prescription', TO_CHAR(NVL(:NEW.id, :OLD.id)), v_old_val, v_new_val);
END;
/

CREATE OR REPLACE TRIGGER tr_audit_lab_results
AFTER INSERT OR UPDATE OR DELETE ON lab_results
FOR EACH ROW
DECLARE
    v_action VARCHAR2(20);
    v_new_val CLOB;
BEGIN
    IF INSERTING THEN
        v_action := 'INSERT';
        v_new_val := 'ID=' || :NEW.id || ', Item=' || :NEW.lab_request_item_id || ', Status=' || :NEW.status;
    ELSIF UPDATING THEN
        v_action := 'UPDATE';
        v_new_val := 'ID=' || :NEW.id || ', Status=' || :NEW.status || ', Value=' || :NEW.result_value;
    ELSIF DELETING THEN
        v_action := 'DELETE';
    END IF;

    INSERT INTO audit_logs (id, user_id, action, entity_type, entity_id, new_value)
    VALUES (seq_audit_logs.NEXTVAL, NVL(:NEW.entered_by, :OLD.entered_by), v_action, 'LabResult', TO_CHAR(NVL(:NEW.id, :OLD.id)), v_new_val);
END;
/

COMMIT;
