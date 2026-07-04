; ============================================================
; Script Inno Setup - Installer Absensi Fingerprint Sekolah
; ============================================================
; Cara pakai:
; 1. Build project SSBFingerprint di Visual Studio dengan konfigurasi RELEASE
;    (Build > Configuration Manager > Active solution configuration: Release)
; 2. Sesuaikan SourceDir di bawah ini kalau path project Anda beda
; 3. Buka file ini pakai Inno Setup Compiler (ISCC / Inno Setup IDE)
; 4. Klik Build > Compile (atau tekan Ctrl+F9)
; 5. Hasil installer ada di folder "Output" di sebelah file .iss ini
; ============================================================

#define MyAppName "Absensi Fingerprint Sekolah"
#define MyAppVersion "1.0"
#define MyAppPublisher "Nama Sekolah / Anda"
#define MyAppExeName "SSBFingerprint.exe"

; Ganti path ini sesuai lokasi folder bin\Release project Anda
#define SourceDir "..\SSBFingerprint\bin\Release"

[Setup]
AppId={{A1B2C3D4-1234-5678-9ABC-ABSENFPSEKOLAH}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\AbsensiFingerprintSekolah
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=Output
OutputBaseFilename=SetupAbsensiFingerprint_v{#MyAppVersion}
Compression=lzma
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64compatible
WizardStyle=modern
; Kalau punya file icon .ico sendiri, aktifkan baris di bawah ini
; SetupIconFile=icon.ico

[Languages]
Name: "indonesian"; MessagesFile: "compiler:Languages\Indonesian.isl"

[Tasks]
Name: "desktopicon"; Description: "Buat shortcut di Desktop"; GroupDescription: "Shortcut tambahan:"; Flags: unchecked

[Files]
; Copy semua file hasil build KECUALI App.config (biar konfigurasi lama
; operator tidak ketiban timpa saat update aplikasi)
Source: "{#SourceDir}\*"; DestDir: "{app}"; Excludes: "{#MyAppExeName}.config"; Flags: ignoreversion recursesubdirs createallsubdirs

; App.config hanya dicopy kalau BELUM ada di folder tujuan (instalasi pertama kali).
; Kalau ini update/reinstall, App.config lama (yang sudah diisi token) tidak akan ditimpa.
Source: "{#SourceDir}\{#MyAppExeName}.config"; DestDir: "{app}"; Flags: onlyifdoesntexist

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\Uninstall {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Jalankan {#MyAppName} sekarang"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Kosongkan bagian ini (jangan hapus App.config saat uninstall) supaya kalau
; nanti di-install ulang, token & konfigurasi tidak perlu diisi ulang dari nol.
; Kalau memang mau bersih total saat uninstall, un-comment baris di bawah:
; Type: filesandordirs; Name: "{app}"
