-- Her sekreter yalnızca bir doktora atanır.
-- Her doktorun da yalnızca bir sekreteri olabilir.

CREATE SEQUENCE seq_secretary_doctor_assignments START WITH 1 NOCACHE ORDER;

CREATE TABLE secretary_doctor_assignments (
    id                  NUMBER PRIMARY KEY,
    secretary_user_id   NUMBER NOT NULL UNIQUE,
    doctor_id           NUMBER NOT NULL UNIQUE,
    created_at          TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_sda_secretary_user FOREIGN KEY (secretary_user_id) REFERENCES users(id),
    CONSTRAINT fk_sda_doctor FOREIGN KEY (doctor_id) REFERENCES doctors(id)
);
