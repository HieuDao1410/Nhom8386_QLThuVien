CREATE DATABASE QL_THUVIEN1
GO
USE QL_THUVIEN1
GO
----------CREATE TABLE----------
CREATE TABLE Loai
(
	MaLoai VARCHAR(10) NOT NULL,
	TenLoai NVARCHAR(50) NOT NULL,
	PRIMARY KEY (MaLoai)
)
GO

CREATE TABLE TacGia
(
	MaTacGia VARCHAR(10) NOT NULL,
	TenTacGia NVARCHAR(50) NOT NULL,
	NamSinh DATE,
	QueQuan NVARCHAR(100),
	PRIMARY KEY (MaTacGia)
)
GO

CREATE TABLE NhaXuatBan
(
	MaNXB VARCHAR(10) NOT NULL,
	TenNXB NVARCHAR(50) NOT NULL,
	DiaChi NVARCHAR(50),
	Sdt VARCHAR(15),
	PRIMARY KEY (MaNXB)
)
GO

CREATE TABLE Sach
(
	MaSach VARCHAR(10) NOT NULL,
	TenSach NVARCHAR(50) NOT NULL,
	MaLoai VARCHAR(10) NOT NULL,
	MaNXB VARCHAR(10) NOT NULL,
	MaTacGia VARCHAR(10),
	NamXB DATE,
	SoLuong INT,
	HinhAnh VARCHAR(50),
	PRIMARY KEY (MaSach),
	FOREIGN KEY (MaTacGia) REFERENCES TacGia(MaTacGia),
	FOREIGN KEY (MaLoai) REFERENCES Loai(MaLoai),
	FOREIGN KEY (MaNXB) REFERENCES NhaXuatBan(MaNXB)
)
GO

CREATE TABLE TheThuVien
(
	MaTheTV VARCHAR(10),
	NgayBD DATE,
	NgayHH DATE,
	GhiChu NVARCHAR(50),
	PRIMARY KEY (MaTheTV)
)
GO

CREATE TABLE DocGia
(
	MaDocGia VARCHAR(10) NOT NULL,
	TenDG NVARCHAR(50) NOT NULL,
	GioiTinh NVARCHAR(5),
	DiaChi NVARCHAR(50),
	MaTheTV VARCHAR(10) NOT NULL,
	PRIMARY KEY (MaDocGia),
	FOREIGN KEY (MaTheTV) REFERENCES TheThuVien(MaTheTV)
)
GO

CREATE TABLE Quyen
(
	MaQuyen VARCHAR(10) NOT NULL,
	TenQuyen NVARCHAR(50),
	PRIMARY KEY(MaQuyen)
)
GO

CREATE TABLE NhanVien
(
	MaNV VARCHAR(10) NOT NULL,
	TenNV NVARCHAR(50) NOT NULL,
	NamSinh DATE,
	GioiTinh NVARCHAR(5),
	Sdt VARCHAR(15),
	NgayBatDau DATE,
	Luong MONEY,
	DiaChi NVARCHAR(50),
	MaQuyen VARCHAR(10) NOT NULL,
	PRIMARY KEY(MaNV),
	FOREIGN KEY (MaQuyen) REFERENCES Quyen(MaQuyen)
)
GO

CREATE TABLE TaiKhoan
(
	MaNV VARCHAR(10) NOT NULL,
	UserName VARCHAR(50),
	Pass VARCHAR(50),
	PRIMARY KEY(MaNV),
	FOREIGN KEY(MaNV) REFERENCES NhanVien(MaNV)
)
GO

CREATE TABLE PhieuMuon
(
	MaPhieuMuon VARCHAR(10) NOT NULL,
	MaNV VARCHAR(10) NOT NULL,
	MaDocGia VARCHAR(10) NOT NULL,
	NgayMuon DATE,
	TinhTrang NVARCHAR(50),
	PRIMARY KEY (MaPhieuMuon),
	FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
	FOREIGN KEY (MaDocGia) REFERENCES DocGia(MaDocGia)
)
GO

