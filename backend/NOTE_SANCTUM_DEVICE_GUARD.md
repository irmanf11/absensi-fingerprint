# Catatan: Autentikasi `Device` via Sanctum

Model `Device` memakai trait `Laravel\Sanctum\HasApiTokens`, sama seperti model
`User` bawaan Laravel. Sanctum **tidak** mengharuskan token dimiliki oleh model
`User` — token bisa dibuat dari model apa pun yang memakai `HasApiTokens`
(disebut *tokenable*). Saat client mengirim header:

```
Authorization: Bearer <token>
```

middleware `auth:sanctum` akan otomatis resolve token tersebut ke model
`Device` yang membuatnya, dan `$request->user()` di controller akan
mengembalikan instance `Device`, bukan `User`. Tidak perlu ubah apa pun di
`config/auth.php` — ini bawaan default Sanctum's `PersonalAccessToken` model.

Yang perlu dipastikan setelah `composer create-project`:

1. Jalankan `php artisan install:api` (Laravel 13) — ini akan generate
   `routes/api.php` bawaan, migration `personal_access_tokens`, dan
   mendaftarkan middleware `EnsureFrontendRequestsAreStateful` bila perlu.
   **Ganti isi `routes/api.php` yang di-generate dengan file `routes/api.php`
   yang sudah saya buatkan.**
2. Pastikan `bootstrap/app.php` memuat `api: __DIR__.'/../routes/api.php'`
   pada `withRouting()` (biasanya otomatis ditambahkan oleh
   `install:api`).
3. Tidak perlu tabel `users` untuk Device — device benar-benar independen
   dari sistem login admin Filament.
