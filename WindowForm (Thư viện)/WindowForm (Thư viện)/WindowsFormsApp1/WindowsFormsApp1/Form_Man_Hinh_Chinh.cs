using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form_Man_Hinh_Chinh : Form
    {
        string connectionString = "Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;";
        string maNV;

        public Form_Man_Hinh_Chinh(string id)
        {
            InitializeComponent();
            maNV = id;
        }

        private void Form_Man_Hinh_Chinh_Load(object sender, EventArgs e)
        {
            string query = @"SELECT TenNV, NamSinh, GioiTinh, Sdt, Luong, DiaChi, NhanVien.MaQuyen, TenQuyen 
                             FROM NhanVien, Quyen 
                             WHERE NhanVien.MaQuyen = Quyen.MaQuyen AND MaNV = @MaNV";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Thêm tham số
                        command.Parameters.AddWithValue("@MaNV", maNV);

                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();

                        // 3. Đọc và hiển thị kết quả
                        if (reader.Read())
                        {
                            // Hiển thị dữ liệu vào các TextBox tương ứng
                            label_Ten.Text = reader["TenNV"].ToString();
                            label_NamS.Text = Convert.ToDateTime(reader["NamSinh"]).ToString("dd/MM/yyyy");
                            label_GioiTinh.Text = reader["GioiTinh"].ToString();
                            label_SDT.Text = reader["Sdt"].ToString();
                            label_Quyen.Text = reader["TenQuyen"].ToString();
                            string maQ = reader["MaQuyen"].ToString();
                            //txtLuong.Text = String.Format("{0:N0}", reader["Luong"]); // Định dạng hiển thị tiền tệ
                            //txtDiaChi.Text = reader["DiaChi"].ToString();
                        }
                        else
                        {
                            // Không tìm thấy nhân viên
                            MessageBox.Show($"Không tìm thấy Nhân Viên có Mã: {maNV}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Xóa các trường hiển thị cũ
                            ClearResultFields();
                        }
                        reader.Close();
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối hoặc truy vấn CSDL: {ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearResultFields()
        {
            label_Ten.Text = string.Empty;
            label_NamS.Text = string.Empty;
            label_GioiTinh.Text = string.Empty;
            label_SDT.Text = string.Empty;
            label_Quyen.Text = string.Empty;
            //txtDiaChi.Text = string.Empty;
        }

        private void linkLabel_Sach_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void Form_Man_Hinh_Chinh_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r;
            r = MessageBox.Show("Bạn muốn thoát", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

            if (r == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void button_Form_Sach_Click(object sender, EventArgs e)
        {
            FormSach newForm = new FormSach();
            newForm.ShowDialog();
        }

        private void button_Form_Loai_Click(object sender, EventArgs e)
        {
            Form newForm = new FormLoai();
            newForm.ShowDialog();
        }

        private void button_Form_NXB_Click(object sender, EventArgs e)
        {
            Form newForm = new FormNXB();
            newForm.ShowDialog();
        }

        private void button_Form_TG_Click(object sender, EventArgs e)
        {
            Form newForm = new FormTG();
            newForm.ShowDialog();
        }
    }
}
