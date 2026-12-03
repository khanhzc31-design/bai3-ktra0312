using System;
using System.ComponentModel;
using System.Windows.Forms;
using Bai3_HeThongMDI.Models;

namespace Bai3_HeThongMDI.Forms
{
    public partial class frmDeviceManager : Form
    {
        private readonly BindingList<Device> _devices = new();
        private readonly BindingSource _bindingSource = new();
        private int _autoIdCounter = 1;

        public frmDeviceManager()
        {
            InitializeComponent();

            if (!DesignMode)
            {
                ConfigureGridColumns();
                InitializeDataBinding();
                SeedSampleData();
                ClearInputs();
            }
        }

        private void ConfigureGridColumns()
        {
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.Columns.Clear();

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "Mã TB",
                DataPropertyName = nameof(Device.DeviceId),
                FillWeight = 15
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colName",
                HeaderText = "Tên thiết bị",
                DataPropertyName = nameof(Device.DeviceName),
                FillWeight = 35
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Loại",
                DataPropertyName = nameof(Device.Category),
                FillWeight = 18
            });

            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = nameof(Device.Price),
                FillWeight = 20
            };
            colPrice.DefaultCellStyle.Format = "#,##0 VNĐ";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDevices.Columns.Add(colPrice);

            var colQty = new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Tồn kho",
                DataPropertyName = nameof(Device.Quantity),
                FillWeight = 12
            };
            colQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDevices.Columns.Add(colQty);
        }

        private void InitializeDataBinding()
        {
            _devices.ListChanged += (s, e) => lblCount.Text = $"Tổng số thiết bị: {_devices.Count}";
            _bindingSource.DataSource = _devices;
            dgvDevices.DataSource = _bindingSource;
        }

        private void SeedSampleData()
        {
            _devices.Add(new Device { DeviceId = GenerateNextId(), DeviceName = "Laptop Dell", Category = "Laptop", Price = 20000000, Quantity = 5 });
            _devices.Add(new Device { DeviceId = GenerateNextId(), DeviceName = "Chuột Logitech", Category = "Phụ kiện", Price = 2450000, Quantity = 20 });
        }

        private string GenerateNextId() => $"TB{_autoIdCounter++:D3}";

        private bool ValidateInputs(out decimal parsedPrice)
        {
            errorProvider1.Clear();
            bool isValid = true;
            parsedPrice = 0;

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider1.SetError(txtDeviceName, "Tên thiết bị không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn loại thiết bị.");
                isValid = false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out parsedPrice) || parsedPrice < 0)
            {
                errorProvider1.SetError(txtPrice, "Đơn giá phải là số hợp lệ và >= 0.");
                isValid = false;
            }

            return isValid;
        }

        private void DgvDevices_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (_bindingSource.Current is Device selected)
            {
                errorProvider1.Clear();
                txtDeviceId.Text = selected.DeviceId;
                txtDeviceName.Text = selected.DeviceName;
                cboCategory.SelectedItem = selected.Category;
                txtPrice.Text = selected.Price.ToString("0");
                numQuantity.Value = Math.Min(numQuantity.Maximum, Math.Max(numQuantity.Minimum, selected.Quantity));
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal price)) return;

            _devices.Add(new Device
            {
                DeviceId = GenerateNextId(),
                DeviceName = txtDeviceName.Text.Trim(),
                Category = cboCategory.SelectedItem!.ToString()!,
                Price = price,
                Quantity = (int)numQuantity.Value
            });

            ClearInputs();
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not Device current)
            {
                MessageBox.Show("Vui lòng chọn một thiết bị để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out decimal price)) return;

            current.DeviceName = txtDeviceName.Text.Trim();
            current.Category = cboCategory.SelectedItem!.ToString()!;
            current.Price = price;
            current.Quantity = (int)numQuantity.Value;

            _bindingSource.ResetCurrentItem();
            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not Device current)
            {
                MessageBox.Show("Vui lòng chọn một thiết bị để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa thiết bị '{current.DeviceName}' ({current.DeviceId})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _devices.Remove(current);
                ClearInputs();
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            errorProvider1.Clear();
            txtDeviceId.Text = $"TB{_autoIdCounter:D3} (Tự động)";
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            txtDeviceName.Focus();
        }
    }
}
