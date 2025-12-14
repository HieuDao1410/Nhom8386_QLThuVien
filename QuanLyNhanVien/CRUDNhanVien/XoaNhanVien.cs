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
    public partial class XoaNhanVien : Form
    {
        SqlConnection conn;
        public XoaNhanVien()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu đầu vào và kiểm tra rỗng
            string maNV = txtMaNhanVien.Text.Trim();
            string tenNV = txtTenNhanVien.Text.Trim();

            if (string.IsNullOrWhiteSpace(maNV) || string.IsNullOrWhiteSpace(tenNV))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã nhân viên và Tên nhân viên để xác nhận xóa.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Hỏi xác nhận trước khi xóa
            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa nhân viên có Mã: {maNV} và Tên: {tenNV}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return; // Người dùng hủy bỏ thao tác
            }

            // 2. Chuẩn bị câu lệnh SQL
            // Câu lệnh DELETE này sử dụng cả MaNV và TenNV trong điều kiện WHERE để đảm bảo độ chính xác cao
            string sqlDelete = "DELETE FROM NhanVien WHERE MaNV = @MaNV AND TenNV = @TenNV";
            SqlCommand cmd = new SqlCommand(sqlDelete, conn);

            // Sử dụng SqlParameter để tránh SQL Injection
            cmd.Parameters.AddWithValue("@MaNV", maNV);
            cmd.Parameters.AddWithValue("@TenNV", tenNV);

            try
            {
                conn.Open();

                // Thực thi lệnh xóa
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show($"Đã xóa nhân viên có Mã: {maNV} thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Xóa trắng các textbox sau khi xóa thành công
                    txtMaNhanVien.Clear();
                    txtTenNhanVien.Clear();

                    // Đóng form xóa và quay về Form chính
                    this.Close();
                }
                else
                {
                    // Trường hợp này xảy ra khi MaNV hoặc TenNV không khớp (hoặc cả hai)
                    MessageBox.Show("Mã nhân viên và Tên nhân viên không khớp với bất kỳ bản ghi nào trong hệ thống, hoặc nhân viên không tồn tại.", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex)
            {
                // Bắt lỗi cụ thể của SQL, thường là lỗi khóa ngoại (Foreign Key)
                if (ex.Number == 547)
                {
                    MessageBox.Show("Lỗi: Không thể xóa nhân viên này vì có dữ liệu liên quan trong các bảng khác (ví dụ: Tài Khoản, Phiếu Mượn, Phiếu Nhập). Vui lòng xóa các bản ghi liên quan trước.", "Lỗi Khóa Ngoại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Lỗi SQL: " + ex.Message, "Lỗi Cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
