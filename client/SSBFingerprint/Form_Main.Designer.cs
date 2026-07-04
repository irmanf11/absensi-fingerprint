namespace SSBFingerprint
{
    partial class Form_Main
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtReaderSelected = new System.Windows.Forms.TextBox();
            this.lblReader = new System.Windows.Forms.Label();
            this.btnReaderSelect = new System.Windows.Forms.Button();
            this.btnEnrollDB = new System.Windows.Forms.Button();
            this.btnVerifyDB = new System.Windows.Forms.Button();
            this.lblApiInfo = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblReader
            this.lblReader.Text = "Reader Terpilih:";
            this.lblReader.Location = new System.Drawing.Point(12, 12);
            this.lblReader.Size = new System.Drawing.Size(253, 15);

            // txtReaderSelected
            this.txtReaderSelected.ReadOnly = true;
            this.txtReaderSelected.Location = new System.Drawing.Point(12, 30);
            this.txtReaderSelected.Size = new System.Drawing.Size(253, 23);
            this.txtReaderSelected.Font = new System.Drawing.Font("Segoe UI", 9F);

            // btnReaderSelect
            this.btnReaderSelect.Text = "📡  Pilih Reader";
            this.btnReaderSelect.Location = new System.Drawing.Point(12, 65);
            this.btnReaderSelect.Size = new System.Drawing.Size(253, 35);
            this.btnReaderSelect.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReaderSelect.Click += new System.EventHandler(this.btnReaderSelect_Click);

            // btnEnrollDB
            this.btnEnrollDB.Text = "👆  Enroll Fingerprint Siswa";
            this.btnEnrollDB.Location = new System.Drawing.Point(12, 115);
            this.btnEnrollDB.Size = new System.Drawing.Size(253, 45);
            this.btnEnrollDB.Enabled = false;
            this.btnEnrollDB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnEnrollDB.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnEnrollDB.ForeColor = System.Drawing.Color.White;
            this.btnEnrollDB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnrollDB.Click += new System.EventHandler(this.btnEnrollDB_Click);

            // btnVerifyDB
            this.btnVerifyDB.Text = "✅  Absensi Siswa";
            this.btnVerifyDB.Location = new System.Drawing.Point(12, 170);
            this.btnVerifyDB.Size = new System.Drawing.Size(253, 45);
            this.btnVerifyDB.Enabled = false;
            this.btnVerifyDB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnVerifyDB.BackColor = System.Drawing.Color.FromArgb(16, 124, 16);
            this.btnVerifyDB.ForeColor = System.Drawing.Color.White;
            this.btnVerifyDB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerifyDB.Click += new System.EventHandler(this.btnVerifyDB_Click);

            // lblApiInfo
            this.lblApiInfo.Text = "Server: -";
            this.lblApiInfo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblApiInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblApiInfo.Location = new System.Drawing.Point(12, 228);
            this.lblApiInfo.Size = new System.Drawing.Size(253, 32);
            this.lblApiInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // Form_Main
            this.ClientSize = new System.Drawing.Size(277, 272);
            this.MinimumSize = new System.Drawing.Size(293, 311);
            this.MaximumSize = new System.Drawing.Size(293, 311);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Absensi Fingerprint Sekolah";
            this.Name = "Form_Main";
            this.Load += new System.EventHandler(this.Form_Main_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form_Main_FormClosing);

            this.Controls.Add(this.lblReader);
            this.Controls.Add(this.txtReaderSelected);
            this.Controls.Add(this.btnReaderSelect);
            this.Controls.Add(this.btnEnrollDB);
            this.Controls.Add(this.btnVerifyDB);
            this.Controls.Add(this.lblApiInfo);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        internal System.Windows.Forms.TextBox txtReaderSelected;
        internal System.Windows.Forms.Label lblReader;
        internal System.Windows.Forms.Button btnReaderSelect;
        internal System.Windows.Forms.Button btnEnrollDB;
        internal System.Windows.Forms.Button btnVerifyDB;
        internal System.Windows.Forms.Label lblApiInfo;
    }
}
