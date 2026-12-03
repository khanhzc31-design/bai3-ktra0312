namespace Bai3_HeThongMDI.Forms
{
    partial class frmInventoryManager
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
            menuStrip1 = new MenuStrip();
            mnuSystem = new ToolStripMenuItem();
            mnuOpenFile = new ToolStripMenuItem();
            mnuSaveReport = new ToolStripMenuItem();
            mnuSep1 = new ToolStripSeparator();
            mnuExit = new ToolStripMenuItem();
            mnuTools = new ToolStripMenuItem();
            mnuImportCsv = new ToolStripMenuItem();
            mnuExportCsv = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            tsbImport = new ToolStripButton();
            tsbExport = new ToolStripButton();
            tss1 = new ToolStripSeparator();
            tsbExit = new ToolStripButton();
            statusStrip1 = new StatusStrip();
            lblTotalQty = new ToolStripStatusLabel();
            lblTotalValue = new ToolStripStatusLabel();
            lblClock = new ToolStripStatusLabel();
            grpInput = new GroupBox();
            lblId = new Label();
            txtId = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            picProductImage = new PictureBox();
            btnChooseImage = new Button();
            dgvInventory = new DataGridView();
            errorProvider1 = new ErrorProvider(components);
            clockTimer = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuSystem, mnuTools });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1004, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuSystem
            // 
            mnuSystem.DropDownItems.AddRange(new ToolStripItem[] { mnuOpenFile, mnuSaveReport, mnuSep1, mnuExit });
            mnuSystem.Name = "mnuSystem";
            mnuSystem.Size = new Size(70, 24);
            mnuSystem.Text = "System";
            // 
            // mnuOpenFile
            // 
            mnuOpenFile.Name = "mnuOpenFile";
            mnuOpenFile.Size = new Size(259, 26);
            mnuOpenFile.Text = "Open File (Import CSV)";
            mnuOpenFile.Click += MnuImportCsv_Click;
            // 
            // mnuSaveReport
            // 
            mnuSaveReport.Name = "mnuSaveReport";
            mnuSaveReport.Size = new Size(259, 26);
            mnuSaveReport.Text = "Save Report (Export CSV)";
            mnuSaveReport.Click += MnuExportCsv_Click;
            // 
            // mnuSep1
            // 
            mnuSep1.Name = "mnuSep1";
            mnuSep1.Size = new Size(256, 6);
            // 
            // mnuExit
            // 
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new Size(259, 26);
            mnuExit.Text = "Exit";
            mnuExit.Click += MnuExit_Click;
            // 
            // mnuTools
            // 
            mnuTools.DropDownItems.AddRange(new ToolStripItem[] { mnuImportCsv, mnuExportCsv });
            mnuTools.Name = "mnuTools";
            mnuTools.Size = new Size(58, 24);
            mnuTools.Text = "Tools";
            // 
            // mnuImportCsv
            // 
            mnuImportCsv.Name = "mnuImportCsv";
            mnuImportCsv.Size = new Size(167, 26);
            mnuImportCsv.Text = "Import CSV";
            mnuImportCsv.Click += MnuImportCsv_Click;
            // 
            // mnuExportCsv
            // 
            mnuExportCsv.Name = "mnuExportCsv";
            mnuExportCsv.Size = new Size(167, 26);
            mnuExportCsv.Text = "Export CSV";
            mnuExportCsv.Click += MnuExportCsv_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbImport, tsbExport, tss1, tsbExit });
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1004, 27);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbImport
            // 
            tsbImport.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbImport.Name = "tsbImport";
            tsbImport.Size = new Size(88, 24);
            tsbImport.Text = "Import CSV";
            tsbImport.Click += MnuImportCsv_Click;
            // 
            // tsbExport
            // 
            tsbExport.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbExport.Name = "tsbExport";
            tsbExport.Size = new Size(86, 24);
            tsbExport.Text = "Export CSV";
            tsbExport.Click += MnuExportCsv_Click;
            // 
            // tss1
            // 
            tss1.Name = "tss1";
            tss1.Size = new Size(6, 27);
            // 
            // tsbExit
            // 
            tsbExit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbExit.Name = "tsbExit";
            tsbExit.Size = new Size(51, 24);
            tsbExit.Text = "Thoát";
            tsbExit.Click += MnuExit_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTotalQty, lblTotalValue, lblClock });
            statusStrip1.Location = new Point(0, 581);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1004, 30);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblTotalQty
            // 
            lblTotalQty.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblTotalQty.Name = "lblTotalQty";
            lblTotalQty.Size = new Size(124, 24);
            lblTotalQty.Text = "Tổng số lượng: 0";
            // 
            // lblTotalValue
            // 
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(722, 24);
            lblTotalValue.Spring = true;
            lblTotalValue.Text = "Tổng giá trị kho: 0 VNĐ";
            lblTotalValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblClock
            // 
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(143, 24);
            lblClock.Text = "00/00/0000 00:00:00";
            // 
            // grpInput
            // 
            grpInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpInput.Controls.Add(lblId);
            grpInput.Controls.Add(txtId);
            grpInput.Controls.Add(lblName);
            grpInput.Controls.Add(txtName);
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
            grpInput.Controls.Add(picProductImage);
            grpInput.Controls.Add(btnChooseImage);
            grpInput.Location = new Point(15, 60);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(974, 185);
            grpInput.TabIndex = 3;
            grpInput.TabStop = false;
            grpInput.Text = "Thông tin sản phẩm trong kho";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(15, 30);
            lblId.Name = "lblId";
            lblId.Size = new Size(57, 21);
            lblId.TabIndex = 0;
            lblId.Text = "Mã SP:";
            // 
            // txtId
            // 
            txtId.BackColor = SystemColors.Control;
            txtId.Location = new Point(100, 27);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(150, 29);
            txtId.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(280, 30);
            lblName.Name = "lblName";
            lblName.Size = new Size(58, 21);
            lblName.TabIndex = 2;
            lblName.Text = "Tên SP:";
            // 
            // txtName
            // 
            txtName.Location = new Point(350, 27);
            txtName.Name = "txtName";
            txtName.Size = new Size(320, 29);
            txtName.TabIndex = 3;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(15, 68);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(84, 21);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Danh mục:";
            // 
            // cboCategory
            // 
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FormattingEnabled = true;
            cboCategory.Items.AddRange(new object[] { "Điện tử", "Gia dụng", "Thực phẩm", "Văn phòng phẩm" });
            cboCategory.Location = new Point(100, 65);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(150, 29);
            cboCategory.TabIndex = 5;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(280, 68);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(68, 21);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "Đơn giá:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(350, 65);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(140, 29);
            txtPrice.TabIndex = 7;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(510, 68);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(76, 21);
            lblQuantity.TabIndex = 8;
            lblQuantity.Text = "Số lượng:";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(592, 65);
            numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(90, 29);
            numQuantity.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(100, 120);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(95, 32);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(205, 120);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(95, 32);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += BtnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(310, 120);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(95, 32);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(415, 120);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(95, 32);
            btnClear.TabIndex = 13;
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;
            // 
            // picProductImage
            // 
            picProductImage.BorderStyle = BorderStyle.FixedSingle;
            picProductImage.Location = new Point(720, 22);
            picProductImage.Name = "picProductImage";
            picProductImage.Size = new Size(125, 125);
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            picProductImage.TabIndex = 14;
            picProductImage.TabStop = false;
            // 
            // btnChooseImage
            // 
            btnChooseImage.Location = new Point(855, 65);
            btnChooseImage.Name = "btnChooseImage";
            btnChooseImage.Size = new Size(100, 32);
            btnChooseImage.TabIndex = 15;
            btnChooseImage.Text = "Chọn ảnh...";
            btnChooseImage.UseVisualStyleBackColor = true;
            btnChooseImage.Click += BtnChooseImage_Click;
            // 
            // dgvInventory
            // 
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.BackgroundColor = Color.White;
            dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventory.Location = new Point(15, 255);
            dgvInventory.MultiSelect = false;
            dgvInventory.Name = "dgvInventory";
            dgvInventory.ReadOnly = true;
            dgvInventory.RowHeadersWidth = 51;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.Size = new Size(974, 320);
            dgvInventory.TabIndex = 4;
            dgvInventory.CellClick += DgvInventory_CellClick;
            // 
            // errorProvider1
            // 
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.ContainerControl = this;
            // 
            // clockTimer
            // 
            clockTimer.Interval = 1000;
            clockTimer.Tick += ClockTimer_Tick;
            // 
            // frmInventoryManager
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1004, 611);
            Controls.Add(dgvInventory);
            Controls.Add(grpInput);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 9.5F);
            MainMenuStrip = menuStrip1;
            Name = "frmInventoryManager";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý kho & Xuất báo cáo tổng hợp";
            FormClosing += FrmInventoryManager_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1 = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuSystem = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuOpenFile = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuSaveReport = null!;
        private System.Windows.Forms.ToolStripSeparator mnuSep1 = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuExit = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuTools = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuImportCsv = null!;
        private System.Windows.Forms.ToolStripMenuItem mnuExportCsv = null!;
        private System.Windows.Forms.ToolStrip toolStrip1 = null!;
        private System.Windows.Forms.ToolStripButton tsbImport = null!;
        private System.Windows.Forms.ToolStripButton tsbExport = null!;
        private System.Windows.Forms.ToolStripSeparator tss1 = null!;
        private System.Windows.Forms.ToolStripButton tsbExit = null!;
        private System.Windows.Forms.StatusStrip statusStrip1 = null!;
        private System.Windows.Forms.ToolStripStatusLabel lblTotalQty = null!;
        private System.Windows.Forms.ToolStripStatusLabel lblTotalValue = null!;
        private System.Windows.Forms.ToolStripStatusLabel lblClock = null!;
        private System.Windows.Forms.GroupBox grpInput = null!;
        private System.Windows.Forms.Label lblId = null!;
        private System.Windows.Forms.TextBox txtId = null!;
        private System.Windows.Forms.Label lblName = null!;
        private System.Windows.Forms.TextBox txtName = null!;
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
        private System.Windows.Forms.PictureBox picProductImage = null!;
        private System.Windows.Forms.Button btnChooseImage = null!;
        private System.Windows.Forms.DataGridView dgvInventory = null!;
        private System.Windows.Forms.ErrorProvider errorProvider1 = null!;
        private System.Windows.Forms.Timer clockTimer = null!;
    }
}
