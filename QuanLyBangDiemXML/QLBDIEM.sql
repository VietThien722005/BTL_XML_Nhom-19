/* KỊCH BẢN CHUẨN HÓA: dùng MaMH (MonHoc) và MaLop (Lop) làm khóa ngoại
   Chạy toàn bộ một lần là có DB + dữ liệu mẫu (10 môn, 8 lớp, 10 SV, 10 bảng điểm) */

USE master;
GO
IF DB_ID(N'QLBangDiem') IS NULL CREATE DATABASE QLBangDiem;
GO
USE QLBangDiem;
GO

/* Xóa bảng cũ theo đúng thứ tự phụ thuộc */
IF OBJECT_ID('dbo.BangDiem','U') IS NOT NULL DROP TABLE dbo.BangDiem;
IF OBJECT_ID('dbo.SinhVien','U') IS NOT NULL DROP TABLE dbo.SinhVien;
IF OBJECT_ID('dbo.Lop','U')      IS NOT NULL DROP TABLE dbo.Lop;
IF OBJECT_ID('dbo.MonHoc','U')   IS NOT NULL DROP TABLE dbo.MonHoc;
GO

/* 1) Môn học */
CREATE TABLE dbo.MonHoc
(
    MaMH      NVARCHAR(20)  NOT NULL PRIMARY KEY,
    TenMH     NVARCHAR(100) NOT NULL,
    SoTinChi  INT           NOT NULL CONSTRAINT CK_MonHoc_SoTinChi CHECK (SoTinChi BETWEEN 1 AND 10),
    SoTietLT  INT           NOT NULL CONSTRAINT CK_MonHoc_SoTietLT  CHECK (SoTietLT >= 0),
    SoTietTH  INT           NOT NULL CONSTRAINT CK_MonHoc_SoTietTH  CHECK (SoTietTH >= 0)
);
GO

/* 2) Lớp hành chính */
CREATE TABLE dbo.Lop
(
    MaLop   NVARCHAR(20)  NOT NULL PRIMARY KEY,
    TenLop  NVARCHAR(50)  NOT NULL,
    Khoa    NVARCHAR(50)  NOT NULL,
    KhoaHoc NVARCHAR(20)  NOT NULL
);
GO

/* 3) Sinh viên (tham chiếu Lop) */
CREATE TABLE dbo.SinhVien
(
    MaSV      NVARCHAR(20)  NOT NULL PRIMARY KEY,
    HoTen     NVARCHAR(100) NOT NULL,
    NgaySinh  DATE          NULL,
    GioiTinh  NVARCHAR(10)  NULL,   -- 'Nam' / 'Nữ'
    QueQuan   NVARCHAR(100) NULL,
    MaLop     NVARCHAR(20)  NULL
        CONSTRAINT FK_SV_Lop REFERENCES dbo.Lop(MaLop)
            ON UPDATE NO ACTION ON DELETE SET NULL
);
GO

/* 4) Bảng điểm (tham chiếu SinhVien & MonHoc) */
CREATE TABLE dbo.BangDiem
(
    ID      INT IDENTITY(1,1) PRIMARY KEY,
    MaSV    NVARCHAR(20) NOT NULL
        CONSTRAINT FK_BD_SV  REFERENCES dbo.SinhVien(MaSV) ON DELETE CASCADE,
    MaMH    NVARCHAR(20) NOT NULL
        CONSTRAINT FK_BD_MH  REFERENCES dbo.MonHoc(MaMH)   ON DELETE CASCADE,
    DiemCC  FLOAT NOT NULL DEFAULT 0,   -- 10%
    DiemGK  FLOAT NOT NULL DEFAULT 0,   -- 30%
    DiemCK  FLOAT NOT NULL DEFAULT 0,   -- 60%
    DiemTB  FLOAT NOT NULL DEFAULT 0,   -- lưu sẵn
    XepLoai NVARCHAR(20) NOT NULL DEFAULT N''
);
GO

/* ===== DỮ LIỆU MẪU ===== */

