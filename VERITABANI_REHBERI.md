# HBYS – Veritabanı Detaylı Rehberi

Bu dosya, projedeki **Oracle veritabanı** yapısını tablolar, ilişkiler, view'lar, trigger'lar ve script sırasıyla birlikte anlatır.

---

## 1. Script Çalıştırma Sırası

Script'leri **mutlaka bu sırayla** çalıştır:

| Sıra | Dosya | Ne yapar? |
|------|--------|-----------|
| 0 | `00_create_user.sql` | HBYS kullanıcısı ve yetkileri (SYS/SYSDBA ile, **bir kez**) |
| 1 | `01_schema.sql` | Tüm tablolar, sequence'lar, indeksler, varsayılan roller |
| 2 | `02_views_analytics.sql` | İstatistik/analitik view'lar |
| 3 | `03_audit_trigger.sql` | Audit log yazan trigger'lar |
| 4 | `04_seed_data.sql` | Örnek branşlar ve tahlil türleri |
| (opsiyonel) | `01_fix_triggers_and_roles.sql` | Eski BI trigger'ları temizler, roller yoksa ekler |
| (opsiyonel) | `06_alter_lab_requests_nullable.sql` | `lab_requests` için appointment_id, doctor_id nullable |
| (opsiyonel) | `07_seed_veznedar_role.sql` | Veznedar rolünü ekler |
| (ödev için) | `10_project_requirements.sql` | 3 function + 3 procedure + trigger setleri + id trigger'ları |

**Not:** `00_create_user.sql` sonrası artık **HBYS** kullanıcısı ile bağlanıp 01, 02, 03, 04'ü bu kullanıcıda çalıştırırsın.

---

## 2. Kullanıcı ve Yetkiler (00_create_user.sql)

- **CREATE USER HBYS** – Şifre örnek: `HBYS123` (kendi şifreni koy).
- **DEFAULT TABLESPACE USERS**, **QUOTA UNLIMITED ON USERS** – Tüm nesneler USERS tablespace'te.
- Verilen yetkiler: **CREATE SESSION**, **CONNECT**, **RESOURCE**, **CREATE VIEW**, **CREATE SEQUENCE**, **CREATE TABLE**, **CREATE TRIGGER**.

Böylece HBYS kullanıcısı tablo, view, sequence, trigger oluşturabilir ve uygulama bu kullanıcı ile bağlanır.

---

## 3. Sequence'lar (01_schema.sql)

Tüm tablolarda **id** alanı için Oracle **sequence** kullanılıyor. INSERT sırasında `seq_xxx.NEXTVAL` ile yeni id alınır.

| Sequence | Kullanıldığı tablo |
|----------|--------------------|
| seq_roles | roles |
| seq_users | users |
| seq_branches | branches |
| seq_doctors | doctors |
| seq_patients | patients |
| seq_appointments | appointments |
| seq_examination_notes | examination_notes |
| seq_prescriptions | prescriptions |
| seq_prescription_items | prescription_items |
| seq_lab_test_types | lab_test_types |
| seq_lab_requests | lab_requests |
| seq_lab_request_items | lab_request_items |
| seq_lab_results | lab_results |
| seq_audit_logs | audit_logs |

**NOCACHE ORDER** – Sıra garantisi için; özellikle audit ve log tablolarında anlamlı.

---

## 4. Tablolar – Tek Tek Açıklama

### 4.1 roles (Roller)

Sistemdeki **rol tanımları**. Her kullanıcı bir role bağlı.

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key (sequence) |
| name | VARCHAR2(50) NOT NULL UNIQUE | Rol adı: Admin, Doctor, Secretary, LabPersonnel, Veznedar |
| description | VARCHAR2(200) | Açıklama |
| created_at | TIMESTAMP | Oluşturulma zamanı |

**Varsayılan veri (01_schema.sql):** Admin, Doctor, Secretary, LabPersonnel. Veznedar sonradan `07_seed_veznedar_role.sql` ile eklenir.

---

### 4.2 users (Kullanıcılar – sistem girişi)

