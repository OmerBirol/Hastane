-- Veznedar id=9 sorunluysa: id=5 ile yeniden oluştur (name UNIQUE olduğu için geçici isim kullanılır).
-- HBYS ile çalıştır.

-- 1) id=5 yoksa geçici isimle ekle (name='Veznedar' id=9'da olduğu için şimdi kullanılamaz)
INSERT INTO roles (id, name, description, created_at)
SELECT 5, 'Veznedar_New', 'Vezne/giriş personeli - randevu oluşturma, randevu ve hasta listesi görüntüleme', SYSTIMESTAMP
FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM roles WHERE id = 5);

-- 2) Eski Veznedar (id=9) atanmış kullanıcıları id=5'e çek
UPDATE users SET role_id = 5 WHERE role_id = 9;

-- 3) Eski Veznedar satırını sil (id=9)
DELETE FROM roles WHERE id = 9 AND name = 'Veznedar';

-- 4) id=5'in adını Veznedar yap
UPDATE roles SET name = 'Veznedar' WHERE id = 5;

COMMIT;
