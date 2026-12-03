namespace Bai3_HeThongMDI.Forms
{
    partial class frmMain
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
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            mnuSystem = new System.Windows.Forms.ToolStripMenuItem();
            mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
            mnuSep1 = new System.Windows.Forms.ToolStripSeparator();
            mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            mnuCatalog = new System.Windows.Forms.ToolStripMenuItem();
            mnuProductCatalog = new System.Windows.Forms.ToolStripMenuItem();
            mnuDeviceManager = new System.Windows.Forms.ToolStripMenuItem();
            mnuReport = new System.Windows.Forms.ToolStripMenuItem();
            mnuRevenueReport = new System.Windows.Forms.ToolStripMenuItem();
            mnuWindow = new System.Windows.Forms.ToolStripMenuItem();
            mnuCascade = new System.Windows.Forms.ToolStripMenuItem();
            mnuTileH = new System.Windows.Forms.ToolStripMenuItem();
            mnuTileV = new System.Windows.Forms.ToolStripMenuItem();
            statusStrip1 = new System.Windows.Forms.StatusStrip();
            lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            prgLoading = new System.Windows.Forms.ToolStripProgressBar();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuSystem, mnuCatalog, mnuReport, mnuWindow });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(1184, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuSystem
            // 
            mnuSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuLogout, mnuSep1, mnuExit });
            mnuSystem.Name = "mnuSystem";
            mnuSystem.Size = new System.Drawing.Size(70, 20);
            mnuSystem.Text = "Hệ thống";
            // 
            // mnuLogout
            // 
            mnuLogout.Name = "mnuLogout";
            mnuLogout.Size = new System.Drawing.Size(140, 22);
            mnuLogout.Text = "Đăng xuất";
            mnuLogout.Click += MnuLogout_Click;
            // 
            // mnuSep1
            // 
            mnuSep1.Name = "mnuSep1";
            mnuSep1.Size = new System.Drawing.Size(137, 6);
            // 
            // mnuExit
            // 
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new System.Drawing.Size(140, 22);
            mnuExit.Text = "Thoát";
            mnuExit.Click += MnuExit_Click;
            // 
            // mnuCatalog
            // 
            mnuCatalog.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuProductCatalog, mnuDeviceManager });
            mnuCatalog.Name = "mnuCatalog";
            mnuCatalog.Size = new System.Drawing.Size(76, 20);
            mnuCatalog.Text = "Danh mục";
            // 
            // mnuProductCatalog
            // 
            mnuProductCatalog.Name = "mnuProductCatalog";
            mnuProductCatalog.Size = new System.Drawing.Size(220, 22);
            mnuProductCatalog.Text = "Quản lý Sản phẩm";
            mnuProductCatalog.Click += MnuProductCatalog_Click;
            // 
            // mnuDeviceManager
            // 
            mnuDeviceManager.Name = "mnuDeviceManager";
            mnuDeviceManager.Size = new System.Drawing.Size(220, 22);
            mnuDeviceManager.Text = "Quản lý Nhập xuất (Thiết bị)";
            mnuDeviceManager.Click += MnuDeviceManager_Click;
            // 
            // mnuReport
            // 
            mnuReport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuRevenueReport });
            mnuReport.Name = "mnuReport";
            mnuReport.Size = new System.Drawing.Size(65, 20);
            mnuReport.Text = "Báo cáo";
            // 
            // mnuRevenueReport
            // 
            mnuRevenueReport.Name = "mnuRevenueReport";
            mnuRevenueReport.Size = new System.Drawing.Size(190, 22);
            mnuRevenueReport.Text = "Thống kê Doanh thu";
            mnuRevenueReport.Click += MnuRevenueReport_Click;
            // 
            // mnuWindow
            // 
            mnuWindow.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuCascade, mnuTileH, mnuTileV });
            mnuWindow.Name = "mnuWindow";
            mnuWindow.Size = new System.Drawing.Size(58, 20);
            mnuWindow.Text = "Cửa sổ";
            // 
            // mnuCascade
            // 
            mnuCascade.Name = "mnuCascade";
            mnuCascade.Size = new System.Drawing.Size(160, 22);
            mnuCascade.Text = "Cascade";
            mnuCascade.Click += MnuCascade_Click;
            // 
            // mnuTileH
            // 
            mnuTileH.Name = "mnuTileH";
            mnuTileH.Size = new System.Drawing.Size(160, 22);
            mnuTileH.Text = "Tile Horizontal";
            mnuTileH.Click += MnuTileH_Click;
            // 
            // mnuTileV
            // 
            mnuTileV.Name = "mnuTileV";
            mnuTileV.Size = new System.Drawing.Size(160, 22);
            mnuTileV.Text = "Tile Vertical";
            mnuTileV.Click += MnuTileV_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { lblUser, lblStatus, prgLoading });
            statusStrip1.Location = new System.Drawing.Point(0, 689);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new System.Drawing.Size(1184, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblUser
            // 
            lblUser.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            lblUser.Name = "lblUser";
            lblUser.Size = new System.Drawing.Size(215, 17);
            lblUser.Text = "Người dùng: Admin (Quản trị viên)";
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(770, 17);
            lblStatus.Spring = true;
            lblStatus.Text = "Sẵn sàng";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // prgLoading
            // 
            prgLoading.MarqueeAnimationSpeed = 30;
            prgLoading.Name = "prgLoading";
            prgLoading.Size = new System.Drawing.Size(180, 16);
            prgLoading.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            prgLoading.Visible = false;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1184, 711);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            Font = new System.Drawing.Font("Segoe UI", 9.5F);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "frmMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Hệ thống MDI Quản lý Siêu thị";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1 = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuSystem = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout = null!;
        private System.Windows.Forms.ToolStripSeparator mnuSep1 = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuExit = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuCatalog = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuProductCatalog = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuDeviceManager = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuReport = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuRevenueReport = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuWindow = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuCascade = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuTileH = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuTileV = null!;
        private System.Windows.Forms.StatusStrip statusStrip1 = null!;
        private System.Windows.Forms.ToolStripStatusLabel lblUser = null!;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus = null!;
        private System.Windows.Forms.ToolStripProgressBar prgLoading = null!;
    }
}
