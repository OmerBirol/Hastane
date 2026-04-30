-- Veznedar rolü: Giriş/veznede çalışan, internetten randevu almayanlara randevu açan personel.
-- HBYS kullanıcısı ile çalıştırın.

INSERT INTO roles (id, name, description)
SELECT seq_roles.NEXTVAL, 'Veznedar', 'Vezne/giriş personeli - randevu oluşturma, randevu ve hasta listesi görüntüleme'
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM roles WHERE name = 'Veznedar');

COMMIT;
