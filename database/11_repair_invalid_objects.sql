-- HBYS - Broken object cleanup and repair
-- Run with SQL*Plus or SQL Developer (Run Script / F5)

BEGIN
    FOR r IN (
        SELECT object_name, object_type
        FROM user_objects
        WHERE object_name IN (
            'TR_AUDIT_PATIENTS',
            'TR_AUDIT_APPOINTMENTS',
            'TR_AUDIT_PRESCRIPTIONS',
            'TR_AUDIT_LAB_RESULTS',
            'TR_PATIENTS_SET_UPDATED_AT',
            'TR_DOCTORS_SET_UPDATED_AT',
            'TR_APPOINTMENTS_SET_UPDATED_AT',
            'TR_ROLES_BI',
            'TR_USERS_BI',
            'TR_BRANCHES_BI',
            'TR_DOCTORS_BI',
            'TR_PATIENTS_BI',
            'TR_APPOINTMENTS_BI',
            'TR_EXAMINATION_NOTES_BI',
            'TR_PRESCRIPTIONS_BI',
            'TR_PRESCRIPTION_ITEMS_BI',
            'TR_LAB_TEST_TYPES_BI',
            'TR_LAB_REQUESTS_BI',
            'TR_LAB_REQUEST_ITEMS_BI',
            'TR_LAB_RESULTS_BI',
            'TR_AUDIT_LOGS_BI',
            'FN_GET_PATIENT_VISIT_COUNT',
            'FN_GET_DOCTOR_DAILY_APPOINTMENT_COUNT',
            'FN_GET_LAB_COMPLETION_RATE',
            'SP_CREATE_PATIENT',
            'SP_SCHEDULE_APPOINTMENT',
            'SP_PREPARE_LAB_RESULTS'
        )
    ) LOOP
        BEGIN
            IF r.object_type = 'TRIGGER' THEN
                EXECUTE IMMEDIATE 'DROP TRIGGER ' || r.object_name;
            ELSIF r.object_type = 'FUNCTION' THEN
                EXECUTE IMMEDIATE 'DROP FUNCTION ' || r.object_name;
            ELSIF r.object_type = 'PROCEDURE' THEN
                EXECUTE IMMEDIATE 'DROP PROCEDURE ' || r.object_name;
            END IF;
        EXCEPTION
            WHEN OTHERS THEN NULL;
        END;
    END LOOP;
END;
/

COMMIT;
