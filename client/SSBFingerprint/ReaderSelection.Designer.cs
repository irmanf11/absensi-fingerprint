namespace SSBFingerprint
{
    partial class ReaderSelection
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnBack = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cboReaders = new System.Windows.Forms.ComboBox();
            this.lblSelectReader = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblSelectReader
            this.lblSelectReader.Location = new System.Drawing.Point(12, 9);
            this.lblSelectReader.Name = "lblSelectReader";
            this.lblSelectReader.Size = new System.Drawing.Size(280, 15);
            this.lblSelectReader.Text = "Pilih Reader:";

            // cboReaders
            this.cboReaders.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReaders.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboReaders.Location = new System.Drawing.Point(12, 28);
            this.cboReaders.Name = "cboReaders";
            this.cboReaders.Size = new System.Drawing.Size(280, 23);

            // btnRefresh
            this.btnRefresh.Location = new System.Drawing.Point(12, 60);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(135, 32);
            this.btnRefresh.Text = "🔄 Refresh List";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // btnSelect
            this.btnSelect.Enabled = false;
            this.btnSelect.Location = new System.Drawing.Point(157, 60);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(135, 32);
            this.btnSelect.Text = "✅ Pilih";
            this.btnSelect.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnSelect.ForeColor = System.Drawing.Color.White;
            this.btnSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelect.Click += new System.EventHandler(this.btnReaderSelect_Click);

            // btnBack
            this.btnBack.Location = new System.Drawing.Point(12, 100);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(280, 28);
            this.btnBack.Text = "Batal";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // ReaderSelection
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.ClientSize = new System.Drawing.Size(304, 140);
            this.Controls.Add(this.lblSelectReader);
            this.Controls.Add(this.cboReaders);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnBack);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MaximumSize = new System.Drawing.Size(320, 179);
            this.MinimumSize = new System.Drawing.Size(320, 179);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "ReaderSelection";
            this.Text = "Pilih Reader";
            this.Load += new System.EventHandler(this.ReaderSelection_Load);
            this.ResumeLayout(false);
        }

        internal System.Windows.Forms.Button btnBack;
        internal System.Windows.Forms.Button btnSelect;
        internal System.Windows.Forms.Button btnRefresh;
        internal System.Windows.Forms.ComboBox cboReaders;
        internal System.Windows.Forms.Label lblSelectReader;
    }
}
