using DPUruNet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SSBFingerprint
{
    public partial class Form_Enroll : Form
    {
        private List<StudentListItem> _allStudents = new List<StudentListItem>();

        // ── State ───────────────────────────────────────────────────
        private readonly Reader _reader;           // diterima dari Form_Main, JANGAN dispose di sini
        private Fmd _capturedFmd;
        private int _fingerSlot = 1;
        private long _selectedStudentId = 0;
        private bool _capturing = false;         // lock agar tidak double-capture

        public Form_Enroll(Reader reader)
        {
            InitializeComponent();
            _reader = reader;
        }

        // ────────────────────────────────────────────────────────────
        // Load form
        // ────────────────────────────────────────────────────────────
        private void Form_Enroll_Load(object sender, EventArgs e)
        {
            cmbFinger.Items.Clear();
            cmbFinger.Items.Add("Jari 1 (Telunjuk Kanan)");
            cmbFinger.Items.Add("Jari 2 (Cadangan)");
            cmbFinger.SelectedIndex = 0;
            LoadStudentsFromApi();
        }

        // ────────────────────────────────────────────────────────────
        // Form closing — batalkan capture yang mungkin sedang jalan
        // ────────────────────────────────────────────────────────────
        private void Form_Enroll_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_capturing)
                _reader.CancelCapture();            // stop async capture kalau masih jalan
        }

        // ────────────────────────────────────────────────────────────
        // Load daftar siswa
        // ────────────────────────────────────────────────────────────
        // Panggil ini SEKALI saat form load — fetch dari API
        private async void LoadStudentsFromApi()
        {
            lstStudents.Items.Clear();

            try
            {
                _allStudents = await ApiService.GetStudentsAsync();
                _allStudents.Sort((a, b) => string.Compare(a.FullName, b.FullName, StringComparison.OrdinalIgnoreCase));
                ApplyFilter(txtSearch.Text.Trim());
            }
            catch (ApiException ex)
            {
                MessageBox.Show("Gagal load siswa: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal koneksi ke server: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Filter LOKAL dari cache, tanpa panggil API lagi
        private void ApplyFilter(string search)
        {
            lstStudents.Items.Clear();
            lstStudents.DisplayMember = "Text";
            lstStudents.ValueMember = "Value";

            var filtered = string.IsNullOrWhiteSpace(search)
                ? _allStudents
                : _allStudents.FindAll(p => p.FullName != null &&
                      p.FullName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                      || (p.Nis != null && p.Nis.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0));

            foreach (var p in filtered)
            {
                string fp = (p.HasFingerprint ? "✓J1" : "—J1") + " " + (p.HasFingerprint2 ? "✓J2" : "—J2");
                lstStudents.Items.Add(new ListItem
                {
                    Value = p.Id,
                    Text = $"{p.FullName} [{p.Nis} - {p.Team}] {fp}"
                });
            }
        }

        // ────────────────────────────────────────────────────────────
        // Search
        // ────────────────────────────────────────────────────────────
        private void txtSearch_TextChanged(object sender, EventArgs e)
            => ApplyFilter(txtSearch.Text.Trim());

        // ────────────────────────────────────────────────────────────
        // Pilih siswa
        // ────────────────────────────────────────────────────────────
        private void lstStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstStudents.SelectedItem is ListItem item)
            {
                _selectedStudentId = item.Value;
                lblSelectedStudent.Text = "Siswa: " + item.Text;
                btnScan.Enabled = true;
                _capturedFmd = null;
                lblScanStatus.Text = "Belum scan";
                lblScanStatus.ForeColor = Color.Gray;
                btnSave.Enabled = false;
            }
        }

        // ────────────────────────────────────────────────────────────
        // Finger slot
        // ────────────────────────────────────────────────────────────
        private void cmbFinger_SelectedIndexChanged(object sender, EventArgs e)
        {
            _fingerSlot = cmbFinger.SelectedIndex + 1;
            _capturedFmd = null;
            lblScanStatus.Text = "Belum scan";
            lblScanStatus.ForeColor = Color.Gray;
            btnSave.Enabled = false;
        }

        // ────────────────────────────────────────────────────────────
        // SCAN — pakai async seperti pola SDK
        // ────────────────────────────────────────────────────────────
        private void btnScan_Click(object sender, EventArgs e)
        {
            if (_selectedStudentId == 0)
            {
                MessageBox.Show("Pilih siswa dulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_reader == null)
            {
                MessageBox.Show("Reader tidak tersambung.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_capturing) return;   // hindari double-click

            _capturing = true;
            _capturedFmd = null;
            btnScan.Enabled = false;
            btnSave.Enabled = false;
            lblScanStatus.Text = "Tempelkan jari ke sensor...";
            lblScanStatus.ForeColor = Color.Blue;

            try
            {
                // ── Pastikan reader tidak busy sebelum capture baru ──
                _reader.CancelCapture();   // no-op kalau tidak ada capture aktif, aman dipanggil

                // ── Cek status reader ──
                Constants.ResultCode statusRc = _reader.GetStatus();
                if (statusRc != Constants.ResultCode.DP_SUCCESS)
                    throw new Exception("GetStatus gagal: " + statusRc);

                if (_reader.Status.Status == Constants.ReaderStatuses.DP_STATUS_BUSY)
                {
                    System.Threading.Thread.Sleep(200);   // tunggu sebentar lalu coba lagi
                    _reader.GetStatus();
                }

                if (_reader.Status.Status == Constants.ReaderStatuses.DP_STATUS_NEED_CALIBRATION)
                    _reader.Calibrate();

                // ── Daftarkan callback ──
                _reader.On_Captured += OnCaptured;

                // ── Mulai async capture ──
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
                btnScan.Enabled = true;
                lblScanStatus.Text = "❌ " + ex.Message;
                lblScanStatus.ForeColor = Color.Red;
            }
        }

        // ────────────────────────────────────────────────────────────
        // Callback dari SDK (thread berbeda — harus Invoke ke UI)
        // ────────────────────────────────────────────────────────────
        private void OnCaptured(CaptureResult result)
        {
            // Lepas event handler — satu kali capture saja
            _reader.On_Captured -= OnCaptured;
            _capturing = false;

            // Marshal ke UI thread
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => ProcessCapture(result)));
            }
            else
            {
                ProcessCapture(result);
            }
        }

        // ────────────────────────────────────────────────────────────
        // Proses hasil capture
        // ────────────────────────────────────────────────────────────
        private void ProcessCapture(CaptureResult capture)
        {
            btnScan.Enabled = true;

            try
            {
                // Cek hasil
                if (capture.ResultCode != Constants.ResultCode.DP_SUCCESS)
                    throw new Exception("Capture gagal: " + capture.ResultCode);

                if (capture.Data == null)
                    throw new Exception("Tidak ada data sidik jari.");

                if (capture.Quality == Constants.CaptureQuality.DP_QUALITY_CANCELED)
                {
                    lblScanStatus.Text = "Scan dibatalkan.";
                    lblScanStatus.ForeColor = Color.Gray;
                    return;
                }

                // Tampilkan preview
                foreach (Fid.Fiv fiv in capture.Data.Views)
                {
                    pbPreview.Image = CreateBitmap(fiv.RawImage, fiv.Width, fiv.Height);
                    break;
                }

                // Ekstrak FMD
                DataResult<Fmd> fmdResult = FeatureExtraction.CreateFmdFromFid(
                    capture.Data, Constants.Formats.Fmd.ANSI);

                if (fmdResult.ResultCode != Constants.ResultCode.DP_SUCCESS)
                    throw new Exception("Ekstraksi FMD gagal: " + fmdResult.ResultCode);

                _capturedFmd = fmdResult.Data;
                lblScanStatus.Text = "✅ Scan berhasil! Klik Simpan untuk menyimpan.";
                lblScanStatus.ForeColor = Color.Green;
                btnSave.Enabled = true;
            }
            catch (Exception ex)
            {
                lblScanStatus.Text = "❌ " + ex.Message;
                lblScanStatus.ForeColor = Color.Red;
            }
        }

        // ────────────────────────────────────────────────────────────
        // Simpan template ke server (via API)
        // ────────────────────────────────────────────────────────────
        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (_capturedFmd == null || _selectedStudentId == 0) return;
            btnSave.Enabled = false;
            try
            {
                string template = Fmd.SerializeXml(_capturedFmd);
                await ApiService.UpdateFingerprintAsync(_selectedStudentId, template, _fingerSlot);
                MessageBox.Show($"✅ Fingerprint jari {_fingerSlot} berhasil disimpan!",
                    "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _capturedFmd = null;
                lblScanStatus.Text = "Tersimpan. Scan lagi atau pilih siswa lain.";
                lblScanStatus.ForeColor = Color.Gray;
                pbPreview.Image = null;
                LoadStudentsFromApi();
            }
            catch (ApiException ex)
            {
                MessageBox.Show("Gagal simpan: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal koneksi ke server: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = true;
            }
        }

        // ────────────────────────────────────────────────────────────
        // Helper bitmap (8bpp grayscale)
        // ────────────────────────────────────────────────────────────
        private Bitmap CreateBitmap(byte[] rawImage, int width, int height)
        {
            var bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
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

        // ────────────────────────────────────────────────────────────
        // ListItem helper
        // ────────────────────────────────────────────────────────────
        private class ListItem
        {
            public long Value { get; set; }
            public string Text { get; set; }
            public override string ToString() => Text;
        }
    }
}
