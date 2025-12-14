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

namespace BaiCaNhan_HQTCSDL
{
    public partial class QLPhieuMuon : Form
    {
        SqlConnection conn;
        DataSet ds_QLTV = new DataSet();
        SqlDataAdapter da_PhieuMuon;
        SqlCommandBuilder cmb_PhieuMuon;
        string currentTableName = string.Empty;

        public QLPhieuMuon()
        {
            InitializeComponent();
            // CHUỖI KẾT NỐI: Đảm bảo khớp với tài khoản CSDL có phân quyền
            conn = new SqlConnection("Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True;");
        }

        public void LoadComboBoxBang()
        {
            // Danh sách các bảng chính
            string[] tableNames = {
                "------Chọn bảng muốn xem dữ liệu------",
                "PhieuMuon",
                "NhanVien",
                "DocGia",
                "Sach",
                "ChiTietPhieuMuon"
            };
            cbo_BangLienQuan.DataSource = tableNames;
            cbo_BangLienQuan.SelectedIndex = 0;
        }

        // Hàm này được chỉnh sửa để chỉ SELECT các cột đã được cấp quyền cho NhanVien và DocGia
        public void LoadDuLieuDataGrid(string tableName)
        {
            try
            {
                if (ds_QLTV.Tables.Contains(tableName))
                {
                    ds_QLTV.Tables[tableName].Clear();
                }
                string strsel;
                if (tableName == "DocGia")
                {
                    strsel = "SELECT MaDocGia, TenDG FROM DocGia";
                }
                else if (tableName == "NhanVien")
                {
                    strsel = "SELECT MaNV, TenNV FROM NhanVien";
                }
                else
                {
                    strsel = "SELECT * FROM " + tableName;
                }

                SqlDataAdapter da = new SqlDataAdapter(strsel, conn);

                if (tableName == "PhieuMuon")
                {
                    da_PhieuMuon = da;
                    cmb_PhieuMuon = new SqlCommandBuilder(da_PhieuMuon);
                }

                da.Fill(ds_QLTV, tableName);
                dataGrid.DataSource = ds_QLTV.Tables[tableName];

                currentTableName = tableName;
                SetPermissions(tableName == "PhieuMuon");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu cho bảng " + tableName + ": " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---

        private void SetPermissions(bool isPhieuMuonTable)
        {
            // Bật/tắt các nút CRUD
            btn_Them.Enabled = isPhieuMuonTable;
            btn_Xoa.Enabled = isPhieuMuonTable;
            btn_Sua.Enabled = isPhieuMuonTable;

            // DataGridView luôn ở chế độ chỉ đọc khi Load/Reload
            dataGrid.ReadOnly = true;
            dataGrid.AllowUserToAddRows = false;
            dataGrid.AllowUserToDeleteRows = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadComboBoxBang();
            btn_QuayLai.Enabled = true;
            SetPermissions(false);
        }

        private void cbo_BangLienQuan_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedTable = cbo_BangLienQuan.SelectedItem.ToString();

            if (selectedTable.Contains("------"))
            {
                dataGrid.DataSource = null;
                currentTableName = string.Empty;
                SetPermissions(false);
            }
            else
            {
                LoadDuLieuDataGrid(selectedTable);
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (currentTableName != "PhieuMuon") return;
            PhieuMuon frmPM = new PhieuMuon(conn);
            this.Hide();
            DialogResult result = frmPM.ShowDialog();

            if (result == DialogResult.OK)
            {
                LoadDuLieuDataGrid("PhieuMuon");
            }
            this.Show();
            SetPermissions(true);
            dataGrid.ReadOnly = true;
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (currentTableName != "PhieuMuon") return;

            dataGrid.ReadOnly = false;
            dataGrid.AllowUserToAddRows = false;

            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;
            btn_Them.Enabled = false;

            for (int i = 0; i < dataGrid.Rows.Count; i++)
            {
                if (!dataGrid.Rows[i].IsNewRow)
                {
                    dataGrid.Rows[i].ReadOnly = false;
                    // Giả định cột MaPhieuMuon là cột khóa chính
                    if (dataGrid.Columns.Contains("MaPhieuMuon"))
                    {
                        dataGrid.Rows[i].Cells["MaPhieuMuon"].ReadOnly = true;
                    }
                }
            }
            MessageBox.Show("Đã chuyển sang chế độ SỬA. Dữ liệu có thể chỉnh sửa trực tiếp trên lưới. Nhấn 'Lưu' để ghi nhận thay đổi.", "Thông báo Sửa", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // File: Form1.cs (Sửa lại sự kiện btn_Xoa_Click)

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (currentTableName != "PhieuMuon")
            {
                MessageBox.Show("Chỉ có thể Xóa dữ liệu trong bảng Phiếu Mượn.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa Phiếu Mượn này?", "Xác nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            // Lấy MaPhieuMuon của dòng đang chọn
            string maPM = dataGrid.SelectedRows[0].Cells["MaPhieuMuon"].Value.ToString();

            try
            {
                conn.Open();

                // ⭐ CHỈ CẦN 1 LỆNH DELETE: Database sẽ tự động xóa các Chi Tiết liên quan
                string sqlDeletePM = "DELETE FROM dbo.PhieuMuon WHERE MaPhieuMuon = @MaPM";
                SqlCommand cmdDeletePM = new SqlCommand(sqlDeletePM, conn);
                cmdDeletePM.Parameters.AddWithValue("@MaPM", maPM);

                int rowsAffected = cmdDeletePM.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Xóa Phiếu Mượn và các Chi Tiết liên quan thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy Phiếu Mượn để xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Tải lại dữ liệu sau khi xóa
                LoadDuLieuDataGrid("PhieuMuon");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa dữ liệu: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void btn_Xem_Click(object sender, EventArgs e)
        {
            if (currentTableName != "PhieuMuon") return;

            if (dataGrid.CurrentRow != null && !dataGrid.CurrentRow.IsNewRow)
            {
                try
                {
                    string maPhieuMuon = dataGrid.CurrentRow.Cells["MaPhieuMuon"].Value.ToString();
                    // Gọi hàm CSDL F_SO_NGAY_MUON
                    SqlCommand cmd = new SqlCommand("SELECT user_Khang.F_SO_NGAY_MUON(@MaPM)", conn);
                    cmd.Parameters.AddWithValue("@MaPM", maPhieuMuon);

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    conn.Close();

                    int soNgayDaMuon = Convert.ToInt32(result);

                    if (soNgayDaMuon == -1)
                    {
                        MessageBox.Show("Không tìm thấy Phiếu Mượn này.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        int maxDays = 30; // Giả sử quy định mượn là 30 ngày
                        if (soNgayDaMuon > maxDays)
                        {
                            // Quá hạn
                            MessageBox.Show("Phiếu mượn **" + maPhieuMuon + "** đã quá hạn **" + (soNgayDaMuon - maxDays).ToString() + "** ngày. Tổng số ngày đã mượn: " + soNgayDaMuon.ToString() + ".", "Cảnh báo Quá hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            // Trong hạn
                            int soNgayConLai = maxDays - soNgayDaMuon;
                            MessageBox.Show("Phiếu mượn **" + maPhieuMuon + "** còn **" + soNgayConLai.ToString() + "** ngày nữa là hết hạn (Tổng " + maxDays.ToString() + " ngày).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                    MessageBox.Show("Lỗi khi tính số ngày mượn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một Phiếu Mượn hợp lệ để xem thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_ThongKeNV_Click(object sender, EventArgs e)
        {
            if (dataGrid.CurrentRow == null || dataGrid.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn một Phiếu Mượn hợp lệ để thống kê nhân viên lập phiếu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNV = string.Empty;
            if (dataGrid.CurrentRow.Cells["MaNV"].Value != null)
            {
                maNV = dataGrid.CurrentRow.Cells["MaNV"].Value.ToString();
            }

            if (string.IsNullOrEmpty(maNV))
            {
                MessageBox.Show("Phiếu mượn đang chọn không có Mã Nhân Viên.", "Thiếu thông tin");
                return;
            }

            // 2. THỰC THI PROCEDURE
            try
            {
                SqlCommand cmd = new SqlCommand("P_THONG_KE_PHIEUMUON_BY_NV", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                conn.Open();
                da.Fill(dt);

                // 3. HIỂN THỊ KẾT QUẢ THỐNG KÊ
                if (dt.Rows.Count > 0)
                {
                    string tenNV = dt.Rows[0]["TenNV"] != DBNull.Value ? (string)dt.Rows[0]["TenNV"] : string.Empty;
                    string thongKe = "Thống kê phiếu mượn của NV: " + tenNV + " (" + maNV + ")\n\n";

                    foreach (DataRow row in dt.Rows)
                    {
                        string tinhTrang = row["TinhTrang"] != DBNull.Value ? (string)row["TinhTrang"] : "Không rõ";
                        int soLuong = row["SoLuongPhieu"] != DBNull.Value ? Convert.ToInt32(row["SoLuongPhieu"]) : 0;
                        thongKe += "Tình trạng '" + tinhTrang + "': " + soLuong.ToString() + " phiếu\n";
                    }
                    MessageBox.Show(thongKe, "Kết Quả Thống Kê", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Nhân viên " + maNV + " chưa tạo phiếu mượn nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi thống kê: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r;
            r = MessageBox.Show("Bạn có chắc muốn thoát?", "Thoát Ứng dụng", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (r == DialogResult.No)
                e.Cancel = true;
        }

        private void dataGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (currentTableName == "PhieuMuon" && dataGrid.SelectedRows.Count > 0)
            {
                btn_Sua.Enabled = true;
                btn_Xoa.Enabled = true;
            }
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (currentTableName != "PhieuMuon")
            {
                MessageBox.Show("Chỉ có thể Lưu/Cập nhật dữ liệu cho bảng Phiếu Mượn.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (da_PhieuMuon != null && cmb_PhieuMuon != null)
                {
                    int recordsUpdated = da_PhieuMuon.Update(ds_QLTV.Tables[currentTableName]);

                    MessageBox.Show("Đã cập nhật thành công {recordsUpdated} dòng dữ liệu vào bảng Phiếu Mượn.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGrid.ReadOnly = true; 
                    LoadDuLieuDataGrid(currentTableName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi Lưu dữ liệu (Update): " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}