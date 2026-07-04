# Backend — Sistem Absensi Sekolah (Laravel 13 + Filament + Sanctum)

Folder ini **bukan** project Laravel yang utuh (vendor/, kernel bawaan, dll
tidak disertakan). Isinya adalah file-file custom (migration, model,
controller, Filament resource) yang perlu Anda salin ke dalam project Laravel
baru.

## 1. Buat project Laravel baru

```bash
composer create-project laravel/laravel school-attendance
cd school-attendance
```

## 2. Install Sanctum (API)

```bash
php artisan install:api
```

Ini akan:

- Menambahkan `routes/api.php`
- Migration `personal_access_tokens`
- Mendaftarkan routing API di `bootstrap/app.php`

## 3. Install Filament

```bash
composer require filament/filament:"^3.3" -W
php artisan filament:install --panels
```

Buat user admin pertama:

```bash
php artisan make:filament-user
```

## 4. Salin file dari folder ini ke project Laravel Anda

Salin (timpa) folder/file berikut persis sesuai strukturnya:

```
app/Models/Student.php
app/Models/Device.php
app/Models/Attendance.php
app/Http/Controllers/Api/StudentApiController.php
app/Http/Controllers/Api/AttendanceApiController.php
app/Filament/Resources/StudentResource.php
app/Filament/Resources/StudentResource/Pages/*.php
app/Filament/Resources/DeviceResource.php
app/Filament/Resources/DeviceResource/Pages/*.php
app/Filament/Resources/AttendanceResource.php
app/Filament/Resources/AttendanceResource/Pages/*.php
app/Filament/Pages/RekapSemester.php
resources/views/filament/pages/rekap-semester.blade.php
database/migrations/*.php
routes/api.php   (timpa file yang di-generate install:api)
```

## 5. Konfigurasi database

Edit `.env`, isi kredensial MySQL, lalu:

```bash
php artisan migrate
```

## 6. Jalankan server

```bash
php artisan serve
```

Panel admin Filament ada di: `http://localhost:8000/admin`

## 7. Buat Device untuk client desktop

1. Login ke `/admin` → menu **Perangkat Absensi** → tambah device baru
   (isi nama & lokasi mesin, misal "Absensi Gerbang Utama").
2. Klik tombol **Generate Token** pada baris device tersebut.
3. Token plaintext akan muncul di notifikasi (hanya sekali!). Salin token
   ini ke `App.config` aplikasi client desktop.

## Ringkasan Endpoint API

Semua butuh header `Authorization: Bearer <token-device>`.

| Method | Endpoint                          | Keterangan                                                             |
| ------ | --------------------------------- | ---------------------------------------------------------------------- |
| GET    | `/api/students`                   | Daftar siswa untuk form Enroll                                         |
| GET    | `/api/students/with-fingerprints` | Kandidat template FMD untuk verifikasi 1:N                             |
| POST   | `/api/students/{id}/fingerprint`  | Simpan template FMD (`slot`, `template`)                               |
| POST   | `/api/attendance`                 | Catat absensi (`student_id`) — tanggal & jam diambil dari waktu server |

## Alur Bisnis

- **Enroll**: dilakukan di aplikasi client. Data siswa diambil dari
  `/api/students`, hasil scan (FMD XML) dikirim ke
  `/api/students/{id}/fingerprint`.
- **Absensi**: dilakukan di aplikasi client. Semua kandidat (`/api/students/with-fingerprints`)
  di-load ke memori, lalu setiap scan dicocokkan 1:N secara lokal (SDK
  DigitalPersona) — **template mentah tidak pernah keluar dari client
  kecuali saat load kandidat**, dan hasil pencocokan yang dikirim ke server
  hanya `student_id` yang match. Server yang menentukan tanggal & jam absen
  (bukan client) supaya tidak bisa dimanipulasi lewat jam PC.
- 1 siswa hanya bisa tercatat hadir 1x per hari (constraint unique di DB +
  validasi di controller, mengembalikan HTTP 409 kalau sudah absen).
