# HBYS Projesi – Detaylı Öğrenme Rehberi

Bu rehber, projeyi **baştan sona** anlaman ve her katmanı öğrenmen için yazıldı. Sırayla okuyup kodla birlikte takip et.

---

## 1. Proje Nedir?

**HBYS** = **H**astane **B**ilgi **Y**önetim **S**istemi. Tek bir hastane için:

- **Backend:** ASP.NET Core Web API (.NET 9), Oracle veritabanı
- **Frontend:** React + Vite + TypeScript (SPA)
- **Kimlik doğrulama:** JWT, rol bazlı yetkilendirme

Kullanıcı tipleri:

| Rol | Ne yapabilir? |
|-----|----------------|
| **Admin** | Kullanıcı/rol yönetimi, sistem logları, istatistikler |
| **Doctor** | Kendi randevuları, muayene notu, reçete, tahlil isteği |
| **Secretary** | Hasta kaydı, randevu oluşturma |
| **LabPersonnel** | Tahlil sonuç girişi |
| **Veznedar** | Randevu, hasta listesi (veznedar rolü ek scriptlerle eklenmiş) |

---

## 2. Genel Mimari (Katmanlar)

```
┌─────────────────────────────────────────────────────────────────┐
│  FRONTEND (React + Vite + TypeScript)                           │
│  Sayfalar, formlar, API çağrıları (axios), AuthContext           │
└───────────────────────────┬────────────────────────────────────┘
                             │ HTTP + JWT
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│  HBYS.API (Controllers)                                         │
│  Route'lar, [Authorize], parametre binding, HTTP yanıtları       │
└───────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│  HBYS.Application (Services + DTOs + Interfaces)                │
│  İş kuralları, DTO dönüşümü, validasyon                         │
└───────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│  HBYS.Infrastructure (Repositories + Oracle bağlantı)           │
│  SQL, Dapper, OracleConnectionFactory                           │
└───────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│  HBYS.Core (Entities, Constants)                                 │
│  Veritabanına karşılık gelen sınıflar, rol isimleri             │
└───────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│  Oracle Database                                                 │
│  Tablolar, view'lar, trigger'lar, sequence'lar                  │
└─────────────────────────────────────────────────────────────────┘
```

**Önemli:** API sadece **interface**’lere (örn. `IPatientService`) bağımlı; somut sınıflar (`PatientService`, `PatientRepository`) `Program.cs` içinde **dependency injection** ile verilir. Bu sayede test ve değişiklik kolaylaşır.

---

## 3. Veritabanı (Oracle)

### 3.1 Script sırası

Script’leri **bu sırayla** çalıştır:

1. `database/01_schema.sql` – Tablolar ve sequence’lar  
2. `database/02_views_analytics.sql` – İstatistik view’ları  
3. `database/03_audit_trigger.sql` – Tablo değişikliklerini `audit_logs`’a yazan trigger’lar  
4. `database/04_seed_data.sql` – Branşlar, tahlil türleri vb.

### 3.2 Ana tablolar ve ilişkiler

- **roles** – Admin, Doctor, Secretary, LabPersonnel (ve gerekiyorsa Veznedar).
- **users** – Giriş bilgisi: `username`, `password_hash` (BCrypt), `role_id` → roles.
- **branches** – Poliklinikler (Genel Cerrahi, Dahiliye, Kardiyoloji vb.).
- **doctors** – `user_id` → users, `branch_id` → branches. Bir kullanıcı “Doctor” rolündeyse bu tabloda kaydı vardır.
- **patients** – TC, ad, soyad, doğum tarihi, iletişim vb. (Bağımsız tablo.)
- **appointments** – `patient_id`, `doctor_id`, tarih, saat, `status` (SCHEDULED, COMPLETED, CANCELLED, NO_SHOW). Randevuyu oluşturan `created_by` → users.
- **examination_notes** – Randevuya bağlı muayene notu: `appointment_id`, `doctor_id`, şikayet, teşhis, notlar.
- **prescriptions** – Reçete: `appointment_id`, `patient_id`, `doctor_id`. **prescription_items** – İlaç satırları (reçeteye bağlı).
- **lab_test_types** – Tahlil türleri (GLU, HGB, WBC vb.).
- **lab_requests** – Doktorun tahlil isteği: `appointment_id`, `patient_id`, `doctor_id`, `status` (PENDING, IN_PROGRESS, COMPLETED, CANCELLED).
- **lab_request_items** – Bir istekte hangi tahlillerin istendiği (lab_requests + lab_test_types).
- **lab_results** – Her tahlil satırı için sonuç: `lab_request_item_id`, `result_value`, `entered_by` → users.
- **audit_logs** – Kim, hangi entity’ye, ne zaman erişti / ne değiştirdi (API + trigger’lar).

