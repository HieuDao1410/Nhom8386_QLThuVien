using System;
using System.Windows.Forms;

namespace test_DB
{
    public partial class formDocGia : Form
    {
        XuLy db = new XuLy();
        bool isEdit = false; // Biến xác định trạng thái: False = Thêm, True = Sửa

        // --- TRƯỜNG HỢP 1: MỞ FORM ĐỂ THÊM MỚI ---
        public formDocGia()
        {
            InitializeComponent();
            KhoiTaoCombobox();

            isEdit = false; // Đánh dấu là đang thêm
            this.Text = "Thêm Độc Giả Mới";

            // Đổi tên nút để người dùng dễ hiểu
            btn_Luu.Text = "Thêm mới";

            // Đảm bảo ô Mã ĐG được nhập
            txt_MaDG.Enabled = true;
        }

        // --- TRƯỜNG HỢP 2: MỞ FORM ĐỂ SỬA (Nhận dữ liệu từ Form1) ---
        public formDocGia(string ma, string ten, string gt, string dc, string maThe)
        {
            InitializeComponent();
            this.Load += FormDocGia_Load;
            KhoiTaoCombobox();

            isEdit = true; // Đánh dấu là đang sửa
            this.Text = "Sửa Thông Tin Độc Giả";

            // Đổi tên nút
            btn_Luu.Text = "Lưu thay đổi";


            // Đổ dữ liệu cũ vào các ô
            txt_MaDG.Text = ma;
            txt_TenDG.Text = ten;
            txt_DiaChi.Text = dc;
            cbo_MaTheTV.Text = maThe;

            // Chọn giới tính tương ứng
            if (gt.Trim() == "M") cboGioiTinh_f.SelectedIndex = 0;
            else cboGioiTinh_f.SelectedIndex = 1;

            // KHÓA MÃ: Khi sửa thì không được đổi mã độc giả (khóa chính)
            txt_MaDG.Enabled = false;
        }

        private void FormDocGia_Load(object sender, EventArgs e)
        {
            cbo_MaTheTV.DataSource = db.LayDanhSachMaThe();
            cbo_MaTheTV.DisplayMember = "MaTheTV"; // Hiện mã thẻ lên
            cbo_MaTheTV.ValueMember = "MaTheTV";
        }

        // Hàm phụ để khởi tạo Combobox và gán sự kiện
        void KhoiTaoCombobox()
        {
            cboGioiTinh_f.Items.Clear();
            cboGioiTinh_f.Items.Add("M");
            cboGioiTinh_f.Items.Add("F");
            cboGioiTinh_f.SelectedIndex = 0;

            // Gán sự kiện click cho các nút
            this.btn_Dong.Click += Btn_Dong_Click;
            this.btn_Luu.Click += Btn_Luu_Click; // Sự kiện quan trọng nhất
        }

        // --- XỬ LÝ NÚT LƯU (DÙNG CHUNG CHO CẢ THÊM VÀ SỬA) ---
        private void Btn_Luu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra rỗng
            if (string.IsNullOrEmpty(txt_MaDG.Text) || string.IsNullOrEmpty(txt_TenDG.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã và Tên độc giả!");
                return;
            }

            bool ketQua = false;

            // 2. Kiểm tra xem đang ở chế độ nào để gọi hàm tương ứng
            if (isEdit == false)
            {
                // Gọi hàm THÊM
                ketQua = db.ThemDocGia(
                    txt_MaDG.Text,
                    txt_TenDG.Text,
                    cboGioiTinh_f.SelectedItem.ToString(),
                    txt_DiaChi.Text,
                    cbo_MaTheTV.Text
                );
            }
            else
            {
                // Gọi hàm SỬA
                ketQua = db.CapNhatDocGia(
                    txt_MaDG.Text,
                    txt_TenDG.Text,
                    cboGioiTinh_f.SelectedItem.ToString(),
                    txt_DiaChi.Text,
                    cbo_MaTheTV.Text
                );
            }

            // 3. Thông báo kết quả
            if (ketQua)
            {
                MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK; // Báo về Form1 là đã xong
                this.Close();
            }
            else
            {
                MessageBox.Show("Lưu thất bại! Hãy kiểm tra lại mã hoặc kết nối.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btn_Dong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}