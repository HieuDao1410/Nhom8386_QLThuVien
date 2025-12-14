using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace BaiNhom
{
    public partial class QuenMatKhau : Form
    {
        string connectionString = "Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;";

        public QuenMatKhau()
        {
            InitializeComponent();
            KhoiTaoMatKhauAn();
            if (txt_TaiKhoan != null)
            {
                txt_TaiKhoan.Focus();
            }
        }

        private void KhoiTaoMatKhauAn()
        {
            if (txt_TaiKhoan != null)
            {
                txt_TaiKhoan.PasswordChar = '\0';
            }

            if (txt_MaKhau != null) txt_MaKhau.PasswordChar = '•';
            if (txt_XacNhan != null) txt_XacNhan.PasswordChar = '•';
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (txt_TaiKhoan == null || txt_MaKhau == null || txt_XacNhan == null) return;

            string username = txt_TaiKhoan.Text.Trim();
            string newPassword = txt_MaKhau.Text;
            string confirmPassword = txt_XacNhan.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tài khoản và Mật khẩu mới.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận mật khẩu không khớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_MaKhau.Clear();
                txt_XacNhan.Clear();
                txt_MaKhau.Focus();
                return;
            }

            if (UpdatePassword(username, newPassword))
            {
                MessageBox.Show("Cập nhật mật khẩu thành công! Vui lòng đăng nhập lại.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btn_QuayLai_Click(sender, e); 
            }
        }

        private bool UpdatePassword(string username, string newPassword)
        {
            string query = "UPDATE TaiKhoan SET Pass = @NewPass WHERE UserName = @User";
            int rowsAffected = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NewPass", newPassword);
                    cmd.Parameters.AddWithValue("@User", username);

                    rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("Tài khoản này không tồn tại trong hệ thống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                    return true;
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Lỗi CSDL khi cập nhật mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }


        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            try
            {
                Form loginForm = new DangNhap();
                loginForm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: Không thể quay lại Form Đăng Nhập. {ex.Message}", "Lỗi Liên kết", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chk_HienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if (txt_MaKhau == null || txt_XacNhan == null) return;

            CheckBox chk = (CheckBox)sender;
            char passwordChar = chk.Checked ? '\0' : '•';

            txt_MaKhau.PasswordChar = passwordChar;
            txt_XacNhan.PasswordChar = passwordChar;
        }
    }
}