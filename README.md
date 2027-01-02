# Ağız ve Diş Sağlığı Takip Uygulaması

Kullanıcıların diş fırçalama, diş ipi kullanımı, diş hekimi kontrolü gibi ağız-diş sağlığı alışkanlıklarını takip edip alışkanlık serilerini (streak) ve "irade puanı"nı görebildiği, tam ölçekli bir web uygulaması. TRtek stajı kapsamında sıfırdan geliştirildi — sadece işlevsel bir CRUD uygulaması değil, gerçek bir yazılım ekibinde kullanılan araç ve pratiklerin uçtan uca uygulanmasını hedefleyen bir proje.

**Canlı demo:** [ads-takip-demo.onrender.com](https://ads-takip-demo.onrender.com) — kayıt olmadan "Tanıtımı Göster" ile örnek verilerle deneyebilirsiniz.

---

## Kullanılan Teknolojiler

### Backend
- **.NET 8 Web API** — katmanlı mimari (Entities / Core / DataAccess / Business / WebAPI)
- **Entity Framework Core + MSSQL** — uygulama ilk açılışta migration'ları otomatik uygular, elle kurulum gerekmez
- **JWT + Google ile Giriş** — kimlik doğrulama
- **Redis** — kısa ömürlü verilerin (şifre sıfırlama kodları) önbelleklenmesi
- **ElasticSearch** — admin panelindeki log kayıtlarında tam metin arama
- **Sentry** — üretimde yakalanan hataların otomatik izlenmesi

### Frontend
- **Angular 19**
- **PrimeNG** — arayüz bileşen kütüphanesi
- **Transloco** — çoklu dil desteği (TR/EN)
- **PWA** (Angular Service Worker) — mobil cihaza "uygulama gibi" eklenebilir
- **Duyarlı (responsive) tasarım** — mobil uyumlu arayüz
- **Açık / Koyu / Otomatik tema** — CSS değişkenleriyle uçtan uca tema desteği

### DevOps & Kalite
- **Docker & Docker Compose** — backend, frontend, MSSQL, Redis, ElasticSearch, SonarQube, Cloudflare Tunnel container'larda; tek komutla (`docker compose up`) tüm sistem ayağa kalkıyor
- **Jenkins (CI/CD)** — GitHub push'unda webhook ile otomatik tetiklenen pipeline: derleme → E2E test → **testler geçerse canlıyı otomatik günceller** (bilinçli olarak container'lanmadı — tek makinelik bir kurulumda taşınabilirlik faydası sağlamıyor, gereksiz karmaşıklık olurdu)
- **Selenium** — kullanıcı arayüzü üzerinden uçtan uca (E2E) test otomasyonu
- **SonarQube** — statik kod analizi (güvenlik açığı ve kod kokusu taraması)
- **Cloudflare Tunnel** — yerel geliştirme makinesinin güvenli şekilde herkese açık bir adrese (bu repodaki demo linki) yayınlanması

---

## Mimari

```
GitHub push
    │
    ▼
Jenkins (host'ta, webhook ile tetiklenir)
    │  derle → Selenium E2E testi
    ▼  (testler geçerse)
docker compose up -d --build
    │
    ├── backend (.NET 8 API)
    ├── frontend (Angular, Nginx ile sunulur)
    ├── db (MSSQL)
    ├── redis
    ├── elasticsearch
    ├── sonarqube
    └── cloudflared (herkese açık demo linkini yayınlar)
```

Her servis kendi container'ında izole çalışıyor; `restart: always` sayesinde makine ya da Docker yeniden başlasa bile elle müdahale gerekmeden ayağa kalkıyor.

---

## Özellikler

- Alışkanlık (hedef) oluşturma — günlük/haftalık/aylık periyot, önem derecesi, süreli ya da "yapıldı" tipi takip
- Takvim görünümü, en uzun seri (streak) istatistikleri, "irade puanı"
- Durum notlarına fotoğraf ekleme
- Admin paneli: kullanıcı yönetimi, iletişim mesajları, log arama (ElasticSearch destekli)
- "Bize Ulaşın" formu — hem e-posta hem veritabanı kaydı
- Google ile tek tıkla giriş / hesap oluşturma

---

## Yerel Kurulum

```bash
git clone <repo-url>
cd Agiz_Dis_Saglik_Takip
cp .env.example .env   # gerekli değerleri doldurun
docker compose up -d --build
```

