using System;
using System.Data;
using System.Windows.Forms;

namespace test_DB
{
    public partial class QLDocGia : Form
    {
        XuLy dt = new XuLy();
        private string currentTable = "DocGia";

        public QLDocGia()
        {
            InitializeComponent();
            this.Load += Form1_Load;

            // Gán sự kiện click cho các nút
            this.btn_Them.Click += btn_Them_Click;
            this.btn_Xoa.Click += btn_Xoa_Click;
            this.btn_Sua.Click += btn_Sua_Click;
            this.cbo_ChonBang.SelectedIndexChanged += Cbo_ChonBang_SelectedIndexChanged;
        }

        void btn_Sua_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;
            DataGridViewRow row = dataGridView1.SelectedRows[0];

            if (currentTable == "DocGia")
            {
                
                string ma = row.Cells["MaDocGia"].Value.ToString();
                string ten = row.Cells["TenDG"].Value.ToString();
                string gt = row.Cells["GioiTinh"].Value.ToString();
                string dc = row.Cells["DiaChi"].Value.ToString();
                string mathe = row.Cells["MaTheTV"].Value.ToString();

                formDocGia f = new formDocGia(ma, ten, gt, dc, mathe);
                if (f.ShowDialog() == DialogResult.OK) LoadDataInForm("DocGia");
            }
            else if (currentTable == "TheThuVien") // Thêm đoạn này
            {
                string ma = row.Cells["MaTheTV"].Value.ToString();
                string bd = row.Cells["NgayBD"].Value.ToString();
                string hh = row.Cells["NgayHH"].Value.ToString();
                string gc = row.Cells["GhiChu"].Value.ToString();

                formTheThuVien f = new formTheThuVien(ma, bd, hh, gc);
                if (f.ShowDialog() == DialogResult.OK) LoadDataInForm("TheThuVien");
            }
        }

        void Form1_Load(object sender, EventArgs e)
        {
            cbo_ChonBang.Items.Add("DocGia");
            cbo_ChonBang.Items.Add("TheThuVien");
            cbo_ChonBang.SelectedItem = "DocGia";

            LoadDataInForm("DocGia");

            // Cấu hình Grid
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
        }

        // --- XỬ LÝ NÚT THÊM ---
        void btn_Them_Click(object sender, EventArgs e)
        {
            if (currentTable == "DocGia")
            {
                formDocGia f = new formDocGia();
                if (f.ShowDialog() == DialogResult.OK) LoadDataInForm("DocGia");
            }
            else if (currentTable == "TheThuVien") // Thêm đoạn này
            {
                formTheThuVien f = new formTheThuVien();
                if (f.ShowDialog() == DialogResult.OK) LoadDataInForm("TheThuVien");
            }
        }

        // --- XỬ LÝ NÚT XÓA ---
        void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string ma = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                bool kq = false;

                if (currentTable == "DocGia")
                    kq = dt.XoaDocGia(ma);
                else if (currentTable == "TheThuVien")
                    kq = dt.XoaTheTV(ma);

                if (kq)
                {
                    MessageBox.Show("Đã xóa!");
                    LoadDataInForm(currentTable);
                }
            }
        }

        private void Cbo_ChonBang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbo_ChonBang.SelectedItem != null)
            {
                string selectedTable = cbo_ChonBang.SelectedItem.ToString();
                LoadDataInForm(selectedTable);
            }
        }

        private void LoadDataInForm(string tenBang)
        {
            DataTable ketqua = dt.LoadData(tenBang);
            dataGridView1.DataSource = ketqua;
            currentTable = tenBang;
        }
    }
}