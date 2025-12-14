using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO; // Thư viện quan trọng để xử lý file và đường dẫn

namespace DocGia
{
    public partial class formChiTietSach : Form
    {
        
        public formChiTietSach(string ma, string ten, string tg, string nxb, string sl, string tenAnhTuSQL)
        {
            InitializeComponent();

            // Gọi hàm load dữ liệu
            LoadChiTiet(ma, ten, tg, nxb, sl);

            // Gán sự kiện cho nút Đóng
            this.btnDong.Click += BtnDong_Click1;
        }

        private void BtnDong_Click1(object sender, EventArgs e)
        {
            this.Close();
        }

        

        private void LoadChiTiet(string ma, string ten, string tg, string nxb, string sl)
        {
            // ---------------------------------------------------------
            // 1. XỬ LÝ TEXT VÀ TRẠNG THÁI
            // ---------------------------------------------------------

            // Reset ảnh cũ để giải phóng bộ nhớ
            if (picBiaSach.Image != null)
            {
                picBiaSach.Image.Dispose();
                picBiaSach.Image = null;
            }

            // Gán thông tin chữ lên giao diện
            lblMaSach.Text = ma;
            lblTenSach.Text = ten;
            lblTacGia.Text = tg;
            lblNXB.Text = nxb;
            lblSoLuong.Text = sl;

            // Xử lý logic trạng thái (Còn hàng / Hết hàng)
            int soLuongInt = 0;
            if (int.TryParse(sl, out soLuongInt) && soLuongInt > 0)
            {
                lblTrangThai.Text = "Có thể mượn ngay";
                lblTrangThai.ForeColor = Color.Green;
            }
            else
            {
                lblTrangThai.Text = "Tạm hết sách";
                lblTrangThai.ForeColor = Color.Red;
            }

            // ---------------------------------------------------------
            // 2. XỬ LÝ ẢNH (TỰ ĐỘNG THEO MÃ SÁCH)
            // ---------------------------------------------------------

            try
            {
                // Bước A: Tự tạo tên file dựa trên Mã Sách
                // Ví dụ: ma = "S001" -> tenFile = "S001.jpg"
                string tenFile = ma.Trim() + ".jpg";

                // Bước B: Tạo đường dẫn tuyệt đối
                
                string folderPath = Path.Combine(Application.StartupPath, "Images");
                string fullPath = Path.Combine(folderPath, tenFile);


                // Bước C: Kiểm tra và load ảnh an toàn (Dùng MemoryStream)
                if (File.Exists(fullPath))
                {
                    byte[] imageBytes = File.ReadAllBytes(fullPath);
                    using (var ms = new MemoryStream(imageBytes))
                    {
                        picBiaSach.Image = new Bitmap(ms);
                    }
                    picBiaSach.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    // Nếu không có ảnh trùng mã sách -> Để trống hoặc load ảnh mặc định
                    picBiaSach.Image = null;
                }
            }
            catch (Exception ex)
            {
                // Gặp lỗi thì thông báo nhẹ và để trống hình
                MessageBox.Show("Lỗi hiển thị ảnh: " + ex.Message);
                picBiaSach.Image = null;
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}