using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace CRUDNhanVien
{
    public partial class GiaoDienChinh : Form
    {
        SqlConnection conn;
        // Dictionary để ánh xạ tên hiển thị trong ComboBox sang tên bảng trong SQL
        private Dictionary<string, string> tableMapping = new Dictionary<string, string>();
        public GiaoDienChinh()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;");
        }
        //Load form chính
        private void GiaoDienChinh_Load(object sender, EventArgs e)
        {
            load_cboTenTable();
            if (cboTenTable.Items.Count > 0)
            {
                cboTenTable.SelectedIndex = 0;
            }
        }

        private void load_Grid(string tenBangSQL)
        {
            try
            {
                string sql = "SELECT * FROM " + tenBangSQL;
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();

                conn.Open();
                da.Fill(dt);
                conn.Close();

                dgvDuLieu.DataSource = dt;
            }
            catch (SqlException ex)
            {
                // Thông báo lỗi nếu user_trung không có quyền truy cập bảng
                MessageBox.Show("Lỗi truy vấn dữ liệu từ bảng " + tenBangSQL + ":\n" + ex.Message,
                                "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Đảm bảo kết nối đóng nếu có lỗi
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //Load ComboBox tên bảng
        private void load_cboTenTable()
        {
            // Thiết lập ánh xạ: Tên hiển thị -> Tên bảng SQL
            tableMapping.Add("Nhân viên", "NhanVien"); // Quyền CRUD
            tableMapping.Add("Phiếu mượn", "PhieuMuon"); // Quyền SELECT
            tableMapping.Add("Phiếu nhập", "PhieuNhap"); // Quyền SELECT
            tableMapping.Add("Quyền", "Quyen"); // Quyền SELECT
            tableMapping.Add("Tài khoản", "TaiKhoan"); // Quyền CRUD
            // Đổ dữ liệu vào ComboBox từ keys của Dictionary
            foreach (var item in tableMapping.Keys)
            {
                cboTenTable.Items.Add(item);
            }
        }
        //Thông báo đóng Form
        private void GiaoDienChinh_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No) e.Cancel = true;
        }

        private void cboTenTable_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTenTable.SelectedItem != null)
            {
                string tenHienThi = cboTenTable.SelectedItem.ToString();

                // Lấy tên bảng SQL từ ánh xạ (Dictionary)
                if (tableMapping.ContainsKey(tenHienThi))
                {
                    string tenBangSQL = tableMapping[tenHienThi];
                    load_Grid(tenBangSQL);
                }
            }
        }
        //Nút thêm nhân viên mới
        private void btnThemNhanVien_Click(object sender, EventArgs e)
        {
            HienThiFormThemNhanVien();
        }
        private void HienThiFormThemNhanVien()
        {
            // Tạo một thể hiện mới của Form cần hiển thị
            ThemNhanVien frmThem = new ThemNhanVien();

            // 1. Sử dụng ShowDialog() để FormThemNhanVien hiển thị độc quyền (ngăn chặn tương tác Form GiaoDienChinh)
            frmThem.ShowDialog();

            // Hoặc sử dụng Show() nếu bạn muốn cả hai Form có thể tương tác đồng thời
            // frmThem.Show(); 

            // Bạn có thể đặt code ở đây để refresh DataGridView (dgvDuLieu)
            // sau khi FormThemNhanVien đóng lại (ví dụ sau khi thêm thành công)
            load_Grid(tableMapping["Nhân viên"]); 
        }

        private void btnXoaNhanVien_Click(object sender, EventArgs e)
        {
            XoaNhanVien frmXoa = new XoaNhanVien();
            frmXoa.ShowDialog();
            load_Grid(tableMapping["Nhân viên"]);
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            SuaNhanVien frmSua = new SuaNhanVien();
            frmSua.ShowDialog();
            load_Grid(tableMapping["Nhân viên"]);
        }

        private void btnThemTaiKhoan_Click(object sender, EventArgs e)
        {
            ThemTaiKhoan formThem = new ThemTaiKhoan();
            formThem.ShowDialog();
            load_Grid(tableMapping["Tài khoản"]);
        }

        private void btnXoaTaiKhoan_Click(object sender, EventArgs e)
        {
            XoaTaiKhoan formXoa = new XoaTaiKhoan();
            formXoa.ShowDialog();
            load_Grid(tableMapping["Tài khoản"]);
        }

        private void btnSuaTaiKhoan_Click(object sender, EventArgs e)
        {
            SuaTaiKhoan formSua = new SuaTaiKhoan();
            formSua.ShowDialog();
            load_Grid(tableMapping["Tài khoản"]);
        }
    }
}
