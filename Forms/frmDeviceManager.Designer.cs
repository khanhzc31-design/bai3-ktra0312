namespace Bai3_HeThongMDI.Forms
{
    partial class frmDeviceManager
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
            components = new System.ComponentModel.Container();
            grpInput = new System.Windows.Forms.GroupBox();
            lblDeviceId = new System.Windows.Forms.Label();
            txtDeviceId = new System.Windows.Forms.TextBox();
            lblDeviceName = new System.Windows.Forms.Label();
            txtDeviceName = new System.Windows.Forms.TextBox();
            lblCategory = new System.Windows.Forms.Label();
            cboCategory = new System.Windows.Forms.ComboBox();
            lblPrice = new System.Windows.Forms.Label();
            txtPrice = new System.Windows.Forms.TextBox();
            lblQuantity = new System.Windows.Forms.Label();
            numQuantity = new System.Windows.Forms.NumericUpDown();
            btnAdd = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            lblListTitle = new System.Windows.Forms.Label();
            dgvDevices = new System.Windows.Forms.DataGridView();
            errorProvider1 = new System.Windows.Forms.ErrorProvider(components);
            statusStrip1 = new System.Windows.Forms.StatusStrip();
            lblReady = new System.Windows.Forms.ToolStripStatusLabel();
            lblCount = new System.Windows.Forms.ToolStripStatusLabel();
            grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDevices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // grpInput
            // 
            grpInput.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            grpInput.Controls.Add(lblDeviceId);
            grpInput.Controls.Add(txtDeviceId);
            grpInput.Controls.Add(lblDeviceName);
            grpInput.Controls.Add(txtDeviceName);
            grpInput.Controls.Add(lblCategory);
            grpInput.Controls.Add(cboCategory);
            grpInput.Controls.Add(lblPrice);
            grpInput.Controls.Add(txtPrice);
            grpInput.Controls.Add(lblQuantity);
            grpInput.Controls.Add(numQuantity);
            grpInput.Controls.Add(btnAdd);
            grpInput.Controls.Add(btnUpdate);
            grpInput.Controls.Add(btnDelete);
            grpInput.Controls.Add(btnClear);
            grpInput.Location = new System.Drawing.Point(16, 14);
            grpInput.Name = "grpInput";
            grpInput.Size = new System.Drawing.Size(870, 165);
            grpInput.TabIndex = 0;
            grpInput.TabStop = false;
            grpInput.Text = "Thông tin thiết bị";
            // 
            // lblDeviceId
            // 
            lblDeviceId.AutoSize = true;
            lblDeviceId.Location = new System.Drawing.Point(22, 34);
            lblDeviceId.Name = "lblDeviceId";
            lblDeviceId.Size = new System.Drawing.Size(82, 17);
            lblDeviceId.TabIndex = 0;
            lblDeviceId.Text = "Mã thiết bị:";
            // 
            // txtDeviceId
            // 
            txtDeviceId.BackColor = System.Drawing.SystemColors.Control;
            txtDeviceId.Location = new System.Drawing.Point(120, 30);
            txtDeviceId.Name = "txtDeviceId";
            txtDeviceId.ReadOnly = true;
            txtDeviceId.Size = new System.Drawing.Size(175, 25);
            txtDeviceId.TabIndex = 1;
            // 
            // lblDeviceName
            // 
            lblDeviceName.AutoSize = true;
            lblDeviceName.Location = new System.Drawing.Point(335, 34);
            lblDeviceName.Name = "lblDeviceName";
            lblDeviceName.Size = new System.Drawing.Size(84, 17);
            lblDeviceName.TabIndex = 2;
            lblDeviceName.Text = "Tên thiết bị:";
            // 
            // txtDeviceName
            // 
            txtDeviceName.Location = new System.Drawing.Point(435, 30);
            txtDeviceName.Name = "txtDeviceName";
            txtDeviceName.Size = new System.Drawing.Size(405, 25);
            txtDeviceName.TabIndex = 3;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new System.Drawing.Point(22, 74);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new System.Drawing.Size(87, 17);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Loại thiết bị:";
            // 
            // cboCategory
            // 
            cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboCategory.FormattingEnabled = true;
            cboCategory.Items.AddRange(new object[] { "Laptop", "Điện thoại", "Máy tính bảng", "Linh kiện", "Phụ kiện" });
            cboCategory.Location = new System.Drawing.Point(120, 70);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new System.Drawing.Size(175, 25);
            cboCategory.TabIndex = 5;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new System.Drawing.Point(335, 74);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new System.Drawing.Size(61, 17);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "Đơn giá:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new System.Drawing.Point(435, 70);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new System.Drawing.Size(170, 25);
            txtPrice.TabIndex = 7;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new System.Drawing.Point(635, 74);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new System.Drawing.Size(92, 17);
            lblQuantity.TabIndex = 8;
            lblQuantity.Text = "Số lượng tồn:";
            // 
            // numQuantity
            // 
            numQuantity.Location = new System.Drawing.Point(740, 70);
            numQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new System.Drawing.Size(100, 25);
            numQuantity.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.Location = new System.Drawing.Point(210, 114);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(105, 34);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new System.Drawing.Point(328, 114);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(105, 34);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += BtnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new System.Drawing.Point(446, 114);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(105, 34);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new System.Drawing.Point(564, 114);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(105, 34);
            btnClear.TabIndex = 13;
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;
            // 
            // lblListTitle
            // 
            lblListTitle.AutoSize = true;
            lblListTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblListTitle.Location = new System.Drawing.Point(16, 190);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.Size = new System.Drawing.Size(134, 19);
            lblListTitle.TabIndex = 1;
            lblListTitle.Text = "Danh sách thiết bị";
            // 
            // dgvDevices
            // 
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AllowUserToDeleteRows = false;
            dgvDevices.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvDevices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvDevices.BackgroundColor = System.Drawing.Color.White;
            dgvDevices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDevices.Location = new System.Drawing.Point(16, 218);
            dgvDevices.MultiSelect = false;
            dgvDevices.Name = "dgvDevices";
            dgvDevices.ReadOnly = true;
            dgvDevices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.Size = new System.Drawing.Size(870, 290);
            dgvDevices.TabIndex = 2;
            dgvDevices.CellClick += DgvDevices_CellClick;
            // 
            // errorProvider1
            // 
            errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            errorProvider1.ContainerControl = this;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { lblReady, lblCount });
            statusStrip1.Location = new System.Drawing.Point(0, 519);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new System.Drawing.Size(904, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblReady
            // 
            lblReady.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            lblReady.Name = "lblReady";
            lblReady.Size = new System.Drawing.Size(66, 17);
            lblReady.Text = "Sẵn sàng";
            // 
            // lblCount
            // 
            lblCount.Name = "lblCount";
            lblCount.Size = new System.Drawing.Size(119, 17);
            lblCount.Text = "Tổng số thiết bị: 0";
            // 
            // frmDeviceManager
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(904, 541);
            Controls.Add(statusStrip1);
            Controls.Add(dgvDevices);
            Controls.Add(lblListTitle);
            Controls.Add(grpInput);
            Font = new System.Drawing.Font("Segoe UI", 9.5F);
            Name = "frmDeviceManager";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Quản lý thiết bị điện tử";
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDevices).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpInput = null!;
        private System.Windows.Forms.Label lblDeviceId = null!;
        private System.Windows.Forms.TextBox txtDeviceId = null!;
        private System.Windows.Forms.Label lblDeviceName = null!;
        private System.Windows.Forms.TextBox txtDeviceName = null!;
        private System.Windows.Forms.Label lblCategory = null!;
        private System.Windows.Forms.ComboBox cboCategory = null!;
        private System.Windows.Forms.Label lblPrice = null!;
        private System.Windows.Forms.TextBox txtPrice = null!;
        private System.Windows.Forms.Label lblQuantity = null!;
        private System.Windows.Forms.NumericUpDown numQuantity = null!;
        private System.Windows.Forms.Button btnAdd = null!;
        private System.Windows.Forms.Button btnUpdate = null!;
        private System.Windows.Forms.Button btnDelete = null!;
        private System.Windows.Forms.Button btnClear = null!;
        private System.Windows.Forms.Label lblListTitle = null!;
        private System.Windows.Forms.DataGridView dgvDevices = null!;
        private System.Windows.Forms.ErrorProvider errorProvider1 = null!;
        private System.Windows.Forms.StatusStrip statusStrip1 = null!;
        private System.Windows.Forms.ToolStripStatusLabel lblReady = null!;
        private System.Windows.Forms.ToolStripStatusLabel lblCount = null!;
    }
}