Sisteme **giriş yapan** kullanıcılar (personel). Şifre düz metin değil, **BCrypt hash** saklanır.

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key |
| username | VARCHAR2(100) NOT NULL UNIQUE | Giriş adı |
| password_hash | VARCHAR2(500) NOT NULL | BCrypt ile hash'lenmiş şifre |
| email | VARCHAR2(200) | E-posta |
| role_id | NUMBER NOT NULL FK → roles(id) | Hangi rol |
| is_active | NUMBER(1) DEFAULT 1 | 1=aktif, 0=pasif |
| last_login_at | TIMESTAMP | Son giriş |
| created_at, updated_at | TIMESTAMP | Denetim alanları |

**İlişki:** Bir kullanıcı tam olarak bir role aittir. Doctor rolündeyse ayrıca `doctors` tablosunda da satır vardır.

---

### 4.3 branches (Branşlar / Poliklinikler)

Poliklinik veya bölüm tanımları (Genel Cerrahi, Dahiliye, Kardiyoloji vb.).

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key |
| name | VARCHAR2(100) NOT NULL | Branş adı |
| code | VARCHAR2(20) UNIQUE | Kısa kod (GC, DAH, KAR vb.) |
| description | VARCHAR2(500) | Açıklama |
| is_active | NUMBER(1) DEFAULT 1 | Aktif/pasif |
| created_at | TIMESTAMP | Oluşturulma |

**İlişki:** Her doktor bir branşa bağlı (`doctors.branch_id`).

---

### 4.4 doctors (Doktorlar)

**Sistemde giriş yapan doktorlar.** `users` ile 1–1 ilişki: bir user “Doctor” rolündeyse bu tabloda da kaydı vardır.

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key |
| user_id | NUMBER NOT NULL UNIQUE FK → users(id) | Hangi kullanıcı (giriş hesabı) |
| branch_id | NUMBER NOT NULL FK → branches(id) | Hangi branş |
| title | VARCHAR2(50) | Ünvan (Dr., Doç. Dr. vb.) |
| first_name | VARCHAR2(100) NOT NULL | Ad |
| last_name | VARCHAR2(100) NOT NULL | Soyad |
| identity_number | VARCHAR2(20) | TC (opsiyonel) |
| phone | VARCHAR2(20) | Telefon |
| created_at, updated_at | TIMESTAMP | Denetim |

**İlişki:**  
- `doctors.user_id` → `users.id` (bir user en fazla bir doctor kaydı)  
- `doctors.branch_id` → `branches.id`

Randevu, reçete, muayene notu, tahlil isteği hep `doctor_id` ile bu tabloya referans verir.

---

### 4.5 patients (Hastalar)

Hastane **hastaları**. Sistem kullanıcısı değiller; sadece hasta bilgisi tutulur.

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key |
| identity_number | VARCHAR2(20) NOT NULL UNIQUE | TC Kimlik No |
| first_name | VARCHAR2(100) NOT NULL | Ad |
| last_name | VARCHAR2(100) NOT NULL | Soyad |
| birth_date | DATE NOT NULL | Doğum tarihi |
| gender | VARCHAR2(10) | Cinsiyet (E/K vb.) |
| phone | VARCHAR2(20) | Telefon |
| email | VARCHAR2(200) | E-posta |
| address | VARCHAR2(500) | Adres |
| blood_type | VARCHAR2(10) | Kan grubu (A+, B- vb.) |
| created_at, updated_at | TIMESTAMP | Denetim |

**İlişki:** Başka tabloda FK yok; randevu, reçete, tahlil isteği `patient_id` ile bu tabloya referans verir.

---

### 4.6 appointments (Randevular)

Hasta + doktor + tarih/saat randevusu.

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key |
| patient_id | NUMBER NOT NULL FK → patients(id) | Hasta |
| doctor_id | NUMBER NOT NULL FK → doctors(id) | Doktor |
| appointment_date | DATE NOT NULL | Randevu tarihi |
| start_time | VARCHAR2(5) NOT NULL | Başlangıç saati (örn. 09:00) |
| end_time | VARCHAR2(5) | Bitiş saati (opsiyonel) |
| status | VARCHAR2(20) DEFAULT 'SCHEDULED' | SCHEDULED, COMPLETED, CANCELLED, NO_SHOW (CHECK) |
| notes | VARCHAR2(1000) | Notlar |
| created_by | NUMBER FK → users(id) | Randevuyu oluşturan kullanıcı (sekretör vb.) |
| created_at, updated_at | TIMESTAMP | Denetim |

