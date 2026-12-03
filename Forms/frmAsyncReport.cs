using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai3_HeThongMDI.Forms
{
    public partial class frmAsyncReport : Form
    {
        private CancellationTokenSource? _syncCts;
        private bool _isSyncing = false;
        private int _orderCounter = 100;

        public frmAsyncReport()
        {
            InitializeComponent();

            if (!DesignMode)
            {
                dgvLiveLogs.Columns.Add("colTime", "Thời gian");
                dgvLiveLogs.Columns.Add("colEvent", "Sự kiện đồng bộ");
                dgvLiveLogs.Columns.Add("colValue", "Dữ liệu mới");
            }
        }

        private void FrmAsyncReport_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _syncCts?.Cancel();
        }

        private async void BtnLoadReport_Click(object? sender, EventArgs e)
        {
            var mainForm = MdiParent as frmMain;
            btnLoadReport.Enabled = false;
            mainForm?.SetLoadingState(true, "Đang tính toán và tổng hợp báo cáo doanh thu...");

            try
            {
                var reportData = await Task.Run(async () =>
                {
                    await Task.Delay(4000);

                    var rnd = new Random();
                    var list = new List<object>();
                    for (int month = 1; month <= 12; month++)
                    {
                        decimal rev = rnd.Next(50, 250) * 1_000_000m;
                        int orders = rnd.Next(120, 600);
                        list.Add(new
                        {
                            Tháng = $"Tháng {month}/2026",
                            Số_Đơn_Hàng = orders,
                            Doanh_Thu = rev.ToString("#,##0 VNĐ")
                        });
                    }
                    return list;
                });

                dgvReport.DataSource = reportData;
                MessageBox.Show("Tải báo cáo doanh thu hoàn tất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                btnLoadReport.Enabled = true;
                mainForm?.SetLoadingState(false, "Sẵn sàng");
            }
        }

        private void BtnToggleSync_Click(object? sender, EventArgs e)
        {
            if (!_isSyncing)
            {
                _isSyncing = true;
                btnToggleSync.Text = "Dừng Đồng Bộ Ngầm";
                _syncCts = new CancellationTokenSource();
                StartBackgroundSync(_syncCts.Token);
            }
            else
            {
                _isSyncing = false;
                btnToggleSync.Text = "Bật Đồng Bộ Ngầm (2s/lần)";
                _syncCts?.Cancel();
                UpdateSyncUI("Đã dừng đồng bộ", null);
            }
        }

        private void StartBackgroundSync(CancellationToken token)
        {
            Task.Run(async () =>
            {
                var rnd = new Random();
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        await Task.Delay(2000, token);

                        int newOrders = rnd.Next(1, 8);
                        _orderCounter += newOrders;
                        decimal rateUsd = 25200 + rnd.Next(-50, 50);

                        string statusText = $"Đang chạy | Tổng đơn: {_orderCounter} | USD: {rateUsd:#,##0}đ";
                        string[] logRow =
                        {
                            DateTime.Now.ToString("HH:mm:ss"),
                            "Quét đơn hàng & Tỷ giá mới",
                            $"+{newOrders} đơn mới (Tỷ giá: {rateUsd:#,##0} VNĐ)"
                        };

                        UpdateSyncUI(statusText, logRow);
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }
                }
            }, token);
        }

        private void UpdateSyncUI(string statusText, string[]? logRow)
        {
            if (IsDisposed || !IsHandleCreated) return;

            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateSyncUI(statusText, logRow)));
                return;
            }

            lblSyncStatus.Text = $"Trạng thái đồng bộ: {statusText}";
            if (logRow != null)
            {
                dgvLiveLogs.Rows.Insert(0, logRow);
            }
        }
    }
}
