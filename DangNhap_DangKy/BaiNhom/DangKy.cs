using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace BaiNhom
{
    public partial class DangKy : Form
    {
        // Chuỗi kết nối
        string connectionString = "Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;";

        public DangKy()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();
        }

        private void DangKy_Load(object sender, EventArgs e)
        {
            // Không cần load danh sách nhân viên nữa
        }

        private void KhoiTaoGiaoDien()
        {
            // Cài đặt ẩn mật khẩu
            if (this.Controls.Find("txt_MatKhau", true).Length > 0)
                ((TextBox)this.Controls.Find("txt_MatKhau", true)[0]).PasswordChar = '•';

            if (this.Controls.Find("txt_XacNhan", true).Length > 0)
                ((TextBox)this.Controls.Find("txt_XacNhan", true)[0]).PasswordChar = '•';
        }

        private void btn_DangKy_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu từ các ô nhập
            TextBox txtHoTen = (TextBox)this.Controls.Find("txt_HoTen", true)[0]; // Bạn nhớ tạo TextBox này trong Design
            TextBox txtTaiKhoan = (TextBox)this.Controls.Find("txt_TaiKhoan", true)[0];
            TextBox txtMatKhau = (TextBox)this.Controls.Find("txt_MatKhau", true)[0];
            TextBox txtXacNhan = (TextBox)this.Controls.Find("txt_XacNhan", true)[0];

            string hoTen = txtHoTen.Text.Trim();
            string username = txtTaiKhoan.Text.Trim();
            string password = txtMatKhau.Text;
            string confirmPassword = txtXacNhan.Text;

            // 2. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Vui lòng điền đầy đủ Họ tên, Tài khoản và Mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Thực hiện đăng ký
            if (RegisterDocGia(hoTen, username, password))
            {
                MessageBox.Show("Đăng ký thành công! Bạn có thể đăng nhập ngay.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Quay lại form đăng nhập
                btn_QuayLai_Click(null, null);
            }
        }

        // Hàm xử lý chính: Thêm Độc giả & Thêm Tài khoản
        private bool RegisterDocGia(string hoTen, string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction(); // Dùng Transaction để đảm bảo toàn vẹn dữ liệu

                try
                {
                    // BƯỚC 1: Kiểm tra tên đăng nhập đã tồn tại chưa (Trong bảng TaiKhoanDocGia)
                    string checkUserQuery = "SELECT COUNT(*) FROM TaiKhoanDocGia WHERE TenDangNhap = @User";
                    SqlCommand cmdCheck = new SqlCommand(checkUserQuery, conn, transaction);
                    cmdCheck.Parameters.AddWithValue("@User", username);

                    if ((int)cmdCheck.ExecuteScalar() > 0)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Tên đăng nhập này đã có người sử dụng.", "Trùng tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    // BƯỚC 2: Sinh Mã Độc Giả mới tự động (VD: DG011)
                    string maDocGiaMoi = GenerateNewMaDocGia(conn, transaction);

                    // BƯỚC 3: Thêm vào bảng DocGia trước
                    string insertDocGia = "INSERT INTO DocGia (MaDocGia, TenDG, MaTheTV) VALUES (@MaDG, @TenDG, @MaThe)";
                    SqlCommand cmdDocGia = new SqlCommand(insertDocGia, conn, transaction);
                    cmdDocGia.Parameters.AddWithValue("@MaDG", maDocGiaMoi);
                    cmdDocGia.Parameters.AddWithValue("@TenDG", hoTen);
                
                    cmdDocGia.Parameters.AddWithValue("@MaThe", "T001");

                    cmdDocGia.ExecuteNonQuery();

                    // BƯỚC 4: Thêm vào bảng TaiKhoanDocGia
                    string insertTK = "INSERT INTO TaiKhoanDocGia (TenDangNhap, MatKhau, MaDocGia) VALUES (@User, @Pass, @MaDG)";
                    SqlCommand cmdTK = new SqlCommand(insertTK, conn, transaction);
                    cmdTK.Parameters.AddWithValue("@User", username);
                    cmdTK.Parameters.AddWithValue("@Pass", password);
                    cmdTK.Parameters.AddWithValue("@MaDG", maDocGiaMoi);

                    cmdTK.ExecuteNonQuery();

                    // Hoàn tất
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // Hàm sinh mã độc giả tự động tăng (DG001 -> DG002...)
        private string GenerateNewMaDocGia(SqlConnection conn, SqlTransaction trans)
        {
            string query = "SELECT TOP 1 MaDocGia FROM DocGia ORDER BY MaDocGia DESC";
            SqlCommand cmd = new SqlCommand(query, conn, trans);
            object result = cmd.ExecuteScalar();

            if (result != null)
            {
                string lastID = result.ToString(); // Ví dụ: DG010
                string numberPart = lastID.Substring(2); // Lấy 010
                int number = int.Parse(numberPart) + 1; // Thành 11
                return "DG" + number.ToString("D3"); // Thành DG011
            }
            else
            {
                return "DG001"; // Nếu chưa có ai
            }
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            // Quay lại form đăng nhập
            DangNhap loginForm = new DangNhap();
            loginForm.Show();
            this.Close();
        }

        private void chk_HienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            char passwordChar = ((CheckBox)sender).Checked ? '\0' : '•';

            if (this.Controls.Find("txt_MatKhau", true).Length > 0)
                ((TextBox)this.Controls.Find("txt_MatKhau", true)[0]).PasswordChar = passwordChar;

            if (this.Controls.Find("txt_XacNhan", true).Length > 0)
                ((TextBox)this.Controls.Find("txt_XacNhan", true)[0]).PasswordChar = passwordChar;
        }
    }
}