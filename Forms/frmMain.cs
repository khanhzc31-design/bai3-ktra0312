using System;
using System.Linq;
using System.Windows.Forms;

namespace Bai3_HeThongMDI.Forms
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void MnuLogout_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Đã đăng xuất khỏi phiên làm việc.", "Hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Information);
            lblUser.Text = "Người dùng: (Chưa đăng nhập)";
        }

        private void MnuExit_Click(object? sender, EventArgs e) => Close();
        private void MnuProductCatalog_Click(object? sender, EventArgs e) => OpenChildForm<frmProductCatalog>();
        private void MnuDeviceManager_Click(object? sender, EventArgs e) => OpenChildForm<frmDeviceManager>();
        private void MnuRevenueReport_Click(object? sender, EventArgs e) => OpenChildForm<frmAsyncReport>();
        private void MnuCascade_Click(object? sender, EventArgs e) => LayoutMdi(MdiLayout.Cascade);
        private void MnuTileH_Click(object? sender, EventArgs e) => LayoutMdi(MdiLayout.TileHorizontal);
        private void MnuTileV_Click(object? sender, EventArgs e) => LayoutMdi(MdiLayout.TileVertical);

        private void OpenChildForm<T>() where T : Form, new()
        {
            var existing = MdiChildren.OfType<T>().FirstOrDefault();
            if (existing != null)
            {
                if (existing.WindowState == FormWindowState.Minimized)
                    existing.WindowState = FormWindowState.Normal;
                existing.Activate();
                return;
            }

            var child = new T { MdiParent = this };
            child.Show();
        }

        public void SetLoadingState(bool isLoading, string message = "Sẵn sàng")
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetLoadingState(isLoading, message)));
                return;
            }

            prgLoading.Visible = isLoading;
            lblStatus.Text = message;
        }
    }
}
