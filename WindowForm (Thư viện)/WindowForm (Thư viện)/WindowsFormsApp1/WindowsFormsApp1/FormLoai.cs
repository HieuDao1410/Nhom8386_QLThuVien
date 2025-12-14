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
using System.Drawing.Printing;
using System.Globalization;
using System.Threading;

namespace WindowsFormsApp1
{
    public partial class FormLoai : Form
    {
        // Chuỗi kết nối đã sửa
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;");
        DataSet ds = new DataSet();

        public FormLoai()
        {
            // Ép buộc Culture cho định dạng ngày tháng (nếu có) và UI
            CultureInfo culture = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            InitializeComponent();
        }

        void load_datagridview()
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                if (ds.Tables.Contains("Loai"))
                {
                    ds.Tables["Loai"].Clear();
                }

                string str = "select * from Loai";
                SqlDataAdapter da_loai = new SqlDataAdapter(str, con);
                da_loai.Fill(ds, "Loai");
                dataGridView1.DataSource = ds.Tables["Loai"];

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load danh sách loại: " + ex.Message, "Thông báo");
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            load_datagridview();

            // Thiết lập mặc định
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Vô hiệu hóa Xóa, Sửa, Lưu ban đầu
            button2.Enabled = button3.Enabled = button4.Enabled = false;
        }

        // THÊM (button1)
        private void button1_Click(object sender, EventArgs e)
        {
            // Chuyển sang chế độ THÊM: Cho phép thêm dòng mới, bật nút Lưu (button4)
            button4.Enabled = true;

            dataGridView1.AllowUserToAddRows = true;
            dataGridView1.ReadOnly = false;

            // Chỉ cho phép chỉnh sửa dòng mới nhất (không sửa các dòng cũ)
            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                dataGridView1.Rows[i].ReadOnly = true;
            }

            // Cuộn xuống dòng cuối cùng (dòng trống để thêm mới)
            dataGridView1.FirstDisplayedScrollingRowIndex = dataGridView1.Rows.Count - 1;

            // Tắt Sửa/Xóa khi đang thêm
            button2.Enabled = button3.Enabled = false;
        }

        // XÓA (button2)
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.", "Thông báo");
                return;
            }

            if (MessageBox.Show("Bạn có muốn xóa?", "Xác nhận Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    // Lấy chỉ mục của dòng đang chọn
                    int index = dataGridView1.CurrentRow.Index;

                    // Lấy giá trị khóa chính (ví dụ: MaLoai) để đảm bảo xóa đúng
                    // string maLoai = ds.Tables["Loai"].Rows[index]["MaLoai"].ToString(); 

                    // Xóa dòng khỏi DataSet
                    ds.Tables["Loai"].Rows[index].Delete();

                    // Lưu thay đổi vào CSDL
                    button4_Click(sender, e);

                    // Tải lại DataGridView (đã có trong button4_Click)
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Thông báo");
                }
            }
        }

        // SỬA (button3)
        private void button3_Click(object sender, EventArgs e)
        {
            // Chuyển sang chế độ SỬA: Cho phép chỉnh sửa tất cả các dòng cũ
            button4.Enabled = true;

            dataGridView1.ReadOnly = false;
            dataGridView1.AllowUserToAddRows = false;

            // Cho phép sửa tất cả các dòng hiện có
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                dataGridView1.Rows[i].ReadOnly = false;
            }

            // Khóa cột khóa chính (MaLoai) không cho sửa
            dataGridView1.Columns[0].ReadOnly = true;

            // Tắt Xóa/Thêm khi đang sửa
            button1.Enabled = button2.Enabled = false;
        }

        // LƯU (button4)
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                // Sử dụng SELECT * FROM Loai để SqlCommandBuilder hoạt động đúng
                SqlDataAdapter da_loai = new SqlDataAdapter("select * from Loai", con);

                // Khởi tạo và liên kết SqlCommandBuilder với DataAdapter
                SqlCommandBuilder cmb = new SqlCommandBuilder(da_loai);

                // Cập nhật CSDL bằng DataSet
                da_loai.Update(ds, "Loai");

                MessageBox.Show("Lưu thành công");

                // Đặt lại trạng thái ban đầu sau khi lưu
                button4.Enabled = false;
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                button1.Enabled = true; // Bật lại nút Thêm
                button2.Enabled = button3.Enabled = false; // Tắt Xóa/Sửa cho đến khi chọn dòng mới

                load_datagridview(); // Tải lại dữ liệu

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu: " + ex.Message, "Thông báo");
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                button2.Enabled = button3.Enabled = true;
            }
            else
            {
                button2.Enabled = button3.Enabled = false;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r;
            r = MessageBox.Show("Bạn có muốn thoát", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

            if (r == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}