İlişki özeti: **User → Role**, **Doctor → User + Branch**, **Appointment → Patient + Doctor**, **Reçete / Muayene / Tahlil isteği → Appointment + Patient + Doctor**.

### 3.3 View’lar (02_views_analytics.sql)

- Günlük hasta/randevu sayıları  
- Doktor başına hasta/randevu istatistikleri  
- Branş bazlı randevu özeti (RANK/DENSE_RANK ile)  
- Hasta son randevu tarihi  
- Reçete istatistikleri  
- Tahlil istek/tamamlanma özeti  

Bunlar raporlama ve istatistik ekranları için kullanılabilir.

### 3.4 Trigger’lar (03_audit_trigger.sql)

`patients`, `appointments` vb. tablolarda INSERT/UPDATE/DELETE sonrası `audit_logs` tablosuna otomatik kayıt yazılır. Böylece hem API üzerinden hem doğrudan veritabanı değişiklikleri izlenir.

---

## 4. Backend Katmanları (Detay)

### 4.1 HBYS.Core

- **Entities:** Veritabanı satırına karşılık gelen POCO sınıfları (örn. `Patient`, `Appointment`, `User`, `Role`). Property isimleri C# convention’ına uygun; Oracle tarafında alias ile eşleşir (örn. `first_name AS FirstName`).
- **Constants:** `RoleNames.cs` – "Admin", "Doctor", "Secretary", "LabPersonnel", "Veznedar" sabitleri. Rol isimlerini tek yerde tutmak için.

**Örnek incele:** `src/HBYS.Core/Entities/Patient.cs`

### 4.2 HBYS.Application

- **DTOs:** API’den dışarı verilen veya dışarıdan alınan modeller. Entity’den farklı olabilir (ör. CreatedAt göstermeyebilir). Klasör yapısı: `DTOs/Patient/PatientDto.cs`, `CreatePatientRequest` vb.
- **Interfaces:**  
  - Servis arayüzleri: `IPatientService`, `IAuthService`…  
  - Repository arayüzleri: `IPatientRepository`, `IUserRepository`…  
- **Services:** İş mantığı burada. Repository’yi çağırır, entity ↔ DTO dönüşümünü yapar, gerekirse hata fırlatır (örn. “TC zaten kayıtlı”).

**Örnek akış (Hasta ekleme):**

1. `PatientService.CreateAsync(CreatePatientRequest)`  
2. TC ile mevcut hasta var mı diye `_patientRepository.GetByIdentityNumberAsync`  
3. Varsa `InvalidOperationException`  
4. Yoksa yeni `Patient` entity oluştur, `_patientRepository.InsertAsync`  
5. Dönen id ile entity’yi tamamla, `MapToDto(patient)` ile DTO dön.

**İncele:** `Application/Services/PatientService.cs`, `Application/Interfaces/IPatientService.cs`, `Application/DTOs/Patient/PatientDto.cs`

### 4.3 HBYS.Infrastructure

- **Data:**  
  - `IOracleConnectionFactory` / `OracleConnectionFactory`: `appsettings.json`’daki connection string ile Oracle bağlantısı açar.  
  - `OracleDecimalHandler`: Oracle NUMBER’ı C# decimal’e map’ler (Dapper için).
- **Repositories:** Her entity için (veya mantıksal grup için) bir repository. **Dapper** ile SQL yazılır; parametreler `:paramName` ile verilir. Oracle’da ID üretimi için sequence kullanılır (örn. `seq_patients.NEXTVAL`), bazen `RETURNING id INTO :id` ile yeni id alınır.

**Örnek incele:** `Infrastructure/Repositories/PatientRepository.cs` – `GetByIdAsync`, `SearchAsync`, `InsertAsync`, `UpdateAsync`. SQL’de kolon isimleri C# property isimlerine alias ile eşleniyor.

### 4.4 HBYS.API

