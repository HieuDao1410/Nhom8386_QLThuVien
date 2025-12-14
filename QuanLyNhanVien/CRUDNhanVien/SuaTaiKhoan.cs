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
    public partial class SuaTaiKhoan : Form
    {
        SqlConnection conn;
        private string currentMaNV = string.Empty;
        public SuaTaiKhoan()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;");
            // Đảm bảo mật khẩu được ẩn
            txtPass.UseSystemPasswordChar = true;
        }

        private void SuaTaiKhoan_Load(object sender, EventArgs e)
        {
            // Ban đầu, chỉ cho phép nhập Mã NV và nút Tìm kiếm
            SetInputFieldsEnabled(false);
            txtMaNhanVien.Enabled = true;
        }
        private void SetInputFieldsEnabled(bool enabled)
        {
            // Chỉ Mã NV và nút Tìm Kiếm là luôn khả dụng
            txtUser.Enabled = enabled;
            txtPass.Enabled = enabled;
            btnSua.Enabled = enabled; // Chỉ cho phép Sửa khi có dữ liệu được tải
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            currentMaNV = txtMaNhanVien.Text.Trim();

            if (string.IsNullOrWhiteSpace(currentMaNV))
            {
                MessageBox.Show("Vui lòng nhập Mã nhân viên cần sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetInputFieldsEnabled(false);
                return;
            }

            string sqlSelect = "SELECT UserName, Pass FROM TaiKhoan WHERE MaNV = @MaNV";
            SqlCommand cmd = new SqlCommand(sqlSelect, conn);
            cmd.Parameters.AddWithValue("@MaNV", currentMaNV);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    // Đọc và gán dữ liệu
                    txtUser.Text = reader["UserName"].ToString();

                    // Do Pass là mật khẩu thô trong CSDL, ta sẽ không hiển thị Pass cũ ra TextBox.
                    // Người dùng sẽ phải nhập mật khẩu mới nếu muốn thay đổi.
                    txtPass.Clear();

                    MessageBox.Show("Đã tải thông tin tài khoản thành công. Vui lòng nhập thông tin mới để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SetInputFieldsEnabled(true);
                }
                else
                {
                    MessageBox.Show($"Không tìm thấy tài khoản với Mã nhân viên: {currentMaNV}. Vui lòng kiểm tra lại Mã NV.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetInputFieldsEnabled(false);
                    txtUser.Clear();
                    txtPass.Clear();
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin: " + ex.Message, "Lỗi Hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetInputFieldsEnabled(false);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentMaNV) || !btnSua.Enabled)
            {
                MessageBox.Show("Vui lòng tìm kiếm tài khoản trước khi Lưu.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Kiểm tra dữ liệu đầu vào (Validation)
            string newUserName = txtUser.Text.Trim();
            string newPass = txtPass.Text;

            if (string.IsNullOrWhiteSpace(newUserName))
            {
                MessageBox.Show("Tên đăng nhập không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu Pass trống, ta sẽ không cập nhật mật khẩu

            // 2. Thực hiện UPDATE vào CSDL
            string sqlUpdate = "UPDATE TaiKhoan SET UserName = @NewUserName";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;

            // Chỉ thêm Pass vào câu lệnh UPDATE nếu người dùng đã nhập mật khẩu mới
            if (!string.IsNullOrWhiteSpace(newPass))
            {
                sqlUpdate += ", Pass = @NewPass";
                cmd.Parameters.AddWithValue("@NewPass", newPass);
            }

            sqlUpdate += " WHERE MaNV = @MaNV";

            // Tham số chung
            cmd.Parameters.AddWithValue("@NewUserName", newUserName);
            cmd.Parameters.AddWithValue("@MaNV", currentMaNV);
            cmd.CommandText = sqlUpdate;

            try
            {
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show($"Cập nhật tài khoản của nhân viên {currentMaNV} thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Đóng Form và quay về Form chính
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu nào được cập nhật. Tài khoản có thể đã bị xóa hoặc không có thay đổi.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex)
            {
                // Bắt lỗi cụ thể của SQL
                // Lỗi 2627: Vi phạm khóa duy nhất (nếu UserName mới đã tồn tại)
                if (ex.Number == 2627 && ex.Message.Contains("UserName"))
                {
                    MessageBox.Show("Lỗi: Tên đăng nhập mới đã tồn tại. Vui lòng chọn Tên đăng nhập khác.", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Lỗi SQL khi cập nhật dữ liệu: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
