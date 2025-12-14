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
    public partial class FormNXB : Form
    {
        // Chuỗi kết nối đã sửa
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;");
        DataSet ds = new DataSet();

        public FormNXB()
        {
            InitializeComponent();
            ApplyMinimalistStyles(); // Áp dụng style mới
        }

        void ApplyMinimalistStyles()
        {
            this.BackColor = Color.White;

            // ⭐ TIÊU ĐỀ: Vàng trên nền Xanh Navy
            label_main_title.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label_main_title.ForeColor = Color.Gold; // Vàng
            label_main_title.BackColor = Color.MidnightBlue; // Nền Navy

            // Thiết lập màu sắc nổi bật cho các nút CRUD
            button1.BackColor = Color.ForestGreen; // THÊM
            button2.BackColor = Color.Firebrick;   // XÓA
            button3.BackColor = Color.RoyalBlue;   // SỬA
            button4.BackColor = Color.Teal;        // LƯU
            button6.BackColor = Color.LightGray;   // ĐÓNG

            button1.ForeColor = button2.ForeColor = button3.ForeColor = button4.ForeColor = Color.White;
            button6.ForeColor = Color.Black;

            // Đặt các nút về Flat
            button1.FlatStyle = button2.FlatStyle = button3.FlatStyle = button4.FlatStyle = button6.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            // ... (Cần đảm bảo tất cả các nút có FlatStyle trong Designer)

            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.FixedSingle;
        }

        // ... (Giữ nguyên các hàm load_datagridview, Form1_Load, button1_Click, v.v.)

        // --- CÁC HÀM LOGIC CÒN LẠI ---

        void load_datagridview()
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                if (ds.Tables.Contains("NhaXuatBan"))
                {
                    ds.Tables["NhaXuatBan"].Clear();
                }

                string str = "select * from NhaXuatBan";
                SqlDataAdapter da_NXB = new SqlDataAdapter(str, con);
                da_NXB.Fill(ds, "NhaXuatBan");
                dataGridView1.DataSource = ds.Tables["NhaXuatBan"];

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load danh sách: " + ex.Message, "Thông báo");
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

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            button2.Enabled = button3.Enabled = button4.Enabled = false;
            button1.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button4.Enabled = true;
            button1.Enabled = false;

            dataGridView1.AllowUserToAddRows = true;
            dataGridView1.ReadOnly = false;

            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                dataGridView1.Rows[i].ReadOnly = true;
            }

            dataGridView1.FirstDisplayedScrollingRowIndex = dataGridView1.Rows.Count - 1;

            button2.Enabled = button3.Enabled = false;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                if (button4.Enabled == false)
                {
                    button2.Enabled = button3.Enabled = true;
                }
            }
            else
            {
                button2.Enabled = button3.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.", "Thông báo");
                return;
            }

            if (MessageBox.Show("Bạn có muốn xóa", "Xác nhận Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    int index = dataGridView1.CurrentRow.Index;
                    ds.Tables["NhaXuatBan"].Rows[index].Delete();

                    button4_Click(sender, e);

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Thông báo");
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button4.Enabled = true;
            button1.Enabled = false;

            dataGridView1.ReadOnly = false;
            dataGridView1.AllowUserToAddRows = false;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                dataGridView1.Rows[i].ReadOnly = false;
            }

            dataGridView1.Columns[0].ReadOnly = true;

            button2.Enabled = button1.Enabled = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlDataAdapter da_NXB = new SqlDataAdapter("select * from NhaXuatBan", con);
                SqlCommandBuilder cmb = new SqlCommandBuilder(da_NXB);

                da_NXB.Update(ds, "NhaXuatBan");

                MessageBox.Show("Lưu thành công");

                button4.Enabled = false;
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                button1.Enabled = true;
                button2.Enabled = button3.Enabled = false;

                load_datagridview();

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

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r;
            r = MessageBox.Show("Bạn muốn thoát", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

            if (r == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}