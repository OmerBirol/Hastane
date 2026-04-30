# HBYS - Hastane Bilgi Yönetim Sistemi

Tek hastane için gerçekçi ve modüler Hastane Bilgi Yönetim Sistemi. ASP.NET Core Web API (backend) + React (Vite) + TypeScript (frontend), Oracle veritabanı.

## Roller

| Rol | Yetkiler |
|-----|----------|
| **Admin** | Kullanıcı/rol yönetimi, sistem logları, istatistikler |
| **Doctor** | Kendi randevuları, muayene notu, reçete, tahlil isteği |
| **Secretary** | Hasta kaydı, randevu oluşturma |
| **LabPersonnel** | Tahlil sonuç girişi |

## Proje Yapısı

```
hastane/
├── database/           # Oracle SQL scriptleri
│   ├── 01_schema.sql   # Tablolar
│   ├── 02_views_analytics.sql
│   ├── 03_audit_trigger.sql
│   └── 04_seed_data.sql
├── src/
│   ├── HBYS.API/       # ASP.NET Core Web API (Controller katmanı)
│   ├── HBYS.Application/  # Servisler, DTO'lar, arayüzler
│   ├── HBYS.Core/      # Entity'ler, sabitler
│   └── HBYS.Infrastructure/  # Repository, Oracle bağlantı
├── frontend/           # React + Vite + TypeScript
└── HBYS.sln
```

## Gereksinimler

- .NET 9 SDK
- Oracle Database (SQL Developer ile bağlantı)
- Node.js 18+
- Oracle.ManagedDataAccess.Core (NuGet)

## Veritabanı Kurulumu

1. Oracle SQL Developer (veya SQL*Plus) ile bağlanın.
2. Scriptleri sırayla çalıştırın: `01_schema.sql` → `02_views_analytics.sql` → `03_audit_trigger.sql` → `04_seed_data.sql`.
3. İlk Admin kullanıcısı: Geliştirme ortamında `POST /api/bootstrap/seed-admin` çağrısı ile oluşturulur (kullanıcı yoksa). Giriş: **admin** / **Admin123!**

## Backend (API) Çalıştırma

1. `appsettings.json` içinde Oracle connection string'i güncelleyin:
   ```json
   "ConnectionStrings": {
     "Oracle": "User Id=HBYS;Password=Şifre;Data Source=localhost:1521/XE;"
   }
   ```
2. JWT ayarları (isteğe bağlı): `Jwt:SecretKey`, `Jwt:ExpiryMinutes`.
3. Çözümü derleyip API'yi başlatın:
   ```bash
   cd c:\Users\lenovo\Desktop\hastane
   dotnet run --project src/HBYS.API
   ```
4. Swagger: https://localhost:5000/swagger (veya uygulama portu).

## Frontend Çalıştırma

```bash
cd frontend
npm install
npm run dev
```

`.env` ile API adresi (varsayılan: `http://localhost:5000/api`):
```
VITE_API_URL=http://localhost:5000/api
```

## Güvenlik

- JWT tabanlı kimlik doğrulama; rol bazlı yetkilendirme.
- Şifreler BCrypt ile hash'lenir.
- Audit log: kim hangi varlığa ne zaman erişti (API erişimleri ve veritabanı tetikleyicileri).

## API Özeti

| Endpoint | Açıklama |
|----------|----------|
| POST /api/auth/login | Giriş (username, password) |
| GET/POST /api/patients | Hasta listesi, hasta ekleme (Secretary/Admin) |
| GET/POST /api/appointments | Randevular (Secretary randevu oluşturur, Doctor kendi randevularını görür) |
| GET/POST /api/prescriptions | Reçete (Doctor) |
| GET /api/lab/requests/pending, POST /api/lab/results | Tahlil (LabPersonnel sonuç girer) |
| GET/POST /api/users | Kullanıcı yönetimi (Admin) |
| GET /api/auditlogs | Sistem logları (Admin) |
| GET /api/statistics/* | İstatistikler (Admin) |

Tüm detaylar Swagger üzerinden görülebilir.
