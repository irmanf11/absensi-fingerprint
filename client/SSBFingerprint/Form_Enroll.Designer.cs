namespace SSBFingerprint
{
    partial class Form_Enroll
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ListBox lstStudents;
        private System.Windows.Forms.Label lblSelectedStudent;
        private System.Windows.Forms.ComboBox cmbFinger;
        private System.Windows.Forms.Button btnScan;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblScanStatus;
        private System.Windows.Forms.PictureBox pbPreview;
        private System.Windows.Forms.Label lblCari;
        private System.Windows.Forms.Label lblJari;

        private void InitializeComponent()
        {
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lstStudents = new System.Windows.Forms.ListBox();
            this.lblSelectedStudent = new System.Windows.Forms.Label();
            this.cmbFinger = new System.Windows.Forms.ComboBox();
            this.btnScan = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblScanStatus = new System.Windows.Forms.Label();
            this.pbPreview = new System.Windows.Forms.PictureBox();
            this.lblCari = new System.Windows.Forms.Label();
            this.lblJari = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).BeginInit();
            this.SuspendLayout();

            // lblCari
            this.lblCari.AutoSize = true;
            this.lblCari.Location = new System.Drawing.Point(12, 15);
            this.lblCari.Text = "Cari Siswa (Nama/NIS):";

            // txtSearch
            this.txtSearch.Location = new System.Drawing.Point(12, 35);
            this.txtSearch.Size = new System.Drawing.Size(280, 23);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            // lstStudents
            this.lstStudents.FormattingEnabled = true;
            this.lstStudents.Location = new System.Drawing.Point(12, 65);
            this.lstStudents.Size = new System.Drawing.Size(280, 260);
            this.lstStudents.SelectedIndexChanged += new System.EventHandler(this.lstStudents_SelectedIndexChanged);

            // lblSelectedStudent
            this.lblSelectedStudent.AutoSize = true;
            this.lblSelectedStudent.Location = new System.Drawing.Point(310, 15);
            this.lblSelectedStudent.Size = new System.Drawing.Size(300, 23);
            this.lblSelectedStudent.Text = "Siswa: (belum dipilih)";

            // lblJari
            this.lblJari.AutoSize = true;
            this.lblJari.Location = new System.Drawing.Point(310, 45);
            this.lblJari.Text = "Slot Jari:";

            // cmbFinger
            this.cmbFinger.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFinger.Location = new System.Drawing.Point(310, 65);
            this.cmbFinger.Size = new System.Drawing.Size(220, 23);
            this.cmbFinger.SelectedIndexChanged += new System.EventHandler(this.cmbFinger_SelectedIndexChanged);

            // pbPreview
            this.pbPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPreview.Location = new System.Drawing.Point(310, 100);
            this.pbPreview.Size = new System.Drawing.Size(220, 220);
            this.pbPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // btnScan
            this.btnScan.Enabled = false;
            this.btnScan.Location = new System.Drawing.Point(310, 335);
            this.btnScan.Size = new System.Drawing.Size(105, 32);
            this.btnScan.Text = "Scan Jari";
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);

            // btnSave
            this.btnSave.Enabled = false;
            this.btnSave.Location = new System.Drawing.Point(425, 335);
            this.btnSave.Size = new System.Drawing.Size(105, 32);
            this.btnSave.Text = "Simpan";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // lblScanStatus
            this.lblScanStatus.AutoSize = true;
            this.lblScanStatus.Location = new System.Drawing.Point(310, 375);
            this.lblScanStatus.Size = new System.Drawing.Size(220, 40);
            this.lblScanStatus.Text = "Belum scan";

            // Form_Enroll
            this.ClientSize = new System.Drawing.Size(560, 430);
            this.Controls.Add(this.lblCari);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lstStudents);
            this.Controls.Add(this.lblSelectedStudent);
            this.Controls.Add(this.lblJari);
            this.Controls.Add(this.cmbFinger);
            this.Controls.Add(this.pbPreview);
            this.Controls.Add(this.btnScan);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblScanStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Enroll Fingerprint Siswa";
            this.Load += new System.EventHandler(this.Form_Enroll_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form_Enroll_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
