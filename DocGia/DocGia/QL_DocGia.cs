using DocGia;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace BaiNhom
{
    public partial class QL_DocGia : Form
    {
        // ========================================================================
        // I. KHAI BÁO BIẾN & CẤU HÌNH
        // ========================================================================

        public static string connectionString = "Data Source=LAPTOP-5IGJ4EFV;Initial Catalog=QL_THUVIEN1;Integrated Security=True";

        private Button currentActiveButton;
        private const string PlaceholderSearch = "Nhập tên sách, tên tác giả, NXB, hoặc Mã sách...";

        private readonly Color InactiveColor = Color.FromArgb(30, 78, 131);
        private readonly Color ActiveColor = Color.FromArgb(46, 139, 87); // Xanh lá cây (Đặt sách)
        private readonly Color ReturnColor = Color.FromArgb(231, 76, 60); // Màu đỏ (Trả sách)

        private Panel panelMuonTra;
        private DataGridView dgvSachDangMuon;
        private Panel panelThongTinCaNhan;

        // KHAI BÁO CÁC CONTROL CHO LỊCH SỬ
        private Panel panelLichSu;
        private DataGridView dgvLichSu;
        private Label lblLichSuTrong;

        private string CurrentDocGiaID = "DG001";

        private TextBox txtHoTen;
        private TextBox txtDiaChi;
        private Button btnLuuThongTin;

        // KHAI BÁO CÁC CHẾ ĐỘ SẮP XẾP VÀ TRẠNG THÁI HIỆN TẠI
        private const string SORT_MODE_DEFAULT = "MaSach_ASC";
        private const string SORT_MODE_TENSACH_AZ = "TenSach_ASC";
        private string currentSortMode = SORT_MODE_DEFAULT;

        // Icon cho nút
        private const string SORT_ICON_AZ = "Sắp xếp A-Z ⬆️";
        private const string SORT_ICON_DEFAULT = "Về Mã Sách 📑";

        private bool IsLoadingData = true;

        public QL_DocGia()
        {
            InitializeComponent();

            InitializeMuonTraControls();
            InitializeThongTinCaNhanControls();
            InitializeLichSuControls();

            // Gán sự kiện cho các Controls Sidebar
            if (btnTrangChu != null)
            {
                btnTrangChu.Click += new EventHandler(btnTrangChu_Click);
            }
            if (btnMuonTra != null)
            {
                btnMuonTra.Click += new EventHandler(btnMuonTra_Click);
            }
            if (btnInfo != null)
            {
                btnInfo.Click += new EventHandler(btnInfo_Click);
            }
            // Gán sự kiện cho nút Lịch Sử
            if (btnLichSu != null)
            {
                btnLichSu.Click += new EventHandler(btnLichSu_Click_1);
            }

            // Gán sự kiện cho các Controls Tìm kiếm/Lọc
            btn_Find.Click += new EventHandler(btn_Find_Click);
            cbo_TacGia.TextChanged += new EventHandler(cbo_TacGia_TextChanged);
            cbo_NXB.TextChanged += new EventHandler(cbo_NXB_TextChanged);
            cbo_Loai.SelectedIndexChanged += new EventHandler(Filter_SelectedIndexChanged);
            cbo_TacGia.SelectedIndexChanged += new EventHandler(Filter_SelectedIndexChanged);
            cbo_NXB.SelectedIndexChanged += new EventHandler(Filter_SelectedIndexChanged);
            dta_ThongTinSach.CellFormatting += new DataGridViewCellFormattingEventHandler(dta_ThongTinSach_CellFormatting);

            // GÁN SỰ KIỆN CHO NÚT SẮP XẾP
            if (btn_SapXep != null)
            {
                btn_SapXep.Click += new EventHandler(btn_SapXep_Click);
            }
        }

        // ========================================================================
        // II. PHƯƠNG THỨC FORM LOAD & QUẢN LÝ GIAO DIỆN
        // ========================================================================

        private void Form1_Load(object sender, EventArgs e)
        {
            IsLoadingData = true;

            ShowTraCuuScreen();

            // Thiết lập trạng thái và tên nút Sắp xếp ban đầu
            currentSortMode = SORT_MODE_DEFAULT;
            if (btn_SapXep != null)
            {
                // Khi ở trạng thái Mặc định (MaSach ASC), nút sẽ hiển thị hành động tiếp theo
                btn_SapXep.Text = SORT_ICON_AZ;
            }

            if (btnTrangChu != null)
            {
                ActivateButton(btnTrangChu);
            }
            else
            {
                ActivateButton(btnMuonTra);
            }

            Application.DoEvents();
            Thread.Sleep(100);

            IsLoadingData = false;
        }

        private void ActivateButton(Button button)
        {
            if (currentActiveButton != null)
            {
                currentActiveButton.BackColor = InactiveColor;
            }
            button.BackColor = ActiveColor;
            currentActiveButton = button;
        }

        private void HideAllContentPanels()
        {
            panelContentMain.Visible = false;
            if (panelMuonTra != null) panelMuonTra.Visible = false;
            if (panelThongTinCaNhan != null) panelThongTinCaNhan.Visible = false;
            if (panelLichSu != null) panelLichSu.Visible = false;
        }

        private void ShowTraCuuScreen()
        {
            HideAllContentPanels();
            panelContentMain.Visible = true;

            bool oldIsLoadingData = IsLoadingData;
            IsLoadingData = true;

            LoadDataToCombobox(cbo_Loai, "Loai", "TenLoai", "MaLoai");
            LoadDataToCombobox(cbo_TacGia, "TacGia", "TenTacGia", "MaTacGia");
            LoadDataToCombobox(cbo_NXB, "NhaXuatBan", "TenNXB", "MaNXB");

            SetupPlaceholder(txt_TìmKiem);

            // **QUAN TRỌNG:** Sắp xếp MẶC ĐỊNH theo MaSach khi load màn hình
            currentSortMode = SORT_MODE_DEFAULT;
            if (btn_SapXep != null)
            {
                btn_SapXep.Text = SORT_ICON_AZ;
            }
            ExecuteSearchQuery(GetBaseQuery() + " ORDER BY S.MaSach ASC");

            IsLoadingData = oldIsLoadingData;
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            ShowTraCuuScreen();
        }

        private void ShowMuonTraScreen()
        {
            HideAllContentPanels();
            panelMuonTra.Visible = true;
            LoadSachDangMuon(CurrentDocGiaID);
        }

        private void btnMuonTra_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            ShowMuonTraScreen();
        }

        private void btnInfo_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            HideAllContentPanels();
            panelThongTinCaNhan.Visible = true;
            LoadThongTinDocGia(CurrentDocGiaID);
        }

        private void btnLichSu_Click_1(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            HideAllContentPanels();
            if (panelLichSu != null)
            {
                panelLichSu.Visible = true;
                LoadLichSuDatMuon(CurrentDocGiaID);
            }
        }


        // ========================================================================
        // III. LOGIC TÌM KIẾM, LỌC & SẮP XẾP
        // ========================================================================

        // Logic sắp xếp (Chuyển đổi giữa TenSach A-Z và MaSach ASC)
        private void btn_SapXep_Click(object sender, EventArgs e)
        {
            string sortQuery = GetFilteredQuery();

            if (currentSortMode == SORT_MODE_DEFAULT)
            {
                // Trạng thái hiện tại: MaSach ASC (Default). Click -> Chuyển sang TenSach A-Z
                sortQuery += " ORDER BY S.TenSach ASC";
                currentSortMode = SORT_MODE_TENSACH_AZ;
                btn_SapXep.Text = SORT_ICON_DEFAULT; // Gợi ý hành động tiếp theo
            }
            else
            {
                // Trạng thái hiện tại: TenSach A-Z. Click -> Chuyển về MaSach ASC (Default)
                sortQuery += " ORDER BY S.MaSach ASC";
                currentSortMode = SORT_MODE_DEFAULT;
                btn_SapXep.Text = SORT_ICON_AZ; // Gợi ý hành động tiếp theo
            }

            ExecuteSearchQuery(sortQuery);
        }

        private void Filter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!IsLoadingData)
            {
                btn_Find_Click(null, null);
            }
        }

        // Hàm xây dựng truy vấn cơ bản (không có WHERE và ORDER BY)
        private string GetBaseQuery()
        {
            return @"SELECT S.MaSach, S.TenSach, S.SoLuong, L.TenLoai, TG.TenTacGia, NXB.TenNXB
                    FROM Sach S 
                    LEFT JOIN Loai L ON S.MaLoai = L.MaLoai
                    LEFT JOIN TacGia TG ON S.MaTacGia = TG.MaTacGia
                    LEFT JOIN NhaXuatBan NXB ON S.MaNXB = NXB.MaNXB
                    WHERE 1=1 ";
        }

        // Hàm xây dựng truy vấn có điều kiện lọc
        private string GetFilteredQuery()
        {
            string keyword = txt_TìmKiem.Text.Trim();
            string loai = cbo_Loai.SelectedValue?.ToString();
            string tacGiaText = cbo_TacGia.Text.Trim();
            string nxbText = cbo_NXB.Text.Trim();

            string query = GetBaseQuery();

            if (keyword != PlaceholderSearch && !string.IsNullOrWhiteSpace(keyword))
            {
                query += $" AND (S.TenSach LIKE N'%{keyword}%' OR S.MaSach LIKE N'%{keyword}%' OR TG.TenTacGia LIKE N'%{keyword}%' OR NXB.TenNXB LIKE N'%{keyword}%')";
            }
            if (loai != null && loai != DBNull.Value.ToString())
            {
                query += $" AND S.MaLoai = '{loai}'";
            }
            if (!string.IsNullOrWhiteSpace(tacGiaText) && tacGiaText != "--- Tất cả ---")
            {
                query += $" AND TG.TenTacGia LIKE N'%{tacGiaText}%'";
            }
            if (!string.IsNullOrWhiteSpace(nxbText) && nxbText != "--- Tất cả ---")
            {
                query += $" AND NXB.TenNXB LIKE N'%{nxbText}%'";
            }

            return query;
        }

        private void btn_Find_Click(object sender, EventArgs e)
        {
            // Mặc định luôn sắp xếp theo MaSach khi tìm kiếm mới
            ExecuteSearchQuery(GetFilteredQuery() + " ORDER BY S.MaSach ASC");

            // Đặt lại trạng thái sắp xếp về Mặc định
            currentSortMode = SORT_MODE_DEFAULT;
            if (btn_SapXep != null)
            {
                btn_SapXep.Text = SORT_ICON_AZ;
            }
        }

        private void cbo_TacGia_TextChanged(object sender, EventArgs e)
        {
            if (!IsLoadingData && cbo_TacGia.DropDownStyle == ComboBoxStyle.DropDown && !string.IsNullOrEmpty(cbo_TacGia.Text.Trim()))
            {
                HandleComboBoxTextChange(cbo_TacGia, "TacGia", "TenTacGia", "MaTacGia", true);
            }
        }

        private void cbo_NXB_TextChanged(object sender, EventArgs e)
        {
            if (!IsLoadingData && cbo_NXB.DropDownStyle == ComboBoxStyle.DropDown && !string.IsNullOrEmpty(cbo_NXB.Text.Trim()))
            {
                HandleComboBoxTextChange(cbo_NXB, "NhaXuatBan", "TenNXB", "MaNXB", true);
            }
        }

        private void HandleComboBoxTextChange(ComboBox cbo, string tableName, string displayMember, string valueMember, bool allowDropdown)
        {
            string searchText = cbo.Text;
            if (string.IsNullOrEmpty(searchText))
            {
                LoadDataToCombobox(cbo, tableName, displayMember, valueMember);
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = $"SELECT {valueMember}, {displayMember} FROM {tableName} WHERE {displayMember} LIKE N'{searchText}%'";
                    SqlDataAdapter da = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    string currentText = cbo.Text;

                    cbo.DataSource = dt;
                    cbo.DisplayMember = displayMember;
                    cbo.ValueMember = valueMember;

                    cbo.Text = currentText;
                    cbo.SelectionStart = currentText.Length;

                    if (allowDropdown)
                    {
                        cbo.DroppedDown = true;
                    }
                }
                catch (Exception)
                {
                    // Bỏ qua lỗi trong quá trình gõ
                }
            }
        }

        // ========================================================================
        // IV. LOGIC SÁCH ĐANG MƯỢN (ĐÃ FIX LỖI NGHIỆP VỤ VÀ MÀU SẮC)
        // ========================================================================

        private void InitializeMuonTraControls()
        {
            panelMuonTra = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Location = panelContentMain.Location,
                Size = panelContentMain.Size,
                Visible = false
            };
            this.Controls.Add(panelMuonTra);
            panelMuonTra.BringToFront();

            dgvSachDangMuon = new DataGridView();
            dgvSachDangMuon.Dock = DockStyle.Fill;
            dgvSachDangMuon.BackgroundColor = Color.WhiteSmoke;
            dgvSachDangMuon.ColumnHeadersHeight = 35;
            dgvSachDangMuon.ReadOnly = true;
            dgvSachDangMuon.CellContentClick += dgvSachDangMuon_CellContentClick;
            dgvSachDangMuon.CellFormatting += dgvSachDangMuon_CellFormatting;
            dgvSachDangMuon.DataError += dgvSachDangMuon_DataError;

            DataGridViewButtonColumn btnTraSach = new DataGridViewButtonColumn();
            btnTraSach.HeaderText = "Hành Động";
            btnTraSach.Name = "btnTraSach";
            btnTraSach.Text = "Trả sách";
            btnTraSach.UseColumnTextForButtonValue = true;
            btnTraSach.Width = 120;

            btnTraSach.FlatStyle = FlatStyle.Popup;

            dgvSachDangMuon.Columns.Add(btnTraSach);

            panelMuonTra.Controls.Add(dgvSachDangMuon);
        }

        private void LoadSachDangMuon(string maDocGia)
        {
            // Sửa câu Query: Lấy sách 'Đang mượn' HOẶC 'Yêu cầu trả'
            // Thêm cột TinhTrang để hiển thị cho rõ
            string query = $@"SELECT PM.MaPhieuMuon, S.TenSach, PM.NgayMuon, CM.MaSach, PM.TinhTrang
                      FROM ChiTietPhieuMuon CM
                      JOIN PhieuMuon PM ON CM.MaPhieuMuon = PM.MaPhieuMuon
                      JOIN Sach S ON CM.MaSach = S.MaSach
                      WHERE PM.MaDocGia = '{maDocGia}' 
                      AND (PM.TinhTrang = N'DangMuon' OR PM.TinhTrang = N'YeuCauTra')
                      AND CM.NgayTra IS NULL";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSachDangMuon.DataSource = dt;

                    // Ẩn các cột ID
                    if (dgvSachDangMuon.Columns.Contains("MaPhieuMuon")) dgvSachDangMuon.Columns["MaPhieuMuon"].Visible = false;
                    if (dgvSachDangMuon.Columns.Contains("MaSach")) dgvSachDangMuon.Columns["MaSach"].Visible = false;

                    // Đặt tên cột tiếng Việt
                    if (dgvSachDangMuon.Columns.Contains("NgayMuon")) dgvSachDangMuon.Columns["NgayMuon"].HeaderText = "Ngày Mượn";
                    if (dgvSachDangMuon.Columns.Contains("TinhTrang")) dgvSachDangMuon.Columns["TinhTrang"].HeaderText = "Trạng Thái";

                    // Đẩy nút bấm về cuối
                    if (dgvSachDangMuon.Columns.Contains("btnTraSach"))
                        dgvSachDangMuon.Columns["btnTraSach"].DisplayIndex = dgvSachDangMuon.ColumnCount - 1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
                }
            }
        }

        private void dgvSachDangMuon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSachDangMuon.Columns.Contains("btnTraSach") &&
                e.ColumnIndex == dgvSachDangMuon.Columns["btnTraSach"].Index &&
                e.RowIndex >= 0)
            {
                e.CellStyle.BackColor = ReturnColor;
                e.CellStyle.ForeColor = Color.White;
                e.CellStyle.SelectionBackColor = ReturnColor;
                e.CellStyle.SelectionForeColor = Color.White;
                e.FormattingApplied = true;
            }
        }

        private void dgvSachDangMuon_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }


        private void dgvSachDangMuon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra đúng nút "btnTraSach"
            if (dgvSachDangMuon.Columns.Contains("btnTraSach") &&
                dgvSachDangMuon.Columns[e.ColumnIndex].Name == "btnTraSach" &&
                e.RowIndex >= 0)
            {
                try
                {
                    string maPhieu = dgvSachDangMuon.Rows[e.RowIndex].Cells["MaPhieuMuon"].Value.ToString();
                    string maSach = dgvSachDangMuon.Rows[e.RowIndex].Cells["MaSach"].Value.ToString();
                    string tenSach = dgvSachDangMuon.Rows[e.RowIndex].Cells["TenSach"].Value.ToString();

                    DialogResult traloi = MessageBox.Show($"Bạn muốn trả cuốn sách '{tenSach}' ngay bây giờ?", "Xác nhận trả sách", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (traloi == DialogResult.Yes)
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();

                            // 1. CẬP NHẬT PHIẾU MƯỢN -> 'DaTra'
                            string sqlPhieu = "UPDATE PhieuMuon SET TinhTrang = N'DaTra' WHERE MaPhieuMuon = @MaPM";
                            SqlCommand cmdPhieu = new SqlCommand(sqlPhieu, connection);
                            cmdPhieu.Parameters.AddWithValue("@MaPM", maPhieu);
                            cmdPhieu.ExecuteNonQuery();

                            // 2. CẬP NHẬT NGÀY TRẢ THỰC TẾ
                            string sqlChiTiet = "UPDATE ChiTietPhieuMuon SET NgayTra = GETDATE() WHERE MaPhieuMuon = @MaPM AND MaSach = @MaSach";
                            SqlCommand cmdChiTiet = new SqlCommand(sqlChiTiet, connection);
                            cmdChiTiet.Parameters.AddWithValue("@MaPM", maPhieu);
                            cmdChiTiet.Parameters.AddWithValue("@MaSach", maSach);
                            cmdChiTiet.ExecuteNonQuery();

                            // 3. CỘNG LẠI SỐ LƯỢNG SÁCH VÀO KHO (+1)
                            string sqlTangSL = "UPDATE Sach SET SoLuong = SoLuong + 1 WHERE MaSach = @MaSach";
                            SqlCommand cmdTangSL = new SqlCommand(sqlTangSL, connection);
                            cmdTangSL.Parameters.AddWithValue("@MaSach", maSach);
                            cmdTangSL.ExecuteNonQuery();

                            MessageBox.Show("Trả sách thành công! Cảm ơn bạn đã sử dụng dịch vụ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Tải lại danh sách để sách biến mất khỏi lưới
                            LoadSachDangMuon(CurrentDocGiaID);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi trả sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ========================================================================
        // V. THÔNG TIN CÁ NHÂN (ĐÃ LOẠI BỎ SỐ ĐIỆN THOẠI)
        // ========================================================================

        private void InitializeThongTinCaNhanControls()
        {
            panelThongTinCaNhan = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Location = panelContentMain.Location,
                Size = panelContentMain.Size,
                Visible = false
            };
            this.Controls.Add(panelThongTinCaNhan);
            panelThongTinCaNhan.BringToFront();

            int yPos = 50;
            int lineHeight = 40;
            int labelWidth = 150;
            int textWidth = 300;
            int xLabel = 50;
            int xText = xLabel + labelWidth + 10;

            // Tiêu đề
            Label lblTitle = new Label
            {
                Text = "THÔNG TIN CÁ NHÂN ĐỘC GIẢ (CHỈNH SỬA)",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            };
            panelThongTinCaNhan.Controls.Add(lblTitle);

            // Tên Độc giả (TenDG)
            panelThongTinCaNhan.Controls.Add(new Label { Text = "Họ Tên ĐG:", Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true, Location = new Point(xLabel, yPos) });
            txtHoTen = new TextBox { Font = new Font("Segoe UI", 10), Width = textWidth, Location = new Point(xText, yPos - 3), ReadOnly = false };
            panelThongTinCaNhan.Controls.Add(txtHoTen);
            yPos += lineHeight;

            // Địa Chỉ
            panelThongTinCaNhan.Controls.Add(new Label { Text = "Địa Chỉ:", Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true, Location = new Point(xLabel, yPos) });
            txtDiaChi = new TextBox { Font = new Font("Segoe UI", 10), Width = textWidth, Location = new Point(xText, yPos - 3), ReadOnly = false };
            panelThongTinCaNhan.Controls.Add(txtDiaChi);
            yPos += lineHeight;

            // Số Điện Thoại đã bị loại bỏ

            // Nút Lưu
            btnLuuThongTin = new Button
            {
                Text = "💾 Lưu Thông Tin",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = ActiveColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(180, 35),
                // Vị trí nút Lưu được điều chỉnh
                Location = new Point(xText, yPos + 10)
            };
            btnLuuThongTin.Click += BtnLuuThongTin_Click;
            panelThongTinCaNhan.Controls.Add(btnLuuThongTin);
        }

        private void LoadThongTinDocGia(string maDocGia)
        {
            // BỎ SoDT khỏi truy vấn
            string query = $"SELECT TenDG, DiaChi FROM DocGia WHERE MaDocGia = '{maDocGia}'";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(query, connection);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtHoTen.Text = reader["TenDG"].ToString();
                        txtDiaChi.Text = reader["DiaChi"].ToString();
                    }
                    else
                    {
                        txtHoTen.Text = "Không tìm thấy";
                        txtDiaChi.Text = "";
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải thông tin độc giả: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnLuuThongTin_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();

            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(diaChi))
            {
                MessageBox.Show("Vui lòng không để trống Họ Tên và Địa chỉ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // BỎ SoDT khỏi truy vấn UPDATE
            string query = $@"UPDATE DocGia
                             SET TenDG = N'{hoTen}', DiaChi = N'{diaChi}'
                             WHERE MaDocGia = '{CurrentDocGiaID}'";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(query, connection);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật thông tin thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy độc giả để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cập nhật CSDL: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ========================================================================
        // VI. LOGIC LỊCH SỬ ĐẶT/MƯỢN (HIỂN THỊ THÔNG BÁO)
        // ========================================================================

        private void InitializeLichSuControls()
        {
            panelLichSu = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Location = panelContentMain.Location,
                Size = panelContentMain.Size,
                Visible = false
            };
            this.Controls.Add(panelLichSu);
            panelLichSu.BringToFront();

            // 1. DataGridView cho Lịch sử
            dgvLichSu = new DataGridView();
            dgvLichSu.Dock = DockStyle.Fill;
            dgvLichSu.BackgroundColor = Color.WhiteSmoke;
            dgvLichSu.ColumnHeadersHeight = 35;
            dgvLichSu.ReadOnly = true;
            dgvLichSu.Visible = false;

            // 2. Label thông báo khi trống
            lblLichSuTrong = new Label
            {
                Text = "🎉 Bạn chưa có giao dịch mượn/đặt sách nào trong lịch sử.",
                Font = new Font("Segoe UI", 14, FontStyle.Regular),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Visible = false
            };

            // 3. Tiêu đề
            Label lblTitle = new Label
            {
                Text = "⏱️ LỊCH SỬ ĐẶT/MƯỢN SÁCH",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Thêm controls vào panel
            panelLichSu.Controls.Add(dgvLichSu);
            panelLichSu.Controls.Add(lblLichSuTrong);
            panelLichSu.Controls.Add(lblTitle);

            // Điều chỉnh vị trí DGV và Label 
            dgvLichSu.Location = new Point(20, 60);
            dgvLichSu.Size = new Size(panelLichSu.Width - 40, panelLichSu.Height - 80);
        }

        private void LoadLichSuDatMuon(string maDocGia)
        {
            string query = $@"SELECT S.TenSach, PM.NgayMuon, CM.NgayTra, PM.MaPhieuMuon, 
                                     CASE 
                                        WHEN CM.NgayTra IS NOT NULL THEN N'Đã Trả'
                                        WHEN PM.TinhTrang = N'Đang mượn' THEN N'Đang Mượn'
                                        ELSE PM.TinhTrang
                                     END AS TrangThai
                             FROM ChiTietPhieuMuon CM
                             JOIN PhieuMuon PM ON CM.MaPhieuMuon = PM.MaPhieuMuon
                             JOIN Sach S ON CM.MaSach = S.MaSach
                             WHERE PM.MaDocGia = '{maDocGia}' 
                             ORDER BY PM.NgayMuon DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        // Hiển thị thông báo khi không có lịch sử
                        dgvLichSu.Visible = false;
                        lblLichSuTrong.Visible = true;
                        lblLichSuTrong.Text = "🎉 Bạn chưa có giao dịch mượn/đặt sách nào trong lịch sử.";
                    }
                    else
                    {
                        // Hiển thị DataGridView
                        dgvLichSu.DataSource = dt;
                        dgvLichSu.Visible = true;
                        lblLichSuTrong.Visible = false;

                        // Định dạng cột
                        if (dgvLichSu.Columns.Contains("TenSach")) dgvLichSu.Columns["TenSach"].HeaderText = "Tên Sách";
                        if (dgvLichSu.Columns.Contains("NgayMuon")) dgvLichSu.Columns["NgayMuon"].HeaderText = "Ngày Mượn";
                        if (dgvLichSu.Columns.Contains("NgayTra")) dgvLichSu.Columns["NgayTra"].HeaderText = "Ngày Trả";
                        if (dgvLichSu.Columns.Contains("TrangThai")) dgvLichSu.Columns["TrangThai"].HeaderText = "Trạng Thái";
                        if (dgvLichSu.Columns.Contains("MaPhieuMuon")) dgvLichSu.Columns["MaPhieuMuon"].Visible = false;
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải lịch sử mượn/đặt: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvLichSu.Visible = false;
                    lblLichSuTrong.Visible = true;
                    lblLichSuTrong.Text = "Lỗi khi tải dữ liệu lịch sử: " + ex.Message;
                }
            }
        }

        // ========================================================================
        // VII. LOGIC ĐẶT SÁCH VÀ HÀM HỖ TRỢ (Giữ nguyên)
        // ========================================================================

        private void dta_ThongTinSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem người dùng có bấm vào cột nút "btnDatSach" không
            if (dta_ThongTinSach.Columns.Contains("btnDatSach") &&
                dta_ThongTinSach.Columns[e.ColumnIndex].Name == "btnDatSach" &&
                e.RowIndex >= 0)
            {
                try
                {
                    // 1. Lấy thông tin sách từ dòng vừa chọn
                    string maSach = dta_ThongTinSach.Rows[e.RowIndex].Cells["MaSach"].Value.ToString();
                    string tenSach = dta_ThongTinSach.Rows[e.RowIndex].Cells["TenSach"].Value.ToString();

                    // Lấy số lượng sách hiện có
                    int soLuong = 0;
                    if (dta_ThongTinSach.Columns.Contains("SoLuong") && dta_ThongTinSach.Rows[e.RowIndex].Cells["SoLuong"].Value != DBNull.Value)
                    {
                        soLuong = Convert.ToInt32(dta_ThongTinSach.Rows[e.RowIndex].Cells["SoLuong"].Value);
                    }

                    // 2. Kiểm tra nếu còn sách mới cho mượn
                    if (soLuong > 0)
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();

                            // --- BƯỚC A: TẠO PHIẾU MƯỢN (TRẠNG THÁI: ĐANG MƯỢN LUÔN) ---

                           
                            Random rd = new Random();

                            // Cách mới: PM + 4 số ngẫu nhiên + 2 giây hiện tại (Tổng 8 ký tự, an toàn tuyệt đối)
                            string maPM = "PM" + rd.Next(1000, 9999) + DateTime.Now.ToString("ss");

                            // Mã chi tiết: CT + 5 số ngẫu nhiên (Tổng 7 ký tự)
                            string maCTPM = "CT" + rd.Next(10000, 99999);

                            // Câu lệnh SQL: Insert thẳng trạng thái 'DangMuon'
                            // Lưu ý: MaNV để cứng là 'NV001' (hoặc mã NV nào đó có trong DB của bạn) coi như hệ thống tự duyệt
                            string sqlPhieu = @"INSERT INTO PhieuMuon (MaPhieuMuon, MaNV, MaDocGia, NgayMuon, TinhTrang) 
                                        VALUES (@MaPM, 'NV001', @MaDG, GETDATE(), N'DangMuon')";

                            SqlCommand cmdPhieu = new SqlCommand(sqlPhieu, connection);
                            cmdPhieu.Parameters.AddWithValue("@MaPM", maPM);
                            cmdPhieu.Parameters.AddWithValue("@MaDG", CurrentDocGiaID); // Biến lưu mã độc giả đang đăng nhập
                            cmdPhieu.ExecuteNonQuery();

                            // --- BƯỚC B: TẠO CHI TIẾT PHIẾU MƯỢN ---
                            string sqlChiTiet = @"INSERT INTO ChiTietPhieuMuon (MaCTPM, MaPhieuMuon, MaSach, GhiChu) 
                                          VALUES (@MaCTPM, @MaPM, @MaSach, N'Mượn trực tuyến')";

                            SqlCommand cmdChiTiet = new SqlCommand(sqlChiTiet, connection);
                            cmdChiTiet.Parameters.AddWithValue("@MaCTPM", maCTPM);
                            cmdChiTiet.Parameters.AddWithValue("@MaPM", maPM);
                            cmdChiTiet.Parameters.AddWithValue("@MaSach", maSach);
                            cmdChiTiet.ExecuteNonQuery();

                            // --- BƯỚC C: TRỪ SỐ LƯỢNG SÁCH TRONG KHO (-1) ---
                            // Vì mượn luôn nên phải trừ kho ngay
                            string sqlGiamSoLuong = "UPDATE Sach SET SoLuong = SoLuong - 1 WHERE MaSach = @MaSach";
                            SqlCommand cmdGiamSL = new SqlCommand(sqlGiamSoLuong, connection);
                            cmdGiamSL.Parameters.AddWithValue("@MaSach", maSach);
                            cmdGiamSL.ExecuteNonQuery();

                            // --- BƯỚC D: HOÀN TẤT ---
                            MessageBox.Show($"Mượn sách '{tenSach}' thành công!\nVui lòng kiểm tra tab 'Sách đang mượn'.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Tải lại danh sách sách để cập nhật số lượng mới hiển thị
                            btn_Find_Click(null, null);
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Sách '{tenSach}' hiện đã hết, không thể mượn.", "Hết sách", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xử lý: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dta_ThongTinSach_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dta_ThongTinSach.Columns.Contains("btnDatSach") &&
                e.ColumnIndex == dta_ThongTinSach.Columns["btnDatSach"].Index &&
                e.RowIndex >= 0)
            {
                int soLuong = 0;
                if (dta_ThongTinSach.Columns.Contains("SoLuong") && dta_ThongTinSach.Rows[e.RowIndex].Cells["SoLuong"].Value != DBNull.Value)
                {
                    soLuong = Convert.ToInt32(dta_ThongTinSach.Rows[e.RowIndex].Cells["SoLuong"].Value);
                }

                if (soLuong > 0)
                {
                    e.CellStyle.BackColor = ActiveColor;
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.SelectionBackColor = ActiveColor;
                    e.CellStyle.SelectionForeColor = Color.White;
                }
                else
                {
                    e.CellStyle.BackColor = Color.LightGray;
                    e.CellStyle.ForeColor = Color.DarkGray;
                    e.CellStyle.SelectionBackColor = Color.LightGray;
                    e.CellStyle.SelectionForeColor = Color.DarkGray;
                }
                e.FormattingApplied = true;
            }
        }

        private void SetupPlaceholder(TextBox textBox)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = PlaceholderSearch;
                textBox.ForeColor = Color.Gray;
            }
            textBox.GotFocus += (s, e) => {
                if (textBox.Text == PlaceholderSearch)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };
            textBox.LostFocus += (s, e) => {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = PlaceholderSearch;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

        private void LoadDataToCombobox(ComboBox cbo, string tableName, string displayMember, string valueMember)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = $"SELECT {valueMember}, {displayMember} FROM {tableName}";
                    SqlDataAdapter da = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DataRow newRow = dt.NewRow();
                    newRow[valueMember] = DBNull.Value;
                    newRow[displayMember] = "--- Tất cả ---";
                    dt.Rows.InsertAt(newRow, 0);

                    cbo.DataSource = dt;
                    cbo.DisplayMember = displayMember;
                    cbo.ValueMember = valueMember;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi tải dữ liệu {tableName}: {ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExecuteSearchQuery(string query)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dta_ThongTinSach.DataSource = dt;

                    if (dta_ThongTinSach.Columns.Contains("btnDatSach"))
                    {
                        dta_ThongTinSach.Columns["btnDatSach"].DisplayIndex = dta_ThongTinSach.ColumnCount - 1;

                        DataGridViewButtonColumn datSachColumn = (DataGridViewButtonColumn)dta_ThongTinSach.Columns["btnDatSach"];
                        datSachColumn.FlatStyle = FlatStyle.Popup;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi truy vấn CSDL: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void QL_DocGia_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show( "Bạn có chắc chắn muốn thoát?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void dta_ThongTinSach_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            // Kiểm tra: Phải click vào dòng dữ liệu (RowIndex >= 0), không phải tiêu đề cột
            if (e.RowIndex >= 0)
            {
                try
                {
                    // 1. Lấy dòng hiện tại đang chọn
                    DataGridViewRow row = dta_ThongTinSach.Rows[e.RowIndex];

                    // 2. Lấy dữ liệu từ các ô (Cell)
                    // LƯU Ý: Chữ trong ngoặc ["..."] phải trùng KHỚP với tên cột (Name) hoặc tên trường dữ liệu (DataPropertyName)
                    string maSach = row.Cells["MaSach"].Value?.ToString() ?? "";
                    string tenSach = row.Cells["TenSach"].Value?.ToString() ?? "";

                    // Các cột khác (Nếu lưới của bạn đặt tên khác thì sửa lại ở đây nhé)
                    string tacGia = "";
                    if (dta_ThongTinSach.Columns.Contains("TenTacGia"))
                        tacGia = row.Cells["TenTacGia"].Value?.ToString();
                    else if (dta_ThongTinSach.Columns.Contains("TenTG")) // Dự phòng trường hợp tên khác
                        tacGia = row.Cells["TenTG"].Value?.ToString();

                    string nxb = "";
                    if (dta_ThongTinSach.Columns.Contains("TenNXB"))
                        nxb = row.Cells["TenNXB"].Value?.ToString();

                    string soLuong = "";
                    if (dta_ThongTinSach.Columns.Contains("SoLuong"))
                        soLuong = row.Cells["SoLuong"].Value?.ToString();

                    string hinhAnh = "";
                    if (dta_ThongTinSach.Columns.Contains("HinhAnh"))
                        hinhAnh = row.Cells["HinhAnh"].Value?.ToString();

                    // 3. Khởi tạo Form Chi Tiết và truyền dữ liệu sang
                    // (Nhớ thêm 'using DocGia;' nếu form chi tiết nằm trong namespace DocGia)
                    formChiTietSach frmDetails = new formChiTietSach(maSach, tenSach, tacGia, nxb, soLuong, hinhAnh);

                    // 4. Hiện Form lên
                    frmDetails.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể mở chi tiết: " + ex.Message);
                }
            }
        }
    }
}