Binus Marketplace Web App

Aplikasi marketplace sederhana untuk .NET C# IT Bootcamp Test 2026/2027. Pengguna bisa mendaftar, login, menjual barang, melihat produk orang lain, berkomentar, dan menerima notifikasi.

Proyek memakai arsitektur Separation of Concerns: WebClient (Blazor WebAssembly) hanya menampilkan data, sedangkan API (ASP.NET Core) mengurus logika bisnis dan database.

Teknologi

Frontend	Blazor WebAssembly (.NET 8), CSS buatan sendiri (tanpa Bootstrap)
Backend	ASP.NET Core Web API (.NET 8), Controller
Database	SQL Server Express, Entity Framework Core
Autentikasi	JWT Bearer, password di-hash dengan BCrypt
Lainnya	API versioning (/api/v1), Swagger
Fitur
Register dan login dengan validasi di sisi klien dan server
Marketplace dengan pencarian dan paginasi (8 produk per halaman, maksimal 30 data)
My Listings: tambah, ubah, hapus produk, dan tandai SOLD
Upload 1 sampai 10 foto per produk (JPG/PNG)
Detail produk dengan galeri gambar dan info penjual
Komentar (maksimal 500 karakter) yang otomatis membuat notifikasi untuk penjual
Lonceng notifikasi dengan waktu relatif ("2 mins ago")
Edit profil, foto profil, dan ganti password
Harga dalam format Rupiah (IDR)
Struktur Folder
BinusMarketplace/
├── BinusMarketplace.Api/          # Backend API
├── BinusMarketplace.WebClient/    # Frontend Blazor WASM
├── database/
│   └── schema.sql                 # Create table + data contoh
├── docs/
│   └── ERD_BinusMarketplace.drawio
└── BinusMarketplace.sln
Cara Menjalankan
1. Prasyarat
.NET 8 SDK
SQL Server Express (localhost\SQLEXPRESS)
SSMS atau Azure Data Studio
2. Siapkan database

Buka database/schema.sql di SSMS lalu klik Execute. Script membuat database BinusMarketplaceDb, semua tabel, dan data contoh.

3. Atur konfigurasi

Di BinusMarketplace.Api/appsettings.json, sesuaikan connection string dan JWT key:

json
{
  "ConnectionStrings": {
    "Default": "Server=localhost\\SQLEXPRESS;Database=BinusMarketplaceDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Jwt": {
    "Key": "GANTI-DENGAN-KUNCI-RAHASIA-MINIMAL-32-KARAKTER"
  }
}
4. Jalankan API dan WebClient

Buka dua terminal.

powershell
# Terminal 1: API  (https://localhost:7157)
cd BinusMarketplace.Api
dotnet run

# Terminal 2: WebClient  (https://localhost:7002)
cd BinusMarketplace.WebClient
dotnet run

Buka https://localhost:7002. Dokumentasi API ada di https://localhost:7157/swagger.

Akun Contoh
Username	Password
budi	Password123
sari	Password123
andi	Password123
Endpoint Utama
Method	Endpoint	Keterangan
POST	/api/v1/Auth/register	Daftar akun
POST	/api/v1/Auth/login	Login, mendapat token JWT
GET	/api/v1/Products	Marketplace (search, page)
GET	/api/v1/Products/mine	My Listings
GET / PUT / DELETE	/api/v1/Products/{id}	Detail, ubah, hapus
POST	/api/v1/Products/{id}/sold	Tandai SOLD
GET / POST	/api/v1/products/{id}/comments	Komentar
GET	/api/v1/Notifications	Daftar notifikasi
POST	/api/v1/Notifications/read	Tandai sudah dibaca
GET / PUT	/api/v1/Users/me	Profil
PUT	/api/v1/Users/me/password	Ganti password
Model Data

Lima tabel: Users, Products, ProductImages, Comments, Notifications. Diagram lengkap ada di docs/ERD_BinusMarketplace.drawio (buka dengan diagrams.net).

Aturan Proyek
WebClient tidak mengakses database secara langsung; semua data lewat HTTP request ke API.
Tidak memakai Bootstrap.
Validasi dilakukan di sisi klien dan server.
Lisensi

Dibuat untuk keperluan lomba dan pembelajaran.
