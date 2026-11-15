-- ==============================================================================
-- THỦ TỤC LƯU TRỮ (STORED PROCEDURES) HỆ THỐNG QUẢN LÝ BÁN MÁY VI TÍNH
-- ==============================================================================
USE QLBanMayViTinh;
GO

-- 1. Thủ tục lấy danh sách máy vi tính kèm tên các linh kiện
IF OBJECT_ID('sp_GetMayViTinh', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetMayViTinh;
GO
CREATE PROCEDURE sp_GetMayViTinh
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.MaMay, m.TenMay, l.TenLoai, h.TenHangSX, c.TenChip, r.TenRAM, 
           o.TenOCung, dl.TenDungLuong, td.TenTocDo, mh.TenManHinh,
           m.SoLuong, m.DonGiaNhap, m.DonGiaBan, m.GhiChu
    FROM MayViTinh m
    LEFT JOIN LoaiMay l ON m.MaLoai = l.MaLoai
    LEFT JOIN HangSanXuat h ON m.MaHangSX = h.MaHangSX
    LEFT JOIN Chip c ON m.MaChip = c.MaChip
    LEFT JOIN RAM r ON m.MaRAM = r.MaRAM
    LEFT JOIN OCung o ON m.MaOCung = o.MaOCung
    LEFT JOIN DungLuong dl ON m.MaDungLuong = dl.MaDungLuong
    LEFT JOIN TocDo td ON m.MaTocDo = td.MaTocDo
    LEFT JOIN ManHinh mh ON m.MaManHinh = mh.MaManHinh;
END;
GO

-- 2. Thủ tục thêm mới máy vi tính
IF OBJECT_ID('sp_InsertMayViTinh', 'P') IS NOT NULL
    DROP PROCEDURE sp_InsertMayViTinh;
GO
CREATE PROCEDURE sp_InsertMayViTinh
    @MaMay NVARCHAR(20),
    @TenMay NVARCHAR(100),
    @MaLoai NVARCHAR(20) = NULL,
    @MaHangSX NVARCHAR(20) = NULL,
    @MaChip NVARCHAR(20) = NULL,
    @MaRAM NVARCHAR(20) = NULL,
    @MaOCung NVARCHAR(20) = NULL,
    @SoLuong INT = 0,
    @DonGiaNhap FLOAT = 0,
    @DonGiaBan FLOAT = 0,
    @GhiChu NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO MayViTinh (MaMay, TenMay, MaLoai, MaHangSX, MaChip, MaRAM, MaOCung, 
                           SoLuong, DonGiaNhap, DonGiaBan, GhiChu)
    VALUES (@MaMay, @TenMay, @MaLoai, @MaHangSX, @MaChip, @MaRAM, @MaOCung, 
            @SoLuong, @DonGiaNhap, @DonGiaBan, @GhiChu);
END;
GO

-- 3. Thủ tục cập nhật thông tin máy vi tính
IF OBJECT_ID('sp_UpdateMayViTinh', 'P') IS NOT NULL
    DROP PROCEDURE sp_UpdateMayViTinh;
GO
CREATE PROCEDURE sp_UpdateMayViTinh
    @MaMay NVARCHAR(20),
    @TenMay NVARCHAR(100),
    @MaLoai NVARCHAR(20) = NULL,
    @MaHangSX NVARCHAR(20) = NULL,
    @MaChip NVARCHAR(20) = NULL,
    @MaRAM NVARCHAR(20) = NULL,
    @MaOCung NVARCHAR(20) = NULL,
    @SoLuong INT = 0,
    @DonGiaNhap FLOAT = 0,
    @DonGiaBan FLOAT = 0,
    @GhiChu NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE MayViTinh
    SET TenMay = @TenMay,
        MaLoai = @MaLoai,
        MaHangSX = @MaHangSX,
        MaChip = @MaChip,
        MaRAM = @MaRAM,
        MaOCung = @MaOCung,
        SoLuong = @SoLuong,
        DonGiaNhap = @DonGiaNhap,
        DonGiaBan = @DonGiaBan,
        GhiChu = @GhiChu
    WHERE MaMay = @MaMay;
END;
GO

-- 4. Thủ tục xóa máy vi tính an toàn
IF OBJECT_ID('sp_DeleteMayViTinh', 'P') IS NOT NULL
    DROP PROCEDURE sp_DeleteMayViTinh;
GO
CREATE PROCEDURE sp_DeleteMayViTinh
    @MaMay NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM MayViTinh WHERE MaMay = @MaMay;
END;
GO

-- 5. Thủ tục tìm kiếm máy vi tính theo từ khóa động
IF OBJECT_ID('sp_SearchMayViTinh', 'P') IS NOT NULL
    DROP PROCEDURE sp_SearchMayViTinh;
GO
CREATE PROCEDURE sp_SearchMayViTinh
    @Keyword NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.MaMay, m.TenMay, l.TenLoai, h.TenHangSX, c.TenChip, r.TenRAM, m.SoLuong, m.DonGiaBan
    FROM MayViTinh m
    LEFT JOIN LoaiMay l ON m.MaLoai = l.MaLoai
    LEFT JOIN HangSanXuat h ON m.MaHangSX = h.MaHangSX
    LEFT JOIN Chip c ON m.MaChip = c.MaChip
    LEFT JOIN RAM r ON m.MaRAM = r.MaRAM
    WHERE m.MaMay LIKE '%' + @Keyword + '%' 
       OR m.TenMay LIKE '%' + @Keyword + '%'
       OR h.TenHangSX LIKE '%' + @Keyword + '%';
END;
GO

-- 6. Thủ tục thống kê doanh thu theo khoảng thời gian
IF OBJECT_ID('sp_ThongKeDoanhThu', 'P') IS NOT NULL
    DROP PROCEDURE sp_ThongKeDoanhThu;
GO
CREATE PROCEDURE sp_ThongKeDoanhThu
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT NgayBan, COUNT(SoHDB) AS SoHoaDon, SUM(TongTien) AS TongDoanhThu
    FROM tblHoaDonBan
    WHERE NgayBan >= @TuNgay AND NgayBan <= @DenNgay
    GROUP BY NgayBan
    ORDER BY NgayBan DESC;
END;
GO

-- 7. Thủ tục thống kê Top 5 sản phẩm bán chạy nhất
IF OBJECT_ID('sp_Top5BanChay', 'P') IS NOT NULL
    DROP PROCEDURE sp_Top5BanChay;
GO
CREATE PROCEDURE sp_Top5BanChay
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 5 m.TenMay, SUM(ct.SoLuong) AS TongDaBan, SUM(ct.ThanhTien) AS DoanhThu
    FROM tblChiTietHDBan ct
    INNER JOIN MayViTinh m ON ct.MaMay = m.MaMay
    GROUP BY m.TenMay
    ORDER BY TongDaBan DESC;
END;
GO

-- 8. Thủ tục cảnh báo hàng tồn kho sắp hết
IF OBJECT_ID('sp_CanhBaoTonKho', 'P') IS NOT NULL
    DROP PROCEDURE sp_CanhBaoTonKho;
GO
CREATE PROCEDURE sp_CanhBaoTonKho
    @NguongTon INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaMay, TenMay, SoLuong, DonGiaBan
    FROM MayViTinh
    WHERE SoLuong <= @NguongTon
    ORDER BY SoLuong ASC;
END;
GO

