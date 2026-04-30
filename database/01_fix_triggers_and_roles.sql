-- HBYS bağlantısında çalıştır.
-- Geçersiz trigger'ları siler; roller zaten varsa tekrar eklemez.
-- Uygulama (C#) id için sequence kullanacak, trigger gerekmez.

BEGIN
   FOR r IN (SELECT trigger_name FROM user_triggers WHERE trigger_name LIKE 'TR_%_BI') LOOP
      EXECUTE IMMEDIATE 'DROP TRIGGER ' || r.trigger_name;
   END LOOP;
END;
/

INSERT INTO roles (id, name, description) SELECT seq_roles.NEXTVAL, 'Admin', 'Sistem yöneticisi - kullanıcı/rol ve log yönetimi' FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM roles WHERE name = 'Admin');
INSERT INTO roles (id, name, description) SELECT seq_roles.NEXTVAL, 'Doctor', 'Doktor - randevu, muayene, reçete, tahlil isteği' FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM roles WHERE name = 'Doctor');
INSERT INTO roles (id, name, description) SELECT seq_roles.NEXTVAL, 'Secretary', 'Sekreter - hasta kaydı, randevu oluşturma' FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM roles WHERE name = 'Secretary');
INSERT INTO roles (id, name, description) SELECT seq_roles.NEXTVAL, 'LabPersonnel', 'Laboratuvar personeli - tahlil sonuç girişi' FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM roles WHERE name = 'LabPersonnel');

COMMIT;