Backend `localhost:5299`, frontend `localhost:4300` üzerinden ayağa kalkar. İlk açılışta veritabanı şeması ve örnek demo verisi otomatik oluşturulur.

### Ücretsiz canlı demo

Canlı demo, [`render.yaml`](render.yaml) ile Render'ın ücretsiz planında çalışır. Backend burada "demo modu" (`ASPNETCORE_ENVIRONMENT=Demo`) ile açılır: SQL Server yerine geçici bir SQLite dosyası, Redis yerine bellek içi önbellek kullanılır; ElasticSearch log araması ve e-posta gönderimi kapalıdır. Sunucu ziyaret almayınca uyur, ilk istekte uyanması yaklaşık 1 dakika sürer ve veriler her açılışta sıfırlanır. Tam sistem için yukarıdaki Docker kurulumunu kullanın.

---

## Sürüm Geçmişi

Proje üç aşamada gelişti. Önceki sürümler ayrı repolarda değil, bu reponun commit geçmişinde duruyor.

### v1 — Temel sürüm (MVP)

Kod: [`v1-sunum`](https://github.com/can-semih-topac/Agiz_Dis_Saglik_Takip/tree/v1-sunum) etiketi (5 Ağustos 2026)

- Kayıt, giriş, e-posta doğrulama, şifremi unuttum (JWT kimlik doğrulama + AES şifreleme)
- Hedef (Goal) oluşturma ve yönetme
- Durum kaydı (GoalStatus) ve not (StatusNote) ekleme
- Rastgele öneri servisi
- Kullanıcı profili görüntüleme / güncelleme
- Temel Angular arayüzü: navbar, form doğrulama, silme onay modalı

### v2 — Cilalama sürümü

Kod: [`156827e`](https://github.com/can-semih-topac/Agiz_Dis_Saglik_Takip/tree/156827e015584bacceb7ef4139d9c513360309fe) commit'i (17 Ağustos 2026)

v1'e ek olarak:

- Google ile giriş
- Açık / koyu / otomatik tema sistemi
- Bize Ulaşın (geri bildirim) formu — e-posta gönderimi + veritabanı kaydı
- Hedeflerde süreli / yapıldı takip türü ayrımı (TrackingType), seri (streak) takibi
- Durum kayıtlarına not ve görsel ekleme, kayıt detay ekranı
- Ana sayfada Bugün bölümü (hızlı ekleme), aylık takvim görünümü, en uzun seriler listesi
- Önem derecesi ve seri uzunluğuna dayalı, kademeli (0-100) irade puanı ve geçmiş çizgi grafiği
- "Bugün Yapılanlar"dan "Yapılması Gerekenler"e sürükle-bırak ile yanlış kaydı geri alma
- WhatsApp tarzı arka plan deseni, genel arayüz ve performans iyileştirmeleri

### v3 — Güncel sürüm

Yukarıdaki [Özellikler](#özellikler) ve [Kullanılan Teknolojiler](#kullanılan-teknolojiler) bölümlerinde anlatılan sürüm. v2'den sonra eklenen başlıca yenilikler: admin paneli, demo hesabı, çoklu dil desteği, PWA, Redis, ElasticSearch, Sentry, Docker ve Jenkins.

### Eski bir sürümü çalıştırma

v1 ve v2, Docker desteğinden önceki sürümlerdir; .NET 8 SDK, Node.js `dotnet-ef` aracı ve yerel bir SQL Server gerektirir.

```bash
git checkout v1-sunum   # v2 için: git checkout 156827e

# Backend (http://localhost:5299)
cd backend/src/AgizDisSaglikTakip.WebAPI
dotnet watch run

# Frontend (http://localhost:4200), repo kök dizininde ayrı bir terminalde
cd frontend
npm ci
npx @angular/cli@19 serve
```

Çalıştırmadan önce `appsettings.json` ve `AppDbContextFactory.cs` içindeki veritabanı bağlantısını kendi SQL Server'ınıza göre değiştirin. Güncel sürümün veritabanıyla çakışmaması için ayrı bir veritabanı adı kullanın, ardından `backend/src/AgizDisSaglikTakip.WebAPI` klasöründe şemayı oluşturun:

```bash
dotnet ef database update --project ../AgizDisSaglikTakip.DataAccess
```
