using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;

namespace WindowsFormsApp1
{
    public partial class FormSach : Form
    {
        // Sử dụng Windows Authentication
        string connectionString = "Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;";

        private bool isFormLoaded = false;

        public FormSach()
        {
            // Thiết lập Culture cho định dạng ngày tháng (dd/MM/yyyy)
            CultureInfo culture = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            InitializeComponent();

            // Áp dụng các style ngay khi khởi tạo
            ApplyVisualStyles();
        }

        void ApplyVisualStyles()
        {
            this.BackColor = SystemColors.ControlLight;
            groupBox1.BackColor = Color.White;
            groupBox2.BackColor = Color.White;

            // Thiết lập màu và font cho các nút CRUD
            button_add.BackColor = Color.ForestGreen;
            button_add.ForeColor = Color.White;
            button_add.Font = new Font(button_add.Font, FontStyle.Bold);

            button_delete.BackColor = Color.Firebrick;
            button_delete.ForeColor = Color.White;
            button_delete.Font = new Font(button_delete.Font, FontStyle.Bold);

            // Đảm bảo nút SỬA bắt đầu ở trạng thái THÊM (Màu Đỏ)
            button_edit.BackColor = Color.Red;
            button_edit.ForeColor = Color.White;
            button_edit.Font = new Font(button_edit.Font, FontStyle.Bold);

            button_save.BackColor = Color.RoyalBlue;
            button_save.ForeColor = Color.White;
            button_save.Font = new Font(button_save.Font, FontStyle.Bold);

            button_close.BackColor = Color.LightGray;
            button_close.Font = new Font(button_close.Font, FontStyle.Bold);

            dataGridView1.BackgroundColor = Color.WhiteSmoke;
        }

        private void FormSach_Load(object sender, EventArgs e)
        {
            LoadDataGridView();

            FillComboBox("SELECT MaTacGia, TenTacGia FROM TacGia", comboBox_TG, "TenTacGia", "MaTacGia");
            FillComboBox("SELECT MaLoai, TenLoai FROM Loai", comboBox_loai, "TenLoai", "MaLoai");
            FillComboBox("SELECT MaNXB, TenNXB FROM NhaXuatBan", comboBox_NXB, "TenNXB", "MaNXB");

            SetUpControls();

            LoadComboBoxSearchLoai();

            isFormLoaded = true;
        }

        void SetUpControls()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;

            dateTimePicker_date.Format = DateTimePickerFormat.Custom;
            dateTimePicker_date.CustomFormat = "dd/MM/yyyy";
            dateTimePicker_date.MaxDate = DateTime.Now;

            numericUpDown_SL.Maximum = int.MaxValue;
            numericUpDown_SL.Value = 1;

            button_save.Enabled = false;
            button_delete.Enabled = false;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        void LoadDataGridView()
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    string query = "SELECT * FROM Sach";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        void FillComboBox(string query, ComboBox cbo, string displayMember, string valueMember)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cbo.DataSource = dt;
                    cbo.DisplayMember = displayMember;
                    cbo.ValueMember = valueMember;
                    cbo.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi load ComboBox: {ex.Message}");
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
            {
                if (button_edit.BackColor != Color.RoyalBlue) button_delete.Enabled = false;
                return;
            }

            try
            {
                if (button_edit.BackColor == Color.RoyalBlue) // Kiểm tra: Chỉ đổ dữ liệu khi đang ở chế độ SỬA (Màu Xanh/RoyalBlue)
                {
                    DataGridViewRow row = dataGridView1.CurrentRow;

                    textBox_maS.Text = row.Cells[0].Value.ToString();
                    textBox_tenS.Text = row.Cells[1].Value.ToString();

                    comboBox_loai.SelectedValue = row.Cells[2].Value == DBNull.Value ? null : row.Cells[2].Value;
                    comboBox_NXB.SelectedValue = row.Cells[3].Value == DBNull.Value ? null : row.Cells[3].Value;
                    comboBox_TG.SelectedValue = row.Cells[4].Value == DBNull.Value ? null : row.Cells[4].Value;

                    if (DateTime.TryParse(row.Cells[5].Value.ToString(), out DateTime dt))
                    {
                        dateTimePicker_date.Value = dt;
                    }

                    if (row.Cells[6].Value != null && row.Cells[6].Value != DBNull.Value)
                    {
                        numericUpDown_SL.Value = Convert.ToDecimal(row.Cells[6].Value);
                    }
                }

                button_delete.Enabled = true;
            }
            catch (Exception)
            {
            }
        }