CREATE TABLE ChiTietPhieuMuon
(
	MaCTPM VARCHAR(10) NOT NULL,
	MaPhieuMuon VARCHAR(10) NOT NULL,
	MaSach VARCHAR(10) NOT NULL,
	NgayTra DATE,
	GhiChu NVARCHAR(50),
	
	PRIMARY KEY (MaCTPM),
	FOREIGN KEY (MaPhieuMuon) 
		REFERENCES PhieuMuon(MaPhieuMuon) 
		ON DELETE CASCADE,
	
	FOREIGN KEY (MaSach) 
		REFERENCES Sach(MaSach)
)
GO

CREATE TABLE NhaCungCap
(
	MaNCC VARCHAR(10) NOT NULL,
	TenNCC NVARCHAR(50) NOT NULL,
	PRIMARY KEY (MaNCC)
)
GO

CREATE TABLE PhieuNhap
(
	MaPhieuNhap VARCHAR(10) NOT NULL,
	MaNCC VARCHAR(10) NOT NULL,
	MaNV VARCHAR(10) NOT NULL,
	NgayNhap DATE,
	PRIMARY KEY(MaPhieuNhap),
	FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
	FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC)
)
GO

CREATE TABLE ChiTietPhieuNhap
(
	MaCTPN VARCHAR(10)NOT NULL,
	MaPhieuNhap VARCHAR(10) NOT NULL,
	MaSach VARCHAR(10) NOT NULL ,
	Gia MONEY,
	SoLuong INT,
	PRIMARY KEY(MaCTPN),
	FOREIGN KEY (MaPhieuNhap) REFERENCES PhieuNhap(MaPhieuNhap),
	FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
)
GO
CREATE TABLE TaiKhoanDocGia
(
	TenDangNhap VARCHAR(50) NOT NULL,
	MatKhau VARCHAR(50) NOT NULL,
	MaDocGia VARCHAR(10) NOT NULL,
	PRIMARY KEY (TenDangNhap),
	FOREIGN KEY (MaDocGia) REFERENCES DocGia(MaDocGia)
)
GO



----------TẠO DIAGRAM----------
USE QL_THUVIEN1;
GO
ALTER AUTHORIZATION ON DATABASE:: QL_THUVIEN1 TO [sa];
GO
--------------------INSERT INTO---------------------
-- Bảng Loai
INSERT INTO Loai (MaLoai, TenLoai) VALUES
('L001', N'Tiểu thuyết'),
('L002', N'Khoa học'),
('L003', N'Giải trí'),
('L004', N'Giáo dục'),
('L005', N'Tâm lý'),
('L006', N'Tin học'),
('L007', N'Lịch sử'),
('L008', N'Văn học'),
('L009', N'Pháp lý'),
('L010', N'Mỹ thuật');

-- Bảng TacGia
INSERT INTO TacGia (MaTacGia, TenTacGia, NamSinh, QueQuan) VALUES
('TG001', N'Nguyễn Trọng Nghĩa', '1980-03-12', N'Hà Nội'),
('TG002', N'Nguyễn Minh Châu', '1972-06-09', N'Tp. Hồ Chí Minh'),
('TG003', N'Trần Thanh Vân', '1985-10-22', N'Đà Nẵng'),
('TG004', N'Phan Quang Hieu', '1975-02-18', N'Hải Phòng'),
('TG005', N'Vũ Thiên Nga', '1990-08-04', N'Vũng Tàu'),
('TG006', N'Nguyễn Thị Mai', '1983-11-10', N'Bình Dương'),
('TG007', N'Lê Thanh Hoàng', '1987-05-03', N'An Giang'),
('TG008', N'Phan Thanh Sơn', '1979-07-07', N'Thái Nguyên'),
('TG009', N'Nguyễn Xuân Sơn', '1982-09-21', N'Tp. Hồ Chí Minh'),
('TG010', N'Vũ Quốc Duy', '1995-01-15', N'Hà Nội');