**İlişkiler:**  
- `patient_id` → patients  
- `doctor_id` → doctors  
- `created_by` → users  

Muayene notu, reçete ve tahlil isteği genelde bir **randevuya** bağlıdır (`appointment_id`).

---

### 4.7 examination_notes (Muayene notları)

Bir **randevu** için doktorun yazdığı muayene notu (şikayet, teşhis, notlar).

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key |
| appointment_id | NUMBER NOT NULL FK → appointments(id) | Hangi randevu |
| doctor_id | NUMBER NOT NULL FK → doctors(id) | Hangi doktor yazdı |
| complaint | VARCHAR2(1000) | Şikayet |
| diagnosis | VARCHAR2(1000) | Teşhis |
| notes | CLOB | Serbest not |
| created_at | TIMESTAMP | Oluşturulma |

**İlişki:** Bir randevuya birden fazla muayene notu teorik olarak açılabilir; uygulama genelde randevu başına bir not mantığında kullanabilir.

---

### 4.8 prescriptions (Reçeteler)

Bir **randevu** için yazılan reçete. Detay satırları `prescription_items` tablosunda.

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key |
| appointment_id | NUMBER NOT NULL FK → appointments(id) | Hangi randevu |
| patient_id | NUMBER NOT NULL FK → patients(id) | Hasta |
| doctor_id | NUMBER NOT NULL FK → doctors(id) | Reçeteyi yazan doktor |
| prescription_no | VARCHAR2(50) UNIQUE | Reçete numarası (benzersiz) |
| notes | VARCHAR2(1000) | Notlar |
| created_at | TIMESTAMP | Oluşturulma |

**İlişki:** Reçete satırları `prescription_items` ile 1–N; silme cascade (`ON DELETE CASCADE`).

---

### 4.9 prescription_items (Reçete satırları – ilaçlar)

Bir reçetedeki her ilaç için bir satır.

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key |
| prescription_id | NUMBER NOT NULL FK → prescriptions(id) ON DELETE CASCADE | Hangi reçete |
| drug_name | VARCHAR2(200) NOT NULL | İlaç adı |
| dosage | VARCHAR2(100) | Doz |
| frequency | VARCHAR2(100) | Kullanım sıklığı (günde 2 kez vb.) |
| duration | VARCHAR2(100) | Süre (7 gün vb.) |
| instructions | VARCHAR2(500) | Kullanım talimatı |

Reçete silinirse satırlar da silinir (CASCADE).

---

### 4.10 lab_test_types (Tahlil türleri)

Laboratuvar **tahlil türü** katalogu (Glukoz, Hemoglobin, Lökosit, CRP vb.).

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key |
| code | VARCHAR2(50) NOT NULL UNIQUE | Kod (GLU, HGB, WBC, CRP) |
| name | VARCHAR2(200) NOT NULL | Ad |
| unit | VARCHAR2(50) | Birim (mg/dL, g/dL vb.) |
| reference_range | VARCHAR2(200) | Referans aralığı (70-100 vb.) |
| is_active | NUMBER(1) DEFAULT 1 | Aktif/pasif |

**İlişki:** `lab_request_items` bu tabloya `test_type_id` ile bağlanır; bir istekte “hangi tahliller” buradan seçilir.

---

### 4.11 lab_requests (Tahlil istekleri)

Doktorun (veya sekreterin) açtığı **tahlil isteği**. Hangi tahlillerin istendiği `lab_request_items` tablosunda.

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key |
| appointment_id | NUMBER FK → appointments(id) | İsteğe bağlı randevu (06_alter ile NULL olabilir) |
| patient_id | NUMBER NOT NULL FK → patients(id) | Hasta |
| doctor_id | NUMBER FK → doctors(id) | İsteği açan doktor (nullable olabilir) |
| request_date | TIMESTAMP | İstek tarihi |
| status | VARCHAR2(20) DEFAULT 'PENDING' | PENDING, IN_PROGRESS, COMPLETED, CANCELLED (CHECK) |
| notes | VARCHAR2(500) | Notlar |

