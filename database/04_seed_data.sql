-- Örnek veri - İlk Admin kullanıcısı API /api/users üzerinden oluşturulmalı (Admin rolü ile).

-- Örnek branşlar (id = sequence, trigger yok)
INSERT INTO branches (id, name, code, description) SELECT seq_branches.NEXTVAL, 'Genel Cerrahi', 'GC', 'Genel Cerrahi Poliklinigi' FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM branches WHERE code = 'GC');
INSERT INTO branches (id, name, code, description) SELECT seq_branches.NEXTVAL, 'Dahiliye', 'DAH', 'Ic Hastaliklari' FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM branches WHERE code = 'DAH');
INSERT INTO branches (id, name, code, description) SELECT seq_branches.NEXTVAL, 'Kardiyoloji', 'KAR', 'Kardiyoloji Poliklinigi' FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM branches WHERE code = 'KAR');

-- Örnek tahlil türleri (id = sequence)
INSERT INTO lab_test_types (id, code, name, unit, reference_range) SELECT seq_lab_test_types.NEXTVAL, 'GLU', 'Glukoz', 'mg/dL', '70-100' FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM lab_test_types WHERE code = 'GLU');
INSERT INTO lab_test_types (id, code, name, unit, reference_range) SELECT seq_lab_test_types.NEXTVAL, 'HGB', 'Hemoglobin', 'g/dL', '12-16' FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM lab_test_types WHERE code = 'HGB');
INSERT INTO lab_test_types (id, code, name, unit, reference_range) SELECT seq_lab_test_types.NEXTVAL, 'WBC', 'Lökosit', '10^3/µL', '4-10' FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM lab_test_types WHERE code = 'WBC');
INSERT INTO lab_test_types (id, code, name, unit, reference_range) SELECT seq_lab_test_types.NEXTVAL, 'CRP', 'CRP', 'mg/L', '0-5' FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM lab_test_types WHERE code = 'CRP');

COMMIT;

-- Not: Doktor ve sekreter kullanıcıları API veya Admin panelinden oluşturulabilir.
-- İlk giriş için admin/Admin123! kullanın (BCrypt hash'i uygulama tarafında üretilmeli).
-- Hash üretmek için: BCrypt.Net.BCrypt.HashPassword("Admin123!")
