<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Sistem Absensi Fingerprint Sekolah</title>
    <style>
        :root {
            --primary: #2563eb;
            --primary-dark: #1e40af;
            --dark: #0f172a;
            --gray: #64748b;
            --light: #f8fafc;
            --border: #e2e8f0;
        }
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body {
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif;
            color: var(--dark);
            background: #fff;
            line-height: 1.6;
        }
        a { text-decoration: none; color: inherit; }

        /* Navbar */
        nav {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 20px 6%;
            border-bottom: 1px solid var(--border);
            position: sticky;
            top: 0;
            background: rgba(255,255,255,0.9);
            backdrop-filter: blur(6px);
            z-index: 10;
        }
        .logo { display: flex; align-items: center; gap: 10px; font-weight: 700; font-size: 1.1rem; }
        .logo-icon {
            width: 36px; height: 36px; border-radius: 10px;
            background: linear-gradient(135deg, var(--primary), #4f46e5);
            display: flex; align-items: center; justify-content: center;
            color: white; font-size: 1.1rem;
        }
        .btn {
            padding: 10px 22px;
            border-radius: 8px;
            font-weight: 600;
            font-size: 0.9rem;
            border: none;
            cursor: pointer;
            display: inline-block;
        }
        .btn-primary { background: var(--primary); color: #fff; }
        .btn-primary:hover { background: var(--primary-dark); }
        .btn-outline { border: 1px solid var(--border); color: var(--dark); }

        /* Hero */
        .hero {
            text-align: center;
            padding: 90px 6% 70px;
            background: radial-gradient(circle at 50% 0%, #eff6ff 0%, #ffffff 60%);
        }
        .badge {
            display: inline-block;
            background: #eff6ff;
            color: var(--primary);
            padding: 6px 16px;
            border-radius: 999px;
            font-size: 0.8rem;
            font-weight: 600;
            margin-bottom: 22px;
        }
        .hero h1 {
            font-size: clamp(1.8rem, 4vw, 3rem);
            font-weight: 800;
            max-width: 760px;
            margin: 0 auto 18px;
        }
        .hero h1 span { color: var(--primary); }
        .hero p {
            color: var(--gray);
            max-width: 560px;
            margin: 0 auto 32px;
            font-size: 1.05rem;
        }
        .hero-actions { display: flex; gap: 14px; justify-content: center; flex-wrap: wrap; }

        /* Stats */
        .stats {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
            gap: 20px;
            max-width: 900px;
            margin: 60px auto 0;
            padding: 0 6%;
        }
        .stat-card {
            border: 1px solid var(--border);
            border-radius: 14px;
            padding: 24px;
            text-align: center;
        }
        .stat-number { font-size: 2rem; font-weight: 800; color: var(--primary); }
        .stat-label { color: var(--gray); font-size: 0.9rem; margin-top: 4px; }

        /* Sections */
        section { padding: 70px 6%; max-width: 1100px; margin: 0 auto; }
        .section-header { text-align: center; max-width: 600px; margin: 0 auto 48px; }
        .section-header h2 { font-size: clamp(1.5rem, 3vw, 2.1rem); font-weight: 800; margin-bottom: 12px; }
        .section-header p { color: var(--gray); }

        .grid-3 { display: grid; grid-template-columns: repeat(auto-fit, minmax(260px, 1fr)); gap: 24px; }
        .card {
            border: 1px solid var(--border);
            border-radius: 16px;
            padding: 28px;
            transition: box-shadow .2s, transform .2s;
        }
        .card:hover { box-shadow: 0 12px 30px rgba(15,23,42,0.08); transform: translateY(-3px); }
        .card-icon {
            width: 46px; height: 46px; border-radius: 12px;
            background: #eff6ff; color: var(--primary);
            display: flex; align-items: center; justify-content: center;
            font-size: 1.3rem; margin-bottom: 16px;
        }
        .card h3 { font-size: 1.05rem; font-weight: 700; margin-bottom: 8px; }
        .card p { color: var(--gray); font-size: 0.92rem; }

        /* Cara kerja */
        .steps { display: flex; flex-direction: column; gap: 0; }
        .step {
            display: flex; gap: 20px;
            padding: 22px 0;
            border-bottom: 1px solid var(--border);
        }
        .step:last-child { border-bottom: none; }
        .step-number {
            flex-shrink: 0;
            width: 40px; height: 40px;
            border-radius: 50%;
            background: var(--dark);
            color: #fff;
            display: flex; align-items: center; justify-content: center;
            font-weight: 700;
        }
        .step h4 { font-weight: 700; margin-bottom: 4px; }
        .step p { color: var(--gray); font-size: 0.92rem; }

        /* CTA */
        .cta {
            background: var(--dark);
            color: #fff;
            border-radius: 24px;
            text-align: center;
            padding: 60px 6%;
            margin: 20px 6% 70px;
        }
        .cta h2 { font-size: clamp(1.4rem, 3vw, 2rem); font-weight: 800; margin-bottom: 12px; }
        .cta p { color: #cbd5e1; max-width: 480px; margin: 0 auto 28px; }
        .cta .btn-primary { background: #fff; color: var(--dark); }
        .cta .btn-primary:hover { background: #e2e8f0; }

        footer {
            text-align: center;
            padding: 30px 6%;
            border-top: 1px solid var(--border);
            color: var(--gray);
            font-size: 0.85rem;
        }
    </style>
</head>
<body>

    <nav>
        <div class="logo">
            <div class="logo-icon">🖐️</div>
            SiAbsenSekolah
        </div>
        <a href="/admin" class="btn btn-primary">Masuk Admin</a>
    </nav>

    <section class="hero">
        <span class="badge">Absensi Digital · Fingerprint</span>
        <h1>Absensi Siswa Lebih <span>Cepat, Akurat,</span> dan Anti Titip Absen</h1>
        <p>
            Sistem manajemen absensi sekolah berbasis sidik jari. Siswa cukup
            menempelkan jari di alat pemindai, data kehadiran otomatis tercatat
            lengkap dengan tanggal dan jam — tanpa kertas, tanpa manipulasi.
        </p>
        <div class="hero-actions">
            <a href="/admin" class="btn btn-primary">Buka Panel Admin</a>
            <a href="#fitur" class="btn btn-outline">Lihat Fitur</a>
        </div>

        <div class="stats">
            <div class="stat-card">
                <div class="stat-number">{{ $totalSiswa ?? 0 }}</div>
                <div class="stat-label">Siswa Terdaftar</div>
            </div>
            <div class="stat-card">
                <div class="stat-number">{{ $absenHariIni ?? 0 }}</div>
                <div class="stat-label">Absen Hari Ini</div>
            </div>
            <div class="stat-card">
                <div class="stat-number">{{ $totalPerangkat ?? 0 }}</div>
                <div class="stat-label">Perangkat Aktif</div>
            </div>
        </div>
    </section>

    <section id="fitur">
        <div class="section-header">
            <h2>Semua yang Dibutuhkan untuk Absensi Sekolah</h2>
            <p>Satu sistem terpadu untuk manajemen data siswa dan pemantauan kehadiran.</p>
        </div>
        <div class="grid-3">
            <div class="card">
                <div class="card-icon">🖐️</div>
                <h3>Verifikasi Sidik Jari</h3>
                <p>Menggunakan sensor DigitalPersona U.are.U 4500. Setiap siswa cukup 1x tempel jari untuk tercatat hadir — tidak bisa dititipkan ke orang lain.</p>
            </div>
            <div class="card">
                <div class="card-icon">👩‍🎓</div>
                <h3>Manajemen Data Siswa</h3>
                <p>Kelola data siswa (NIS, nama, kelas, jenis kelamin) dengan mudah lewat panel admin — tambah, edit, hapus, dan pantau status pendaftaran fingerprint.</p>
            </div>
            <div class="card">
                <div class="card-icon">📅</div>
                <h3>Laporan Harian</h3>
                <p>Lihat siapa saja yang hadir hari ini lengkap dengan jam absen, bisa difilter per tanggal dan per kelas.</p>
            </div>
            <div class="card">
                <div class="card-icon">📊</div>
                <h3>Rekap per Semester</h3>
                <p>Rekap otomatis jumlah kehadiran tiap siswa dalam rentang semester, lengkap dengan persentase kehadiran terhadap hari efektif sekolah.</p>
            </div>
            <div class="card">
                <div class="card-icon">💻</div>
                <h3>Aplikasi Client Desktop</h3>
                <p>Proses enroll dan pemindaian sidik jari dilakukan lewat aplikasi desktop di lokasi absen, terhubung ke sistem ini secara real-time via API.</p>
            </div>
            <div class="card">
                <div class="card-icon">🔒</div>
                <h3>Akses Aman per Perangkat</h3>
                <p>Setiap mesin absensi punya token akses tersendiri, sehingga mudah dipantau dan bisa dicabut aksesnya kapan saja tanpa mengganggu perangkat lain.</p>
            </div>
        </div>
    </section>

    <section>
        <div class="section-header">
            <h2>Cara Kerja Sistem</h2>
            <p>Alur sederhana dari pendaftaran sampai laporan kehadiran.</p>
        </div>
        <div class="steps">
            <div class="step">
                <div class="step-number">1</div>
                <div>
                    <h4>Pendaftaran Siswa</h4>
                    <p>Admin menambahkan data siswa baru lewat panel admin (NIS, nama, kelas, jenis kelamin).</p>
                </div>
            </div>
            <div class="step">
                <div class="step-number">2</div>
                <div>
                    <h4>Enroll Sidik Jari</h4>
                    <p>Operator melakukan pemindaian sidik jari siswa lewat aplikasi client desktop yang terhubung ke sensor fingerprint.</p>
                </div>
            </div>
            <div class="step">
                <div class="step-number">3</div>
                <div>
                    <h4>Absensi Harian</h4>
                    <p>Setiap pagi, siswa menempelkan jari di sensor. Sistem mencocokkan sidik jari dan langsung mencatat kehadiran beserta tanggal & jam.</p>
                </div>
            </div>
            <div class="step">
                <div class="step-number">4</div>
                <div>
                    <h4>Pemantauan & Laporan</h4>
                    <p>Guru/staf tata usaha memantau laporan harian dan rekap semester langsung dari panel admin, kapan saja.</p>
                </div>
            </div>
        </div>
    </section>

    <div class="cta">
        <h2>Mulai Kelola Absensi Sekolah Anda</h2>
        <p>Masuk ke panel admin untuk mengelola data siswa, perangkat, dan melihat laporan kehadiran.</p>
        <a href="/admin" class="btn btn-primary">Masuk ke Panel Admin</a>
    </div>

    <footer>
        &copy; {{ date('Y') }} Sistem Absensi Fingerprint Sekolah. Dibangun dengan Laravel &amp; Filament.
    </footer>

</body>
</html>
