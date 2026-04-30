-- Sekreter sadece hasta + tahlil türü ile istek açabilsin diye appointment_id ve doctor_id nullable yapılıyor.
-- HBYS kullanıcısı ile çalıştırın.

ALTER TABLE lab_requests MODIFY (appointment_id NULL);
ALTER TABLE lab_requests MODIFY (doctor_id NULL);
