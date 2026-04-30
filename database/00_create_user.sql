-- ============================================================
-- Bu script'i SADECE BİR KEZ çalıştırın ve SYS veya SYSDBA ile
-- bağlı olarak çalıştırın. Sonra SQL Developer'da HBYS kullanıcısı
-- ile yeni bağlantı açıp 01_schema.sql dosyasını o bağlantıda çalıştırın.
-- ============================================================

-- HBYS kullanıcısı oluştur (şifreyi kendi şifrenizle değiştirin)
CREATE USER HBYS IDENTIFIED BY HBYS123
  DEFAULT TABLESPACE USERS
  QUOTA UNLIMITED ON USERS;

-- Gerekli yetkiler (CREATE SESSION = bağlanabilmesi için zorunlu)
GRANT CREATE SESSION TO HBYS;
GRANT CONNECT, RESOURCE TO HBYS;
GRANT CREATE VIEW TO HBYS;
GRANT CREATE SEQUENCE TO HBYS;
GRANT CREATE TABLE TO HBYS;
GRANT CREATE TRIGGER TO HBYS;