-- Bảng NhaXuatBan
INSERT INTO NhaXuatBan (MaNXB, TenNXB, DiaChi, Sdt) VALUES
('NXB001', N'Trẻ', N'Hà Nội', '02438275291'),
('NXB002', N'Đại học Quốc gia', N'Hà Nội', '02438681291'),
('NXB003', N'Tri thức', N'Hồ Chí Minh', '02838482939'),
('NXB004', N'Penguin Random House', N'Mỹ', '18005755000'),
('NXB005', N'Văn Hóa Thông Tin', N'Hà Nội', '02439458290'),
('NXB006', N'HarperCollins', N'Anh', '02071172291'),
('NXB007', N'Simon & Schuster', N'Mỹ', '18002459420'),
('NXB008', N'Faber and Faber', N'Anh', '02074257373'),
('NXB009', N'Kim Đồng', N'Hà Nội', '02438271327'),
('NXB010', N'Thế Giới', N'Hà Nội', '02435851426');

-- Bảng Sach
INSERT INTO Sach (MaSach, TenSach, MaLoai, MaNXB, MaTacGia, NamXB, SoLuong, HinhAnh) VALUES
('S001', N'Khởi đầu và kết thúc', 'L001', 'NXB001', 'TG001', '2010-03-15', 3, 'khoi-dau-va-ket-thuc.jpg'),
('S002', N'Cuộc sống muôn màu', 'L003', 'NXB002', 'TG002', '2015-05-20', 5, 'cuoc-song-muon-mau.jpg'),
('S003', N'Sự thật về thế giới', 'L002', 'NXB003', 'TG003', '2020-06-12', 7, 'su-that-ve-the-gioi.jpg'),
('S004', N'Tương lai nhân loại', 'L004', 'NXB004', 'TG004', '2017-08-04', 2, 'tuong-lai-nhan-loai.jpg'),
('S005', N'Tin học căn bản', 'L006', 'NXB005', 'TG005', '2019-03-25', 10, 'tin-hoc-can-ban.jpg'),
('S006', N'Vượt qua chính mình', 'L005', 'NXB001', 'TG006', '2018-07-30', 4, 'vuot-qua-chinh-minh.jpg'),
('S007', N'Chặng đường sáng tạo', 'L007', 'NXB002', 'TG007', '2015-11-01', 6, 'chang-duong-sang-tao.jpg'),
('S008', N'Hành trình của sự đổi mới', 'L003', 'NXB003', 'TG008', '2021-04-19', 3, 'hanh-trinh-doi-moi.jpg'),
('S009', N'Kết nối thế giới', 'L002', 'NXB004', 'TG009', '2018-05-22', 5, 'ket-noi-the-gioi.jpg'),
('S010', N'Tầm nhìn tương lai', 'L004', 'NXB010', 'TG010', '2019-09-18', 9, 'tam-nhin-tuong-lai.jpg');

-- Bảng TheThuVien
INSERT INTO TheThuVien (MaTheTV, NgayBD, NgayHH, GhiChu) VALUES
('T001', '2023-01-01', '2024-01-01', N'Người mới'),
('T002', '2023-02-15', '2024-02-14', N'Đã gia hạn 6 tháng'),
('T003', '2023-05-05', '2024-05-05', N'Phí thư viện cao'),
('T004', '2023-03-01', '2024-03-01', N'Thẻ vàng'),
('T005', '2023-07-20', '2024-07-20', N'Thẻ sinh viên'),
('T006', '2023-04-10', '2024-04-10', N'Khách mượn lẻ'),
('T007', '2023-08-01', '2024-08-01', N'Phí gia hạn'),
('T008', '2023-06-15', '2024-06-15', N'Thẻ dành cho học sinh'),
('T009', '2023-09-01', '2024-09-01', N'Chưa gia hạn'),
('T010', '2023-05-20', '2024-05-20', N'Khách VIP');

