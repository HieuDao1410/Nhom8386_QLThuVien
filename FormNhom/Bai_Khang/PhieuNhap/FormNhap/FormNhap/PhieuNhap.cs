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
    public partial class PhieuNhap : Form
    {
        private SqlConnection conn;
        public PhieuNhapDTO NewPhieuNhap { get; private set; }

        public PhieuNhap(SqlConnection dbConnection)
        {
            CultureInfo culture = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            InitializeComponent();
            conn = dbConnection; 
            SetupFormDefaults();
            LoadComboboxes();
        }

        private void SetupFormDefaults()
        {
            dta_NgayNhap.Value = DateTime.Now;
            dta_NgayNhap.Enabled = false;
        }

        private void LoadComboboxes()
        {
            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            {
                try
                {
                    connection.Open();

                    string sqlNCC = "SELECT MaNCC, TenNCC FROM NhaCungCap";
                    SqlDataAdapter daNCC = new SqlDataAdapter(sqlNCC, connection);
                    DataTable dtNCC = new DataTable();
                    daNCC.Fill(dtNCC);

                    cbo_MaNCC.DataSource = dtNCC;
                    cbo_MaNCC.DisplayMember = "MaNCC";
                    cbo_MaNCC.ValueMember = "MaNCC";
                    cbo_MaNCC.SelectedIndex = -1;

                    string sqlNV = "SELECT MaNV, TenNV FROM NhanVien";
                    SqlDataAdapter daNV = new SqlDataAdapter(sqlNV, connection);
                    DataTable dtNV = new DataTable();
                    daNV.Fill(dtNV);

                    cbo_MaNV.DataSource = dtNV;
                    cbo_MaNV.DisplayMember = "MaNV";
                    cbo_MaNV.ValueMember = "MaNV";
                    cbo_MaNV.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu Comboboxes: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btn_Continue_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_MaPN.Text) || cbo_MaNCC.SelectedValue == null || cbo_MaNV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng điền đầy đủ Mã Phiếu Nhập, Mã NCC và Mã Nhân Viên.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NewPhieuNhap = new PhieuNhapDTO
            {
                MaPN = txt_MaPN.Text.Trim(),
                MaNCC = cbo_MaNCC.SelectedValue.ToString(),
                MaNV = cbo_MaNV.SelectedValue.ToString(),
                NgayNhap = dta_NgayNhap.Value.Date,
            };

            try
            {
                ChiTietPN frmCTPN = new ChiTietPN(conn, NewPhieuNhap);

                this.Hide();
                DialogResult result = frmCTPN.ShowDialog();
                this.Show();

                if (result == DialogResult.OK)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    NewPhieuNhap = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở Form Chi Tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}