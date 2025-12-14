using System.Windows.Forms;

namespace BaiNhom
{
    partial class QL_DocGia
    {
        private System.ComponentModel.IContainer components = null;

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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnLichSu = new System.Windows.Forms.Button();
            this.btnInfo = new System.Windows.Forms.Button();
            this.btnMuonTra = new System.Windows.Forms.Button();
            this.btnTrangChu = new System.Windows.Forms.Button();
            this.panelContentMain = new System.Windows.Forms.Panel();
            this.dta_ThongTinSach = new System.Windows.Forms.DataGridView();
            this.btnDatSach = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btn_SapXep = new System.Windows.Forms.Button();
            this.btn_Find = new System.Windows.Forms.Button();
            this.txt_TìmKiem = new System.Windows.Forms.TextBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.cbo_NXB = new System.Windows.Forms.ComboBox();
            this.lblNXB = new System.Windows.Forms.Label();
            this.cbo_TacGia = new System.Windows.Forms.ComboBox();
            this.lblTacGia = new System.Windows.Forms.Label();
            this.cbo_Loai = new System.Windows.Forms.ComboBox();
            this.lblLoai = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelSidebar.SuspendLayout();
            this.panelContentMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dta_ThongTinSach)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1377, 60);
            this.panelHeader.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblTitle.Size = new System.Drawing.Size(1377, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📚 THƯ VIỆN SỐ - CỔNG DÀNH CHO ĐỘC GIẢ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(78)))), ((int)(((byte)(131)))));
            this.panelSidebar.Controls.Add(this.btnLichSu);
            this.panelSidebar.Controls.Add(this.btnInfo);
            this.panelSidebar.Controls.Add(this.btnMuonTra);
            this.panelSidebar.Controls.Add(this.btnTrangChu);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 60);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Padding = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.panelSidebar.Size = new System.Drawing.Size(304, 690);
            this.panelSidebar.TabIndex = 1;
            // 
            // btnLichSu
            // 
            this.btnLichSu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(78)))), ((int)(((byte)(131)))));
            this.btnLichSu.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLichSu.FlatAppearance.BorderSize = 0;
            this.btnLichSu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLichSu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLichSu.ForeColor = System.Drawing.Color.White;
            this.btnLichSu.Location = new System.Drawing.Point(0, 200);
            this.btnLichSu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.btnLichSu.Name = "btnLichSu";
            this.btnLichSu.Size = new System.Drawing.Size(304, 60);
            this.btnLichSu.TabIndex = 4;
            this.btnLichSu.Text = "  ⏱️ LỊCH SỬ ĐẶT SÁCH";
            this.btnLichSu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLichSu.UseVisualStyleBackColor = false;
            this.btnLichSu.Click += new System.EventHandler(this.btnLichSu_Click_1);
            // 
            // btnInfo
            // 
            this.btnInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(78)))), ((int)(((byte)(131)))));
            this.btnInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnInfo.FlatAppearance.BorderSize = 0;
            this.btnInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInfo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInfo.ForeColor = System.Drawing.Color.White;
            this.btnInfo.Location = new System.Drawing.Point(0, 140);
            this.btnInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.btnInfo.Name = "btnInfo";
            this.btnInfo.Size = new System.Drawing.Size(304, 60);
            this.btnInfo.TabIndex = 0;
            this.btnInfo.Text = "  👤 THÔNG TIN CÁ NHÂN";
            this.btnInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInfo.UseVisualStyleBackColor = false;
            this.btnInfo.Click += new System.EventHandler(this.btnInfo_Click);
            // 
            // btnMuonTra
            // 
            this.btnMuonTra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(78)))), ((int)(((byte)(131)))));
            this.btnMuonTra.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMuonTra.FlatAppearance.BorderSize = 0;
            this.btnMuonTra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMuonTra.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMuonTra.ForeColor = System.Drawing.Color.White;
            this.btnMuonTra.Location = new System.Drawing.Point(0, 80);
            this.btnMuonTra.Margin = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.btnMuonTra.Name = "btnMuonTra";
            this.btnMuonTra.Size = new System.Drawing.Size(304, 60);
            this.btnMuonTra.TabIndex = 1;
            this.btnMuonTra.Text = "  🔖 SÁCH ĐANG MƯỢN";
            this.btnMuonTra.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMuonTra.UseVisualStyleBackColor = false;
            this.btnMuonTra.Click += new System.EventHandler(this.btnMuonTra_Click);
            // 
            // btnTrangChu
            // 
            this.btnTrangChu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(78)))), ((int)(((byte)(131)))));
            this.btnTrangChu.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTrangChu.FlatAppearance.BorderSize = 0;
            this.btnTrangChu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrangChu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrangChu.ForeColor = System.Drawing.Color.White;
            this.btnTrangChu.Location = new System.Drawing.Point(0, 20);
            this.btnTrangChu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.btnTrangChu.Name = "btnTrangChu";
            this.btnTrangChu.Size = new System.Drawing.Size(304, 60);
            this.btnTrangChu.TabIndex = 3;
            this.btnTrangChu.Text = "  🏠 TRANG CHỦ";
            this.btnTrangChu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTrangChu.UseVisualStyleBackColor = false;
            this.btnTrangChu.Click += new System.EventHandler(this.btnTrangChu_Click);
            // 
            // panelContentMain
            // 
            this.panelContentMain.BackColor = System.Drawing.Color.White;
            this.panelContentMain.Controls.Add(this.dta_ThongTinSach);
            this.panelContentMain.Controls.Add(this.btn_SapXep);
            this.panelContentMain.Controls.Add(this.btn_Find);
            this.panelContentMain.Controls.Add(this.txt_TìmKiem);
            this.panelContentMain.Controls.Add(this.lblTimKiem);
            this.panelContentMain.Controls.Add(this.cbo_NXB);
            this.panelContentMain.Controls.Add(this.lblNXB);
            this.panelContentMain.Controls.Add(this.cbo_TacGia);
            this.panelContentMain.Controls.Add(this.lblTacGia);
            this.panelContentMain.Controls.Add(this.cbo_Loai);
            this.panelContentMain.Controls.Add(this.lblLoai);
            this.panelContentMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContentMain.Location = new System.Drawing.Point(304, 60);
            this.panelContentMain.Name = "panelContentMain";
            this.panelContentMain.Size = new System.Drawing.Size(1073, 690);
            this.panelContentMain.TabIndex = 3;
            // 
            // dta_ThongTinSach
            // 
            this.dta_ThongTinSach.AllowUserToAddRows = false;
            this.dta_ThongTinSach.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.dta_ThongTinSach.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dta_ThongTinSach.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(78)))), ((int)(((byte)(131)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dta_ThongTinSach.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dta_ThongTinSach.ColumnHeadersHeight = 35;
            this.dta_ThongTinSach.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.btnDatSach});
            this.dta_ThongTinSach.EnableHeadersVisualStyles = false;
            this.dta_ThongTinSach.Location = new System.Drawing.Point(20, 130);
            this.dta_ThongTinSach.Name = "dta_ThongTinSach";
            this.dta_ThongTinSach.ReadOnly = true;
            this.dta_ThongTinSach.RowHeadersWidth = 51;
            this.dta_ThongTinSach.RowTemplate.Height = 32;
            this.dta_ThongTinSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dta_ThongTinSach.Size = new System.Drawing.Size(1034, 540);
            this.dta_ThongTinSach.TabIndex = 15;
            this.dta_ThongTinSach.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dta_ThongTinSach_CellContentClick);
            this.dta_ThongTinSach.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dta_ThongTinSach_CellDoubleClick);
            this.dta_ThongTinSach.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dta_ThongTinSach_CellFormatting);
            // 
            // btnDatSach
            // 
            this.btnDatSach.HeaderText = "Hành Động";
            this.btnDatSach.MinimumWidth = 6;
            this.btnDatSach.Name = "btnDatSach";
            this.btnDatSach.ReadOnly = true;
            this.btnDatSach.Text = "Đặt sách";
            this.btnDatSach.UseColumnTextForButtonValue = true;
            this.btnDatSach.Width = 120;
            // 
            // btn_SapXep
            // 
            this.btn_SapXep.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(78)))), ((int)(((byte)(131)))));
            this.btn_SapXep.FlatAppearance.BorderSize = 0;
            this.btn_SapXep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SapXep.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SapXep.ForeColor = System.Drawing.Color.White;
            this.btn_SapXep.Location = new System.Drawing.Point(939, 74);
            this.btn_SapXep.Name = "btn_SapXep";
            this.btn_SapXep.Size = new System.Drawing.Size(115, 34);
            this.btn_SapXep.TabIndex = 16;
            this.btn_SapXep.Text = "A-Z ⬇️";
            this.btn_SapXep.UseVisualStyleBackColor = false;
            // 
            // btn_Find
            // 
            this.btn_Find.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btn_Find.FlatAppearance.BorderSize = 0;
            this.btn_Find.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Find.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Find.ForeColor = System.Drawing.Color.White;
            this.btn_Find.Location = new System.Drawing.Point(600, 25);
            this.btn_Find.Name = "btn_Find";
            this.btn_Find.Size = new System.Drawing.Size(110, 34);
            this.btn_Find.TabIndex = 17;
            this.btn_Find.Text = "🔎 Tìm";
            this.btn_Find.UseVisualStyleBackColor = false;
            this.btn_Find.Click += new System.EventHandler(this.btn_Find_Click);
            // 
            // txt_TìmKiem
            // 
            this.txt_TìmKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_TìmKiem.Location = new System.Drawing.Point(117, 27);
            this.txt_TìmKiem.Name = "txt_TìmKiem";
            this.txt_TìmKiem.Size = new System.Drawing.Size(477, 30);
            this.txt_TìmKiem.TabIndex = 18;
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimKiem.Location = new System.Drawing.Point(20, 30);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(91, 23);
            this.lblTimKiem.TabIndex = 19;
            this.lblTimKiem.Text = "Tìm kiếm:";
            // 
            // cbo_NXB
            // 
            this.cbo_NXB.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbo_NXB.Location = new System.Drawing.Point(718, 77);
            this.cbo_NXB.Name = "cbo_NXB";
            this.cbo_NXB.Size = new System.Drawing.Size(190, 31);
            this.cbo_NXB.TabIndex = 20;
            this.cbo_NXB.TextChanged += new System.EventHandler(this.cbo_NXB_TextChanged);
            // 
            // lblNXB
            // 
            this.lblNXB.AutoSize = true;
            this.lblNXB.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNXB.Location = new System.Drawing.Point(580, 80);
            this.lblNXB.Name = "lblNXB";
            this.lblNXB.Size = new System.Drawing.Size(122, 23);
            this.lblNXB.TabIndex = 21;
            this.lblNXB.Text = "Nhà xuất bản:";
            // 
            // cbo_TacGia
            // 
            this.cbo_TacGia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbo_TacGia.Location = new System.Drawing.Point(375, 77);
            this.cbo_TacGia.Name = "cbo_TacGia";
            this.cbo_TacGia.Size = new System.Drawing.Size(180, 31);
            this.cbo_TacGia.TabIndex = 22;
            this.cbo_TacGia.TextChanged += new System.EventHandler(this.cbo_TacGia_TextChanged);
            // 
            // lblTacGia
            // 
            this.lblTacGia.AutoSize = true;
            this.lblTacGia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTacGia.Location = new System.Drawing.Point(300, 80);
            this.lblTacGia.Name = "lblTacGia";
            this.lblTacGia.Size = new System.Drawing.Size(71, 23);
            this.lblTacGia.TabIndex = 23;
            this.lblTacGia.Text = "Tác giả:";
            // 
            // cbo_Loai
            // 
            this.cbo_Loai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_Loai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbo_Loai.Location = new System.Drawing.Point(100, 77);
            this.cbo_Loai.Name = "cbo_Loai";
            this.cbo_Loai.Size = new System.Drawing.Size(180, 31);
            this.cbo_Loai.TabIndex = 24;
            // 
            // lblLoai
            // 
            this.lblLoai.AutoSize = true;
            this.lblLoai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoai.Location = new System.Drawing.Point(20, 80);
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.Size = new System.Drawing.Size(78, 23);
            this.lblLoai.TabIndex = 25;
            this.lblLoai.Text = "Thể loại:";
            // 
            // QL_DocGia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1377, 750);
            this.Controls.Add(this.panelContentMain);
            this.Controls.Add(this.panelSidebar);
            this.Controls.Add(this.panelHeader);
            this.Name = "QL_DocGia";
            this.Text = "Hệ thống Quản lý Thư viện";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.QL_DocGia_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelSidebar.ResumeLayout(false);
            this.panelContentMain.ResumeLayout(false);
            this.panelContentMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dta_ThongTinSach)).EndInit();
            this.ResumeLayout(false);

        }

        // Khai báo biến thành viên mới
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelSidebar;

        // Buttons Sidebar
        private System.Windows.Forms.Button btnTrangChu; // ĐẢO VỊ TRÍ KHAI BÁO BIẾN
        private System.Windows.Forms.Button btnMuonTra;
        private System.Windows.Forms.Button btnInfo;

        // Controls Tra cứu
        private System.Windows.Forms.Panel panelContentMain;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.ComboBox cbo_Loai;
        private System.Windows.Forms.Label lblTacGia;
        private System.Windows.Forms.ComboBox cbo_TacGia;
        private System.Windows.Forms.Label lblNXB;
        private System.Windows.Forms.ComboBox cbo_NXB;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txt_TìmKiem;
        private System.Windows.Forms.Button btn_Find;
        private System.Windows.Forms.Button btn_SapXep;
        private System.Windows.Forms.DataGridView dta_ThongTinSach;
        private DataGridViewButtonColumn btnDatSach;

        #endregion

        private Button btnLichSu;
    }
}