**Not:** `06_alter_lab_requests_nullable.sql` ile `appointment_id` ve `doctor_id` NULL yapılmış; böylece sekreter sadece hasta + tahlil türü ile de istek açabilir.

---

### 4.12 lab_request_items (Tahlil isteği detayı)

Bir **lab_request** içinde hangi **tahlil türleri**nin istendiği.

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key |
| lab_request_id | NUMBER NOT NULL FK → lab_requests(id) ON DELETE CASCADE | Hangi istek |
| test_type_id | NUMBER NOT NULL FK → lab_test_types(id) | Hangi tahlil türü |

İstek silinirse satırlar da silinir. Her satır için sonuç `lab_results` tablosunda tek satırla (veya uygulama tasarımına göre) tutulur.

---

### 4.13 lab_results (Tahlil sonuçları)

Laboratuvar personeli, **lab_request_items** satırları için sonuç girer.

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key |
| lab_request_item_id | NUMBER NOT NULL FK → lab_request_items(id) | Hangi istek satırı |
| result_value | VARCHAR2(500) | Sonuç değeri |
| result_unit | VARCHAR2(50) | Birim |
| reference_range | VARCHAR2(200) | Referans aralığı |
| status | VARCHAR2(20) DEFAULT 'PENDING' | PENDING, COMPLETED, CANCELLED (CHECK) |
| performed_at | TIMESTAMP | Tahlilin yapıldığı zaman |
| entered_by | NUMBER FK → users(id) | Sonucu giren kullanıcı (lab personeli) |
| notes | VARCHAR2(500) | Notlar |
| created_at | TIMESTAMP | Kayıt zamanı |

**İlişki:** Bir istek satırı (`lab_request_item`) için bir sonuç kaydı (veya uygulama kurallarına göre birden fazla).

---

### 4.14 audit_logs (Denetim kayıtları)

**Kim, neye, ne zaman** erişti veya değişiklik yaptı. Hem API middleware hem de tablo trigger'ları bu tabloya yazar.