/* MonHoc: 10 dòng */
INSERT INTO dbo.MonHoc(MaMH,TenMH,SoTinChi,SoTietLT,SoTietTH) VALUES
(N'MH001', N'Lập trình Windows',             3, 30, 30),
(N'MH002', N'Công nghệ XML',                 3, 30, 30),
(N'MH003', N'Cơ sở dữ liệu',                 3, 30, 15),
(N'MH004', N'Cấu trúc dữ liệu & Giải thuật', 3, 45, 15),
(N'MH005', N'Lập trình Web',                 3, 30, 30),
(N'MH006', N'Mạng máy tính',                 3, 45, 15),
(N'MH007', N'Hệ điều hành',                  3, 45, 15),
(N'MH008', N'Kỹ thuật phần mềm',             3, 30, 30),
(N'MH009', N'Toán rời rạc',                  2, 30,  0),
(N'MH010', N'Trí tuệ nhân tạo cơ bản',       3, 30, 30);
GO

/* Lop: 8 dòng */
INSERT INTO dbo.Lop(MaLop,TenLop,Khoa,KhoaHoc) VALUES
(N'21T1',  N'Công nghệ thông tin 1', N'CNTT',  N'K21'),
(N'21T2',  N'Công nghệ thông tin 2', N'CNTT',  N'K21'),
(N'22T1',  N'Công nghệ thông tin 1', N'CNTT',  N'K22'),
(N'22T2',  N'Công nghệ thông tin 2', N'CNTT',  N'K22'),
(N'21CK1', N'Cơ khí 1',              N'Cơ khí',N'K21'),
(N'22CK1', N'Cơ khí 1',              N'Cơ khí',N'K22'),
(N'21DT1', N'Điện–Điện tử 1',        N'Điện',  N'K21'),
(N'22DT1', N'Điện–Điện tử 1',        N'Điện',  N'K22');
GO

/* SinhVien: 10 dòng (tham chiếu MaLop) */
INSERT INTO dbo.SinhVien(MaSV,HoTen,NgaySinh,GioiTinh,QueQuan,MaLop) VALUES
(N'SV001', N'Phan Huỳnh Viết Thiện','2005-02-07',N'Nam',N'Đà Nẵng',   N'21T1'),
(N'SV002', N'Hồ Thành Tài',          '2005-08-31',N'Nam',N'Đà Nẵng',   N'21T1'),
(N'SV003', N'Lê Văn Mạnh',           '2005-01-15',N'Nam',N'Đà Nẵng',   N'22T1'),
(N'SV004', N'Phạm Thị Duyên',        '2005-07-02',N'Nữ', N'Huế',       N'22T1'),
(N'SV005', N'Hoàng Văn Nam',         '2005-11-30',N'Nam',N'Quảng Ninh',N'21T2'),
(N'SV006', N'Võ Thị Hoa',            '2005-03-22',N'Nữ', N'Quảng Nam', N'21T2'),
(N'SV007', N'Đặng Văn Giang',        '2004-06-18',N'Nam',N'Nam Định',  N'22T2'),
(N'SV008', N'Ngô Thị Hằng',          '2005-08-05',N'Nữ', N'Nghệ An',   N'22T2'),
(N'SV009', N'Bùi Văn Ngọc',          '2003-10-12',N'Nam',N'Thái Bình', N'21T1'),
(N'SV010', N'Phan Thị Huyền',        '2003-12-25',N'Nữ', N'Bình Định', N'21T2');
GO

/* BangDiem: 10 dòng – dùng MaMH, DiemTB đã tính sẵn */
INSERT INTO dbo.BangDiem(MaSV,MaMH,DiemCC,DiemGK,DiemCK,DiemTB,XepLoai) VALUES

-- SV001: Phan Huỳnh Viết Thiện (Học lực: Giỏi/Xuất sắc)
(N'SV001', N'MH001', 9.0, 8.5, 9.0, 8.85, N'Giỏi'),
(N'SV001', N'MH002', 8.0, 8.0, 8.5, 8.30, N'Giỏi'),
(N'SV001', N'MH003', 9.0, 9.0, 9.5, 9.30, N'Xuất sắc'),
(N'SV001', N'MH004', 7.0, 8.0, 7.5, 7.60, N'Khá'),
(N'SV001', N'MH005', 9.0, 9.0, 9.0, 9.00, N'Xuất sắc'),
(N'SV001', N'MH006', 8.5, 8.0, 8.5, 8.35, N'Giỏi'),
(N'SV001', N'MH008', 8.0, 9.0, 9.0, 8.90, N'Giỏi'),

