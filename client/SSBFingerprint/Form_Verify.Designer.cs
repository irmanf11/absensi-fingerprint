namespace SSBFingerprint
{
    partial class Form_Verify
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label lblCandidateCount;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnToggleQueue;
        private System.Windows.Forms.PictureBox pbPreview;
        private System.Windows.Forms.Label lblScanStatus;
        private System.Windows.Forms.Panel panelResult;
        private System.Windows.Forms.Label lblResultIcon;
        private System.Windows.Forms.Label lblResultName;
        private System.Windows.Forms.Label lblResultTeam;
        private System.Windows.Forms.Label lblResultFinger;
        private System.Windows.Forms.Label lblResultStatus;

        private void InitializeComponent()
        {
            this.lblCandidateCount = new System.Windows.Forms.Label();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnToggleQueue = new System.Windows.Forms.Button();
            this.pbPreview = new System.Windows.Forms.PictureBox();
            this.lblScanStatus = new System.Windows.Forms.Label();
            this.panelResult = new System.Windows.Forms.Panel();
            this.lblResultIcon = new System.Windows.Forms.Label();
            this.lblResultName = new System.Windows.Forms.Label();
            this.lblResultTeam = new System.Windows.Forms.Label();
            this.lblResultFinger = new System.Windows.Forms.Label();
            this.lblResultStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).BeginInit();
            this.panelResult.SuspendLayout();
            this.SuspendLayout();

            // lblCandidateCount
            this.lblCandidateCount.AutoSize = true;
            this.lblCandidateCount.Location = new System.Drawing.Point(12, 15);
            this.lblCandidateCount.Size = new System.Drawing.Size(300, 20);
            this.lblCandidateCount.Text = "Memuat...";

            // btnReload
            this.btnReload.Location = new System.Drawing.Point(430, 10);
            this.btnReload.Size = new System.Drawing.Size(100, 28);
            this.btnReload.Text = "Reload Data";
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);

            // pbPreview
            this.pbPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPreview.Location = new System.Drawing.Point(12, 50);
            this.pbPreview.Size = new System.Drawing.Size(220, 220);
            this.pbPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // btnToggleQueue
            this.btnToggleQueue.Enabled = false;
            this.btnToggleQueue.Location = new System.Drawing.Point(12, 280);
            this.btnToggleQueue.Size = new System.Drawing.Size(220, 36);
            this.btnToggleQueue.Text = "▶️ Mulai Antrian";
            this.btnToggleQueue.BackColor = System.Drawing.Color.FromArgb(16, 124, 16);
            this.btnToggleQueue.ForeColor = System.Drawing.Color.White;
            this.btnToggleQueue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleQueue.Click += new System.EventHandler(this.btnToggleQueue_Click);

            // lblScanStatus
            this.lblScanStatus.AutoSize = true;
            this.lblScanStatus.Location = new System.Drawing.Point(12, 325);
            this.lblScanStatus.Size = new System.Drawing.Size(220, 40);
            this.lblScanStatus.Text = "Belum scan";

            // panelResult
            this.panelResult.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelResult.Location = new System.Drawing.Point(250, 50);
            this.panelResult.Size = new System.Drawing.Size(280, 266);
            this.panelResult.Controls.Add(this.lblResultIcon);
            this.panelResult.Controls.Add(this.lblResultName);
            this.panelResult.Controls.Add(this.lblResultTeam);
            this.panelResult.Controls.Add(this.lblResultFinger);
            this.panelResult.Controls.Add(this.lblResultStatus);

            // lblResultIcon
            this.lblResultIcon.AutoSize = true;
            this.lblResultIcon.Font = new System.Drawing.Font("Segoe UI", 32F);
            this.lblResultIcon.Location = new System.Drawing.Point(15, 15);
            this.lblResultIcon.Text = "👆";

            // lblResultName
            this.lblResultName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblResultName.Location = new System.Drawing.Point(15, 90);
            this.lblResultName.Size = new System.Drawing.Size(250, 30);
            this.lblResultName.Text = "Tempelkan jari untuk absen";

            // lblResultTeam
            this.lblResultTeam.AutoSize = true;
            this.lblResultTeam.Location = new System.Drawing.Point(15, 125);
            this.lblResultTeam.Size = new System.Drawing.Size(250, 20);

            // lblResultFinger
            this.lblResultFinger.AutoSize = true;
            this.lblResultFinger.Location = new System.Drawing.Point(15, 150);
            this.lblResultFinger.Size = new System.Drawing.Size(250, 20);
            this.lblResultFinger.Visible = false;

            // lblResultStatus
            this.lblResultStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResultStatus.Location = new System.Drawing.Point(15, 200);
            this.lblResultStatus.Size = new System.Drawing.Size(250, 30);

            // Form_Verify
            this.ClientSize = new System.Drawing.Size(544, 340);
            this.Controls.Add(this.lblCandidateCount);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.pbPreview);
            this.Controls.Add(this.btnToggleQueue);
            this.Controls.Add(this.lblScanStatus);
            this.Controls.Add(this.panelResult);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Absensi Fingerprint";
            this.Load += new System.EventHandler(this.Form_Verify_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).EndInit();
            this.panelResult.ResumeLayout(false);
            this.panelResult.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
