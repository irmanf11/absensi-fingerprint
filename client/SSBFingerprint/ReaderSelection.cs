using System;
using System.Windows.Forms;
using DPUruNet;

namespace SSBFingerprint
{
    public partial class ReaderSelection : Form
    {
        private ReaderCollection _readers;
        private Form_Main _sender;
        public Form_Main Sender
        {
            get { return _sender; }
            set { _sender = value; }
        }

        private Reader _reader;
        public Reader CurrentReader
        {
            get { return _reader; }
            set { _reader = value; }
        }

        public ReaderSelection()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Bersihkan daftar reader, ambil ulang, dan tampilkan.
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            cboReaders.Text = string.Empty;
            cboReaders.Items.Clear();
            cboReaders.SelectedIndex = -1;

            try
            {
                _readers = ReaderCollection.GetReaders();
                foreach (Reader reader in _readers)
                {
                    cboReaders.Items.Add(reader.Description.Name);
                }

                if (cboReaders.Items.Count > 0)
                {
                    cboReaders.SelectedIndex = 0;
                    btnSelect.Enabled = true;
                }
                else
                {
                    btnSelect.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                string text = ex.Message;
                text += "\r\n\r\nPastikan DigitalPersona service sudah berjalan.";
                string caption = "Tidak bisa mengakses reader";
                MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReaderSelect_Click(object sender, EventArgs e)
        {
            if (cboReaders.SelectedIndex < 0)
            {
                MessageBox.Show("Pilih reader dari daftar dulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Dispose reader lama kalau ada
            if (_sender.CurrentReader != null)
            {
                _sender.CurrentReader.Dispose();
                _sender.CurrentReader = null;
            }

            Reader selected = _readers[cboReaders.SelectedIndex];

            // Open reader SEBELUM di-set ke Form_Main
            Constants.ResultCode rc = selected.Open(Constants.CapturePriority.DP_PRIORITY_COOPERATIVE);
            if (rc != Constants.ResultCode.DP_SUCCESS)
            {
                MessageBox.Show("Gagal membuka reader: " + rc, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _sender.CurrentReader = selected;
            this.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ReaderSelection_Load(object sender, EventArgs e)
        {
            btnRefresh_Click(this, EventArgs.Empty);
        }
    }
}
