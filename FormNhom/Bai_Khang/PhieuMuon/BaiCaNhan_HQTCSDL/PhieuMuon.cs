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
    public partial class PhieuMuon : Form
    {
        private SqlConnection conn;
        public PhieuMuonDTO NewPhieuMuon { get; private set; }
        public PhieuMuon(SqlConnection dbConnection)
        {
            InitializeComponent();
            conn = dbConnection;
            LoadComboboxes();
            dta_NgayMuon.Value = DateTime.Now;
        }
        private void LoadComboboxes()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                string sqlNV = "SELECT MaNV, TenNV FROM NhanVien";
                SqlDataAdapter daNV = new SqlDataAdapter(sqlNV, conn);
                DataTable dtNV = new DataTable();
                daNV.Fill(dtNV);

                cbo_MaNV.DataSource = dtNV;
                cbo_MaNV.DisplayMember = "MaNV";
                cbo_MaNV.ValueMember = "MaNV";
                if (cbo_MaNV.Items.Count > 0) cbo_MaNV.SelectedIndex = -1;

                string sqlDG = "SELECT MaDocGia, TenDG FROM DocGia";
                SqlDataAdapter daDG = new SqlDataAdapter(sqlDG, conn);
                DataTable dtDG = new DataTable();
                daDG.Fill(dtDG);

                cbo_MaDG.DataSource = dtDG;
                cbo_MaDG.DisplayMember = "MaDocGia";
                cbo_MaDG.ValueMember = "MaDocGia";
                if (cbo_MaDG.Items.Count > 0) cbo_MaDG.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu Comboboxes: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btn_Continue_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_MaPM.Text) || cbo_MaNV.SelectedValue == null || cbo_MaDG.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng điền đầy đủ Mã Phiếu Mượn, Mã Nhân Viên và Mã Độc Giả.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Tạo đối tượng Phiếu Mượn DTO. Constructor sẽ khởi tạo list.
            NewPhieuMuon = new PhieuMuonDTO
            {
                MaPM = txt_MaPM.Text.Trim(),
                MaNV = cbo_MaNV.SelectedValue.ToString(),
                MaDG = cbo_MaDG.SelectedValue.ToString(),
                NgayMuon = dta_NgayMuon.Value, 
                TinhTrang = txt_TinhTrang.Text.Trim()
            };

            // 3. Mở Form Chi Tiết Phiếu Mượn
            ChiTietPM frmCTPM = new ChiTietPM(conn, NewPhieuMuon);

            this.Hide(); 
            frmCTPM.ShowDialog(); 

            // 4. Kiểm tra kết quả sau khi Form Chi Tiết đóng
            if (frmCTPM.DialogResult == DialogResult.OK)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                this.Show(); 
                NewPhieuMuon = null; 
            }
        }
    }
}