        private void button_add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_maS.Text)) { MessageBox.Show("Chưa nhập mã sách"); return; }
            if (string.IsNullOrWhiteSpace(textBox_tenS.Text)) { MessageBox.Show("Chưa nhập tên sách"); return; }

            string sql = "INSERT INTO Sach (MaSach, TenSach, MaLoai, MaNXB, MaTacGia, NamXB, SoLuong, HinhAnh) VALUES (@ms, @tens, @ml, @manxb, @matg, @namxb, @sl, '')";

            ExecuteQuery(sql, "Thêm");
            ResetControls();
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_maS.Text)) { MessageBox.Show("Chưa nhập mã sách"); return; }
            if (string.IsNullOrWhiteSpace(textBox_tenS.Text)) { MessageBox.Show("Chưa nhập tên sách"); return; }

            string sql = "UPDATE Sach SET TenSach=@tens, MaLoai=@ml, MaNXB=@manxb, MaTacGia=@matg, NamXB=@namxb, SoLuong=@sl WHERE MaSach=@ms WHERE MaSach=@ms";

            ExecuteQuery(sql, "Cập nhật");
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox_maS.Text) && dataGridView1.CurrentRow != null)
            {
                textBox_maS.Text = dataGridView1.CurrentRow.Cells["MaSach"].Value.ToString();
            }

            if (string.IsNullOrEmpty(textBox_maS.Text))
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa.", "Cảnh báo");
                return;
            }

            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Sach WHERE MaSach = @ms", con);
                    cmd.Parameters.AddWithValue("@ms", textBox_maS.Text);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        LoadDataGridView();
                        ResetControls();
                        MessageBox.Show("Xóa thành công");
                    }
                    catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
                }
            }
        }

        private void ExecuteQuery(string sql, string actionName)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        object maLoai = comboBox_loai.SelectedValue ?? DBNull.Value;
                        object maNXB = comboBox_NXB.SelectedValue ?? DBNull.Value;
                        object maTG = comboBox_TG.SelectedValue ?? DBNull.Value;

                        cmd.Parameters.AddWithValue("@ms", textBox_maS.Text.Trim());
                        cmd.Parameters.AddWithValue("@tens", textBox_tenS.Text.Trim());
                        cmd.Parameters.AddWithValue("@ml", maLoai);
                        cmd.Parameters.AddWithValue("@manxb", maNXB);
                        cmd.Parameters.AddWithValue("@matg", maTG);
                        cmd.Parameters.AddWithValue("@namxb", dateTimePicker_date.Value);
                        cmd.Parameters.AddWithValue("@sl", numericUpDown_SL.Value);

                        cmd.ExecuteNonQuery();
                    }
                }
                LoadDataGridView();
                MessageBox.Show(actionName + " thành công!");

                if (actionName == "Cập nhật")
                {
                    button_edit_Click(this.button_edit, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi {actionName}: {ex.Message}");
            }
        }

        private void button_edit_Click(object sender, EventArgs e)
        {
            // Kiểm tra màu: Màu Đỏ (THÊM) -> Chuyển sang SỬA (RoyalBlue)
            if (button_edit.BackColor == Color.Red)
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn sách cần sửa trên bảng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                textBox_maS.Enabled = false;
                button_edit.BackColor = Color.RoyalBlue; // MÀU SỬA
                button_add.Enabled = button_delete.Enabled = false;
                button_save.Enabled = true;

                MessageBox.Show("Đã **BẬT** chế độ chỉnh sửa. Dữ liệu sách đang chọn đã được nạp lên ô nhập liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dataGridView1_SelectionChanged(sender, EventArgs.Empty);
            }
            else
            {
                // Màu RoyalBlue (SỬA) -> Chuyển về THÊM (Màu Đỏ)
                textBox_maS.Enabled = true;
                button_edit.BackColor = Color.Red; // MÀU THÊM
                button_add.Enabled = true;
                button_save.Enabled = false;
                button_delete.Enabled = true;

                ResetControls();

                MessageBox.Show("Đã **TẮT** chế độ chỉnh sửa. Bạn có thể nhập thông tin sách mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        void ResetControls()
        {
            textBox_maS.Clear();
            textBox_tenS.Clear();
            numericUpDown_SL.Value = 1;
            dateTimePicker_date.Value = (DateTime.Today);
            comboBox_loai.SelectedIndex = -1;
            comboBox_NXB.SelectedIndex = -1;
            comboBox_TG.SelectedIndex = -1;
        }

        void LoadComboBoxSearchLoai()
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    string str = "SELECT MaLoai, TenLoai FROM Loai";
                    SqlDataAdapter da_L = new SqlDataAdapter(str, con);
                    DataTable dtLoai = new DataTable();
                    da_L.Fill(dtLoai);

                    DataRow allRow = dtLoai.NewRow();
                    allRow["MaLoai"] = DBNull.Value;
                    allRow["TenLoai"] = "--- Tất cả Loại Sách ---";
                    dtLoai.Rows.InsertAt(allRow, 0);

                    comboBox_search_loai.DataSource = dtLoai;
                    comboBox_search_loai.DisplayMember = "TenLoai";
                    comboBox_search_loai.ValueMember = "MaLoai";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load combobox tìm kiếm (Loai): " + ex.Message, "Thông báo");
            }
        }

        void SearchBooks(string keyword, object maLoai)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string query = "SELECT * FROM Sach WHERE 1 = 1";

                    if (!string.IsNullOrEmpty(keyword))
                    {
                        query += " AND TenSach LIKE N'%' + @kw + '%'";
                    }

                    if (maLoai != DBNull.Value && maLoai != null)
                    {
                        query += " AND MaLoai = @ml";
                    }

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    da.SelectCommand.Parameters.AddWithValue("@kw", keyword);
                    if (maLoai != DBNull.Value && maLoai != null)
                    {
                        da.SelectCommand.Parameters.AddWithValue("@ml", maLoai);
                    }

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        void PerformSearch()
        {
            string keyword = textBox_search.Text.Trim();
            object maLoai = comboBox_search_loai.SelectedValue;

            bool isMaLoaiAll = (maLoai == null || maLoai == DBNull.Value);

            if (string.IsNullOrEmpty(keyword) && isMaLoaiAll)
            {
                LoadDataGridView();
            }
            else
            {
                SearchBooks(keyword, maLoai);
            }
        }

        private void textBox_search_TextChanged(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void comboBox_search_loai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded)
            {
                return;
            }

            if (comboBox_search_loai.SelectedValue != null)
            {
                PerformSearch();
            }
        }

        private void button_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormSach_FormClosing(object sender, FormClosingEventArgs e)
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