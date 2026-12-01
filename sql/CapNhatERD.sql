SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.DoanhNghieps', N'U') IS NULL THROW 50000, 'Select the existing recruitment database first.', 1;
IF COL_LENGTH(N'dbo.DoanhNghieps', N'MaDN') IS NULL
BEGIN
    ALTER TABLE dbo.DoanhNghieps ADD MaDN nvarchar(100) NULL, NguoiDaiDien nvarchar(100) NULL, NgayThanhLap date NULL, QuyMoNhanSu nvarchar(50) NULL, MoTa nvarchar(max) NULL, LoaiHinhId int NULL, XaPhuongId int NULL;
    ALTER TABLE dbo.DoanhNghieps ALTER COLUMN MaSoThue nvarchar(15) NOT NULL;
    ALTER TABLE dbo.HoSoTuyenDungs ALTER COLUMN DotTuyenDung nvarchar(50) NOT NULL;
    ALTER TABLE dbo.HoSoTuyenDungs ALTER COLUMN MaHoSo nvarchar(50) NOT NULL;
    ALTER TABLE dbo.ChiTietTuyenDungs ALTER COLUMN MoTaCongViec nvarchar(max) NULL;
    ALTER TABLE dbo.HoSoTuyenDungs ADD TieuDeHS nvarchar(200) NULL, NgayDuyet datetime2 NULL;
    ALTER TABLE dbo.ChiTietTuyenDungs ADD MaCT nvarchar(50), MucLuongTu decimal(18,2) NULL, MucLuongDen decimal(18,2) NULL, HanNop datetime2 NULL, HinhThucLamViec nvarchar(50) NULL, KinhNghiemToiThieu int NULL, QuyenLoi nvarchar(max) NULL, TrangThai nvarchar(50) NULL;
    ALTER TABLE dbo.ViTriTuyenDungs ADD CapBac nvarchar(50) NULL, NganhNgheId int NULL;
    ALTER TABLE dbo.BangCaps ADD ThuTuCap int NULL;
    ALTER TABLE dbo.ChungChis ADD ToChucCap nvarchar(100) NULL;
    ALTER TABLE dbo.KyNangs ADD LoaiKyNang nvarchar(50) NULL;
    ALTER TABLE dbo.KienThucs ADD LinhVuc nvarchar(100) NULL;
    ALTER TABLE dbo.NganhNghes ALTER COLUMN Ma nvarchar(50) NOT NULL;
    ALTER TABLE dbo.ViTriTuyenDungs ALTER COLUMN Ma nvarchar(50) NOT NULL;
    ALTER TABLE dbo.KienThucs ALTER COLUMN Ma nvarchar(50) NOT NULL;
    ALTER TABLE dbo.KyNangs ALTER COLUMN Ma nvarchar(50) NOT NULL;
    ALTER TABLE dbo.ChungChis ALTER COLUMN Ma nvarchar(50) NOT NULL;
    ALTER TABLE dbo.BangCaps ALTER COLUMN Ma nvarchar(50) NOT NULL;
    CREATE TABLE dbo.LoaiHinhs (Id int IDENTITY PRIMARY KEY, Ma nvarchar(50) NOT NULL UNIQUE, Ten nvarchar(200) NOT NULL, MoTa nvarchar(300) NULL, ConSuDung bit NOT NULL);
    CREATE TABLE dbo.TinhThanhs (Id int IDENTITY PRIMARY KEY, Ma nvarchar(50) NOT NULL UNIQUE, Ten nvarchar(200) NOT NULL, MoTa nvarchar(300) NULL, ConSuDung bit NOT NULL, CapHanhChinh nvarchar(30) NULL);
    CREATE TABLE dbo.XaPhuongs (Id int IDENTITY PRIMARY KEY, Ma nvarchar(50) NOT NULL UNIQUE, Ten nvarchar(200) NOT NULL, MoTa nvarchar(300) NULL, ConSuDung bit NOT NULL, LoaiDonVi nvarchar(20) NULL, TinhThanhId int NOT NULL REFERENCES dbo.TinhThanhs(Id));
    CREATE TABLE dbo.NguoiLienHes (Id int IDENTITY PRIMARY KEY, MaNLH nvarchar(50) NOT NULL UNIQUE, HoTenNLH nvarchar(50) NOT NULL, GioiTinh nvarchar(10) NULL, ChucVu nvarchar(100) NULL, PhongBan nvarchar(100) NULL, SDT nvarchar(15) NULL, Email nvarchar(100) NULL, LaLienHeChinh bit NOT NULL, DoanhNghiepId int NOT NULL REFERENCES dbo.DoanhNghieps(Id) ON DELETE CASCADE);
    CREATE TABLE dbo.YeuCauBangCap (ChiTietTuyenDungId int NOT NULL REFERENCES dbo.ChiTietTuyenDungs(Id) ON DELETE CASCADE, BangCapId int NOT NULL REFERENCES dbo.BangCaps(Id), ChuyenNganhYeuCau nvarchar(100) NULL, BatBuoc bit NOT NULL, PRIMARY KEY (ChiTietTuyenDungId, BangCapId));
    INSERT dbo.YeuCauBangCap (ChiTietTuyenDungId, BangCapId, BatBuoc) SELECT Id, BangCapId, 1 FROM dbo.ChiTietTuyenDungs WHERE BangCapId IS NOT NULL;
    INSERT dbo.NguoiLienHes (MaNLH, HoTenNLH, LaLienHeChinh, DoanhNghiepId) SELECT CONCAT('NLH-', Id), LEFT(NguoiLienHe, 50), 1, Id FROM dbo.DoanhNghieps WHERE NULLIF(LTRIM(RTRIM(NguoiLienHe)), '') IS NOT NULL;
    ALTER TABLE dbo.DoanhNghieps ADD FOREIGN KEY (LoaiHinhId) REFERENCES dbo.LoaiHinhs(Id), FOREIGN KEY (XaPhuongId) REFERENCES dbo.XaPhuongs(Id);
    EXEC(N'UPDATE v SET NganhNgheId = nguon.NganhNgheId
        FROM dbo.ViTriTuyenDungs v
        INNER JOIN (
            SELECT ViTriTuyenDungId, MIN(NganhNgheId) AS NganhNgheId
            FROM dbo.ChiTietTuyenDungs
            GROUP BY ViTriTuyenDungId
            HAVING COUNT(DISTINCT NganhNgheId) = 1
        ) nguon ON nguon.ViTriTuyenDungId = v.Id');
    ALTER TABLE dbo.ViTriTuyenDungs ADD FOREIGN KEY (NganhNgheId) REFERENCES dbo.NganhNghes(Id);
    EXEC(N'CREATE UNIQUE INDEX IX_DoanhNghieps_MaDN ON dbo.DoanhNghieps(MaDN) WHERE MaDN IS NOT NULL');
    EXEC(N'CREATE UNIQUE INDEX IX_ChiTietTuyenDungs_MaCT ON dbo.ChiTietTuyenDungs(MaCT) WHERE MaCT IS NOT NULL');
    ALTER TABLE dbo.ChiTiet_KienThuc ADD MucDoYeuCau nvarchar(50) NULL, BatBuoc bit NOT NULL DEFAULT (1);
    ALTER TABLE dbo.ChiTiet_KyNang ADD MucDoThanhThao nvarchar(50) NULL, SoNamKinhNghiem int NULL, BatBuoc bit NOT NULL DEFAULT (1);
    ALTER TABLE dbo.ChiTiet_ChungChi ADD DiemToiThieu decimal(5,2) NULL, BatBuoc bit NOT NULL DEFAULT (1);
END;
COMMIT;
