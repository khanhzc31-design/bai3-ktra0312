using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Bai3_HeThongMDI.Models;

namespace Bai3_HeThongMDI.Forms
{
    public partial class frmInventoryManager : Form
    {
        private readonly BindingList<Product> _products = new();
        private readonly BindingSource _bindingSource = new();
        private string _currentImagePath = string.Empty;
        private int _autoId = 1;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ConfirmOnExit { get; set; } = true;

        public frmInventoryManager()
        {
            InitializeComponent();

            if (!DesignMode)
            {
                ConfigureGrid();
                InitializeData();
                lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                clockTimer.Start();
            }
        }

        private void ClockTimer_Tick(object? sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void MnuImportCsv_Click(object? sender, EventArgs e) => ImportCsv();
        private void MnuExportCsv_Click(object? sender, EventArgs e) => ExportCsv();
        private void MnuExit_Click(object? sender, EventArgs e) => Close();

        private void ConfigureGrid()
        {
            dgvInventory.AutoGenerateColumns = false;
            dgvInventory.Columns.Clear();

            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã SP", DataPropertyName = nameof(Product.DeviceId), FillWeight = 12 });
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên sản phẩm", DataPropertyName = nameof(Product.DeviceName), FillWeight = 28 });
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Danh mục", DataPropertyName = nameof(Product.Category), FillWeight = 15 });

            var colPrice = new DataGridViewTextBoxColumn { HeaderText = "Đơn giá", DataPropertyName = nameof(Product.Price), FillWeight = 15 };
            colPrice.DefaultCellStyle.Format = "#,##0 VNĐ";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvInventory.Columns.Add(colPrice);

            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SL Tồn", DataPropertyName = nameof(Product.Quantity), FillWeight = 10 });
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ảnh đại diện (File)", DataPropertyName = nameof(Product.ImageFileName), FillWeight = 20 });
        }

        private void InitializeData()
        {
            _products.ListChanged += (s, e) => UpdateStatusStrip();
            _bindingSource.DataSource = _products;
            dgvInventory.DataSource = _bindingSource;

            _products.Add(new Product { DeviceId = $"SP{_autoId++:D3}", DeviceName = "Nồi cơm điện Sharp", Category = "Gia dụng", Price = 1250000, Quantity = 12 });
            _products.Add(new Product { DeviceId = $"SP{_autoId++:D3}", DeviceName = "Tai nghe Sony WH-1000XM5", Category = "Điện tử", Price = 7490000, Quantity = 6 });
            ClearInputs();
        }

        private void UpdateStatusStrip()
        {
            int totalQty = _products.Sum(p => p.Quantity);
            decimal totalValue = _products.Sum(p => p.Price * p.Quantity);

            lblTotalQty.Text = $"Tổng số lượng: {totalQty:N0} sản phẩm";
            lblTotalValue.Text = $"   Tổng giá trị kho: {totalValue:#,##0} VNĐ";
        }

        private void BtnChooseImage_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Chọn ảnh sản phẩm",
                Filter = "Image Files (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _currentImagePath = ofd.FileName;
                LoadImageSafe(_currentImagePath);
            }
        }

        private void LoadImageSafe(string path)
        {
            picProductImage.Image?.Dispose();
            picProductImage.Image = null;

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                using var ms = new MemoryStream(File.ReadAllBytes(path));
                picProductImage.Image = Image.FromStream(ms);
            }
        }

        private void ExportCsv()
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Xuất báo cáo kho (CSV)",
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"BaoCaoKho_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var sb = new StringBuilder();
                sb.AppendLine("DeviceId,DeviceName,Category,Price,Quantity,ImagePath");

                foreach (var p in _products)
                {
                    sb.AppendLine($"{EscapeCsv(p.DeviceId)},{EscapeCsv(p.DeviceName)},{EscapeCsv(p.Category)},{p.Price},{p.Quantity},{EscapeCsv(p.ImagePath)}");
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Xuất file CSV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ImportCsv()
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Nhập dữ liệu từ CSV",
                Filter = "CSV Files (*.csv)|*.csv"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                    _products.RaiseListChangedEvents = false;
                    _products.Clear();

                    for (int i = 1; i < lines.Length; i++)
                    {
                        if (string.IsNullOrWhiteSpace(lines[i])) continue;
                        var cols = SplitCsvLine(lines[i]);
                        if (cols.Count < 6) continue;

                        _products.Add(new Product
                        {
                            DeviceId = cols[0],
                            DeviceName = cols[1],
                            Category = cols[2],
                            Price = decimal.TryParse(cols[3], out var pr) ? pr : 0,
                            Quantity = int.TryParse(cols[4], out var qty) ? qty : 0,
                            ImagePath = cols[5]
                        });
                    }

                    _products.RaiseListChangedEvents = true;
                    _products.ResetBindings();
                    MessageBox.Show($"Đã nhập {_products.Count} sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi đọc file CSV: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string EscapeCsv(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            if (input.Contains(',') || input.Contains('"'))
                return $"\"{input.Replace("\"", "\"\"")}\"";
            return input;
        }

        private static List<string> SplitCsvLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            var current = new StringBuilder();
            foreach (char c in line)
            {
                if (c == '"') inQuotes = !inQuotes;
                else if (c == ',' && !inQuotes) { result.Add(current.ToString()); current.Clear(); }
                else current.Append(c);
            }
            result.Add(current.ToString());
            return result;
        }

        private bool ValidateInputs(out decimal price)
        {
            errorProvider1.Clear();
            bool ok = true;
            price = 0;

            if (string.IsNullOrWhiteSpace(txtName.Text)) { errorProvider1.SetError(txtName, "Không được để trống."); ok = false; }
            if (cboCategory.SelectedIndex < 0) { errorProvider1.SetError(cboCategory, "Vui lòng chọn danh mục."); ok = false; }
            if (!decimal.TryParse(txtPrice.Text, out price) || price < 0) { errorProvider1.SetError(txtPrice, "Giá không hợp lệ."); ok = false; }

            return ok;
        }

        private void DgvInventory_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _bindingSource.Current is not Product p) return;

            txtId.Text = p.DeviceId;
            txtName.Text = p.DeviceName;
            cboCategory.SelectedItem = p.Category;
            txtPrice.Text = p.Price.ToString("0");
            numQuantity.Value = Math.Min(numQuantity.Maximum, Math.Max(0, p.Quantity));
            _currentImagePath = p.ImagePath;
            LoadImageSafe(_currentImagePath);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal price)) return;
            _products.Add(new Product
            {
                DeviceId = $"SP{_autoId++:D3}",
                DeviceName = txtName.Text.Trim(),
                Category = cboCategory.SelectedItem!.ToString()!,
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = _currentImagePath
            });
            ClearInputs();
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not Product p || !ValidateInputs(out decimal price)) return;
            p.DeviceName = txtName.Text.Trim();
            p.Category = cboCategory.SelectedItem!.ToString()!;
            p.Price = price;
            p.Quantity = (int)numQuantity.Value;
            p.ImagePath = _currentImagePath;
            _bindingSource.ResetCurrentItem();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not Product p) return;
            if (MessageBox.Show($"Xóa sản phẩm '{p.DeviceName}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _products.Remove(p);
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
            txtId.Text = $"SP{_autoId:D3} (Tự động)";
            txtName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            _currentImagePath = string.Empty;
            LoadImageSafe(string.Empty);
        }

        private void FrmInventoryManager_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!ConfirmOnExit)
            {
                clockTimer.Stop();
                return;
            }

            var res = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.No) e.Cancel = true;
            else clockTimer.Stop();
        }
    }
}
