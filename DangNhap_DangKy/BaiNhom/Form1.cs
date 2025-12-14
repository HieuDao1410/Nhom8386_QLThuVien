using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using DocGia;
using CRUDNhanVien;
using test_DB;
using BaiCaNhan_HQTCSDL;
using FormNhap;
using WindowsFormsApp1;
namespace BaiNhom
{
    public partial class DangNhap : Form
    {
        // Chuỗi kết nối
        string connectionString = "Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;";

        public DangNhap()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            // 1. Cài đặt cho ô Mật khẩu
            if (this.Controls.Find("txt_MatKhau", true).Length > 0)
            {
                TextBox txtPass = (TextBox)this.Controls.Find("txt_MatKhau", true)[0];
                txtPass.PasswordChar = '•';
            }

            // 2. Cài đặt ComboBox Loại Tài Khoản
            if (cboLoaiTaiKhoan.Items.Count == 0)
            {
                cboLoaiTaiKhoan.Items.Add("Nhân viên / Admin");
                cboLoaiTaiKhoan.Items.Add("Độc giả");
                cboLoaiTaiKhoan.SelectedIndex = 0; // Mặc định chọn Nhân viên
                cboLoaiTaiKhoan.DropDownStyle = ComboBoxStyle.DropDownList;
            }
        }

        // =========================================================================
        // KHU VỰC XỬ LÝ CƠ SỞ DỮ LIỆU
        // =========================================================================

        private string AuthenticateDocGia(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT MaDocGia FROM TaiKhoanDocGia WHERE TenDangNhap = @User AND MatKhau = @Pass";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@User", username);
                    cmd.Parameters.AddWithValue("@Pass", password);

                    object result = cmd.ExecuteScalar();
                    return result != null ? result.ToString() : null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối (Độc giả): " + ex.Message);
                    return null;
                }
            }
        }

        private string AuthenticateNhanVien(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT NV.MaQuyen 
                                     FROM TaiKhoan TK 
                                     JOIN NhanVien NV ON TK.MaNV = NV.MaNV 
                                     WHERE TK.UserName = @User AND TK.Pass = @Pass";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@User", username);
                    cmd.Parameters.AddWithValue("@Pass", password);

                    object result = cmd.ExecuteScalar();
                    return result != null ? result.ToString() : null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối (Nhân viên): " + ex.Message);
                    return null;
                }
            }
        }

        // =========================================================================
        // KHU VỰC SỰ KIỆN (EVENT)
        // =========================================================================

        private void btn_LogIn_Click(object sender, EventArgs e)
        {
            string username = txt_TaiKhoan.Text.Trim();
            string password = txt_MatKhau.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- TRƯỜNG HỢP 1: ĐỘC GIẢ ---
            if (cboLoaiTaiKhoan.Text == "Độc giả")
            {
                string maDocGia = AuthenticateDocGia(username, password);
                if (maDocGia != null)
                {
                    this.Hide();

                    // Khởi tạo và mở form Độc Giả
                    QL_DocGia frmReader = new QL_DocGia();

                    // Nếu bên Form QL_DocGia có biến lưu mã người đăng nhập (ví dụ: public static string CurrentDocGiaID;)
                    // QL_DocGia.CurrentDocGiaID = maDocGia; 

                    frmReader.ShowDialog();
                    this.Show();
                    txt_MatKhau.Clear();
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu Độc giả!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            // --- TRƯỜNG HỢP 2: NHÂN VIÊN ---
            else
            {
                string maQuyen = AuthenticateNhanVien(username, password);

                if (maQuyen != null)
                {
                    this.Hide();

                    // Mở form theo quyền
                    switch (maQuyen)
                    {
                        case "ADMIN":
                        case "Q001":
                            
                            MessageBox.Show("Chào Admin (Code mở form chưa có, bạn tự uncomment nhé)");
                            break;

                        case "Q002":
                            ManHinhChinhNV frmNV = new ManHinhChinhNV("NV011");
                            frmNV.ShowDialog();
                            break;
                        case "Q003":
                            ManHinhChinhDG frmDG = new ManHinhChinhDG("NV012");
                            frmDG.ShowDialog();
                            break;
                        case "Q008":
                            ManHinhChinhPM frmPM = new ManHinhChinhPM("NV013");
                            frmPM.ShowDialog();
                            break;
                        case "Q004":
                            ManHinhChinhPN frmPN = new ManHinhChinhPN("NV014");
                            frmPN.ShowDialog();
                            break;
                        case "Q006":
                            Form_Man_Hinh_Chinh frmSach = new Form_Man_Hinh_Chinh("NV015");
                            frmSach.ShowDialog();
                            break;
                        // ... Các case khác giữ nguyên như code cũ của bạn ...

                        default:
                            MessageBox.Show($"Đăng nhập thành công với quyền '{maQuyen}' (Chưa set form).");
                            break;
                    }

                    this.Show();
                    txt_MatKhau.Clear();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu Nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lnk_DangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // 1. Nếu chọn "Nhân viên / Admin" -> CHẶN
            if (cboLoaiTaiKhoan.Text != "Độc giả")
            {
                MessageBox.Show("Chức năng đăng ký chỉ dành cho Độc giả.\nNhân viên vui lòng liên hệ Quản trị viên để được cấp tài khoản.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Nếu chọn "Độc giả" -> CHO PHÉP MỞ FORM ĐĂNG KÝ
            try
            {
                DangKy frmDangKy = new DangKy();
                frmDangKy.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở Form Đăng Ký: " + ex.Message);
            }
        }

        private void lnk_QuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Tạm thời để trống hoặc mở form quên mật khẩu
            MessageBox.Show("Chức năng đang phát triển.");
        }

        private void chk_HienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if (this.Controls.Find("txt_MatKhau", true).Length > 0)
            {
                TextBox txtPass = (TextBox)this.Controls.Find("txt_MatKhau", true)[0];
                txtPass.PasswordChar = chk_HienMatKhau.Checked ? '\0' : '•';
            }
        }

        private void DangNhap_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}