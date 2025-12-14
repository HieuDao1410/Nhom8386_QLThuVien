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
    public partial class XoaTaiKhoan : Form
    {
        SqlConnection conn;
        public XoaTaiKhoan()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Lấy và kiểm tra dữ liệu đầu vào
            string maNV = txtMaNhanVien.Text.Trim();
            string userName = txtUser.Text.Trim();

            if (string.IsNullOrWhiteSpace(maNV) || string.IsNullOrWhiteSpace(userName))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã nhân viên và Tên đăng nhập để xác nhận xóa.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hỏi xác nhận trước khi xóa
            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa tài khoản '{userName}' của nhân viên có Mã: {maNV}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return; // Người dùng hủy bỏ thao tác
            }

            // 3. Chuẩn bị câu lệnh SQL DELETE
            // Sử dụng cả MaNV và UserName trong điều kiện WHERE để đảm bảo chính xác.
            string sqlDelete = "DELETE FROM TaiKhoan WHERE MaNV = @MaNV AND UserName = @UserName";
            SqlCommand cmd = new SqlCommand(sqlDelete, conn);

            // Sử dụng SqlParameter để tránh SQL Injection
            cmd.Parameters.AddWithValue("@MaNV", maNV);
            cmd.Parameters.AddWithValue("@UserName", userName);

            try
            {
                conn.Open();

                // Thực thi lệnh xóa
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show($"Đã xóa tài khoản '{userName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Xóa trắng các textbox sau khi xóa thành công
                    txtMaNhanVien.Clear();
                    txtUser.Clear();

                    // Đóng form xóa và quay về Form chính
                    this.Close();
                }
                else
                {
                    // Trường hợp này xảy ra khi MaNV hoặc UserName không khớp hoặc không tồn tại
                    MessageBox.Show("Mã nhân viên và Tên đăng nhập không khớp với bất kỳ tài khoản nào trong hệ thống, hoặc tài khoản không tồn tại.", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex)
            {
                // Bắt lỗi SQL nếu có
                MessageBox.Show("Lỗi SQL khi xóa dữ liệu: " + ex.Message, "Lỗi Cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Đảm bảo kết nối được đóng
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