- **Program.cs:**  
  - Dapper için Oracle decimal handler kaydı.  
  - Controllers, Swagger.  
  - JWT Authentication (SecretKey, Issuer, Audience, ExpiryMinutes).  
  - CORS (varsayılan frontend: http://localhost:5173).  
  - Middleware sırası: `GlobalExceptionMiddleware` → `AuditLogMiddleware` → (Dev’de Swagger) → CORS → Authentication → Authorization → MapControllers.  
  - Tüm servis ve repository’ler DI ile register edilir (AddScoped/AddSingleton).
- **Controllers:**  
  - `[ApiController]`, `[Route("api/[controller]")]`.  
  - `[Authorize]` veya `[Authorize(Roles = "Admin,Secretary")]` ile rol kısıtı.  
  - Action’da servisi çağır, DTO dön, `NotFound()`, `CreatedAtAction()` vb. kullan.
- **Middleware:**  
  - `GlobalExceptionMiddleware`: Yakalanmamış hataları yakalar, uygun HTTP cevabı ve mesajı döner.  
  - `AuditLogMiddleware`: Başarılı (2xx) ve GET dışı istekleri `IAuditService` ile `audit_logs`’a yazar (action, path, user, IP, User-Agent).

**Örnek incele:** `API/Controllers/PatientsController.cs` – GET my (sadece Doctor), GET by id, GET search, POST create (Admin/Secretary), PUT update (Admin/Secretary). `AuthController.cs` – POST login, JWT dönüşü.

---

## 5. Frontend Yapısı

### 5.1 Giriş noktası

- `frontend/index.html` → `src/main.tsx`  
- `main.tsx`: React root, `ErrorBoundary` + `App` render.

### 5.2 Routing ve yetkilendirme

- `App.tsx`: `BrowserRouter` + `AuthProvider` + `Routes`.  
  - `/login` → `Login` (herkese açık).  
  - `/` → `ProtectedRoute` içinde `Layout`; alt route’lar: `/patients`, `/appointments`, `/doctors`, `/users`, `/audit`, `/lab`, `/prescriptions` vb.  
  - `ProtectedRoute`: Giriş yoksa `/login`’e yönlendirir; `roles` verilmişse sadece o rollere sayfa açılır.
- `Layout.tsx`: Üst menü (rol bazlı, `getMenuForRole`), kullanıcı adı/rol, çıkış butonu; içerik için `<Outlet />`.

**İncele:** `frontend/src/App.tsx`, `frontend/src/components/ProtectedRoute.tsx`, `frontend/src/components/Layout.tsx`, `frontend/src/config/menu.ts`

### 5.3 Kimlik ve API çağrıları

- **AuthContext (`context/AuthContext.tsx`):**  
  - `user` (username, role, userId, doctorId), `token`.  
  - `login(LoginResponse)` → token ve user bilgisini state + localStorage’a yazar.  
  - `logout()` → state ve localStorage temizlenir.  
  - `hasRole(...roles)` → sayfa/buton görünürlüğü için.
- **API client (`api/client.ts`):**  
  - `axios` instance, `baseURL`: `VITE_API_URL` veya `http://localhost:5000/api`.  
  - Request interceptor: `localStorage`’dan token alır, `Authorization: Bearer <token>` ekler.  
  - Response interceptor: 401’de token/user silinir ve `/login`’e yönlendirilir.  
  - Her modül için fonksiyonlar: `authApi.login`, `patientsApi.search`, `patientsApi.create`, `appointmentsApi.getMy` vb.

### 5.4 Sayfa örneği: Hastalar

- `pages/Patients.tsx`:  
  - `useAuth()` ile `hasRole`; Doctor ise “sadece kendi hastalarım” listesi (`patientsApi.getMy()`), değilse arama listesi (`patientsApi.search`).  
  - Arama metni, liste, “Yeni hasta” formu (Admin/Secretary için).  
  - Form submit → `patientsApi.create` → başarıda liste yenilenir, hata mesajı gösterilir.  
  - Tablo: TC, ad soyad, doğum tarihi, telefon.

Aynı mantık: randevular, reçeteler, tahliller, kullanıcılar, audit log sayfalarında da API client + AuthContext + rol kontrolü kullanılır.

---

## 6. Bir İsteğin Hayat Döngüsü (Örnek: Hasta Ekleme)

1. Kullanıcı (Secretary/Admin) “Yeni hasta” formunu doldurup gönderir.  
2. **React** `Patients.tsx` → `handleCreate` → `patientsApi.create({ identityNumber, firstName, ... })`.  
3. **axios** request interceptor token’ı ekler; istek `POST /api/patients` + JSON body olur.  
4. **API** `PatientsController.Create`:  
   - `[Authorize(Roles = "Admin,Secretary")]` kontrolü.  
   - `_patientService.CreateAsync(request)` çağrılır.  
5. **PatientService.CreateAsync**:  
   - TC ile hasta var mı diye repository sorgusu.  
   - Yoksa entity oluştur, `InsertAsync`, DTO dön.  
6. **PatientRepository.InsertAsync**:  
   - Oracle bağlantısı, `INSERT INTO patients ... VALUES (seq_patients.NEXTVAL, ...)` (ve gerekirse RETURNING id).  
   - Yeni id döner.  
7. Controller `CreatedAtAction(nameof(GetById), new { id }, dto)` ile 201 + Location header döner.  
8. **AuditLogMiddleware** bu başarılı POST’u `audit_logs`’a yazar.  
9. Veritabanında **trigger** (varsa) `patients` INSERT’ını da audit’e ekler.  
10. Frontend 201 alınca listeyi yeniler, formu kapatır, “Hasta kaydı oluşturuldu” mesajı gösterir.

Bu döngüyü **randevu oluşturma**, **reçete kaydetme**, **tahlil sonucu girişi** için de aynı mantıkla takip edebilirsin: Controller → Service → Repository → Oracle.

---

## 7. Güvenlik Özeti

- **Şifre:** BCrypt ile hash; düz metin saklanmaz.  
- **Giriş:** `POST /api/auth/login` → kullanıcı + şifre doğrulanır → JWT üretilir (UserId, Username, Role; Doctor ise DoctorId de).  
- **İstekler:** `Authorization: Bearer <token>`. API tarafında `[Authorize]` ve `[Authorize(Roles = "...")]` ile yetki.  
- **Audit:** Başarılı mutasyon istekleri + veritabanı trigger’ları ile `audit_logs` doldurulur.

---

## 8. Nereden Başlamalı? (Çalışma Sırası)

1. **README.md** – Genel bakış, kurulum, çalıştırma.  
2. **database/01_schema.sql** – Tabloları ve ilişkileri oku.  
3. **HBYS.Core/Entities** – Bir iki entity (Patient, User, Appointment).  
4. **HBYS.Application:**  
   - `DTOs/Patient`  
   - `Interfaces/IPatientService.cs`, `Interfaces/Repositories/IPatientRepository.cs`  
   - `Services/PatientService.cs`  
5. **HBYS.Infrastructure:**  
   - `Data/OracleConnectionFactory.cs`  
   - `Repositories/PatientRepository.cs`  
6. **HBYS.API:**  
   - `Program.cs` (kayıtlar, middleware, JWT)  
   - `Controllers/PatientsController.cs`, `Controllers/AuthController.cs`  
7. **Frontend:**  
   - `api/client.ts`  
   - `context/AuthContext.tsx`  
   - `App.tsx`, `ProtectedRoute.tsx`, `Layout.tsx`, `config/menu.ts`  
   - `pages/Patients.tsx` (ve ardından Appointments, Login vb.)

---

## 9. Özet Tablo: Dosya – Sorumluluk

| Katman / Dosya | Sorumluluk |
|----------------|------------|
| `database/01_schema.sql` | Tablolar, sequence’lar, FK’lar |
| `database/02_views_analytics.sql` | İstatistik view’ları |
| `database/03_audit_trigger.sql` | Tablo değişikliklerini audit’e yazan trigger’lar |
| `HBYS.Core/Entities/*.cs` | Veritabanı entity’leri |
| `HBYS.Core/Constants/RoleNames.cs` | Rol string sabitleri |
| `HBYS.Application/DTOs/**` | API giriş/çıkış modelleri |
| `HBYS.Application/Interfaces/*.cs` | Servis arayüzleri |
| `HBYS.Application/Interfaces/Repositories/*.cs` | Repository arayüzleri |
| `HBYS.Application/Services/*.cs` | İş kuralları, DTO dönüşümü |
| `HBYS.Infrastructure/Data/*.cs` | Oracle bağlantı, tip handler’ları |
| `HBYS.Infrastructure/Repositories/*.cs` | Dapper ile SQL, CRUD |
| `HBYS.API/Program.cs` | DI, JWT, CORS, middleware |
| `HBYS.API/Controllers/*.cs` | HTTP endpoint’leri, yetkilendirme |
| `HBYS.API/Middleware/*.cs` | Hata yakalama, audit log |
| `frontend/src/api/client.ts` | Axios instance, API fonksiyonları |
| `frontend/src/context/AuthContext.tsx` | Giriş state’i, token, hasRole |
| `frontend/src/App.tsx` | Route ve ProtectedRoute yapısı |
| `frontend/src/pages/*.tsx` | Sayfa bileşenleri, API çağrıları |

Bu rehberi adım adım ve yukarıdaki sırayla takip edersen, projenin **veritabanı → backend katmanları → API → frontend** akışını bütünüyle kavrarsın. Belirli bir özelliği (örn. “randevu iptali” veya “tahlil sonucu girişi”) incelemek için ilgili Controller → Service → Repository ve frontend sayfasını birlikte oku.
