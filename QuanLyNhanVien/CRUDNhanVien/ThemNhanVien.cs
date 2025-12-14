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
namespace CRUDNhanVien
{
    public partial class ThemNhanVien : Form
    {
        SqlConnection conn;
        public ThemNhanVien()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;");
        }
        // --- Xử lý sự kiện khi nhấn nút Xác Nhận (Thêm) ---
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dữ liệu đầu vào (Validation)
            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text) ||
                string.IsNullOrWhiteSpace(txtTenNhanVien.Text) ||
                cboMaQuyen.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã nhân viên, Tên nhân viên và chọn Quyền.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra định dạng Lương (phải là số)
            if (!decimal.TryParse(txtLuong.Text, out decimal luong))
            {
                MessageBox.Show("Lương phải là một giá trị số hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy giá trị từ các control
            string maNV = txtMaNhanVien.Text.Trim();
            string tenNV = txtTenNhanVien.Text.Trim();
            DateTime namSinh = dTPNamSinh.Value;
            string gioiTinh = cboGioiTinh.SelectedItem.ToString();
            string sdt = txtSDT.Text.Trim();
            DateTime ngayBD = dTPNgayBatDau.Value;
            string diaChi = txtDiaChi.Text.Trim();
            string maQuyen = cboMaQuyen.SelectedValue.ToString(); // Lấy MaQuyen từ ValueMember

            // 2. Thực hiện INSERT vào CSDL
            string sqlInsert = "INSERT INTO NhanVien (MaNV, TenNV, NamSinh, GioiTinh, Sdt, NgayBatDau, Luong, DiaChi, MaQuyen) " +
                               "VALUES (@MaNV, @TenNV, @NamSinh, @GioiTinh, @Sdt, @NgayBatDau, @Luong, @DiaChi, @MaQuyen)";

            SqlCommand cmd = new SqlCommand(sqlInsert, conn);

            // Sử dụng SqlParameter để tránh lỗi SQL Injection và xử lý kiểu dữ liệu
            cmd.Parameters.AddWithValue("@MaNV", maNV);
            cmd.Parameters.AddWithValue("@TenNV", tenNV);
            cmd.Parameters.AddWithValue("@NamSinh", namSinh.Date); // Chỉ lấy phần ngày
            cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
            cmd.Parameters.AddWithValue("@Sdt", sdt);
            cmd.Parameters.AddWithValue("@NgayBatDau", ngayBD.Date); // Chỉ lấy phần ngày
            cmd.Parameters.AddWithValue("@Luong", luong); // Đã parse thành decimal (Money)
            cmd.Parameters.AddWithValue("@DiaChi", diaChi);
            cmd.Parameters.AddWithValue("@MaQuyen", maQuyen);

            try
            {
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Thêm nhân viên mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Đóng form Thêm Nhân Viên và quay về Form chính
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không thể thêm nhân viên. Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex)
            {
                // Bắt lỗi cụ thể của SQL (ví dụ: trùng khóa chính MaNV)
                if (ex.Number == 2627) // Lỗi vi phạm khóa chính/khóa duy nhất
                {
                    MessageBox.Show("Mã nhân viên đã tồn tại. Vui lòng nhập Mã nhân viên khác.", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Lỗi SQL khi thêm dữ liệu: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Đảm bảo kết nối được đóng ngay cả khi có lỗi xảy ra
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void ThemNhanVien_Load(object sender, EventArgs e)
        {
            LoadMaQuyen();
            LoadGioiTinh();
            // Thiết lập giá trị mặc định (tùy chọn)
            cboGioiTinh.SelectedIndex = 0;
            if (cboMaQuyen.Items.Count > 0)
            {
                cboMaQuyen.SelectedIndex = 0;
            }
        }
        private void LoadMaQuyen()
        {
            try
            {
                string sql = "SELECT MaQuyen, TenQuyen FROM Quyen";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();

                conn.Open();
                da.Fill(dt);
                conn.Close();

                // Cấu hình ComboBox để hiển thị TenQuyen nhưng lưu trữ MaQuyen
                cboMaQuyen.DataSource = dt;
                cboMaQuyen.DisplayMember = "TenQuyen"; // Tên hiển thị trong ComboBox
                cboMaQuyen.ValueMember = "MaQuyen";   // Giá trị thực tế được lưu khi chọn
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách Quyền: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private void LoadGioiTinh()
        {
            // Đổ dữ liệu tĩnh cho Giới Tính
            cboGioiTinh.Items.Add("M"); // Nam
            cboGioiTinh.Items.Add("F"); // Nữ
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