| Kolon | Tip | Açıklama |
|-------|-----|----------|
| id | NUMBER PK | Primary key |
| user_id | NUMBER FK → users(id) | İşlemi yapan kullanıcı (trigger'da NULL olabilir) |
| username | VARCHAR2(100) | Kullanıcı adı (raporlama için) |
| action | VARCHAR2(50) NOT NULL | INSERT, UPDATE, DELETE, API_ACCESS vb. |
| entity_type | VARCHAR2(100) | Hangi varlık: Patient, Appointment, Prescription, LabResult, Request vb. |
| entity_id | VARCHAR2(50) | İlgili kaydın id’si |
| old_value | CLOB | Eski değer (UPDATE/DELETE) |
| new_value | CLOB | Yeni değer (INSERT/UPDATE) |
| ip_address | VARCHAR2(50) | İstek IP (API’den) |
| user_agent | VARCHAR2(500) | Tarayıcı/istemci bilgisi |
| created_at | TIMESTAMP | Kayıt zamanı |

---

## 5. İndeksler (01_schema.sql)

Sorgu performansı için tanımlı indeksler:

| İndeks | Tablo | Kolon(lar) | Amaç |
|--------|-------|------------|------|
| idx_audit_user | audit_logs | user_id | Kullanıcıya göre log filtreleme |
| idx_audit_entity | audit_logs | entity_type, entity_id | Varlığa göre log filtreleme |
| idx_audit_created | audit_logs | created_at | Tarih aralığı sorguları |
| idx_appointments_doctor_date | appointments | doctor_id, appointment_date | Doktorun günlük randevu listesi |
| idx_appointments_patient | appointments | patient_id | Hastanın randevu geçmişi |
| idx_lab_requests_patient | lab_requests | patient_id | Hastanın tahlil istekleri |
| idx_prescriptions_patient | prescriptions | patient_id | Hastanın reçeteleri |

---

## 6. Tablo İlişkileri – Özet Şema

```
roles (1) ──────< (N) users
                      │
                      │ 1
                      ▼
branches (1) ──────< (N) doctors <────── 1 users (user_id)
     │                    │
     │                    │ N
     │                    ▼
     │              appointments (N) >──── patients (1)
     │                    │
     │                    ├── examination_notes (1–N)
     │                    ├── prescriptions (1–N) ──> prescription_items (1–N)
     │                    └── lab_requests (1–N) ──> lab_request_items (1–N) ──> lab_test_types (1)
     │                                    │
     │                                    └──> lab_results (1–N), entered_by → users

audit_logs ── user_id → users (opsiyonel)
```

- **roles → users:** Bir rol, birden çok kullanıcıda kullanılır.  
- **users → doctors:** 1–1 (sadece Doctor rolündekiler).  
- **branches → doctors:** Bir branşta birden çok doktor.  
- **patients:** Bağımsız; randevu, reçete, tahlil isteği patient_id ile bağlanır.  
- **appointments:** patient + doctor + tarih/saat; muayene notu, reçete, tahlil isteği appointment’a bağlanabilir.  
- **lab_requests:** 06_alter sonrası appointment_id ve doctor_id nullable; sekreter hasta + tahlil türü ile de istek açabilir.

---

## 7. View'lar (02_views_analytics.sql)

Raporlama ve istatistik için **sadece okuma** view’ları.

| View | Açıklama |
|------|----------|
| **v_daily_patient_count** | Günlük hasta sayısı ve randevu sayısı (iptal hariç). visit_date, patient_count, appointment_count. |
| **v_doctor_patient_stats** | Doktor başına toplam ve son 30 gün hasta/randevu sayıları. doctor_id, doctor_name, branch_name, total_patients, patients_last_30_days, total_appointments, appointments_last_30_days. |
| **v_appointment_summary_by_branch** | Günlük, branş bazlı randevu sayısı ve o gün içinde sıralama (RANK). appt_date, branch_name, appointment_count, rank_by_count. |
| **v_patient_last_visit** | Hastanın son randevu tarihi ve toplam randevu sayısı. patient_id, patient_name, identity_number, last_visit_date, total_visits. |
| **v_prescription_stats** | Doktor bazlı reçete sayısı ve toplam ilaç satırı. doctor_id, doctor_name, prescription_count, total_drug_items. |
| **v_lab_request_summary** | Tahlil isteği özeti: toplam test sayısı, tamamlanan test sayısı. request_id, patient_id, patient_name, request_date, request_status, total_tests, completed_tests. |
| **v_audit_user_activity** | Kullanıcı bazlı audit özeti: action, entity_type başına sayı, ilk/son aktivite. user_id, username, action, entity_type, action_count, first_activity, last_activity. |

Bunları API veya raporlama ekranlarında doğrudan SELECT ile kullanabilirsin.

---

## 8. Trigger'lar (03_audit_trigger.sql)

Belirli tablolarda **INSERT/UPDATE/DELETE** sonrası otomatik olarak `audit_logs` tablosuna kayıt yazan trigger’lar. `EXECUTE IMMEDIATE` ile PL/SQL blok içinde tanımlanıyor; script aracının noktalı virgülleri yanlış bölmesi engelleniyor.

| Trigger | Tablo | Ne yazar? |
|---------|--------|-----------|
| **tr_audit_patients** | patients | INSERT/UPDATE/DELETE → entity_type='Patient', old/new özet değerler. |
| **tr_audit_appointments** | appointments | INSERT/UPDATE/DELETE → entity_type='Appointment', özellikle status değişimi. |
| **tr_audit_prescriptions** | prescriptions | INSERT/UPDATE/DELETE → entity_type='Prescription', id ve prescription_no. |
| **tr_audit_lab_results** | lab_results | INSERT/UPDATE/DELETE → entity_type='LabResult'; entered_by audit’e user_id olarak yazılabilir. |

Trigger’lar **user_id**’yi trigger içinde set etmiyor (NULL kalır); API tarafındaki **AuditLogMiddleware** ise kullanıcıyı ve IP/User-Agent’i yazar. Yani hem “kim API’den ne yaptı” hem “veritabanında bu tabloda ne değişti” audit’te bir arada tutulur.

---

## 9. Seed / Örnek Veri

- **01_schema.sql:** Varsayılan **roller** (Admin, Doctor, Secretary, LabPersonnel) INSERT.  
- **04_seed_data.sql:** Örnek **branşlar** (Genel Cerrahi, Dahiliye, Kardiyoloji) ve **lab_test_types** (GLU, HGB, WBC, CRP). Aynı code ile tekrar ekleme yapılmaz (WHERE NOT EXISTS).  
- **07_seed_veznedar_role.sql:** **Veznedar** rolü eklenir (yoksa).  

İlk **Admin** kullanıcısı veritabanına doğrudan konmaz; şifre BCrypt ile uygulama tarafında üretilir. README’deki gibi `POST /api/bootstrap/seed-admin` (veya kullanıcı oluşturma API’si) ile admin kullanıcısı oluşturulur; örnek giriş: **admin** / **Admin123!**.

---

## 10. Özet Tablo Listesi

| # | Tablo | Kısa açıklama |
|---|--------|----------------|
| 1 | roles | Rol tanımları |
| 2 | users | Sistem kullanıcıları (giriş, şifre hash, rol) |
| 3 | branches | Poliklinikler |
| 4 | doctors | Doktorlar (user + branş) |
| 5 | patients | Hastalar |
| 6 | appointments | Randevular (hasta + doktor + tarih/saat) |
| 7 | examination_notes | Muayene notları (randevuya bağlı) |
| 8 | prescriptions | Reçeteler (randevu + hasta + doktor) |
| 9 | prescription_items | Reçete ilaç satırları |
| 10 | lab_test_types | Tahlil türü katalogu |
| 11 | lab_requests | Tahlil istekleri (hasta; randevu/doktor opsiyonel) |
| 12 | lab_request_items | İstekte hangi tahliller |
| 13 | lab_results | Tahlil sonuçları (lab personeli girer) |
| 14 | audit_logs | Denetim kayıtları |

Tablolar arası ilişkileri takip etmek için yukarıdaki **Bölüm 6** şeması ve her tablonun **FK** açıklamaları yeterli olur. View’lar ve trigger’lar ise **Bölüm 7** ve **Bölüm 8**’de özetlendi.

Bu rehber, veritabanı kısmını detaylıca öğrenmek için tek referans olarak kullanılabilir; script sırası, her tablonun anlamı ve ilişkiler hep bu dokümanda toplandı.

---

## 11. Ödev Gereklilik Kontrolü

`database/10_project_requirements.sql` dosyası ile aşağıdakiler tamamlanır:

- **En az 3 prosedür:** `sp_create_patient`, `sp_schedule_appointment`, `sp_prepare_lab_results`
- **En az 3 fonksiyon:** `fn_get_patient_visit_count`, `fn_get_doctor_daily_appointment_count`, `fn_get_lab_completion_rate`
- **En az 3 trigger:** `tr_patients_set_updated_at`, `tr_doctors_set_updated_at`, `tr_appointments_set_updated_at`
- **ID + sequence trigger şartı:** tüm ana tablolarda `tr_*_bi` BEFORE INSERT trigger seti

Kontrol sorguları:

```sql
SELECT object_type, COUNT(*) AS adet
FROM user_objects
WHERE object_name IN (
  'SP_CREATE_PATIENT',
  'SP_SCHEDULE_APPOINTMENT',
  'SP_PREPARE_LAB_RESULTS',
  'FN_GET_PATIENT_VISIT_COUNT',
  'FN_GET_DOCTOR_DAILY_APPOINTMENT_COUNT',
  'FN_GET_LAB_COMPLETION_RATE',
  'TR_PATIENTS_SET_UPDATED_AT',
  'TR_DOCTORS_SET_UPDATED_AT',
  'TR_APPOINTMENTS_SET_UPDATED_AT'
)
GROUP BY object_type
ORDER BY object_type;
```

Tüm trigger/procedure/function listesini görmek için:

```sql
SELECT object_type, object_name, status
FROM user_objects
WHERE object_type IN ('TRIGGER', 'PROCEDURE', 'FUNCTION', 'VIEW')
ORDER BY object_type, object_name;
```