-- SV002: Hồ Thành Tài (Học lực: Khá/Giỏi)
(N'SV002', N'MH003', 7.5, 7.0, 7.2, 7.17, N'Khá'),
(N'SV002', N'MH005', 8.0, 8.0, 8.0, 8.00, N'Giỏi'),
(N'SV002', N'MH006', 7.0, 6.5, 7.0, 6.85, N'Trung bình'),
(N'SV002', N'MH007', 9.0, 8.5, 8.0, 8.25, N'Giỏi'),
(N'SV002', N'MH001', 7.0, 7.5, 7.5, 7.40, N'Khá'),
(N'SV002', N'MH004', 8.0, 8.0, 8.5, 8.30, N'Giỏi'),
(N'SV002', N'MH010', 6.5, 7.0, 7.0, 6.95, N'Trung bình'),

-- SV003: Lê Văn Mạnh (Học lực: Trung bình/Khá)
(N'SV003', N'MH004', 5.0, 5.5, 5.7, 5.57, N'Trung bình'),
(N'SV003', N'MH009', 8.0, 8.5, 8.5, 8.45, N'Giỏi'),
(N'SV003', N'MH008', 6.0, 6.0, 6.0, 6.00, N'Trung bình'),
(N'SV003', N'MH001', 7.0, 7.0, 7.5, 7.30, N'Khá'),
(N'SV003', N'MH002', 5.5, 6.0, 6.0, 5.95, N'Trung bình'),
(N'SV003', N'MH007', 7.5, 7.0, 7.0, 7.05, N'Khá'),
(N'SV003', N'MH005', 6.0, 6.5, 6.5, 6.45, N'Trung bình'),

-- SV004: Phạm Thị Duyên (Học lực: Yếu/Trung bình)
(N'SV004', N'MH005', 4.0, 4.5, 4.8, 4.63, N'Yếu'),
(N'SV004', N'MH001', 5.0, 5.0, 5.5, 5.30, N'Trung bình'),
(N'SV004', N'MH007', 6.0, 6.5, 6.5, 6.45, N'Trung bình'),
(N'SV004', N'MH002', 3.0, 4.0, 4.0, 3.90, N'Yếu'),
(N'SV004', N'MH008', 5.0, 5.0, 5.0, 5.00, N'Trung bình'),
(N'SV004', N'MH004', 4.5, 4.5, 5.0, 4.80, N'Yếu'),
(N'SV004', N'MH009', 6.0, 6.0, 6.0, 6.00, N'Trung bình'),

-- SV005: Hoàng Văn Nam (Học lực: Yếu/Kém)
(N'SV005', N'MH009', 3.0, 3.0, 3.3, 3.18, N'Kém'),
(N'SV005', N'MH004', 5.0, 4.5, 5.0, 4.85, N'Yếu'),
(N'SV005', N'MH003', 6.0, 5.5, 5.5, 5.55, N'Trung bình'),
(N'SV005', N'MH006', 4.0, 4.0, 4.5, 4.30, N'Yếu'),
(N'SV005', N'MH001', 5.0, 5.0, 5.0, 5.00, N'Trung bình'),
(N'SV005', N'MH002', 3.5, 4.0, 4.0, 3.95, N'Kém'),
(N'SV005', N'MH007', 4.5, 5.0, 5.0, 4.95, N'Yếu'),

-- SV006: Võ Thị Hoa (Học lực: Giỏi/Xuất sắc)
(N'SV006', N'MH006', 8.8, 8.0, 8.7, 8.50, N'Giỏi'),
(N'SV006', N'MH001', 9.0, 9.0, 9.0, 9.00, N'Xuất sắc'),
(N'SV006', N'MH002', 8.5, 8.5, 8.0, 8.20, N'Giỏi'),
(N'SV006', N'MH003', 8.0, 8.0, 8.5, 8.30, N'Giỏi'),
(N'SV006', N'MH010', 9.0, 8.5, 9.0, 8.85, N'Giỏi'),
(N'SV006', N'MH005', 8.0, 8.5, 8.0, 8.15, N'Giỏi'),
(N'SV006', N'MH008', 9.5, 9.0, 9.5, 9.35, N'Xuất sắc'),

