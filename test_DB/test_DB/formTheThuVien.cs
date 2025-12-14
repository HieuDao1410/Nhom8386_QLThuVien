using System;
using System.Windows.Forms;

namespace test_DB
{
    public partial class formTheThuVien : Form
    {
        XuLy db = new XuLy();
        bool isEdit = false; // Biến cờ: false = Thêm, true = Sửa

        // --- CONSTRUCTOR 1: Dùng cho nút THÊM ---
        public formTheThuVien()
        {
            InitializeComponent();

            isEdit = false;
            this.Text = "Thêm Thẻ Thư Viện";
            btn_Luu.Text = "Thêm mới";

            // Mặc định ngày hết hạn là 1 năm sau ngày bắt đầu
            dtp_NgayBD.Value = DateTime.Now;
            dtp_NgayHH.Value = DateTime.Now.AddYears(1);
        }

        // --- CONSTRUCTOR 2: Dùng cho nút SỬA ---
        public formTheThuVien(string ma, string ngayBD, string ngayHH, string ghiChu)
        {
            InitializeComponent();

            isEdit = true;
            this.Text = "Cập Nhật Thẻ Thư Viện";
            btn_Luu.Text = "Lưu thay đổi";

            // Đổ dữ liệu cũ lên form
            txt_MaThe.Text = ma;
            txt_GhiChu.Text = ghiChu;

            // Chuyển chuỗi string sang DateTime để gán vào DateTimePicker
            try
            {
                dtp_NgayBD.Value = DateTime.Parse(ngayBD);
                dtp_NgayHH.Value = DateTime.Parse(ngayHH);
            }
            catch
            {
                // Phòng trường hợp dữ liệu ngày bị lỗi
                dtp_NgayBD.Value = DateTime.Now;
                dtp_NgayHH.Value = DateTime.Now;
            }

            // Khóa mã thẻ (Không cho sửa khóa chính)
            txt_MaThe.Enabled = false;
        }

        // --- SỰ KIỆN FORM LOAD (Gán sự kiện click) ---
        private void formTheThuVien_Load(object sender, EventArgs e)
        {
            // Nếu bạn chưa gán sự kiện trong Design thì gán ở đây, nếu gán rồi thì bỏ qua
            this.btn_Luu.Click += Btn_Luu_Click;
            this.btn_Dong.Click += Btn_Dong_Click;
        }

        // --- XỬ LÝ NÚT LƯU ---
        private void Btn_Luu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dữ liệu
            if (string.IsNullOrEmpty(txt_MaThe.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã thẻ!");
                return;
            }
            if (dtp_NgayHH.Value < dtp_NgayBD.Value)
            {
                MessageBox.Show("Ngày hết hạn không được nhỏ hơn ngày bắt đầu!");
                return;
            }

            bool ketQua = false;

            // 2. Gọi hàm xử lý
            if (isEdit == false)
            {
                // THÊM MỚI
                ketQua = db.ThemTheTV(
                    txt_MaThe.Text,
                    dtp_NgayBD.Value,
                    dtp_NgayHH.Value,
                    txt_GhiChu.Text
                );
            }
            else
            {
                // CẬP NHẬT
                ketQua = db.SuaTheTV(
                    txt_MaThe.Text,
                    dtp_NgayBD.Value,
                    dtp_NgayHH.Value,
                    txt_GhiChu.Text
                );
            }

            // 3. Thông báo
            if (ketQua)
            {
                MessageBox.Show("Thao tác thành công!");
                this.DialogResult = DialogResult.OK; // Báo OK cho Form1
                this.Close();
            }
            else
            {
                MessageBox.Show("Thao tác thất bại!");
            }
        }

        private void Btn_Dong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}