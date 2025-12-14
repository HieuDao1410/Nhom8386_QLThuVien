namespace test_DB
{
    partial class formTheThuVien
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txt_MaThe = new System.Windows.Forms.TextBox();
            this.dtp_NgayBD = new System.Windows.Forms.DateTimePicker();
            this.dtp_NgayHH = new System.Windows.Forms.DateTimePicker();
            this.txt_GhiChu = new System.Windows.Forms.TextBox();
            this.btn_Luu = new System.Windows.Forms.Button();
            this.btn_Dong = new System.Windows.Forms.Button();
            this.lblMaThe = new System.Windows.Forms.Label(); // Đổi tên label1
            this.lblNgayBD = new System.Windows.Forms.Label(); // Đổi tên label2
            this.lblNgayHH = new System.Windows.Forms.Label(); // Đổi tên label3
            this.lblGhiChu = new System.Windows.Forms.Label(); // Đổi tên label4
            this.lblTitle = new System.Windows.Forms.Label(); // Thêm tiêu đề
            this.groupBox1 = new System.Windows.Forms.GroupBox(); // Thêm GroupBox

            // Bắt đầu cấu hình
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTitle.Location = new System.Drawing.Point(220, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(350, 38);
            this.lblTitle.TabIndex = 12;
            this.lblTitle.Text = "THÔNG TIN THẺ THƯ VIỆN";

            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel1);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(50, 90);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(650, 300);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chi tiết Thẻ thư viện";

            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2; // 2 cột: Label và Control
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.Controls.Add(this.lblMaThe, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblNgayBD, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblNgayHH, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblGhiChu, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.txt_MaThe, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.dtp_NgayBD, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.dtp_NgayHH, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.txt_GhiChu, 1, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 23);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(15);
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(644, 274);
            this.tableLayoutPanel1.TabIndex = 0;

            // 
            // lblMaThe (Mã thẻ)
            // 
            this.lblMaThe.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMaThe.AutoSize = true;
            this.lblMaThe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaThe.Margin = new System.Windows.Forms.Padding(4);
            this.lblMaThe.Size = new System.Drawing.Size(59, 20);
            this.lblMaThe.TabIndex = 6;
            this.lblMaThe.Text = "Mã thẻ:";

            // 
            // txt_MaThe
            // 
            this.txt_MaThe.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txt_MaThe.Margin = new System.Windows.Forms.Padding(4, 8, 40, 8);
            this.txt_MaThe.Size = new System.Drawing.Size(192, 22);
            this.txt_MaThe.TabIndex = 0;

            // 
            // lblNgayBD (Ngày bắt đầu)
            // 
            this.lblNgayBD.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNgayBD.AutoSize = true;
            this.lblNgayBD.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayBD.Margin = new System.Windows.Forms.Padding(4);
            this.lblNgayBD.Size = new System.Drawing.Size(107, 20);
            this.lblNgayBD.TabIndex = 7;
            this.lblNgayBD.Text = "Ngày bắt đầu:";

            // 
            // dtp_NgayBD
            // 
            this.dtp_NgayBD.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dtp_NgayBD.CustomFormat = "dd/MM/yyyy";
            this.dtp_NgayBD.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_NgayBD.Margin = new System.Windows.Forms.Padding(4, 8, 40, 8);
            this.dtp_NgayBD.Size = new System.Drawing.Size(200, 22);
            this.dtp_NgayBD.TabIndex = 1;

            // 
            // lblNgayHH (Ngày hết hạn)
            // 
            this.lblNgayHH.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNgayHH.AutoSize = true;
            this.lblNgayHH.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayHH.Margin = new System.Windows.Forms.Padding(4);
            this.lblNgayHH.Size = new System.Drawing.Size(103, 20);
            this.lblNgayHH.TabIndex = 9;
            this.lblNgayHH.Text = "Ngày hết hạn:";

            // 
            // dtp_NgayHH
            // 
            this.dtp_NgayHH.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dtp_NgayHH.CustomFormat = "dd/MM/yyyy";
            this.dtp_NgayHH.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_NgayHH.Location = new System.Drawing.Point(273, 228);
            this.dtp_NgayHH.Margin = new System.Windows.Forms.Padding(4, 8, 40, 8);
            this.dtp_NgayHH.Size = new System.Drawing.Size(200, 22);
            this.dtp_NgayHH.TabIndex = 2;

            // 
            // lblGhiChu (Ghi chú)
            // 
            this.lblGhiChu.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGhiChu.Margin = new System.Windows.Forms.Padding(4);
            this.lblGhiChu.Size = new System.Drawing.Size(64, 20);
            this.lblGhiChu.TabIndex = 11;
            this.lblGhiChu.Text = "Ghi chú:";

            // 
            // txt_GhiChu
            // 
            this.txt_GhiChu.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txt_GhiChu.Margin = new System.Windows.Forms.Padding(4, 8, 40, 8);
            this.txt_GhiChu.Size = new System.Drawing.Size(192, 22);
            this.txt_GhiChu.TabIndex = 3;

            // 
            // btn_Luu
            // 
            this.btn_Luu.BackColor = System.Drawing.Color.ForestGreen;
            this.btn_Luu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Luu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Luu.ForeColor = System.Drawing.Color.White;
            this.btn_Luu.Location = new System.Drawing.Point(400, 420);
            this.btn_Luu.Name = "btn_Luu";
            this.btn_Luu.Size = new System.Drawing.Size(140, 45);
            this.btn_Luu.TabIndex = 4;
            this.btn_Luu.Text = "💾 Lưu";
            this.btn_Luu.UseVisualStyleBackColor = false;
            this.btn_Luu.Click += new System.EventHandler(this.Btn_Luu_Click);

            // 
            // btn_Dong (Hủy/Đóng)
            // 
            this.btn_Dong.BackColor = System.Drawing.Color.Gray;
            this.btn_Dong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Dong.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Dong.ForeColor = System.Drawing.Color.White;
            this.btn_Dong.Location = new System.Drawing.Point(240, 420);
            this.btn_Dong.Name = "btn_Dong";
            this.btn_Dong.Size = new System.Drawing.Size(140, 45);
            this.btn_Dong.TabIndex = 5;
            this.btn_Dong.Text = "✖ Đóng";
            this.btn_Dong.UseVisualStyleBackColor = false;
            this.btn_Dong.Click += new System.EventHandler(this.Btn_Dong_Click);

            // 
            // formTheThuVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 520); // Cố định kích thước form

            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btn_Dong);
            this.Controls.Add(this.btn_Luu);

            this.Name = "formTheThuVien";
            this.Text = "Thông Tin Thẻ Thư Viện";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_MaThe;
        private System.Windows.Forms.DateTimePicker dtp_NgayBD;
        private System.Windows.Forms.DateTimePicker dtp_NgayHH;
        private System.Windows.Forms.TextBox txt_GhiChu;
        private System.Windows.Forms.Button btn_Luu;
        private System.Windows.Forms.Button btn_Dong;
        private System.Windows.Forms.Label lblMaThe;
        private System.Windows.Forms.Label lblNgayBD;
        private System.Windows.Forms.Label lblNgayHH;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}