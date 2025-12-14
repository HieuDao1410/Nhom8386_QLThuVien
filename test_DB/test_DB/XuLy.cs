using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; // Thư viện SQL
using System.Data;

namespace test_DB
{
    public class XuLy
    {
        // Connection String từ code của bạn
        string _cnn = "Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;";
        SqlConnection sqlcnn;
        DataSet QL_THUVIEN1;

        public XuLy()
        {
            sqlcnn = new SqlConnection(_cnn);
            QL_THUVIEN1 = new DataSet();
        }

        // Hàm lấy dữ liệu lên Grid
        public DataTable LoadData(string tenBang)
        {
            try
            {
                if (sqlcnn.State == ConnectionState.Closed) sqlcnn.Open();

                string CauLenh = $"SELECT * FROM {tenBang}";
                SqlDataAdapter dataAdapter = new SqlDataAdapter(CauLenh, sqlcnn);

                // Xóa dữ liệu cũ trong Dataset để load mới
                if (QL_THUVIEN1.Tables.Contains(tenBang))
                    QL_THUVIEN1.Tables[tenBang].Clear();

                dataAdapter.Fill(QL_THUVIEN1, tenBang);
                return QL_THUVIEN1.Tables[tenBang];
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
                return null;
            }
        }

        // --- HÀM THÊM ĐỘC GIẢ (Dùng SQL trực tiếp cho an toàn) ---
        public bool ThemDocGia(string maDG, string tenDG, string gioiTinh, string diaChi, string maTheTV)
        {
            try
            {
                if (sqlcnn.State == ConnectionState.Closed) sqlcnn.Open();

                string sql = "INSERT INTO DocGia (MaDocGia, TenDG, GioiTinh, DiaChi, MaTheTV) " +
                             "VALUES (@MaDG, @TenDG, @GioiTinh, @DiaChi, @MaTheTV)";

                SqlCommand cmd = new SqlCommand(sql, sqlcnn);
                cmd.Parameters.AddWithValue("@MaDG", maDG);
                cmd.Parameters.AddWithValue("@TenDG", tenDG);
                cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                cmd.Parameters.AddWithValue("@MaTheTV", maTheTV);

                int kq = cmd.ExecuteNonQuery(); // Trả về số dòng bị ảnh hưởng
                return kq > 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi thêm: " + ex.Message);
                return false;
            }
        }

        // --- HÀM XÓA ĐỘC GIẢ ---
        public bool XoaDocGia(string maDG)
        {
            try
            {
                if (sqlcnn.State == ConnectionState.Closed) sqlcnn.Open();

                string sql = "DELETE FROM DocGia WHERE MaDocGia = @MaDG";
                SqlCommand cmd = new SqlCommand(sql, sqlcnn);
                cmd.Parameters.AddWithValue("@MaDG", maDG);

                int kq = cmd.ExecuteNonQuery();
                return kq > 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi xóa: " + ex.Message);
                return false;
            }
        }
        public bool CapNhatDocGia(string maDG, string tenDG, string gioiTinh, string diaChi, string maTheTV)
        {
            try
            {
                if (sqlcnn.State == System.Data.ConnectionState.Closed) sqlcnn.Open();

                // Cập nhật thông tin dựa theo MaDocGia (MaDocGia là khóa chính nên không được đổi)
                string sql = "UPDATE DocGia " +
                             "SET TenDG = @TenDG, GioiTinh = @GioiTinh, DiaChi = @DiaChi, MaTheTV = @MaTheTV " +
                             "WHERE MaDocGia = @MaDG";

                SqlCommand cmd = new SqlCommand(sql, sqlcnn);
                cmd.Parameters.AddWithValue("@MaDG", maDG);
                cmd.Parameters.AddWithValue("@TenDG", tenDG);
                cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                cmd.Parameters.AddWithValue("@MaTheTV", maTheTV);

                int kq = cmd.ExecuteNonQuery();
                return kq > 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi cập nhật: " + ex.Message);
                return false;
            }
            // --- THÊM THẺ ---
        }
public bool ThemTheTV(string ma, DateTime ngayBD, DateTime ngayHH, string ghiChu)
        {
            try
            {
                if (sqlcnn.State == ConnectionState.Closed) sqlcnn.Open();
                string sql = "INSERT INTO TheThuVien (MaTheTV, NgayBD, NgayHH, GhiChu) VALUES (@Ma, @BD, @HH, @GC)";
                SqlCommand cmd = new SqlCommand(sql, sqlcnn);
                cmd.Parameters.AddWithValue("@Ma", ma);
                cmd.Parameters.AddWithValue("@BD", ngayBD);
                cmd.Parameters.AddWithValue("@HH", ngayHH);
                cmd.Parameters.AddWithValue("@GC", ghiChu);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
        }

        // --- SỬA THẺ ---
        public bool SuaTheTV(string ma, DateTime ngayBD, DateTime ngayHH, string ghiChu)
        {
            try
            {
                if (sqlcnn.State == ConnectionState.Closed) sqlcnn.Open();
                string sql = "UPDATE TheThuVien SET NgayBD=@BD, NgayHH=@HH, GhiChu=@GC WHERE MaTheTV=@Ma";
                SqlCommand cmd = new SqlCommand(sql, sqlcnn);
                cmd.Parameters.AddWithValue("@Ma", ma);
                cmd.Parameters.AddWithValue("@BD", ngayBD);
                cmd.Parameters.AddWithValue("@HH", ngayHH);
                cmd.Parameters.AddWithValue("@GC", ghiChu);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
        }

        // --- XÓA THẺ ---
        public bool XoaTheTV(string ma)
        {
            // Lưu ý: Chỉ xóa được nếu thẻ này CHƯA được gán cho ai
            try
            {
                if (sqlcnn.State == ConnectionState.Closed) sqlcnn.Open();
                string sql = "DELETE FROM TheThuVien WHERE MaTheTV=@Ma";
                SqlCommand cmd = new SqlCommand(sql, sqlcnn);
                cmd.Parameters.AddWithValue("@Ma", ma);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                // Thường sẽ lỗi do ràng buộc khóa ngoại với bảng DocGia
                System.Windows.Forms.MessageBox.Show("Không thể xóa thẻ đang được sử dụng bởi độc giả!");
                return false;
            }
        }
        public DataTable LayDanhSachMaThe()
        {
            return LoadData("TheThuVien"); // Tận dụng hàm LoadData cũ
        }

    }
}