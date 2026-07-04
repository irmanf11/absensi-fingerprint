using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DPUruNet;

namespace SSBFingerprint
{
    public partial class Form_Verify : Form
    {
        private const int THRESHOLD = (int)(0x7FFFFFFF * (1.0 / 100000.0));

        // Jeda sebelum sensor "mendengarkan" lagi setelah 1 siswa selesai diproses.
        // Biar operator/siswa sempat baca hasil sebelum siswa berikutnya nempel jari.
        private const int DELAY_BEFORE_NEXT_CAPTURE_MS = 1200;

        private readonly Reader _reader;
        private bool _capturing = false;
        private bool _submittingAttendance = false;

        // Mode antrian: true = sensor otomatis siap terus menerus tanpa perlu klik.
        private bool _queueModeActive = false;

        private List<(long Id, string Name, string Kelas, int Finger, Fmd Template)> _candidates
            = new List<(long, string, string, int, Fmd)>();

        public Form_Verify(Reader reader)
        {
            InitializeComponent();
            _reader = reader;
            this.FormClosing += Form_Verify_FormClosing;
        }

        // ────────────────────────────────────────────────────────────
        // Load & FormClosing
        // ────────────────────────────────────────────────────────────
        private async void Form_Verify_Load(object sender, EventArgs e)
        {
            await LoadCandidatesAsync();

            // Langsung mulai mode antrian otomatis begitu form dibuka,
            // kalau kandidat fingerprint ada.
            if (_candidates.Count > 0)
            {
                StartQueueMode();
            }
        }

        private void Form_Verify_FormClosing(object sender, FormClosingEventArgs e)
        {
            _queueModeActive = false;
            if (_capturing)
                _reader.CancelCapture();
        }

