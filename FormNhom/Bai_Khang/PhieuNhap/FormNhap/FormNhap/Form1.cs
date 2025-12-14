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
    public partial class QuanLyPN : Form
    {
        SqlConnection conn;
        DataSet ds_QLTV = new DataSet();
        SqlDataAdapter da_PhieuNhap;
        SqlCommandBuilder cmb_PhieuNhap;
        string currentTableName = string.Empty;

        public QuanLyPN()
        {
            CultureInfo culture = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            InitializeComponent();
            conn = new SqlConnection("Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True");
        }

        public void LoadComboBoxBang()
        {
            string[] tableNames = {
                "------Chọn bảng muốn xem dữ liệu------",
                "PhieuNhap",
                "NhaCungCap",
                "ChiTietPhieuNhap",
                "Sach",
                "NhanVien"
            };
            cbo_BangLienQuan.DataSource = tableNames;
            cbo_BangLienQuan.SelectedIndex = 0;
        }

        public void LoadDuLieuDataGrid(string tableName)
        {
            try
            {
                if (ds_QLTV.Tables.Contains(tableName))
                {
                    ds_QLTV.Tables[tableName].Clear();
                }

                string strsel;
                if (tableName == "NhanVien")
                {
                    strsel = "SELECT MaNV, TenNV FROM NhanVien";
                }
                else
                {
                    strsel = "SELECT * FROM " + tableName;
                }

                SqlDataAdapter da = new SqlDataAdapter(strsel, conn);

                if (tableName == "PhieuNhap")
                {
                    da_PhieuNhap = da;
                    cmb_PhieuNhap = new SqlCommandBuilder(da_PhieuNhap);
                }

                da.Fill(ds_QLTV, tableName);
                dataGrid.DataSource = ds_QLTV.Tables[tableName];

                currentTableName = tableName;
                SetPermissions(tableName == "PhieuNhap");

                dataGrid.ReadOnly = true;
                dataGrid.AllowUserToAddRows = false;
                dataGrid.AllowUserToDeleteRows = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu cho bảng " + tableName + ": " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetPermissions(bool isPhieuNhapTable)
        {
            btn_Them.Enabled = isPhieuNhapTable;
            btn_Xoa.Enabled = isPhieuNhapTable;
            btn_Sua.Enabled = isPhieuNhapTable;
            btn_Luu.Enabled = false;
        }

        private void QuanLyPN_Load(object sender, EventArgs e)
        {
            LoadComboBoxBang();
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
            if (currentTableName != "PhieuNhap") return;

            PhieuNhap frmPN = new PhieuNhap(conn);

            this.Hide();
            DialogResult result = frmPN.ShowDialog();
            this.Show();

            if (result == DialogResult.OK)
            {
                LoadDuLieuDataGrid("PhieuNhap");
            }

            SetPermissions(true);
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (currentTableName != "PhieuNhap") return;

            btn_Luu.Enabled = true;
            btn_Them.Enabled = btn_Xoa.Enabled = btn_Sua.Enabled = false;

            dataGrid.ReadOnly = false;
            dataGrid.AllowUserToAddRows = false;

            for (int i = 0; i < dataGrid.Rows.Count; i++)
            {
                if (!dataGrid.Rows[i].IsNewRow)
                {
                    dataGrid.Rows[i].ReadOnly = false;
                    if (dataGrid.Columns.Contains("MaPhieuNhap"))
                    {
                        dataGrid.Rows[i].Cells["MaPhieuNhap"].ReadOnly = true;
                    }
                }
            }

            MessageBox.Show("Đã bật chế độ SỬA. Vui lòng chỉnh sửa trực tiếp trên lưới, sau đó nhấn LƯU CẬP NHẬT.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (currentTableName != "PhieuNhap")
            {
                MessageBox.Show("Chỉ có thể Xóa dữ liệu trong bảng Phiếu Nhập.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa Phiếu Nhập này (và các Chi Tiết liên quan)?", "Xác nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            string maPN = dataGrid.SelectedRows[0].Cells["MaPhieuNhap"].Value.ToString();

            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string sqlDeleteCTPN = "DELETE FROM ChiTietPhieuNhap WHERE MaPhieuNhap = @MaPN";
                    SqlCommand cmdDeleteCTPN = new SqlCommand(sqlDeleteCTPN, conn, transaction);
                    cmdDeleteCTPN.Parameters.AddWithValue("@MaPN", maPN);
                    cmdDeleteCTPN.ExecuteNonQuery();

                    string sqlDeletePN = "DELETE FROM PhieuNhap WHERE MaPhieuNhap = @MaPN";
                    SqlCommand cmdDeletePN = new SqlCommand(sqlDeletePN, conn, transaction);
                    cmdDeletePN.Parameters.AddWithValue("@MaPN", maPN);
                    cmdDeletePN.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show("Xóa Phiếu Nhập và Chi Tiết liên quan thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Lỗi xóa giao dịch: " + ex.Message);
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }

                LoadDuLieuDataGrid("PhieuNhap");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa dữ liệu: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (currentTableName != "PhieuNhap")
            {
                MessageBox.Show("Chỉ có thể Lưu/Cập nhật dữ liệu cho bảng Phiếu Nhập.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (da_PhieuNhap != null && cmb_PhieuNhap != null)
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    int recordsUpdated = da_PhieuNhap.Update(ds_QLTV.Tables[currentTableName]);

                    MessageBox.Show($"Đã cập nhật thành công {recordsUpdated} dòng dữ liệu vào bảng Phiếu Nhập.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    SetPermissions(true);
                    LoadDuLieuDataGrid(currentTableName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi Lưu dữ liệu (Update): " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}