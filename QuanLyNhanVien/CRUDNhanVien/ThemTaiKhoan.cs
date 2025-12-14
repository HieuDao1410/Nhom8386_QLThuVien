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
    public partial class ThemTaiKhoan : Form
    {
        SqlConnection conn;
        public ThemTaiKhoan()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;");
            txtPass.UseSystemPasswordChar = true;
            txtConf.UseSystemPasswordChar = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Lấy và kiểm tra dữ liệu đầu vào
            string maNV = txtMaNhanVien.Text.Trim();
            string userName = txtUser.Text.Trim();
            string pass = txtPass.Text; // Giữ nguyên mật khẩu thô
            string confPass = txtConf.Text;

            if (string.IsNullOrWhiteSpace(maNV) || string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(pass) || string.IsNullOrWhiteSpace(confPass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã nhân viên, Tên đăng nhập và Mật khẩu.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra xác nhận mật khẩu
            if (pass != confPass)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp. Vui lòng nhập lại.", "Lỗi xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtConf.Clear();
                txtPass.Clear();
                txtPass.Focus();
                return;
            }

            // 3. Thực hiện INSERT vào CSDL
            string sqlInsert = "INSERT INTO TaiKhoan (MaNV, UserName, Pass) VALUES (@MaNV, @UserName, @Pass)";
            SqlCommand cmd = new SqlCommand(sqlInsert, conn);

            cmd.Parameters.AddWithValue("@MaNV", maNV);
            cmd.Parameters.AddWithValue("@UserName", userName);
            cmd.Parameters.AddWithValue("@Pass", pass); // Lưu mật khẩu thô

            try
            {
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Thêm tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không thể thêm tài khoản. Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex)
            {
                // Bắt lỗi cụ thể của SQL
                if (ex.Number == 2627) // Lỗi khóa chính (MaNV đã tồn tại trong bảng TaiKhoan)
                {
                    MessageBox.Show("Lỗi: Mã nhân viên này đã có tài khoản. Vui lòng kiểm tra Mã NV.", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (ex.Number == 547) // Lỗi khóa ngoại (MaNV không tồn tại trong bảng NhanVien)
                {
                    MessageBox.Show("Lỗi: Mã nhân viên không tồn tại trong danh sách nhân viên. Vui lòng kiểm tra Mã NV.", "Lỗi Khóa Ngoại", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