        // ────────────────────────────────────────────────────────────
        // Load kandidat dari server
        // ────────────────────────────────────────────────────────────
        private async System.Threading.Tasks.Task LoadCandidatesAsync()
        {
            _candidates.Clear();
            lblCandidateCount.Text = "Memuat...";
            btnToggleQueue.Enabled = false;

            try
            {
                var students = await ApiService.GetStudentsWithFingerprintsAsync();

                foreach (var s in students)
                {
                    if (!string.IsNullOrEmpty(s.FingerprintTemplate))
                    {
                        Fmd fmd = Fmd.DeserializeXml(s.FingerprintTemplate);
                        _candidates.Add((s.Id, s.FullName, s.Team, 1, fmd));
                    }

                    if (!string.IsNullOrEmpty(s.FingerprintTemplate2))
                    {
                        Fmd fmd = Fmd.DeserializeXml(s.FingerprintTemplate2);
                        _candidates.Add((s.Id, s.FullName, s.Team, 2, fmd));
                    }
                }

                lblCandidateCount.Text = $"{_candidates.Count} template dimuat dari server.";
                btnToggleQueue.Enabled = _candidates.Count > 0;

                if (_candidates.Count == 0)
                    ShowIdle("Belum ada siswa yang mendaftarkan fingerprint.");
                else
                    ShowIdle(null);
            }
            catch (ApiException ex)
            {
                lblCandidateCount.Text = "Gagal load: " + ex.Message;
                MessageBox.Show("Gagal load kandidat: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                lblCandidateCount.Text = "Gagal koneksi ke server";
                MessageBox.Show("Gagal koneksi ke server: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ────────────────────────────────────────────────────────────
        // Toggle Mode Antrian (Mulai / Jeda)
        // ────────────────────────────────────────────────────────────
        private void btnToggleQueue_Click(object sender, EventArgs e)
        {
            if (_queueModeActive)
                StopQueueMode();
            else
                StartQueueMode();
        }

        private void StartQueueMode()
        {
            if (_candidates.Count == 0)
            {
                MessageBox.Show("Tidak ada kandidat fingerprint di database.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _queueModeActive = true;
            btnToggleQueue.Text = "⏸ Jeda Antrian";
            btnReload.Enabled = false;
            BeginCaptureCycle();
        }

        private void StopQueueMode()
        {
            _queueModeActive = false;
            btnToggleQueue.Text = "▶️ Mulai Antrian";
            btnReload.Enabled = true;

            if (_capturing)
            {
                // Jangan andalkan callback SDK untuk reset _capturing setelah cancel manual —
                // pada beberapa kondisi callback tidak terpanggil balik, jadi paksa reset di sini
                // supaya siklus antrian tidak "nyangkut" saat mau dimulai lagi.
                _reader.On_Captured -= OnCaptured;
                _reader.CancelCapture();
                _capturing = false;
            }

            ShowIdle("Antrian dijeda. Klik \"Mulai Antrian\" untuk lanjut.");
            lblScanStatus.Text = "Dijeda.";
            lblScanStatus.ForeColor = Color.Gray;
        }

        // ────────────────────────────────────────────────────────────
        // Mulai 1 siklus capture (dipanggil otomatis berulang selama mode antrian aktif)
        // ────────────────────────────────────────────────────────────
        private void BeginCaptureCycle()
        {
            if (!_queueModeActive) return;
            if (_reader == null)
            {
                MessageBox.Show("Reader tidak tersambung.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                StopQueueMode();
                return;
            }

            if (_capturing) return; // sudah ada capture berjalan

            _capturing = true;
            ShowIdle(null);
            lblScanStatus.Text = "👉 Tempelkan jari ke sensor...";
            lblScanStatus.ForeColor = Color.Blue;

            try
            {
                _reader.CancelCapture(); // bersihkan state sebelumnya

                Constants.ResultCode statusRc = _reader.GetStatus();
                if (statusRc != Constants.ResultCode.DP_SUCCESS)
                    throw new Exception("GetStatus gagal: " + statusRc);

                if (_reader.Status.Status == Constants.ReaderStatuses.DP_STATUS_BUSY)
                    System.Threading.Thread.Sleep(200);

                if (_reader.Status.Status == Constants.ReaderStatuses.DP_STATUS_NEED_CALIBRATION)
                    _reader.Calibrate();

                _reader.On_Captured += OnCaptured;

                Constants.ResultCode rc = _reader.CaptureAsync(
                    Constants.Formats.Fid.ANSI,
                    Constants.CaptureProcessing.DP_IMG_PROC_DEFAULT,
                    _reader.Capabilities.Resolutions[0]);

                if (rc != Constants.ResultCode.DP_SUCCESS)
                    throw new Exception("Gagal mulai capture: " + rc);
            }
            catch (Exception ex)
            {
                _reader.On_Captured -= OnCaptured;
                _capturing = false;
                lblScanStatus.Text = "❌ " + ex.Message;
                lblScanStatus.ForeColor = Color.Red;
                StopQueueMode();
            }
        }

        // ────────────────────────────────────────────────────────────
        // Callback dari SDK
        // ────────────────────────────────────────────────────────────
        private void OnCaptured(CaptureResult result)
        {
            _reader.On_Captured -= OnCaptured;
            _capturing = false;

            if (this.InvokeRequired)
                this.Invoke(new Action(() => ProcessCapture(result)));
            else
                ProcessCapture(result);
        }

        // ────────────────────────────────────────────────────────────
        // Proses capture, identify 1:N, kirim absensi, lalu otomatis
        // siap lagi untuk siswa berikutnya (kalau mode antrian masih aktif).
        // ────────────────────────────────────────────────────────────
        private async void ProcessCapture(CaptureResult capture)
        {
            try
            {
                if (capture.ResultCode != Constants.ResultCode.DP_SUCCESS)
                    throw new Exception("Capture gagal: " + capture.ResultCode);

                if (capture.Data == null)
                    throw new Exception("Tidak ada data sidik jari.");

                if (capture.Quality == Constants.CaptureQuality.DP_QUALITY_CANCELED)
                {
                    // Dibatalkan (misal operator klik Jeda saat menunggu jari) — jangan lanjut siklus otomatis.
                    lblScanStatus.Text = "Scan dibatalkan.";
                    lblScanStatus.ForeColor = Color.Gray;
                    return;
                }

                // Preview
                foreach (Fid.Fiv fiv in capture.Data.Views)
                {
                    pbPreview.Image = CreateBitmap(fiv.RawImage, fiv.Width, fiv.Height);
                    break;
                }

                lblScanStatus.Text = "Mengidentifikasi...";
                lblScanStatus.ForeColor = Color.Orange;

                DataResult<Fmd> fmdResult = FeatureExtraction.CreateFmdFromFid(
                    capture.Data, Constants.Formats.Fmd.ANSI);

                if (fmdResult.ResultCode != Constants.ResultCode.DP_SUCCESS)
                    throw new Exception("Ekstraksi FMD gagal: " + fmdResult.ResultCode);

                Fmd probe = fmdResult.Data;

                Fmd[] fmdArray = new Fmd[_candidates.Count];
                for (int i = 0; i < _candidates.Count; i++)
                    fmdArray[i] = _candidates[i].Template;

                IdentifyResult idResult = Comparison.Identify(
                    probe, 0, fmdArray, THRESHOLD, _candidates.Count);

                if (idResult.ResultCode != Constants.ResultCode.DP_SUCCESS)
                    throw new Exception("Identify gagal: " + idResult.ResultCode);

                if (idResult.Indexes != null && idResult.Indexes.Length > 0)
                {
                    int matchIdx = idResult.Indexes[0][0];
                    var matched = _candidates[matchIdx];

                    lblScanStatus.Text = "Mencatat absensi...";
                    lblScanStatus.ForeColor = Color.Orange;

                    await SubmitAttendance(matched.Id, matched.Name, matched.Kelas);
                }
                else
                {
                    ShowNotRecognized("Sidik jari tidak dikenali.");
                    lblScanStatus.Text = "❌ Tidak ada yang cocok.";
                    lblScanStatus.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblScanStatus.Text = "❌ " + ex.Message;
                lblScanStatus.ForeColor = Color.Red;
                ShowNotRecognized(ex.Message);
            }
            finally
            {
                // ── Kunci mode antrian: siapkan sensor lagi untuk siswa berikutnya ──
                if (_queueModeActive)
                {
                    await System.Threading.Tasks.Task.Delay(DELAY_BEFORE_NEXT_CAPTURE_MS);
                    if (_queueModeActive) // cek lagi, siapa tau di-jeda selama delay
                        BeginCaptureCycle();
                }
            }
        }

        // ────────────────────────────────────────────────────────────
        // Kirim hasil match ke server (POST /api/attendance)
        // ────────────────────────────────────────────────────────────
        private async System.Threading.Tasks.Task SubmitAttendance(long studentId, string fallbackName, string fallbackKelas)
        {
            if (_submittingAttendance) return;
            _submittingAttendance = true;

            try
            {
                AttendanceResponse resp = await ApiService.RecordAttendanceAsync(studentId);

                if (resp.AlreadyRecorded)
                {
                    ShowAlreadyRecorded(resp.Name ?? fallbackName, resp.Class ?? fallbackKelas, resp.Time);
                    lblScanStatus.Text = "ℹ️ " + resp.Message;
                    lblScanStatus.ForeColor = Color.DarkOrange;
                }
                else
                {
                    ShowSuccess(resp.Name ?? fallbackName, resp.Class ?? fallbackKelas, resp.Date, resp.Time);
                    lblScanStatus.Text = "✅ Absensi berhasil dicatat!";
                    lblScanStatus.ForeColor = Color.Green;
                }
            }
            catch (ApiException ex)
            {
                ShowNotRecognized("Gagal mencatat absensi: " + ex.Message);
                lblScanStatus.Text = "❌ " + ex.Message;
                lblScanStatus.ForeColor = Color.Red;
            }
            catch (Exception ex)
            {
                ShowNotRecognized("Gagal koneksi ke server: " + ex.Message);
                lblScanStatus.Text = "❌ Gagal koneksi ke server.";
                lblScanStatus.ForeColor = Color.Red;
            }
            finally
            {
                _submittingAttendance = false;
            }
        }

        // ────────────────────────────────────────────────────────────
        // Reload data kandidat
        // ────────────────────────────────────────────────────────────
        private async void btnReload_Click(object sender, EventArgs e)
        {
            await LoadCandidatesAsync();
        }

        // ────────────────────────────────────────────────────────────
        // Tampilan hasil
        // ────────────────────────────────────────────────────────────
        private void ShowSuccess(string name, string kelas, string date, string time)
        {
            panelResult.BackColor = Color.FromArgb(198, 239, 206);
            lblResultIcon.Text = "✅";
            lblResultName.Text = name;
            lblResultTeam.Text = string.IsNullOrEmpty(kelas) ? "" : kelas;
            lblResultFinger.Text = $"{date} {time}";
            lblResultFinger.Visible = true;
            lblResultStatus.Text = "HADIR";
            lblResultStatus.ForeColor = Color.FromArgb(0, 97, 0);
        }

        private void ShowAlreadyRecorded(string name, string kelas, string time)
        {
            panelResult.BackColor = Color.FromArgb(255, 242, 204);
            lblResultIcon.Text = "ℹ️";
            lblResultName.Text = name;
            lblResultTeam.Text = string.IsNullOrEmpty(kelas) ? "" : kelas;
            lblResultFinger.Text = $"Sudah absen jam {time}";
            lblResultFinger.Visible = true;
            lblResultStatus.Text = "SUDAH ABSEN HARI INI";
            lblResultStatus.ForeColor = Color.FromArgb(156, 101, 0);
        }

        private void ShowNotRecognized(string message)
        {
            panelResult.BackColor = Color.FromArgb(255, 199, 206);
            lblResultIcon.Text = "❌";
            lblResultName.Text = message;
            lblResultTeam.Text = "";
            lblResultFinger.Visible = false;
            lblResultStatus.Text = "TIDAK DIKENALI";
            lblResultStatus.ForeColor = Color.FromArgb(156, 0, 6);
        }

        private void ShowIdle(string message)
        {
            panelResult.BackColor = Color.FromArgb(240, 240, 240);
            lblResultIcon.Text = "👆";
            lblResultName.Text = message ?? "Tempelkan jari untuk absen";
            lblResultTeam.Text = "";
            lblResultFinger.Visible = false;
            lblResultStatus.Text = "";
        }

        // ────────────────────────────────────────────────────────────
        // Helper bitmap
        // ────────────────────────────────────────────────────────────
        private Bitmap CreateBitmap(byte[] rawImage, int width, int height)
        {
            var bmp = new Bitmap(width, height,
                System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
            var palette = bmp.Palette;
            for (int i = 0; i < 256; i++)
                palette.Entries[i] = Color.FromArgb(i, i, i);
            bmp.Palette = palette;

            var bmpData = bmp.LockBits(
                new Rectangle(0, 0, width, height),
                System.Drawing.Imaging.ImageLockMode.WriteOnly,
                System.Drawing.Imaging.PixelFormat.Format8bppIndexed);

            for (int y = 0; y < height; y++)
                System.Runtime.InteropServices.Marshal.Copy(
                    rawImage, y * width,
                    bmpData.Scan0 + y * bmpData.Stride, width);

            bmp.UnlockBits(bmpData);
            return bmp;
        }
    }
}
