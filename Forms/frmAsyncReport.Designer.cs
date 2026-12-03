namespace Bai3_HeThongMDI.Forms
{
    partial class frmAsyncReport
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            btnLoadReport = new Button();
            btnToggleSync = new Button();
            lblSyncStatus = new Label();
            splitContainer1 = new SplitContainer();
            dgvReport = new DataGridView();
            dgvLiveLogs = new DataGridView();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLiveLogs).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnLoadReport);
            pnlTop.Controls.Add(btnToggleSync);
            pnlTop.Controls.Add(lblSyncStatus);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(10);
            pnlTop.Size = new Size(904, 60);
            pnlTop.TabIndex = 0;
            // 
            // btnLoadReport
            // 
            btnLoadReport.Location = new Point(15, 14);
            btnLoadReport.Name = "btnLoadReport";
            btnLoadReport.Size = new Size(230, 34);
            btnLoadReport.TabIndex = 0;
            btnLoadReport.Text = "Tải Báo Cáo Doanh Thu (Async)";
            btnLoadReport.UseVisualStyleBackColor = true;
            btnLoadReport.Click += BtnLoadReport_Click;
            // 
            // btnToggleSync
            // 
            btnToggleSync.ForeColor = SystemColors.ControlText;
            btnToggleSync.Location = new Point(260, 14);
            btnToggleSync.Name = "btnToggleSync";
            btnToggleSync.Size = new Size(210, 34);
            btnToggleSync.TabIndex = 1;
            btnToggleSync.Text = "Bật Đồng Bộ Ngầm (2s/lần)";
            btnToggleSync.UseVisualStyleBackColor = true;
            btnToggleSync.Click += BtnToggleSync_Click;
            // 
            // lblSyncStatus
            // 
            lblSyncStatus.AutoSize = true;
            lblSyncStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSyncStatus.ForeColor = Color.DarkBlue;
            lblSyncStatus.Location = new Point(485, 22);
            lblSyncStatus.Name = "lblSyncStatus";
            lblSyncStatus.Size = new Size(249, 21);
            lblSyncStatus.TabIndex = 2;
            lblSyncStatus.Text = "Trạng thái đồng bộ: Đang dừng";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 60);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(dgvReport);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvLiveLogs);
            splitContainer1.Size = new Size(904, 461);
            splitContainer1.SplitterDistance = 229;
            splitContainer1.TabIndex = 1;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.Location = new Point(0, 0);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersWidth = 51;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(904, 229);
            dgvReport.TabIndex = 0;
            // 
            // dgvLiveLogs
            // 
            dgvLiveLogs.AllowUserToAddRows = false;
            dgvLiveLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLiveLogs.BackgroundColor = Color.White;
            dgvLiveLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLiveLogs.Dock = DockStyle.Fill;
            dgvLiveLogs.Location = new Point(0, 0);
            dgvLiveLogs.Name = "dgvLiveLogs";
            dgvLiveLogs.ReadOnly = true;
            dgvLiveLogs.RowHeadersWidth = 51;
            dgvLiveLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLiveLogs.Size = new Size(904, 228);
            dgvLiveLogs.TabIndex = 0;
            // 
            // frmAsyncReport
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(904, 521);
            Controls.Add(splitContainer1);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9.5F);
            Name = "frmAsyncReport";
            Text = "Báo cáo Thống kê & Đồng bộ Thời gian thực";
            FormClosing += FrmAsyncReport_FormClosing;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLiveLogs).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop = null!;
        private System.Windows.Forms.Button btnLoadReport = null!;
        private System.Windows.Forms.Button btnToggleSync = null!;
        private System.Windows.Forms.Label lblSyncStatus = null!;
        private System.Windows.Forms.SplitContainer splitContainer1 = null!;
        private System.Windows.Forms.DataGridView dgvReport = null!;
        private System.Windows.Forms.DataGridView dgvLiveLogs = null!;
    }
}
