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
using System.Globalization;
using System.Threading;

namespace FormNhap
{
    public partial class ChiTietPN : Form
    {
        private SqlConnection conn;
        private PhieuNhapDTO phieuNhapData;
        public ChiTietPN(SqlConnection dbConnection, PhieuNhapDTO pnData)
        {
            InitializeComponent();
            conn = dbConnection;
            phieuNhapData = pnData;

            SetupFormDefaults();
            LoadComboboxes();
        }

        public ChiTietPN() : this(new SqlConnection(), new PhieuNhapDTO()) { }

        private void SetupFormDefaults()
        {
            txt_PN.Text = phieuNhapData.MaPN;
            txt_PN.ReadOnly = true;
            this.Text = "Nhập Chi Tiết Phiếu Nhập";
        }

        private void LoadComboboxes()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                string sqlSach = "SELECT MaSach, TenSach FROM Sach";
                SqlDataAdapter daSach = new SqlDataAdapter(sqlSach, conn);
                DataTable dtSach = new DataTable();
                daSach.Fill(dtSach);

                cbo_MaSach.DataSource = dtSach;
                cbo_MaSach.DisplayMember = "MaSach";
                cbo_MaSach.ValueMember = "MaSach";
                cbo_MaSach.SelectedIndex = -1;
                cbo_MaSach.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cbo_MaSach.AutoCompleteSource = AutoCompleteSource.ListItems;
                cbo_MaSach.DropDownStyle = ComboBoxStyle.DropDown;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sách: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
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
            if (string.IsNullOrWhiteSpace(txt_ChiTietPN.Text) || cbo_MaSach.SelectedValue == null || string.IsNullOrWhiteSpace(txt_Gia.Text) || string.IsNullOrWhiteSpace(txt_GhiChu.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ Mã Chi Tiết PN, Mã Sách, Giá và Số lượng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txt_Gia.Text, out decimal gia) || gia <= 0)
            {
                MessageBox.Show("Giá nhập không hợp lệ hoặc phải lớn hơn 0.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txt_GhiChu.Text, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng nhập không hợp lệ hoặc phải lớn hơn 0.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            phieuNhapData.ChiTietNhap.Add(new ChiTietPNDTO
            {
                MaCTPN = txt_ChiTietPN.Text.Trim(),
                MaSach = cbo_MaSach.SelectedValue.ToString(),
                Gia = gia,
                SoLuong = soLuong
            });

            SqlTransaction transaction = null;
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                transaction = conn.BeginTransaction();

                string sqlPN = "INSERT INTO PhieuNhap (MaPhieuNhap, MaNCC, MaNV, NgayNhap) VALUES (@MaPN, @MaNCC, @MaNV, @NgayNhap)";
                SqlCommand cmdPN = new SqlCommand(sqlPN, conn, transaction);

                cmdPN.Parameters.AddWithValue("@MaPN", phieuNhapData.MaPN);
                cmdPN.Parameters.AddWithValue("@MaNCC", phieuNhapData.MaNCC);
                cmdPN.Parameters.AddWithValue("@MaNV", phieuNhapData.MaNV);
                cmdPN.Parameters.AddWithValue("@NgayNhap", phieuNhapData.NgayNhap);

                cmdPN.ExecuteNonQuery();

                foreach (var ct in phieuNhapData.ChiTietNhap)
                {
                    string sqlCTPN = "INSERT INTO ChiTietPhieuNhap (MaCTPN, MaPhieuNhap, MaSach, Gia, SoLuong) VALUES (@MaCTPN, @MaPN, @MaSach, @Gia, @SoLuong)";
                    SqlCommand cmdCTPN = new SqlCommand(sqlCTPN, conn, transaction);

                    cmdCTPN.Parameters.AddWithValue("@MaCTPN", ct.MaCTPN);
                    cmdCTPN.Parameters.AddWithValue("@MaPN", phieuNhapData.MaPN);
                    cmdCTPN.Parameters.AddWithValue("@MaSach", ct.MaSach);
                    cmdCTPN.Parameters.AddWithValue("@Gia", ct.Gia);
                    cmdCTPN.Parameters.AddWithValue("@SoLuong", ct.SoLuong);

                    cmdCTPN.ExecuteNonQuery();
                }

                transaction.Commit();
                MessageBox.Show("Thêm Phiếu Nhập và Chi Tiết thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    transaction.Rollback();
                }

                MessageBox.Show("Lỗi khi lưu vào CSDL: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);

                phieuNhapData.ChiTietNhap.RemoveAt(phieuNhapData.ChiTietNhap.Count - 1);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
    }
}