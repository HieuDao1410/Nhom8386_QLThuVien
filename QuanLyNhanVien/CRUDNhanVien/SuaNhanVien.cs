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
    public partial class SuaNhanVien : Form
    {
        SqlConnection conn;
        private string currentMaNV = string.Empty;
        public SuaNhanVien()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;");
        }

        private void SuaNhanVien_Load(object sender, EventArgs e)
        {
            // Tải dữ liệu ban đầu cho ComboBoxes
            LoadMaQuyen();
            LoadGioiTinh();
            // Ban đầu, các trường nhập liệu sẽ bị khóa cho đến khi MaNV được hiển thị
            SetInputFieldsEnabled(false);
        }
        private void SetInputFieldsEnabled(bool enabled)
        {
            txtTenNhanVien.Enabled = enabled;
            cboMaQuyen.Enabled = enabled;
            cboGioiTinh.Enabled = enabled;
            txtSDT.Enabled = enabled;
            txtDiaChi.Enabled = enabled;
            txtLuong.Enabled = enabled;
            dTPNamSinh.Enabled = enabled;
            dTPNgayBatDau.Enabled = enabled;
            btnLuu.Enabled = enabled; // Chỉ cho phép Lưu khi có dữ liệu được hiển thị
        }
        private void LoadGioiTinh()
        {
            // Đổ dữ liệu tĩnh cho Giới Tính
            cboGioiTinh.Items.Add("M"); // Nam
            cboGioiTinh.Items.Add("F"); // Nữ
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

                cboMaQuyen.DataSource = dt;
                cboMaQuyen.DisplayMember = "TenQuyen";
                cboMaQuyen.ValueMember = "MaQuyen";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách Quyền: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void btnShowTT_Click(object sender, EventArgs e)
        {
            currentMaNV = txtMaNhanVien.Text.Trim();

            if (string.IsNullOrWhiteSpace(currentMaNV))
            {
                MessageBox.Show("Vui lòng nhập Mã nhân viên cần sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetInputFieldsEnabled(false);
                return;
            }

            string sqlSelect = "SELECT TenNV, NamSinh, GioiTinh, Sdt, NgayBatDau, Luong, DiaChi, MaQuyen FROM NhanVien WHERE MaNV = @MaNV";
            SqlCommand cmd = new SqlCommand(sqlSelect, conn);
            cmd.Parameters.AddWithValue("@MaNV", currentMaNV);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    // Đọc và gán dữ liệu
                    txtTenNhanVien.Text = reader["TenNV"].ToString();
                    txtSDT.Text = reader["Sdt"].ToString();
                    txtDiaChi.Text = reader["DiaChi"].ToString();

                    // Xử lý Lương (có thể cần định dạng lại nếu là kiểu Money)
                    txtLuong.Text = reader["Luong"].ToString();

                    // Xử lý DateTimes
                    dTPNamSinh.Value = reader.GetDateTime(reader.GetOrdinal("NamSinh"));
                    dTPNgayBatDau.Value = reader.GetDateTime(reader.GetOrdinal("NgayBatDau"));

                    // Xử lý Giới Tính
                    string gioiTinh = reader["GioiTinh"].ToString();
                    cboGioiTinh.SelectedItem = gioiTinh;

                    // Xử lý Mã Quyền (Phải chọn MaQuyen tương ứng với ValueMember)
                    string maQuyen = reader["MaQuyen"].ToString();
                    cboMaQuyen.SelectedValue = maQuyen;

                    MessageBox.Show("Đã tải thông tin nhân viên thành công. Bạn có thể chỉnh sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SetInputFieldsEnabled(true);
                }
                else
                {
                    MessageBox.Show($"Không tìm thấy nhân viên với Mã: {currentMaNV}.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetInputFieldsEnabled(false);
                    // Xóa các trường cũ nếu không tìm thấy
                    ClearFields();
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
        private void ClearFields()
        {
            txtTenNhanVien.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtLuong.Clear();
            dTPNamSinh.Value = DateTime.Now;
            dTPNgayBatDau.Value = DateTime.Now;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentMaNV) || !btnLuu.Enabled)
            {
                MessageBox.Show("Vui lòng hiển thị thông tin nhân viên cần sửa trước khi Lưu.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Kiểm tra dữ liệu đầu vào (Validation)
            if (string.IsNullOrWhiteSpace(txtTenNhanVien.Text) || cboMaQuyen.SelectedValue == null)
            {
                MessageBox.Show("Tên nhân viên và Quyền không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra định dạng Lương (phải là số)
            if (!decimal.TryParse(txtLuong.Text, out decimal luong))
            {
                MessageBox.Show("Lương phải là một giá trị số hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy giá trị mới
            string tenNV = txtTenNhanVien.Text.Trim();
            DateTime namSinh = dTPNamSinh.Value.Date;
            string gioiTinh = cboGioiTinh.SelectedItem.ToString();
            string sdt = txtSDT.Text.Trim();
            DateTime ngayBD = dTPNgayBatDau.Value.Date;
            string diaChi = txtDiaChi.Text.Trim();
            string maQuyen = cboMaQuyen.SelectedValue.ToString();

            // 2. Thực hiện UPDATE vào CSDL
            string sqlUpdate = "UPDATE NhanVien SET TenNV = @TenNV, NamSinh = @NamSinh, GioiTinh = @GioiTinh, " +
                               "Sdt = @Sdt, NgayBatDau = @NgayBatDau, Luong = @Luong, DiaChi = @DiaChi, MaQuyen = @MaQuyen " +
                               "WHERE MaNV = @MaNV";

            SqlCommand cmd = new SqlCommand(sqlUpdate, conn);

            // Sử dụng SqlParameter cho dữ liệu mới
            cmd.Parameters.AddWithValue("@TenNV", tenNV);
            cmd.Parameters.AddWithValue("@NamSinh", namSinh);
            cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
            cmd.Parameters.AddWithValue("@Sdt", sdt);
            cmd.Parameters.AddWithValue("@NgayBatDau", ngayBD);
            cmd.Parameters.AddWithValue("@Luong", luong);
            cmd.Parameters.AddWithValue("@DiaChi", diaChi);
            cmd.Parameters.AddWithValue("@MaQuyen", maQuyen);

            // Tham số WHERE
            cmd.Parameters.AddWithValue("@MaNV", currentMaNV);

            try
            {
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show($"Cập nhật thông tin nhân viên {currentMaNV} thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Đóng Form và quay về Form chính
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu nào được cập nhật. Vui lòng kiểm tra lại Mã Nhân Viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex)
            {
                // Bắt lỗi cụ thể của SQL (ví dụ: lỗi khóa ngoại MaQuyen không hợp lệ)
                if (ex.Number == 547)
                {
                    MessageBox.Show("Lỗi: Mã Quyền không hợp lệ hoặc không tồn tại. Vui lòng chọn Quyền khác.", "Lỗi Khóa Ngoại", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
