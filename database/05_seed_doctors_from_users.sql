-- HBYS bağlantısında çalıştır.
-- Doctor rolüne sahip kullanıcılar için doctors tablosuna bir satır ekler
-- (Randevu formundaki "Doktor" listesinin dolması için gerekli).
-- first_name / last_name için username kullanılır; istersen sonradan güncellersin.

INSERT INTO doctors (id, user_id, branch_id, first_name, last_name)
SELECT seq_doctors.NEXTVAL, u.id, (SELECT MIN(id) FROM branches), u.username, u.username
FROM users u
WHERE u.role_id = (SELECT id FROM roles WHERE name = 'Doctor')
  AND NOT EXISTS (SELECT 1 FROM doctors d WHERE d.user_id = u.id);

COMMIT;