-- SV007: Đặng Văn Giang (Học lực: Trung bình/Khá)
(N'SV007', N'MH007', 6.5, 6.0, 6.2, 6.17, N'Trung bình'),
(N'SV007', N'MH008', 7.0, 7.5, 7.5, 7.45, N'Khá'),
(N'SV007', N'MH009', 5.0, 5.0, 5.5, 5.30, N'Trung bình'),
(N'SV007', N'MH010', 4.5, 5.0, 5.0, 4.95, N'Yếu'),
(N'SV007', N'MH001', 6.0, 6.5, 6.5, 6.45, N'Trung bình'),
(N'SV007', N'MH003', 7.5, 7.0, 7.0, 7.05, N'Khá'),
(N'SV007', N'MH004', 5.5, 6.0, 6.0, 5.95, N'Trung bình'),

-- SV008: Ngô Thị Hằng (Học lực: Khá/Giỏi)
(N'SV008', N'MH010', 7.8, 7.8, 8.0, 7.92, N'Khá'),
(N'SV008', N'MH005', 8.0, 8.5, 8.5, 8.45, N'Giỏi'),
(N'SV008', N'MH006', 8.5, 8.0, 8.0, 8.05, N'Giỏi'),
(N'SV008', N'MH001', 7.0, 7.5, 7.0, 7.15, N'Khá'),
(N'SV008', N'MH002', 8.0, 8.0, 8.0, 8.00, N'Giỏi'),
(N'SV008', N'MH003', 7.5, 7.0, 7.5, 7.35, N'Khá'),
(N'SV008', N'MH008', 8.0, 8.0, 8.5, 8.30, N'Giỏi'),

-- SV009: Bùi Văn Ngọc (Học lực: Trung bình)
(N'SV009', N'MH008', 5.8, 6.0, 5.9, 5.92, N'Trung bình'),
(N'SV009', N'MH002', 6.0, 6.5, 6.5, 6.45, N'Trung bình'),
(N'SV009', N'MH003', 7.0, 7.0, 7.5, 7.30, N'Khá'),
(N'SV009', N'MH004', 5.0, 5.0, 5.5, 5.30, N'Trung bình'),
(N'SV009', N'MH007', 5.5, 6.0, 6.0, 5.95, N'Trung bình'),
(N'SV009', N'MH009', 6.5, 6.0, 6.0, 6.05, N'Trung bình'),
(N'SV009', N'MH001', 4.5, 5.0, 5.0, 4.95, N'Yếu'),

-- SV010: Phan Thị Huyền (Học lực: Khá/Giỏi)
(N'SV010', N'MH002', 7.2, 7.0, 7.5, 7.32, N'Khá'),
(N'SV010', N'MH005', 8.5, 8.0, 8.5, 8.35, N'Giỏi'),
(N'SV010', N'MH006', 9.0, 8.5, 9.0, 8.85, N'Giỏi'),
(N'SV010', N'MH007', 7.0, 7.0, 7.0, 7.00, N'Khá'),
(N'SV010', N'MH008', 8.0, 8.0, 8.0, 8.00, N'Giỏi'),
(N'SV010', N'MH009', 7.5, 7.5, 7.0, 7.20, N'Khá'),
(N'SV010', N'MH001', 8.0, 8.5, 8.5, 8.45, N'Giỏi');
GO

/* Chỉ mục hỗ trợ tra cứu theo khóa ngoại (khuyến nghị) */
CREATE INDEX IX_BangDiem_MaSV ON dbo.BangDiem(MaSV);
CREATE INDEX IX_BangDiem_MaMH ON dbo.BangDiem(MaMH);
GO

/* Kiểm tra JOIN 3 bảng */
SELECT
    sv.MaSV, sv.HoTen,
    l.MaLop, l.TenLop,
    mh.MaMH, mh.TenMH,
    bd.DiemTB, bd.XepLoai
FROM dbo.BangDiem AS bd
JOIN dbo.SinhVien AS sv ON sv.MaSV = bd.MaSV
LEFT JOIN dbo.Lop      AS l  ON l.MaLop = sv.MaLop
JOIN dbo.MonHoc  AS mh ON mh.MaMH = bd.MaMH
ORDER BY sv.MaSV, mh.MaMH;
GO
