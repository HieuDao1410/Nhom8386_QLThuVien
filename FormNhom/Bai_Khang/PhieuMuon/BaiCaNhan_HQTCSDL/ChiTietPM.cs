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
    public partial class ChiTietPM : Form
    {
        private SqlConnection conn;
        private PhieuMuonDTO phieuMuonData;

        public ChiTietPM(SqlConnection dbConnection, PhieuMuonDTO pmData)
        {
            InitializeComponent();
            conn = dbConnection;
            phieuMuonData = pmData;

            txt_PM.Text = phieuMuonData.MaPM;
            txt_PM.ReadOnly = true;

            LoadComboboxes();

            dta_NgayTra.Value = DateTime.Today.AddDays(7);
            dta_NgayTra.MinDate = DateTime.Today.AddDays(1);
        }

        private void LoadComboboxes()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open(); // Cần mở kết nối ở đây nếu nó đóng

                string sqlSach = "SELECT MaSach, TenSach FROM Sach";
                SqlDataAdapter daSach = new SqlDataAdapter(sqlSach, conn);
                DataTable dtSach = new DataTable();
                daSach.Fill(dtSach);

                cbo_MaSach.DataSource = dtSach;
                cbo_MaSach.DisplayMember = "MaSach";
                cbo_MaSach.ValueMember = "MaSach";
                if (cbo_MaSach.Items.Count > 0) cbo_MaSach.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sách: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Thêm đóng kết nối sau khi LoadComboboxes
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            // ⭐ 1. KIỂM TRA THÔNG TIN CẦN THIẾT
            if (string.IsNullOrWhiteSpace(txt_ChiTietPM.Text) || cbo_MaSach.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng điền đầy đủ Mã Chi Tiết PM và chọn Mã Sách.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ⭐ 2. KIỂM TRA NGÀY TRẢ HỢP LỆ
            if (dta_NgayTra.Value.Date <= DateTime.Today)
            {
                MessageBox.Show("Ngày trả phải là một ngày sau ngày hiện tại.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lệnh này được giữ nguyên để tạo DTO trước khi lưu
            ChiTietPMDTO chiTietData = new ChiTietPMDTO
            {
                MaCTPM = txt_ChiTietPM.Text.Trim(),
                MaSach = cbo_MaSach.SelectedValue.ToString(),
                NgayTra = dta_NgayTra.Value,
                GhiChu = txt_GhiChu.Text.Trim()
            };
            phieuMuonData.ChiTietMuon.Add(chiTietData);


            SqlTransaction transaction = null;
            try
            {
                // Kết nối cần được mở trước khi bắt đầu transaction
                if (conn.State == ConnectionState.Closed) conn.Open();
                transaction = conn.BeginTransaction();

                // ... (Lưu Phiếu Mượn chính - Giữ nguyên) ...
                string sqlPM = "INSERT INTO dbo.PhieuMuon (MaPhieuMuon, MaNV, MaDocGia, NgayMuon, TinhTrang) VALUES (@MaPM, @MaNV, @MaDocGia, @NgayMuon, @TinhTrang)";
                SqlCommand cmdPM = new SqlCommand(sqlPM, conn, transaction);
                cmdPM.Parameters.AddWithValue("@MaPM", phieuMuonData.MaPM);
                cmdPM.Parameters.AddWithValue("@MaNV", phieuMuonData.MaNV);
                cmdPM.Parameters.AddWithValue("@MaDocGia", phieuMuonData.MaDG);
                cmdPM.Parameters.AddWithValue("@NgayMuon", phieuMuonData.NgayMuon);
                cmdPM.Parameters.AddWithValue("@TinhTrang", phieuMuonData.TinhTrang);
                cmdPM.ExecuteNonQuery();

                // ... (Lưu Chi Tiết Phiếu Mượn - Giữ nguyên) ...
                foreach (var ct in phieuMuonData.ChiTietMuon)
                {
                    string sqlCTPM = "INSERT INTO dbo.ChiTietPhieuMuon (MaCTPM, MaPhieuMuon, MaSach, NgayTra, GhiChu) VALUES (@MaCTPM, @MaPM, @MaSach, @NgayTra, @GhiChu)";
                    SqlCommand cmdCTPM = new SqlCommand(sqlCTPM, conn, transaction);
                    cmdCTPM.Parameters.AddWithValue("@MaCTPM", ct.MaCTPM);
                    cmdCTPM.Parameters.AddWithValue("@MaPM", phieuMuonData.MaPM);
                    cmdCTPM.Parameters.AddWithValue("@MaSach", ct.MaSach);

                    if (ct.NgayTra.HasValue)
                    {
                        cmdCTPM.Parameters.AddWithValue("@NgayTra", ct.NgayTra.Value);
                    }
                    else
                    {
                        cmdCTPM.Parameters.AddWithValue("@NgayTra", DBNull.Value);
                    }

                    cmdCTPM.Parameters.AddWithValue("@GhiChu", ct.GhiChu);
                    cmdCTPM.ExecuteNonQuery();
                }

                transaction.Commit();
                MessageBox.Show("Thêm Phiếu Mượn và Chi Tiết thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    transaction.Rollback();
                }

                MessageBox.Show("Lỗi khi lưu vào CSDL (Kiểm tra Khóa chính, Khóa ngoại, và trigger): " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
    }
}