-- Bảng DocGia
INSERT INTO DocGia (MaDocGia, TenDG, GioiTinh, DiaChi, MaTheTV) VALUES
('DG001', N'Nguyễn Trọng Nghĩa', N'M', N'Hà Nội', 'T001'),
('DG002', N'Trần Thanh Thảo', N'F', N'Tp. Hồ Chí Minh', 'T002'),
('DG003', N'Phan Quang Bình', N'M', N'Đà Nẵng', 'T003'),
('DG004', N'Lê Thiên Thanh', N'F', N'Hải Phòng', 'T004'),
('DG005', N'Hoàng Văn Cường', N'M', N'Vũng Tàu', 'T005'),
('DG006', N'Nguyễn Thị Thanh', N'F', N'Bình Dương', 'T006'),
('DG007', N'Trương Minh Tuấn', N'M', N'An Giang', 'T007'),
('DG008', N'Vũ Minh Tâm', N'M', N'Tp. Hồ Chí Minh', 'T008'),
('DG009', N'Nguyễn Thị Mai', N'F', N'Hải Phòng', 'T009'),
('DG010', N'Trần Kiều Châu', N'F', N'An Giang', 'T010');

-- Bảng Quyen
INSERT INTO Quyen (MaQuyen, TenQuyen) VALUES
('Q001', N'Quản trị viên'),
('Q002', N'Nhân viên'),
('Q003', N'Khách hàng'),
('Q004', N'Quản lý kho'),
('Q005', N'Quản lý tài chính'),
('Q006', N'Quản lý sách'),
('Q007', N'Giám đốc'),
('Q008', N'Quản lý mượn sách'),
('Q009', N'Nhân viên thu ngân'),
('Q010', N'Nhân viên quản lý hệ thống');

-- Bảng NhanVien
INSERT INTO NhanVien (MaNV, TenNV, NamSinh, GioiTinh, Sdt, NgayBatDau, Luong, DiaChi, MaQuyen) VALUES
('NV001', N'Nguyễn Trọng Nghĩa', '1980-03-12', N'M', '0987654321', '2020-01-01', 10000000, N'Hà Nội', 'Q001'),
('NV002', N'Nguyễn Minh Châu', '1972-06-09', N'M', '0987654322', '2020-02-15', 12000000, N'Tp. Hồ Chí Minh', 'Q002'),
('NV003', N'Trần Thanh Vân', '1985-10-22', N'F', '0987654323', '2021-06-01', 9000000, N'Đà Nẵng', 'Q003'),
('NV004', N'Phan Quang Hieu', '1975-02-18', N'M', '0987654324', '2020-07-07', 15000000, N'Hải Phòng', 'Q004'),
('NV005', N'Vũ Thiên Nga', '1990-08-04', N'F', '0987654325', '2021-09-10', 11000000, N'Vũng Tàu', 'Q005'),
('NV006', N'Nguyễn Thị Mai', '1983-11-10', N'F', '0987654326', '2022-01-01', 13000000, N'Bình Dương', 'Q006'),
('NV007', N'Lê Thanh Hoàng', '1987-05-03', N'M', '0987654327', '2022-05-15', 10000000, N'An Giang', 'Q007'),
('NV008', N'Phan Thanh Sơn', '1979-07-07', N'M', '0987654328', '2021-03-01', 9500000, N'Thái Nguyên', 'Q008'),
('NV009', N'Nguyễn Xuân Sơn', '1982-09-21', N'M', '0987654329', '2021-08-15', 10500000, N'Tp. Hồ Chí Minh', 'Q009'),
('NV010', N'Vũ Quốc Duy', '1995-01-15', N'M', '0987654330', '2022-06-20', 9500000, N'Hà Nội', 'Q010'),
('NV011', N'Trung Nhân Viên', '2005-12-31', N'M', '0944311204', '2023-05-12', 6500000, N'Tp. Hồ Chí Minh', 'Q002'),
('NV012', N'Trung Độc Giả', '2005-11-30', N'M', '0944311203', '2023-06-13', 3400000, N'Hà Nội', 'Q002'),
('NV013', N'Khang Phiếu Mượn', '2005-10-29', N'M', '0944311202', '2023-04-11', 8500000, N'Đồng Nai', 'Q008'),
('NV014', N'Khang Phiếu Nhập', '2005-09-28', N'M', '0944311201', '2023-03-10', 4600000, N'Phú Yên', 'Q004'),
('NV015', N'Đạt Sách', '2005-08-27', N'M', '0944311200', '2023-02-09', 1200000, N'Huế', 'Q006'),
('NV016', N'Trần Thu Quỳnh', '1990-04-12', N'F', '0987254321', '2020-05-08', 14000000, N'Hà Nội', 'Q001')

