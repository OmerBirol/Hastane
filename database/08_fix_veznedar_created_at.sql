-- Veznedar satırında CREATED_AT NULL ise güncelle (INSERT/FK vb. takılmalarını önlemek için)
-- HBYS ile çalıştır.

UPDATE roles SET created_at = COALESCE(created_at, SYSTIMESTAMP) WHERE name = 'Veznedar';
COMMIT;
