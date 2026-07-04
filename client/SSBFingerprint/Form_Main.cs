using System;
using System.Windows.Forms;
using DPUruNet;

namespace SSBFingerprint
{
    public partial class Form_Main : Form
    {
        public Form_Main()
        {
            InitializeComponent();
        }

        private void Form_Main_Load(object sender, EventArgs e)
        {
            // Tampilkan info konfigurasi API biar operator tahu koneksi ke server mana
            string baseUrl = System.Configuration.ConfigurationManager.AppSettings["ApiBaseUrl"];
            lblApiInfo.Text = "Server: " + (string.IsNullOrWhiteSpace(baseUrl) ? "(belum di-set di App.config)" : baseUrl);
        }

        // ────────────────────────────────────────────────────────────
        // Reader saat ini (di-set dari ReaderSelection)
        // ────────────────────────────────────────────────────────────
        public Reader CurrentReader
        {
            get { return currentReader; }
            set
            {
                currentReader = value;
                SendMessage(Action.UpdateReaderState, value);
            }
        }
        private Reader currentReader;

        // ────────────────────────────────────────────────────────────
        // Button handlers
        // ────────────────────────────────────────────────────────────
        private ReaderSelection _readerSelection;
        private void btnReaderSelect_Click(object sender, EventArgs e)
        {
            if (_readerSelection == null)
            {
                _readerSelection = new ReaderSelection();
                _readerSelection.Sender = this;
            }
            _readerSelection.ShowDialog();
            _readerSelection.Dispose();
            _readerSelection = null;
        }

        private void btnEnrollDB_Click(object sender, EventArgs e)
        {
            if (currentReader == null)
            {
                MessageBox.Show("Pilih reader dulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var form = new Form_Enroll(currentReader))
                form.ShowDialog();
        }

        private void btnVerifyDB_Click(object sender, EventArgs e)
        {
            if (currentReader == null)
            {
                MessageBox.Show("Pilih reader dulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var form = new Form_Verify(currentReader))
                form.ShowDialog();
        }

        // ────────────────────────────────────────────────────────────
        // Form closing — pastikan reader ditutup rapi
        // ────────────────────────────────────────────────────────────
        private void Form_Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (currentReader != null)
            {
                try { currentReader.Dispose(); } catch { /* abaikan */ }
                currentReader = null;
            }
        }

        // ────────────────────────────────────────────────────────────
        // SendMessage — update UI dari thread manapun (dipanggil ReaderSelection)
        // ────────────────────────────────────────────────────────────
        private enum Action { UpdateReaderState }
        private delegate void SendMessageCallback(Action state, object payload);

        private void SendMessage(Action state, object payload)
        {
            if (this.txtReaderSelected.InvokeRequired)
            {
                this.Invoke(new SendMessageCallback(SendMessage),
                    new object[] { state, payload });
            }
            else
            {
                switch (state)
                {
                    case Action.UpdateReaderState:
                        if ((Reader)payload != null)
                        {
                            txtReaderSelected.Text = ((Reader)payload).Description.Name;
                            btnEnrollDB.Enabled = true;
                            btnVerifyDB.Enabled = true;
                        }
                        else
                        {
                            txtReaderSelected.Text = string.Empty;
                            btnEnrollDB.Enabled = false;
                            btnVerifyDB.Enabled = false;
                        }
                        break;
                }
            }
        }
    }
}