-- Bảng TaiKhoan
INSERT INTO TaiKhoan (MaNV, UserName, Pass) VALUES
('NV001', N'nghianv', N'123456'),
('NV002', N'chau1980', N'654321'),
('NV003', N'vanchitran', N'789456'),
('NV004', N'hieuphan', N'abc123'),
('NV005', N'ngathuvi', N'123abc'),
('NV006', N'mainguye', N'098xyz'),
('NV007', N'hoangle', N'pass123'),
('NV008', N'thansonthai', N'password1'),
('NV009', N'xuansonnv', N'000xyz'),
('NV010', N'duyvu', N'hello123'),
('NV011', N'trungnhanvien', N'123456'),
('NV012', N'trungdocgia', N'123456'),
('NV013', N'khangphieumuon', N'123456'),
('NV014', N'khangphieunhap', N'123456'),
('NV015', N'datsach', N'123456')

-- Bảng PhieuMuon
INSERT INTO PhieuMuon (MaPhieuMuon, MaNV, MaDocGia, NgayMuon, TinhTrang) VALUES
('PM001', 'NV001', 'DG001', '2023-09-01', N'Đang mượn'),
('PM002', 'NV002', 'DG002', '2023-08-20', N'Đang mượn'),
('PM003', 'NV003', 'DG003', '2023-07-15', N'Quá hạn'),
('PM004', 'NV004', 'DG004', '2023-06-10', N'Đang mượn'),
('PM005', 'NV005', 'DG005', '2023-06-25', N'Đang mượn'),
('PM006', 'NV006', 'DG006', '2023-08-10', N'Đang mượn'),
('PM007', 'NV007', 'DG007', '2023-09-05', N'Đang mượn'),
('PM008', 'NV008', 'DG008', '2023-09-07', N'Quá hạn'),
('PM009', 'NV009', 'DG009', '2023-07-20', N'Đang mượn'),
('PM010', 'NV010', 'DG010', '2023-08-01', N'Đang mượn');

-- Bảng ChiTietPhieuMuon
INSERT INTO ChiTietPhieuMuon (MaCTPM, MaPhieuMuon, MaSach, NgayTra, GhiChu) VALUES
('CTPM001', 'PM001', 'S001', NULL, N'Mượn lần đầu'),
('CTPM002', 'PM002', 'S002', NULL, N'Mượn lần đầu'),
('CTPM003', 'PM003', 'S003', '2023-09-10', N'Quá hạn 10 ngày'),
('CTPM004', 'PM004', 'S004', NULL, N'Mượn lần đầu'),
('CTPM005', 'PM005', 'S005', NULL, N'Mượn lần đầu'),
('CTPM006', 'PM006', 'S006', NULL, N'Mượn lần đầu'),
('CTPM007', 'PM007', 'S007', NULL, N'Mượn lần đầu'),
('CTPM008', 'PM008', 'S008', '2023-09-05', N'Trách nhiệm đã hết hạn'),
('CTPM009', 'PM009', 'S009', NULL, N'Mượn lần đầu'),
('CTPM010', 'PM010', 'S010', NULL, N'Mượn lần đầu');

