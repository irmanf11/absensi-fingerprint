# Client Desktop — Absensi Fingerprint (C# WinForm, Visual Studio 2022)

## Yang disertakan di sini

```
SSBFingerprint/
├── App.config                        ← ApiBaseUrl & ApiToken
├── ApiService.cs                     ← Semua komunikasi ke backend Laravel (Sanctum)
├── Models/StudentListItem.cs         ← DTO response API
├── Form_Main.cs / .Designer.cs       ← Form menu utama
├── ReaderSelection.cs / .Designer.cs ← Form untuk pilih reader (device)
├── Form_Enroll.cs / .Designer.cs     ← Form enroll fingerprint siswa
└── Form_Verify.cs / .Designer.cs     ← Form absensi (scan + identify 1:N + kirim ke API)
```
