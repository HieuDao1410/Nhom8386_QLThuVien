namespace CRUDNhanVien
{
    partial class GiaoDienChinh
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvDuLieu = new System.Windows.Forms.DataGridView();
            this.cboTenTable = new System.Windows.Forms.ComboBox();
            this.lblTenTable = new System.Windows.Forms.Label();
            this.btnThemNhanVien = new System.Windows.Forms.Button();
            this.btnXoaNhanVien = new System.Windows.Forms.Button();
            this.btnSuaNhanVien = new System.Windows.Forms.Button();
            this.btnThemTaiKhoan = new System.Windows.Forms.Button();
            this.btnXoaTaiKhoan = new System.Windows.Forms.Button();
            this.btnSuaTaiKhoan = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.groupBoxNhanVien = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanelNhanVien = new System.Windows.Forms.TableLayoutPanel();
            this.groupBoxTaiKhoan = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanelTaiKhoan = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDuLieu)).BeginInit();
            this.groupBoxNhanVien.SuspendLayout();
            this.tableLayoutPanelNhanVien.SuspendLayout();
            this.groupBoxTaiKhoan.SuspendLayout();
            this.tableLayoutPanelTaiKhoan.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvDuLieu
            // 
            this.dgvDuLieu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDuLieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDuLieu.Location = new System.Drawing.Point(61, 250);
            this.dgvDuLieu.Margin = new System.Windows.Forms.Padding(4);
            this.dgvDuLieu.Name = "dgvDuLieu";
            this.dgvDuLieu.RowHeadersWidth = 51;
            this.dgvDuLieu.Size = new System.Drawing.Size(1250, 420);
            this.dgvDuLieu.TabIndex = 0;
            // 
            // cboTenTable
            // 
            this.cboTenTable.FormattingEnabled = true;
            this.cboTenTable.Location = new System.Drawing.Point(1090, 97);
            this.cboTenTable.Margin = new System.Windows.Forms.Padding(4);
            this.cboTenTable.Name = "cboTenTable";
            this.cboTenTable.Size = new System.Drawing.Size(200, 24);
            this.cboTenTable.TabIndex = 1;
            this.cboTenTable.SelectedIndexChanged += new System.EventHandler(this.cboTenTable_SelectedIndexChanged);
            // 
            // lblTenTable
            // 
            this.lblTenTable.AutoSize = true;
            this.lblTenTable.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenTable.Location = new System.Drawing.Point(1000, 100);
            this.lblTenTable.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTenTable.Name = "lblTenTable";
            this.lblTenTable.Size = new System.Drawing.Size(77, 20);
            this.lblTenTable.TabIndex = 2;
            this.lblTenTable.Text = "Tên bảng:";
            // 
            // btnThemNhanVien
            // 
            this.btnThemNhanVien.BackColor = System.Drawing.Color.LightGreen;
            this.btnThemNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThemNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemNhanVien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemNhanVien.Location = new System.Drawing.Point(4, 4);
            this.btnThemNhanVien.Margin = new System.Windows.Forms.Padding(4);
            this.btnThemNhanVien.Name = "btnThemNhanVien";
            this.btnThemNhanVien.Size = new System.Drawing.Size(223, 41);
            this.btnThemNhanVien.TabIndex = 3;
            this.btnThemNhanVien.Text = "➕ Thêm NV";
            this.btnThemNhanVien.UseVisualStyleBackColor = false;
            this.btnThemNhanVien.Click += new System.EventHandler(this.btnThemNhanVien_Click);
            // 
            // btnXoaNhanVien
            // 
            this.btnXoaNhanVien.BackColor = System.Drawing.Color.LightCoral;
            this.btnXoaNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXoaNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaNhanVien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaNhanVien.Location = new System.Drawing.Point(235, 4);
            this.btnXoaNhanVien.Margin = new System.Windows.Forms.Padding(4);
            this.btnXoaNhanVien.Name = "btnXoaNhanVien";
            this.btnXoaNhanVien.Size = new System.Drawing.Size(223, 41);
            this.btnXoaNhanVien.TabIndex = 4;
            this.btnXoaNhanVien.Text = "🗑️ Xóa NV";
            this.btnXoaNhanVien.UseVisualStyleBackColor = false;
            this.btnXoaNhanVien.Click += new System.EventHandler(this.btnXoaNhanVien_Click);
            // 
            // btnSuaNhanVien
            // 
            this.btnSuaNhanVien.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnSuaNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSuaNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuaNhanVien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSuaNhanVien.Location = new System.Drawing.Point(466, 4);
            this.btnSuaNhanVien.Margin = new System.Windows.Forms.Padding(4);
            this.btnSuaNhanVien.Name = "btnSuaNhanVien";
            this.btnSuaNhanVien.Size = new System.Drawing.Size(224, 41);
            this.btnSuaNhanVien.TabIndex = 5;
            this.btnSuaNhanVien.Text = "📝 Sửa NV";
            this.btnSuaNhanVien.UseVisualStyleBackColor = false;
            this.btnSuaNhanVien.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThemTaiKhoan
            // 
            this.btnThemTaiKhoan.BackColor = System.Drawing.Color.LightGreen;
            this.btnThemTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThemTaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemTaiKhoan.Location = new System.Drawing.Point(4, 4);
            this.btnThemTaiKhoan.Margin = new System.Windows.Forms.Padding(4);
            this.btnThemTaiKhoan.Name = "btnThemTaiKhoan";
            this.btnThemTaiKhoan.Size = new System.Drawing.Size(223, 41);
            this.btnThemTaiKhoan.TabIndex = 6;
            this.btnThemTaiKhoan.Text = "➕ Thêm TK";
            this.btnThemTaiKhoan.UseVisualStyleBackColor = true;
            this.btnThemTaiKhoan.Click += new System.EventHandler(this.btnThemTaiKhoan_Click);
            // 
            // btnXoaTaiKhoan
            // 
            this.btnXoaTaiKhoan.BackColor = System.Drawing.Color.LightCoral;
            this.btnXoaTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXoaTaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaTaiKhoan.Location = new System.Drawing.Point(235, 4);
            this.btnXoaTaiKhoan.Margin = new System.Windows.Forms.Padding(4);
            this.btnXoaTaiKhoan.Name = "btnXoaTaiKhoan";
            this.btnXoaTaiKhoan.Size = new System.Drawing.Size(223, 41);
            this.btnXoaTaiKhoan.TabIndex = 7;
            this.btnXoaTaiKhoan.Text = "🗑️ Xóa TK";
            this.btnXoaTaiKhoan.UseVisualStyleBackColor = true;
            this.btnXoaTaiKhoan.Click += new System.EventHandler(this.btnXoaTaiKhoan_Click);
            // 
            // btnSuaTaiKhoan
            // 
            this.btnSuaTaiKhoan.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnSuaTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSuaTaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuaTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSuaTaiKhoan.Location = new System.Drawing.Point(466, 4);
            this.btnSuaTaiKhoan.Margin = new System.Windows.Forms.Padding(4);
            this.btnSuaTaiKhoan.Name = "btnSuaTaiKhoan";
            this.btnSuaTaiKhoan.Size = new System.Drawing.Size(224, 41);
            this.btnSuaTaiKhoan.TabIndex = 8;
            this.btnSuaTaiKhoan.Text = "📝 Sửa TK";
            this.btnSuaTaiKhoan.UseVisualStyleBackColor = true;
            this.btnSuaTaiKhoan.Click += new System.EventHandler(this.btnSuaTaiKhoan_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblTitle.Location = new System.Drawing.Point(60, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(463, 41);
            this.lblTitle.TabIndex = 9;
            this.lblTitle.Text = "HỆ THỐNG QUẢN LÝ THƯ VIỆN";
            // 
            // groupBoxNhanVien
            // 
            this.groupBoxNhanVien.Controls.Add(this.tableLayoutPanelNhanVien);
            this.groupBoxNhanVien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxNhanVien.Location = new System.Drawing.Point(61, 75);
            this.groupBoxNhanVien.Name = "groupBoxNhanVien";
            this.groupBoxNhanVien.Size = new System.Drawing.Size(700, 75);
            this.groupBoxNhanVien.TabIndex = 10;
            this.groupBoxNhanVien.TabStop = false;
            this.groupBoxNhanVien.Text = "Quản lý Nhân viên";
            // 
            // tableLayoutPanelNhanVien
            // 
            this.tableLayoutPanelNhanVien.ColumnCount = 3;
            this.tableLayoutPanelNhanVien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanelNhanVien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanelNhanVien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanelNhanVien.Controls.Add(this.btnThemNhanVien, 0, 0);
            this.tableLayoutPanelNhanVien.Controls.Add(this.btnXoaNhanVien, 1, 0);
            this.tableLayoutPanelNhanVien.Controls.Add(this.btnSuaNhanVien, 2, 0);
            this.tableLayoutPanelNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelNhanVien.Location = new System.Drawing.Point(3, 23);
            this.tableLayoutPanelNhanVien.Name = "tableLayoutPanelNhanVien";
            this.tableLayoutPanelNhanVien.RowCount = 1;
            this.tableLayoutPanelNhanVien.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelNhanVien.Size = new System.Drawing.Size(694, 49);
            this.tableLayoutPanelNhanVien.TabIndex = 0;
            // 
            // groupBoxTaiKhoan
            // 
            this.groupBoxTaiKhoan.Controls.Add(this.tableLayoutPanelTaiKhoan);
            this.groupBoxTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxTaiKhoan.Location = new System.Drawing.Point(61, 155);
            this.groupBoxTaiKhoan.Name = "groupBoxTaiKhoan";
            this.groupBoxTaiKhoan.Size = new System.Drawing.Size(700, 75);
            this.groupBoxTaiKhoan.TabIndex = 11;
            this.groupBoxTaiKhoan.TabStop = false;
            this.groupBoxTaiKhoan.Text = "Quản lý Tài khoản";
            // 
            // tableLayoutPanelTaiKhoan
            // 
            this.tableLayoutPanelTaiKhoan.ColumnCount = 3;
            this.tableLayoutPanelTaiKhoan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanelTaiKhoan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanelTaiKhoan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanelTaiKhoan.Controls.Add(this.btnThemTaiKhoan, 0, 0);
            this.tableLayoutPanelTaiKhoan.Controls.Add(this.btnXoaTaiKhoan, 1, 0);
            this.tableLayoutPanelTaiKhoan.Controls.Add(this.btnSuaTaiKhoan, 2, 0);
            this.tableLayoutPanelTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelTaiKhoan.Location = new System.Drawing.Point(3, 23);
            this.tableLayoutPanelTaiKhoan.Name = "tableLayoutPanelTaiKhoan";
            this.tableLayoutPanelTaiKhoan.RowCount = 1;
            this.tableLayoutPanelTaiKhoan.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelTaiKhoan.Size = new System.Drawing.Size(694, 49);
            this.tableLayoutPanelTaiKhoan.TabIndex = 0;
            // 
            // GiaoDienChinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1360, 720);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.groupBoxNhanVien);
            this.Controls.Add(this.groupBoxTaiKhoan);
            this.Controls.Add(this.lblTenTable);
            this.Controls.Add(this.cboTenTable);
            this.Controls.Add(this.dgvDuLieu);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "GiaoDienChinh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giao Diện Chính - Quản Lý Thư Viện";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GiaoDienChinh_FormClosing);
            this.Load += new System.EventHandler(this.GiaoDienChinh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDuLieu)).EndInit();
            this.groupBoxNhanVien.ResumeLayout(false);
            this.tableLayoutPanelNhanVien.ResumeLayout(false);
            this.groupBoxTaiKhoan.ResumeLayout(false);
            this.tableLayoutPanelTaiKhoan.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        // Khai báo lại các control
        private System.Windows.Forms.DataGridView dgvDuLieu;
        private System.Windows.Forms.ComboBox cboTenTable;
        private System.Windows.Forms.Label lblTenTable;
        private System.Windows.Forms.Button btnThemNhanVien;
        private System.Windows.Forms.Button btnXoaNhanVien;
        private System.Windows.Forms.Button btnSuaNhanVien;
        private System.Windows.Forms.Button btnThemTaiKhoan;
        private System.Windows.Forms.Button btnXoaTaiKhoan;
        private System.Windows.Forms.Button btnSuaTaiKhoan;
        private System.Windows.Forms.Label lblTitle; // Thêm mới
        private System.Windows.Forms.GroupBox groupBoxNhanVien; // Thêm mới
        private System.Windows.Forms.GroupBox groupBoxTaiKhoan; // Thêm mới
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelNhanVien; // Thêm mới
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelTaiKhoan; // Thêm mới
    }
}