-- Bảng NhaCungCap
INSERT INTO NhaCungCap (MaNCC, TenNCC) VALUES
('NCC001', N'Trẻ'),
('NCC002', N'Đại học Quốc gia'),
('NCC003', N'Tri thức'),
('NCC004', N'Penguin Random House'),
('NCC005', N'Văn Hóa Thông Tin'),
('NCC006', N'HarperCollins'),
('NCC007', N'Simon & Schuster'),
('NCC008', N'Faber and Faber'),
('NCC009', N'Kim Đồng'),
('NCC010', N'Thế Giới');

-- Bảng PhieuNhap
INSERT INTO PhieuNhap (MaPhieuNhap, MaNCC, MaNV, NgayNhap) VALUES
('PN001', 'NCC001', 'NV001', '2023-08-01'),
('PN002', 'NCC002', 'NV002', '2023-07-05'),
('PN003', 'NCC003', 'NV003', '2023-06-10'),
('PN004', 'NCC004', 'NV004', '2023-05-15'),
('PN005', 'NCC005', 'NV005', '2023-04-22'),
('PN006', 'NCC006', 'NV006', '2023-03-29'),
('PN007', 'NCC007', 'NV007', '2023-02-17'),
('PN008', 'NCC008', 'NV008', '2023-01-10'),
('PN009', 'NCC009', 'NV009', '2022-12-25'),
('PN010', 'NCC010', 'NV010', '2022-11-30');

-- Bảng ChiTietPhieuNhap
INSERT INTO ChiTietPhieuNhap (MaCTPN, MaPhieuNhap, MaSach, Gia, SoLuong) VALUES
('CTPN001', 'PN001', 'S001', 150000, 10),
('CTPN002', 'PN002', 'S002', 100000, 15),
('CTPN003', 'PN003', 'S003', 200000, 8),
('CTPN004', 'PN004', 'S004', 250000, 12),
('CTPN005', 'PN005', 'S005', 180000, 20),
('CTPN006', 'PN006', 'S006', 220000, 5),
('CTPN007', 'PN007', 'S007', 170000, 10),
('CTPN008', 'PN008', 'S008', 120000, 15),
('CTPN009', 'PN009', 'S009', 160000, 25),
('CTPN010', 'PN010', 'S010', 190000, 18);

INSERT INTO TaiKhoanDocGia (TenDangNhap, MatKhau, MaDocGia) 
VALUES ('docgia1', '123', 'DG001');
-- 1. BACKUP DATABASE (Sao lưu toàn bộ)
-- Chú ý: Thay thế 'C:\Backup\' bằng đường dẫn thư mục có thật trên máy chủ SQL.
BACKUP DATABASE QL_THUVIEN1
TO DISK = 'C:\Backup\QL_THUVIEN1_Full_Backup.bak'
WITH 
    COMPRESSION,             -- Nén file backup lại (Tùy chọn)
    INIT,                    -- Ghi đè lên file backup cũ nếu đã tồn tại
    STATS = 10;              -- Hiển thị tiến trình sau mỗi 10%
GO
-- KHUYẾN NGHỊ: Sau khi backup xong, bạn nên sao chép file .bak này ra nơi an toàn.


-- 2. RESTORE DATABASE (Phục hồi từ file)
-- Bước 2a: Đưa CSDL vào chế độ SINGLE_USER để ngắt các kết nối hiện tại
ALTER DATABASE QL_THUVIEN1
SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

-- Bước 2b: Thực hiện Restore
RESTORE DATABASE QL_THUVIEN1
FROM DISK = 'C:\Backup\QL_THUVIEN1_Full_Backup.bak' -- Đường dẫn tới file .bak
WITH 
    REPLACE, -- Ghi đè CSDL hiện tại
    STATS = 10;
GO

-- Bước 2c: Đưa CSDL trở lại chế độ MULTI_USER (Chế độ hoạt động bình thường)
ALTER DATABASE QL_THUVIEN1
SET MULTI_USER;
GO