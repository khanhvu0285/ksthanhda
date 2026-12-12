USE [master]
GO

IF DB_ID(N'Hotel') IS NULL
BEGIN
    CREATE DATABASE [Hotel]
     CONTAINMENT = NONE
     WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF;
END
GO

DECLARE @MajorVersion INT = CONVERT(INT, SERVERPROPERTY('ProductMajorVersion'));
IF @MajorVersion >= 17
BEGIN
    EXEC(N'ALTER DATABASE [Hotel] SET COMPATIBILITY_LEVEL = 170;');
    EXEC(N'ALTER DATABASE [Hotel] SET OPTIMIZED_LOCKING = OFF;');
END
ELSE IF @MajorVersion = 16
BEGIN
    EXEC(N'ALTER DATABASE [Hotel] SET COMPATIBILITY_LEVEL = 160;');
END
ELSE
BEGIN
    EXEC(N'ALTER DATABASE [Hotel] SET COMPATIBILITY_LEVEL = 150;');
END
GO

IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
BEGIN
    EXEC [Hotel].[dbo].[sp_fulltext_database] @action = 'enable'
END
GO
ALTER DATABASE [Hotel] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [Hotel] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [Hotel] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [Hotel] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [Hotel] SET ARITHABORT OFF 
GO
ALTER DATABASE [Hotel] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [Hotel] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [Hotel] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [Hotel] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [Hotel] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [Hotel] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [Hotel] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [Hotel] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [Hotel] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [Hotel] SET  DISABLE_BROKER 
GO
ALTER DATABASE [Hotel] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [Hotel] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [Hotel] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [Hotel] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [Hotel] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [Hotel] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [Hotel] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [Hotel] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [Hotel] SET  MULTI_USER 
GO
ALTER DATABASE [Hotel] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [Hotel] SET DB_CHAINING OFF 
GO
ALTER DATABASE [Hotel] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [Hotel] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [Hotel] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [Hotel] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [Hotel] SET QUERY_STORE = ON
GO
ALTER DATABASE [Hotel] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [Hotel]
GO
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'DM') EXEC(N'CREATE SCHEMA [DM]');
GO
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'DP') EXEC(N'CREATE SCHEMA [DP]');
GO
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'LT') EXEC(N'CREATE SCHEMA [LT]');
GO
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'TC') EXEC(N'CREATE SCHEMA [TC]');
GO
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'GS') EXEC(N'CREATE SCHEMA [GS]');
GO
/****** Object:  UserDefinedFunction [DP].[GetNewMaDatPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Minh Quân (Sync Hotel)
-- Create date: 2026-11-27
-- Description:	Tự sinh mã đặt phòng mới theo ngày (DPyyMMdd0001)
-- =============================================
CREATE OR ALTER FUNCTION [DP].[GetNewMaDatPhong]()
RETURNS NVARCHAR(30)
AS
BEGIN
    DECLARE @Prefix NVARCHAR(10) =
        N'DP'
        + RIGHT(CONVERT(NVARCHAR(4), YEAR(GETDATE())), 2)
        + FORMAT(GETDATE(), 'MM')
        + FORMAT(GETDATE(), 'dd');

    DECLARE @NextSeq INT = ISNULL(
        (
            SELECT MAX(TRY_CONVERT(INT, RIGHT([MaDatPhong], 4)))
            FROM [DP].[DatPhong] WITH (NOLOCK)
            WHERE [MaDatPhong] LIKE @Prefix + N'%'
              AND LEN([MaDatPhong]) = LEN(@Prefix) + 4
        ),
        0
    ) + 1;

    RETURN @Prefix + FORMAT(@NextSeq, '0000');
END

GO
/****** Object:  Table [DM].[Phong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [DM].[Phong](
	[PhongId] [uniqueidentifier] NOT NULL,
	[SoPhong] [nvarchar](20) NULL,
	[Tang] [int] NULL,
	[LoaiPhongId] [uniqueidentifier] NULL,
	[TrangThaiPhong] [int] NULL,
	[GhiChu] [nvarchar](500) NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_Phong] PRIMARY KEY CLUSTERED 
(
	[PhongId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [LT].[LichSuTrangThaiPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [LT].[LichSuTrangThaiPhong](
	[LichSuId] [uniqueidentifier] NOT NULL,
	[PhongId] [uniqueidentifier] NULL,
	[TuTrangThai] [int] NULL,
	[DenTrangThai] [int] NULL,
	[HanhDongNguon] [nvarchar](50) NULL,
	[LuuTruId] [uniqueidentifier] NULL,
	[DatPhongId] [uniqueidentifier] NULL,
	[GhiChu] [nvarchar](500) NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_LichSuTrangThaiPhong] PRIMARY KEY CLUSTERED 
(
	[LichSuId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [LT].[GetItemLichSuTrangThaiPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 0. Cap nhat LichSuTrangThaiPhong TVF bo sung CreateBy / CreateDate cho Kiem tra dot xuat (Yeu cau 7)
CREATE OR ALTER FUNCTION [LT].[GetItemLichSuTrangThaiPhong]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT l.[LichSuId]
        ,l.[PhongId]
        ,p.[SoPhong]
        ,l.[TuTrangThai]
        ,l.[DenTrangThai]
        ,l.[HanhDongNguon]
        ,l.[LuuTruId]
        ,l.[DatPhongId]
        ,l.[GhiChu]
        ,l.[CreateBy]
        ,l.[CreateDate]
    FROM [LT].[LichSuTrangThaiPhong] l WITH (NOLOCK)
    LEFT JOIN [DM].[Phong] p WITH (NOLOCK) ON l.[PhongId] = p.[PhongId]
    WHERE l.[LichSuId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
);

GO
/****** Object:  Table [GS].[CanhBaoDoiSoat]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [GS].[CanhBaoDoiSoat](
	[CanhBaoId] [uniqueidentifier] NOT NULL,
	[PhongId] [uniqueidentifier] NOT NULL,
	[LoaiCanhBao] [int] NOT NULL,
	[MucDo] [int] NOT NULL,
	[MoTa] [nvarchar](500) NOT NULL,
	[TrangThai] [int] NOT NULL,
	[GhiChuXuLy] [nvarchar](500) NULL,
	[NguoiBao] [nvarchar](50) NOT NULL,
	[ThoiGianPhatHien] [datetime] NOT NULL,
	[NguoiXuLy] [nvarchar](50) NULL,
	[ThoiGianXuLy] [datetime] NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_CanhBaoDoiSoat] PRIMARY KEY CLUSTERED 
(
	[CanhBaoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [GS].[GetItemCanhBaoDoiSoat]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 12. CanhBaoDoiSoat
CREATE OR ALTER FUNCTION [GS].[GetItemCanhBaoDoiSoat]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT cb.[CanhBaoId]
        ,cb.[PhongId]
        ,p.[SoPhong]
        ,cb.[LoaiCanhBao]
        ,cb.[MucDo]
        ,cb.[MoTa]
        ,cb.[TrangThai]
        ,cb.[GhiChuXuLy]
        ,cb.[NguoiBao]
        ,cb.[ThoiGianPhatHien]
        ,cb.[NguoiXuLy]
        ,cb.[ThoiGianXuLy]
    FROM [GS].[CanhBaoDoiSoat] cb WITH (NOLOCK)
    INNER JOIN [DM].[Phong] p WITH (NOLOCK) ON cb.[PhongId] = p.[PhongId]
    WHERE cb.[CanhBaoId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
);

GO
/****** Object:  UserDefinedFunction [GS].[GetListCanhBaoDoiSoat]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [GS].[GetListCanhBaoDoiSoat]
(
    @PhongId     UNIQUEIDENTIFIER = NULL,
    @LoaiCanhBao INT              = NULL,
    @TrangThai   INT              = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT cb.[CanhBaoId]
        ,cb.[PhongId]
        ,p.[SoPhong]
        ,cb.[LoaiCanhBao]
        ,cb.[MucDo]
        ,cb.[MoTa]
        ,cb.[TrangThai]
        ,cb.[GhiChuXuLy]
        ,cb.[NguoiBao]
        ,cb.[ThoiGianPhatHien]
        ,cb.[NguoiXuLy]
        ,cb.[ThoiGianXuLy]
    FROM [GS].[CanhBaoDoiSoat] cb WITH (NOLOCK)
    INNER JOIN [DM].[Phong] p WITH (NOLOCK) ON cb.[PhongId] = p.[PhongId]
    WHERE (@PhongId IS NULL OR cb.[PhongId] = @PhongId)
      AND (@LoaiCanhBao IS NULL OR cb.[LoaiCanhBao] = @LoaiCanhBao)
      AND (@TrangThai IS NULL OR cb.[TrangThai] = @TrangThai)
);

GO
/****** Object:  Table [DM].[LoaiPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [DM].[LoaiPhong](
	[LoaiPhongId] [uniqueidentifier] NOT NULL,
	[TenLoaiPhong] [nvarchar](100) NULL,
	[GiaGio] [decimal](18, 0) NULL,
	[GiaQuaDem] [decimal](18, 0) NULL,
	[GiaNgay] [decimal](18, 0) NULL,
	[GiaPhuThuQuaGio] [decimal](18, 0) NULL,
	[Gia1Phan3QuaDem] [decimal](18, 0) NULL,
	[Gia1Phan2QuaDem] [decimal](18, 0) NULL,
	[SoKhachToiDa] [int] NULL,
	[MoTa] [nvarchar](500) NULL,
	[TrangThai] [int] NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_LoaiPhong] PRIMARY KEY CLUSTERED 
(
	[LoaiPhongId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [DP].[ChiTietDatPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [DP].[ChiTietDatPhong](
	[ChiTietDatPhongId] [uniqueidentifier] NOT NULL,
	[DatPhongId] [uniqueidentifier] NOT NULL,
	[PhongId] [uniqueidentifier] NOT NULL,
	[HinhThucThue] [int] NOT NULL,
	[DonGiaDuKien] [decimal](18, 0) NOT NULL,
	[TrangThai] [int] NOT NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_ChiTietDatPhong] PRIMARY KEY CLUSTERED 
(
	[ChiTietDatPhongId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [DP].[GetItemChiTietDatPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [DP].[GetItemChiTietDatPhong]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT ct.[ChiTietDatPhongId]
        ,ct.[DatPhongId]
        ,ct.[PhongId]
        ,p.[SoPhong]
        ,lp.[TenLoaiPhong]
        ,ct.[HinhThucThue]
        ,ct.[DonGiaDuKien]
        ,ct.[TrangThai]
    FROM [DP].[ChiTietDatPhong] ct WITH (NOLOCK)
    INNER JOIN [DM].[Phong] p WITH (NOLOCK) ON ct.[PhongId] = p.[PhongId]
    INNER JOIN [DM].[LoaiPhong] lp WITH (NOLOCK) ON p.[LoaiPhongId] = lp.[LoaiPhongId]
    WHERE ct.[ChiTietDatPhongId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
);

GO
/****** Object:  UserDefinedFunction [DP].[GetListChiTietDatPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [DP].[GetListChiTietDatPhong]
(
    @DatPhongId UNIQUEIDENTIFIER = NULL,
    @PhongId    UNIQUEIDENTIFIER = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT ct.[ChiTietDatPhongId]
        ,ct.[DatPhongId]
        ,ct.[PhongId]
        ,p.[SoPhong]
        ,lp.[TenLoaiPhong]
        ,ct.[HinhThucThue]
        ,ct.[DonGiaDuKien]
        ,ct.[TrangThai]
    FROM [DP].[ChiTietDatPhong] ct WITH (NOLOCK)
    INNER JOIN [DM].[Phong] p WITH (NOLOCK) ON ct.[PhongId] = p.[PhongId]
    INNER JOIN [DM].[LoaiPhong] lp WITH (NOLOCK) ON p.[LoaiPhongId] = lp.[LoaiPhongId]
    WHERE (@DatPhongId IS NULL OR ct.[DatPhongId] = @DatPhongId)
      AND (@PhongId IS NULL OR ct.[PhongId] = @PhongId)
);

GO
/****** Object:  Table [DP].[KhachHang]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [DP].[KhachHang](
	[KhachHangId] [uniqueidentifier] NOT NULL,
	[HoTen] [nvarchar](120) NOT NULL,
	[SoDienThoai] [nvarchar](20) NULL,
	[SoGiayTo] [nvarchar](30) NULL,
	[GioiTinh] [int] NULL,
	[QuocTich] [nvarchar](60) NULL,
	[DiaChi] [nvarchar](max) NULL,
	[CccdMatTruoc] [varbinary](max) NULL,
	[CccdMatSau] [varbinary](max) NULL,
	[GhiChu] [nvarchar](500) NULL,
	[TrangThai] [int] NOT NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_KhachHang] PRIMARY KEY CLUSTERED 
(
	[KhachHangId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [LT].[LuuTruKhach]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [LT].[LuuTruKhach](
	[LuuTruKhachId] [uniqueidentifier] NOT NULL,
	[LuuTruId] [uniqueidentifier] NOT NULL,
	[KhachHangId] [uniqueidentifier] NOT NULL,
	[LaKhachChinh] [bit] NOT NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_LuuTruKhach] PRIMARY KEY CLUSTERED 
(
	[LuuTruKhachId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_LuuTruKhach_LuuTru_Khach] UNIQUE NONCLUSTERED 
(
	[LuuTruId] ASC,
	[KhachHangId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [LT].[GetItemLuuTruKhach]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 13. LuuTruKhach
CREATE OR ALTER FUNCTION [LT].[GetItemLuuTruKhach]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT ltk.[LuuTruKhachId]
        ,ltk.[LuuTruId]
        ,ltk.[KhachHangId]
        ,kh.[HoTen]
        ,kh.[SoDienThoai]
        ,kh.[SoGiayTo]
        ,kh.[GioiTinh]
        ,kh.[QuocTich]
        ,CAST(CASE WHEN kh.[CccdMatTruoc] IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS [CoCccdMatTruoc]
        ,CAST(CASE WHEN kh.[CccdMatSau] IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS [CoCccdMatSau]
        ,ltk.[LaKhachChinh]
    FROM [LT].[LuuTruKhach] ltk WITH (NOLOCK)
    INNER JOIN [DP].[KhachHang] kh WITH (NOLOCK) ON ltk.[KhachHangId] = kh.[KhachHangId]
    WHERE ltk.[LuuTruKhachId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
);

GO
/****** Object:  UserDefinedFunction [LT].[GetListLuuTruKhach]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [LT].[GetListLuuTruKhach]
(
    @LuuTruId UNIQUEIDENTIFIER = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT ltk.[LuuTruKhachId]
        ,ltk.[LuuTruId]
        ,ltk.[KhachHangId]
        ,kh.[HoTen]
        ,kh.[SoDienThoai]
        ,kh.[SoGiayTo]
        ,kh.[GioiTinh]
        ,kh.[QuocTich]
        ,CAST(CASE WHEN kh.[CccdMatTruoc] IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS [CoCccdMatTruoc]
        ,CAST(CASE WHEN kh.[CccdMatSau] IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS [CoCccdMatSau]
        ,ltk.[LaKhachChinh]
    FROM [LT].[LuuTruKhach] ltk WITH (NOLOCK)
    INNER JOIN [DP].[KhachHang] kh WITH (NOLOCK) ON ltk.[KhachHangId] = kh.[KhachHangId]
    WHERE (@LuuTruId IS NULL OR ltk.[LuuTruId] = @LuuTruId)
);

GO
/****** Object:  Table [DP].[DatPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [DP].[DatPhong](
	[DatPhongId] [uniqueidentifier] NOT NULL,
	[MaDatPhong] [nvarchar](30) NOT NULL,
	[KhachHangId] [uniqueidentifier] NOT NULL,
	[NguonDat] [int] NOT NULL,
	[NgayNhanDuKien] [datetime] NOT NULL,
	[NgayTraDuKien] [datetime] NOT NULL,
	[GioHenMoi] [datetime] NULL,
	[TongTienCoc] [decimal](18, 0) NOT NULL,
	[SoPhongDuKien] [int] NULL,
	[SoNguoiDuKien] [int] NULL,
	[SoPhongThucTe] [int] NULL,
	[SoKhachThucTe] [int] NULL,
	[HinhThucThueDuKien] [int] NULL,
	[LaDatUocChung] [bit] NOT NULL CONSTRAINT [DF_DatPhong_LaDatUocChung] DEFAULT ((0)),
	[UocChungDaChot] [bit] NOT NULL CONSTRAINT [DF_DatPhong_UocChungDaChot] DEFAULT ((0)),
	[TrangThai] [int] NOT NULL,
	[LyDoHuy] [nvarchar](500) NULL,
	[GhiChu] [nvarchar](500) NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_DatPhong] PRIMARY KEY CLUSTERED 
(
	[DatPhongId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_DatPhong_MaDatPhong] UNIQUE NONCLUSTERED 
(
	[MaDatPhong] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [TC].[PhanBoCoc]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [TC].[PhanBoCoc](
	[PhanBoCocId] [uniqueidentifier] NOT NULL,
	[DatPhongId] [uniqueidentifier] NOT NULL,
	[PhieuTinhTienId] [uniqueidentifier] NOT NULL,
	[SoTien] [decimal](18, 0) NOT NULL,
	[CreateBy] [nvarchar](50) NOT NULL,
	[CreateDate] [datetime] NOT NULL,
 CONSTRAINT [PK_PhanBoCoc] PRIMARY KEY CLUSTERED 
(
	[PhanBoCocId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [TC].[GetListPhanBoCoc]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 14. PhanBoCoc
CREATE OR ALTER FUNCTION [TC].[GetListPhanBoCoc]
(
    @DatPhongId UNIQUEIDENTIFIER = NULL,
    @PhieuTinhTienId    UNIQUEIDENTIFIER = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT pb.[PhanBoCocId]
        ,pb.[DatPhongId]
        ,dp.[MaDatPhong]
        ,pb.[PhieuTinhTienId]
        ,pb.[SoTien]
        ,pb.[CreateBy]
        ,pb.[CreateDate]
    FROM [TC].[PhanBoCoc] pb WITH (NOLOCK)
    INNER JOIN [DP].[DatPhong] dp WITH (NOLOCK) ON pb.[DatPhongId] = dp.[DatPhongId]
    WHERE (@DatPhongId IS NULL OR pb.[DatPhongId] = @DatPhongId)
      AND (@PhieuTinhTienId IS NULL OR pb.[PhieuTinhTienId] = @PhieuTinhTienId)
);

GO
/****** Object:  Table [DM].[DichVu]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [DM].[DichVu](
	[DichVuId] [uniqueidentifier] NOT NULL,
	[TenDichVu] [nvarchar](100) NOT NULL,
	[DonViTinh] [nvarchar](30) NULL,
	[DonGia] [decimal](18, 0) NOT NULL,
	[NhomDichVu] [int] NOT NULL,
	[TrangThai] [int] NOT NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_DichVu] PRIMARY KEY CLUSTERED 
(
	[DichVuId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_DichVu_TenDichVu] UNIQUE NONCLUSTERED 
(
	[TenDichVu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [TC].[ChiTietPhieuTinhTien]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [TC].[ChiTietPhieuTinhTien](
	[ChiTietPhieuTinhTienId] [uniqueidentifier] NOT NULL,
	[PhieuTinhTienId] [uniqueidentifier] NOT NULL,
	[LoaiDong] [int] NOT NULL,
	[DichVuId] [uniqueidentifier] NULL,
	[DienGiai] [nvarchar](200) NOT NULL,
	[SoLuong] [decimal](10, 2) NOT NULL,
	[DonGia] [decimal](18, 0) NOT NULL,
	[ThanhTien] [decimal](18, 0) NOT NULL,
	[LyDoDieuChinh] [nvarchar](500) NULL,
	[NgayNghiepVu] [date] NOT NULL,
	[CreateBy] [nvarchar](50) NOT NULL,
	[CreateDate] [datetime] NOT NULL,
 CONSTRAINT [PK_ChiTietPhieuTinhTien] PRIMARY KEY CLUSTERED 
(
	[ChiTietPhieuTinhTienId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [TC].[GetItemChiTietPhieuTinhTien]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 2. Bo sung TVF GetItemChiTietPhieuTinhTien & cap nhat GetListChiTietPhieuTinhTien (kem DonViTinh, NhomDichVu)
CREATE OR ALTER FUNCTION [TC].[GetItemChiTietPhieuTinhTien]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT ct.[ChiTietPhieuTinhTienId]
        ,ct.[PhieuTinhTienId]
        ,ct.[LoaiDong]
        ,ct.[DichVuId]
        ,dv.[TenDichVu]
        ,dv.[DonViTinh]
        ,dv.[NhomDichVu]
        ,ct.[DienGiai]
        ,ct.[SoLuong]
        ,ct.[DonGia]
        ,ct.[ThanhTien]
        ,ct.[LyDoDieuChinh]
        ,ct.[NgayNghiepVu]
        ,ct.[CreateBy]
        ,ct.[CreateDate]
    FROM [TC].[ChiTietPhieuTinhTien] ct WITH (NOLOCK)
    LEFT JOIN [DM].[DichVu] dv WITH (NOLOCK) ON ct.[DichVuId] = dv.[DichVuId]
    WHERE ct.[ChiTietPhieuTinhTienId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
);

GO
/****** Object:  Table [dbo].[UserAccount]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserAccount](
	[UserName] [nvarchar](50) NOT NULL,
	[PasswordHash] [nvarchar](500) NOT NULL,
	[Status] [int] NOT NULL,
	[SecurityStamp] [uniqueidentifier] NOT NULL,
	[LastLogin] [datetime] NULL,
	[AccessFailedCount] [int] NOT NULL,
	[LockoutEnd] [datetime] NULL,
	[LastFailedLoginAt] [datetime] NULL,
	[PasswordChangedAt] [datetime] NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime2](7) NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_UserAccount] PRIMARY KEY CLUSTERED 
(
	[UserName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Role]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Role](
	[RoleId] [int] NOT NULL,
	[RoleName] [nvarchar](255) NULL,
	[Status] [int] NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_Role] PRIMARY KEY CLUSTERED 
(
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UserRole]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserRole](
	[UserRoleId] [uniqueidentifier] NOT NULL,
	[UserName] [nvarchar](50) NULL,
	[RoleId] [int] NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_UserRole] PRIMARY KEY CLUSTERED 
(
	[UserRoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [dbo].[GetListUserAccount_ActiveAdmin]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Minh Quân (Sync Hotel)
-- Create date: 2026-11-27
-- Description:	Danh sách Admin đang hoạt động (Inline TVF)
-- =============================================
CREATE OR ALTER FUNCTION [dbo].[GetListUserAccount_ActiveAdmin]
(
    @ExcludeUserName NVARCHAR(50) = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT DISTINCT
        ua.[UserName]
    FROM [dbo].[UserAccount] AS ua WITH (NOLOCK)
    INNER JOIN [dbo].[UserRole] AS ur WITH (NOLOCK)
        ON ur.[UserName] = ua.[UserName]
    INNER JOIN [dbo].[Role] AS r WITH (NOLOCK)
        ON r.[RoleId] = ur.[RoleId]
    WHERE ua.[Status] = 1
      AND r.[RoleName] = N'Admin'
      AND ISNULL(r.[Status], 1) = 1
      AND (@ExcludeUserName IS NULL OR ua.[UserName] <> @ExcludeUserName)
);

GO
/****** Object:  UserDefinedFunction [dbo].[GetItemUserAccount]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Create date: 2026-11-25
-- Description:	Lấy thông tin 1 bản ghi bảng [dbo].[UserAccount] theo UserName
-- =============================================
CREATE OR ALTER FUNCTION [dbo].[GetItemUserAccount]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        [UserName],
        [PasswordHash],
        [Status],
        [SecurityStamp],
        [LastLogin],
        [AccessFailedCount],
        [LockoutEnd],
        [LastFailedLoginAt],
        [PasswordChangedAt]
    FROM [dbo].[UserAccount] WITH (NOLOCK)
    WHERE [UserName] = @Key
);
GO
/****** Object:  UserDefinedFunction [dbo].[GetListUserAccount]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Create date: 2026-11-25
-- Description:	Lấy danh sách bản ghi bảng [dbo].[UserAccount]
-- =============================================
CREATE OR ALTER FUNCTION [dbo].[GetListUserAccount]()
RETURNS TABLE
AS
RETURN
(
    SELECT
        [UserName],
        [PasswordHash],
        [Status],
        [SecurityStamp],
        [LastLogin],
        [AccessFailedCount],
        [LockoutEnd],
        [LastFailedLoginAt],
        [PasswordChangedAt]
    FROM [dbo].[UserAccount] WITH (NOLOCK)
);
GO
/****** Object:  UserDefinedFunction [dbo].[GetListUserRole]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Create date: 2026-11-25
-- Description:	Lấy danh sách vai trò đang hoạt động của 1 UserName
-- =============================================
CREATE OR ALTER FUNCTION [dbo].[GetListUserRole]
(
    @UserName NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        ur.[UserRoleId],
        ur.[UserName],
        ur.[RoleId],
        r.[RoleName]
    FROM [dbo].[UserRole] ur WITH (NOLOCK)
    LEFT JOIN [dbo].[Role] r WITH (NOLOCK) ON ur.[RoleId] = r.[RoleId]
    WHERE ur.[UserName] = @UserName
      AND (r.[Status] = 1 OR r.[Status] IS NULL)
);
GO
/****** Object:  UserDefinedFunction [dbo].[GetListRole]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Create date: 2026-11-25
-- Description:	Lấy danh sách bản ghi bảng [dbo].[Role]
-- =============================================
CREATE OR ALTER FUNCTION [dbo].[GetListRole]()
RETURNS TABLE
AS
RETURN
(
    SELECT
        [RoleId],
        [RoleName],
        [Status]
    FROM [dbo].[Role] WITH (NOLOCK)
);
GO
/****** Object:  UserDefinedFunction [DM].[GetItemDichVu]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 1. DichVu
CREATE OR ALTER FUNCTION [DM].[GetItemDichVu]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT [DichVuId]
        ,[TenDichVu]
        ,[DonViTinh]
        ,[DonGia]
        ,[NhomDichVu]
        ,[TrangThai]
    FROM [DM].[DichVu] WITH (NOLOCK)
    WHERE [DichVuId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
);

GO
/****** Object:  UserDefinedFunction [DM].[GetListDichVu]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [DM].[GetListDichVu]
(
    @TuKhoa     NVARCHAR(100) = NULL,
    @NhomDichVu INT           = NULL,
    @TrangThai  INT           = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT [DichVuId]
        ,[TenDichVu]
        ,[DonViTinh]
        ,[DonGia]
        ,[NhomDichVu]
        ,[TrangThai]
    FROM [DM].[DichVu] WITH (NOLOCK)
    WHERE (@TuKhoa IS NULL OR [TenDichVu] LIKE N'%' + @TuKhoa + N'%')
      AND (@NhomDichVu IS NULL OR [NhomDichVu] = @NhomDichVu)
      AND (@TrangThai IS NULL OR [TrangThai] = @TrangThai)
);

GO
/****** Object:  UserDefinedFunction [DP].[GetItemKhachHang]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 2. KhachHang (GetItem tra full VARBINARY(MAX); GetList chi tra co BIT)
CREATE OR ALTER FUNCTION [DP].[GetItemKhachHang]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT [KhachHangId]
        ,[HoTen]
        ,[SoDienThoai]
        ,[SoGiayTo]
        ,[GioiTinh]
        ,[QuocTich]
        ,[DiaChi]
        ,[CccdMatTruoc]
        ,[CccdMatSau]
        ,CAST(CASE WHEN [CccdMatTruoc] IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS [CoCccdMatTruoc]
        ,CAST(CASE WHEN [CccdMatSau] IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS [CoCccdMatSau]
        ,[GhiChu]
        ,[TrangThai]
    FROM [DP].[KhachHang] WITH (NOLOCK)
    WHERE [KhachHangId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
);

GO
/****** Object:  UserDefinedFunction [DP].[GetListKhachHang]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [DP].[GetListKhachHang]
(
    @TuKhoa    NVARCHAR(120) = NULL,
    @TrangThai INT           = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT [KhachHangId]
        ,[HoTen]
        ,[SoDienThoai]
        ,[SoGiayTo]
        ,[GioiTinh]
        ,[QuocTich]
        ,[DiaChi]
        ,CAST(CASE WHEN [CccdMatTruoc] IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS [CoCccdMatTruoc]
        ,CAST(CASE WHEN [CccdMatSau] IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS [CoCccdMatSau]
        ,[GhiChu]
        ,[TrangThai]
    FROM [DP].[KhachHang] WITH (NOLOCK)
    WHERE (@TuKhoa IS NULL
            OR [HoTen] LIKE N'%' + @TuKhoa + N'%'
            OR [SoDienThoai] LIKE N'%' + @TuKhoa + N'%'
            OR [SoGiayTo] LIKE N'%' + @TuKhoa + N'%')
      AND (@TrangThai IS NULL OR [TrangThai] = @TrangThai)
);

GO
/****** Object:  UserDefinedFunction [DP].[GetItemDatPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 3. DatPhong
CREATE OR ALTER FUNCTION [DP].[GetItemDatPhong]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT dp.[DatPhongId]
        ,dp.[MaDatPhong]
        ,dp.[KhachHangId]
        ,kh.[HoTen] AS [TenKhachHang]
        ,kh.[SoDienThoai]
        ,dp.[NguonDat]
        ,dp.[NgayNhanDuKien]
        ,dp.[NgayTraDuKien]
        ,dp.[GioHenMoi]
        ,dp.[TongTienCoc]
        ,dp.[SoPhongDuKien]
        ,dp.[SoNguoiDuKien]
        ,dp.[SoPhongThucTe]
        ,dp.[SoKhachThucTe]
        ,dp.[HinhThucThueDuKien]
        ,dp.[LaDatUocChung]
        ,dp.[UocChungDaChot]
        ,dp.[TrangThai]
        ,dp.[LyDoHuy]
        ,dp.[GhiChu]
    FROM [DP].[DatPhong] dp WITH (NOLOCK)
    INNER JOIN [DP].[KhachHang] kh WITH (NOLOCK) ON dp.[KhachHangId] = kh.[KhachHangId]
    WHERE dp.[DatPhongId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
       OR dp.[MaDatPhong] = @Key
);

GO
/****** Object:  UserDefinedFunction [DP].[GetListDatPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [DP].[GetListDatPhong]
(
    @TuKhoa    NVARCHAR(100) = NULL,
    @TrangThai INT           = NULL,
    @TuNgay    DATE          = NULL,
    @DenNgay   DATE          = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT dp.[DatPhongId]
        ,dp.[MaDatPhong]
        ,dp.[KhachHangId]
        ,kh.[HoTen] AS [TenKhachHang]
        ,kh.[SoDienThoai]
        ,dp.[NguonDat]
        ,dp.[NgayNhanDuKien]
        ,dp.[NgayTraDuKien]
        ,dp.[GioHenMoi]
        ,dp.[TongTienCoc]
        ,dp.[SoPhongDuKien]
        ,dp.[SoNguoiDuKien]
        ,dp.[SoPhongThucTe]
        ,dp.[SoKhachThucTe]
        ,dp.[HinhThucThueDuKien]
        ,dp.[LaDatUocChung]
        ,dp.[UocChungDaChot]
        ,dp.[TrangThai]
        ,dp.[LyDoHuy]
        ,dp.[GhiChu]
    FROM [DP].[DatPhong] dp WITH (NOLOCK)
    INNER JOIN [DP].[KhachHang] kh WITH (NOLOCK) ON dp.[KhachHangId] = kh.[KhachHangId]
    WHERE (@TuKhoa IS NULL
            OR dp.[MaDatPhong] LIKE N'%' + @TuKhoa + N'%'
            OR kh.[HoTen] LIKE N'%' + @TuKhoa + N'%'
            OR kh.[SoDienThoai] LIKE N'%' + @TuKhoa + N'%')
      AND (@TrangThai IS NULL OR dp.[TrangThai] = @TrangThai)
      AND (@TuNgay IS NULL OR CAST(dp.[NgayNhanDuKien] AS DATE) >= @TuNgay)
      AND (@DenNgay IS NULL OR CAST(dp.[NgayNhanDuKien] AS DATE) <= @DenNgay)
);

GO
/****** Object:  Table [LT].[LuuTru]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [LT].[LuuTru](
	[LuuTruId] [uniqueidentifier] NOT NULL,
	[DatPhongId] [uniqueidentifier] NULL,
	[PhongId] [uniqueidentifier] NOT NULL,
	[KhachHangId] [uniqueidentifier] NOT NULL,
	[HinhThucThue] [int] NOT NULL,
	[DonGiaApDung] [decimal](18, 0) NOT NULL,
	[GioNhanPhong] [datetime] NOT NULL,
	[GioTraDuKien] [datetime] NULL,
	[GioTraThucTe] [datetime] NULL,
	[SoNguoiO] [int] NOT NULL,
	[CoXuatHoaDon] [bit] NOT NULL,
	[TrangThai] [int] NOT NULL,
	[GhiChu] [nvarchar](500) NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_LuuTru] PRIMARY KEY CLUSTERED 
(
	[LuuTruId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [LT].[GetItemLuuTru]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 5. LuuTru
CREATE OR ALTER FUNCTION [LT].[GetItemLuuTru]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT lt.[LuuTruId]
        ,lt.[DatPhongId]
        ,dp.[MaDatPhong]
        ,lt.[PhongId]
        ,p.[SoPhong]
        ,lp.[TenLoaiPhong]
        ,lt.[KhachHangId]
        ,kh.[HoTen] AS [TenKhachHang]
        ,kh.[SoDienThoai]
        ,lt.[HinhThucThue]
        ,lt.[DonGiaApDung]
        ,lt.[GioNhanPhong]
        ,lt.[GioTraDuKien]
        ,lt.[GioTraThucTe]
        ,lt.[SoNguoiO]
        ,lt.[CoXuatHoaDon]
        ,lt.[TrangThai]
        ,lt.[GhiChu]
    FROM [LT].[LuuTru] lt WITH (NOLOCK)
    INNER JOIN [DM].[Phong] p WITH (NOLOCK) ON lt.[PhongId] = p.[PhongId]
    INNER JOIN [DM].[LoaiPhong] lp WITH (NOLOCK) ON p.[LoaiPhongId] = lp.[LoaiPhongId]
    INNER JOIN [DP].[KhachHang] kh WITH (NOLOCK) ON lt.[KhachHangId] = kh.[KhachHangId]
    LEFT JOIN [DP].[DatPhong] dp WITH (NOLOCK) ON lt.[DatPhongId] = dp.[DatPhongId]
    WHERE lt.[LuuTruId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
);

GO
/****** Object:  UserDefinedFunction [LT].[GetListLuuTru]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [LT].[GetListLuuTru]
(
    @TuKhoa       NVARCHAR(100)    = NULL,
    @PhongId      UNIQUEIDENTIFIER = NULL,
    @TrangThai    INT              = NULL,
    @CoXuatHoaDon BIT              = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT lt.[LuuTruId]
        ,lt.[DatPhongId]
        ,dp.[MaDatPhong]
        ,lt.[PhongId]
        ,p.[SoPhong]
        ,lp.[TenLoaiPhong]
        ,lt.[KhachHangId]
        ,kh.[HoTen] AS [TenKhachHang]
        ,kh.[SoDienThoai]
        ,lt.[HinhThucThue]
        ,lt.[DonGiaApDung]
        ,lt.[GioNhanPhong]
        ,lt.[GioTraDuKien]
        ,lt.[GioTraThucTe]
        ,lt.[SoNguoiO]
        ,lt.[CoXuatHoaDon]
        ,lt.[TrangThai]
        ,lt.[GhiChu]
    FROM [LT].[LuuTru] lt WITH (NOLOCK)
    INNER JOIN [DM].[Phong] p WITH (NOLOCK) ON lt.[PhongId] = p.[PhongId]
    INNER JOIN [DM].[LoaiPhong] lp WITH (NOLOCK) ON p.[LoaiPhongId] = lp.[LoaiPhongId]
    INNER JOIN [DP].[KhachHang] kh WITH (NOLOCK) ON lt.[KhachHangId] = kh.[KhachHangId]
    LEFT JOIN [DP].[DatPhong] dp WITH (NOLOCK) ON lt.[DatPhongId] = dp.[DatPhongId]
    WHERE (@TuKhoa IS NULL
            OR p.[SoPhong] LIKE N'%' + @TuKhoa + N'%'
            OR kh.[HoTen] LIKE N'%' + @TuKhoa + N'%'
            OR kh.[SoDienThoai] LIKE N'%' + @TuKhoa + N'%')
      AND (@PhongId IS NULL OR lt.[PhongId] = @PhongId)
      AND (@TrangThai IS NULL OR lt.[TrangThai] = @TrangThai)
      AND (@CoXuatHoaDon IS NULL OR lt.[CoXuatHoaDon] = @CoXuatHoaDon)
);

GO
/****** Object:  Table [LT].[LichSuDoiPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [LT].[LichSuDoiPhong](
	[LichSuDoiPhongId] [uniqueidentifier] NOT NULL,
	[LuuTruId] [uniqueidentifier] NOT NULL,
	[TuPhongId] [uniqueidentifier] NOT NULL,
	[DenPhongId] [uniqueidentifier] NOT NULL,
	[LyDo] [nvarchar](500) NULL,
	[CreateBy] [nvarchar](50) NOT NULL,
	[CreateDate] [datetime] NOT NULL,
 CONSTRAINT [PK_LichSuDoiPhong] PRIMARY KEY CLUSTERED 
(
	[LichSuDoiPhongId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [LT].[GetListLichSuDoiPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 6. LichSuDoiPhong
CREATE OR ALTER FUNCTION [LT].[GetListLichSuDoiPhong]
(
    @LuuTruId UNIQUEIDENTIFIER = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT ls.[LichSuDoiPhongId]
        ,ls.[LuuTruId]
        ,ls.[TuPhongId]
        ,pt.[SoPhong] AS [TuSoPhong]
        ,ls.[DenPhongId]
        ,pd.[SoPhong] AS [DenSoPhong]
        ,ls.[LyDo]
        ,ls.[CreateBy]
        ,ls.[CreateDate]
    FROM [LT].[LichSuDoiPhong] ls WITH (NOLOCK)
    INNER JOIN [DM].[Phong] pt WITH (NOLOCK) ON ls.[TuPhongId] = pt.[PhongId]
    INNER JOIN [DM].[Phong] pd WITH (NOLOCK) ON ls.[DenPhongId] = pd.[PhongId]
    WHERE (@LuuTruId IS NULL OR ls.[LuuTruId] = @LuuTruId)
);

GO
/****** Object:  Table [TC].[CaThuNgan]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [TC].[CaThuNgan](
	[CaThuNganId] [uniqueidentifier] NOT NULL,
	[NguoiDung] [nvarchar](50) NOT NULL,
	[ThoiGianMo] [datetime] NOT NULL,
	[ThoiGianDong] [datetime] NULL,
	[TienDauCa] [decimal](18, 0) NOT NULL,
	[TienMatDuKien] [decimal](18, 0) NOT NULL,
	[TienMatThucTe] [decimal](18, 0) NULL,
	[ChenhLech] [decimal](18, 0) NULL,
	[TrangThai] [int] NOT NULL,
	[GhiChu] [nvarchar](500) NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_CaThuNgan] PRIMARY KEY CLUSTERED 
(
	[CaThuNganId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [TC].[GetItemCaThuNgan]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 7. CaThuNgan
CREATE OR ALTER FUNCTION [TC].[GetItemCaThuNgan]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT [CaThuNganId]
        ,[NguoiDung]
        ,[ThoiGianMo]
        ,[ThoiGianDong]
        ,[TienDauCa]
        ,[TienMatDuKien]
        ,[TienMatThucTe]
        ,[ChenhLech]
        ,[TrangThai]
        ,[GhiChu]
    FROM [TC].[CaThuNgan] WITH (NOLOCK)
    WHERE [CaThuNganId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
);

GO
/****** Object:  UserDefinedFunction [TC].[GetListCaThuNgan]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [TC].[GetListCaThuNgan]
(
    @NguoiDung NVARCHAR(50) = NULL,
    @TrangThai INT          = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT [CaThuNganId]
        ,[NguoiDung]
        ,[ThoiGianMo]
        ,[ThoiGianDong]
        ,[TienDauCa]
        ,[TienMatDuKien]
        ,[TienMatThucTe]
        ,[ChenhLech]
        ,[TrangThai]
        ,[GhiChu]
    FROM [TC].[CaThuNgan] WITH (NOLOCK)
    WHERE (@NguoiDung IS NULL OR [NguoiDung] = @NguoiDung)
      AND (@TrangThai IS NULL OR [TrangThai] = @TrangThai)
);

GO
/****** Object:  UserDefinedFunction [DM].[GetItemLoaiPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO

CREATE OR ALTER FUNCTION [DM].[GetItemLoaiPhong]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT [LoaiPhongId]
        ,[TenLoaiPhong]
        ,[GiaGio]
        ,[GiaQuaDem]
        ,[GiaNgay]
        ,[GiaPhuThuQuaGio]
        ,[Gia1Phan3QuaDem]
        ,[Gia1Phan2QuaDem]
        ,[SoKhachToiDa]
        ,[MoTa]
        ,[TrangThai]
    FROM [DM].[LoaiPhong] WITH (NOLOCK)
    WHERE [LoaiPhongId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
);

GO
/****** Object:  Table [TC].[PhieuTinhTien]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [TC].[PhieuTinhTien](
	[PhieuTinhTienId] [uniqueidentifier] NOT NULL,
	[LuuTruId] [uniqueidentifier] NOT NULL,
	[NgayNghiepVu] [date] NOT NULL,
	[TrangThai] [int] NOT NULL,
	[GhiChu] [nvarchar](500) NULL,
	[CreateBy] [nvarchar](50) NULL,
	[CreateDate] [datetime] NULL,
	[ModifyBy] [nvarchar](50) NULL,
	[ModifyDate] [datetime] NULL,
 CONSTRAINT [PK_PhieuTinhTien] PRIMARY KEY CLUSTERED 
(
	[PhieuTinhTienId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_PhieuTinhTien_LuuTru] UNIQUE NONCLUSTERED 
(
	[LuuTruId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [TC].[ThanhToan]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [TC].[ThanhToan](
	[ThanhToanId] [uniqueidentifier] NOT NULL,
	[PhieuTinhTienId] [uniqueidentifier] NULL,
	[DatPhongId] [uniqueidentifier] NULL,
	[CaThuNganId] [uniqueidentifier] NULL,
	[LoaiGiaoDich] [int] NOT NULL,
	[PhuongThuc] [int] NOT NULL,
	[SoTien] [decimal](18, 0) NOT NULL,
	[GiaoDichGocId] [uniqueidentifier] NULL,
	[GhiChu] [nvarchar](500) NULL,
	[NgayNghiepVu] [date] NOT NULL,
	[CreateBy] [nvarchar](50) NOT NULL,
	[CreateDate] [datetime] NOT NULL,
 CONSTRAINT [PK_ThanhToan] PRIMARY KEY CLUSTERED 
(
	[ThanhToanId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [TC].[GetItemPhieuTinhTien]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 8. Folio (kem tong hop chi phi / da thu bao gom PhanBoCoc / con no)
CREATE OR ALTER FUNCTION [TC].[GetItemPhieuTinhTien]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT f.[PhieuTinhTienId]
        ,f.[LuuTruId]
        ,lt.[PhongId]
        ,p.[SoPhong]
        ,kh.[HoTen] AS [TenKhachHang]
        ,lt.[CoXuatHoaDon]
        ,f.[NgayNghiepVu]
        ,f.[TrangThai]
        ,f.[GhiChu]
        ,ISNULL((SELECT SUM(ct.[ThanhTien]) FROM [TC].[ChiTietPhieuTinhTien] ct WITH (NOLOCK) WHERE ct.[PhieuTinhTienId] = f.[PhieuTinhTienId]), 0) AS [TongChiPhi]
        ,ISNULL((SELECT SUM(CASE WHEN tt.[LoaiGiaoDich] = 3 THEN -tt.[SoTien] ELSE tt.[SoTien] END)
                 FROM [TC].[ThanhToan] tt WITH (NOLOCK) WHERE tt.[PhieuTinhTienId] = f.[PhieuTinhTienId]), 0)
         + ISNULL((SELECT SUM(pb.[SoTien]) FROM [TC].[PhanBoCoc] pb WITH (NOLOCK) WHERE pb.[PhieuTinhTienId] = f.[PhieuTinhTienId]), 0) AS [TongDaThu]
    FROM [TC].[PhieuTinhTien] f WITH (NOLOCK)
    INNER JOIN [LT].[LuuTru] lt WITH (NOLOCK) ON f.[LuuTruId] = lt.[LuuTruId]
    INNER JOIN [DM].[Phong] p WITH (NOLOCK) ON lt.[PhongId] = p.[PhongId]
    INNER JOIN [DP].[KhachHang] kh WITH (NOLOCK) ON lt.[KhachHangId] = kh.[KhachHangId]
    WHERE f.[PhieuTinhTienId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
       OR f.[LuuTruId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
);

GO
/****** Object:  UserDefinedFunction [DM].[GetListLoaiPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO

CREATE OR ALTER FUNCTION [DM].[GetListLoaiPhong]
(
    @TuKhoa    NVARCHAR(100) = NULL,
    @TrangThai INT           = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT [LoaiPhongId]
        ,[TenLoaiPhong]
        ,[GiaGio]
        ,[GiaQuaDem]
        ,[GiaNgay]
        ,[GiaPhuThuQuaGio]
        ,[Gia1Phan3QuaDem]
        ,[Gia1Phan2QuaDem]
        ,[SoKhachToiDa]
        ,[MoTa]
        ,[TrangThai]
    FROM [DM].[LoaiPhong] WITH (NOLOCK)
    WHERE (@TuKhoa IS NULL OR [TenLoaiPhong] LIKE N'%' + @TuKhoa + N'%')
        AND (@TrangThai IS NULL OR [TrangThai] = @TrangThai)
);

GO
/****** Object:  UserDefinedFunction [TC].[GetListPhieuTinhTien]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [TC].[GetListPhieuTinhTien]
(
    @NgayNghiepVu DATE = NULL,
    @TrangThai    INT  = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT f.[PhieuTinhTienId]
        ,f.[LuuTruId]
        ,lt.[PhongId]
        ,p.[SoPhong]
        ,kh.[HoTen] AS [TenKhachHang]
        ,lt.[CoXuatHoaDon]
        ,f.[NgayNghiepVu]
        ,f.[TrangThai]
        ,f.[GhiChu]
        ,ISNULL((SELECT SUM(ct.[ThanhTien]) FROM [TC].[ChiTietPhieuTinhTien] ct WITH (NOLOCK) WHERE ct.[PhieuTinhTienId] = f.[PhieuTinhTienId]), 0) AS [TongChiPhi]
        ,ISNULL((SELECT SUM(CASE WHEN tt.[LoaiGiaoDich] = 3 THEN -tt.[SoTien] ELSE tt.[SoTien] END)
                 FROM [TC].[ThanhToan] tt WITH (NOLOCK) WHERE tt.[PhieuTinhTienId] = f.[PhieuTinhTienId]), 0)
         + ISNULL((SELECT SUM(pb.[SoTien]) FROM [TC].[PhanBoCoc] pb WITH (NOLOCK) WHERE pb.[PhieuTinhTienId] = f.[PhieuTinhTienId]), 0) AS [TongDaThu]
    FROM [TC].[PhieuTinhTien] f WITH (NOLOCK)
    INNER JOIN [LT].[LuuTru] lt WITH (NOLOCK) ON f.[LuuTruId] = lt.[LuuTruId]
    INNER JOIN [DM].[Phong] p WITH (NOLOCK) ON lt.[PhongId] = p.[PhongId]
    INNER JOIN [DP].[KhachHang] kh WITH (NOLOCK) ON lt.[KhachHangId] = kh.[KhachHangId]
    WHERE (@NgayNghiepVu IS NULL OR f.[NgayNghiepVu] = @NgayNghiepVu)
      AND (@TrangThai IS NULL OR f.[TrangThai] = @TrangThai)
);

GO
/****** Object:  UserDefinedFunction [DM].[GetItemPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO

CREATE OR ALTER FUNCTION [DM].[GetItemPhong]
(
    @Key NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT p.[PhongId]
        ,p.[SoPhong]
        ,p.[Tang]
        ,p.[LoaiPhongId]
        ,lp.[TenLoaiPhong]
        ,p.[TrangThaiPhong]
        ,p.[GhiChu]
    FROM [DM].[Phong] p WITH (NOLOCK)
    LEFT JOIN [DM].[LoaiPhong] lp WITH (NOLOCK) ON p.[LoaiPhongId] = lp.[LoaiPhongId]
    WHERE p.[PhongId] = TRY_CONVERT(UNIQUEIDENTIFIER, @Key)
        OR p.[SoPhong] = @Key
);

GO
/****** Object:  UserDefinedFunction [TC].[GetListChiTietPhieuTinhTien]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [TC].[GetListChiTietPhieuTinhTien]
(
    @PhieuTinhTienId UNIQUEIDENTIFIER = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT ct.[ChiTietPhieuTinhTienId]
        ,ct.[PhieuTinhTienId]
        ,ct.[LoaiDong]
        ,ct.[DichVuId]
        ,dv.[TenDichVu]
        ,dv.[DonViTinh]
        ,dv.[NhomDichVu]
        ,ct.[DienGiai]
        ,ct.[SoLuong]
        ,ct.[DonGia]
        ,ct.[ThanhTien]
        ,ct.[LyDoDieuChinh]
        ,ct.[NgayNghiepVu]
        ,ct.[CreateBy]
        ,ct.[CreateDate]
    FROM [TC].[ChiTietPhieuTinhTien] ct WITH (NOLOCK)
    LEFT JOIN [DM].[DichVu] dv WITH (NOLOCK) ON ct.[DichVuId] = dv.[DichVuId]
    WHERE (@PhieuTinhTienId IS NULL OR ct.[PhieuTinhTienId] = @PhieuTinhTienId)
);

GO
/****** Object:  UserDefinedFunction [DM].[GetListPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO

CREATE OR ALTER FUNCTION [DM].[GetListPhong]
(
    @TuKhoa         NVARCHAR(20)     = NULL,
    @LoaiPhongId    UNIQUEIDENTIFIER = NULL,
    @TrangThaiPhong INT              = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT p.[PhongId]
        ,p.[SoPhong]
        ,p.[Tang]
        ,p.[LoaiPhongId]
        ,lp.[TenLoaiPhong]
        ,lp.[GiaGio]
        ,lp.[GiaQuaDem]
        ,lp.[GiaNgay]
        ,p.[TrangThaiPhong]
        ,p.[GhiChu]
    FROM [DM].[Phong] p WITH (NOLOCK)
    LEFT JOIN [DM].[LoaiPhong] lp WITH (NOLOCK) ON p.[LoaiPhongId] = lp.[LoaiPhongId]
    WHERE (@TuKhoa IS NULL OR p.[SoPhong] LIKE N'%' + @TuKhoa + N'%')
        AND (@LoaiPhongId IS NULL OR p.[LoaiPhongId] = @LoaiPhongId)
        AND (@TrangThaiPhong IS NULL OR p.[TrangThaiPhong] = @TrangThaiPhong)
);

GO
/****** Object:  UserDefinedFunction [TC].[GetListThanhToan]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 10. ThanhToan
CREATE OR ALTER FUNCTION [TC].[GetListThanhToan]
(
    @PhieuTinhTienId     UNIQUEIDENTIFIER = NULL,
    @DatPhongId  UNIQUEIDENTIFIER = NULL,
    @CaThuNganId UNIQUEIDENTIFIER = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT tt.[ThanhToanId]
        ,tt.[PhieuTinhTienId]
        ,tt.[DatPhongId]
        ,tt.[CaThuNganId]
        ,tt.[LoaiGiaoDich]
        ,tt.[PhuongThuc]
        ,tt.[SoTien]
        ,tt.[GiaoDichGocId]
        ,tt.[GhiChu]
        ,tt.[NgayNghiepVu]
        ,tt.[CreateBy]
        ,tt.[CreateDate]
    FROM [TC].[ThanhToan] tt WITH (NOLOCK)
    WHERE (@PhieuTinhTienId IS NULL OR tt.[PhieuTinhTienId] = @PhieuTinhTienId)
      AND (@DatPhongId IS NULL OR tt.[DatPhongId] = @DatPhongId)
      AND (@CaThuNganId IS NULL OR tt.[CaThuNganId] = @CaThuNganId)
);

GO
/****** Object:  UserDefinedFunction [LT].[GetListLichSuTrangThaiPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [LT].[GetListLichSuTrangThaiPhong]
(
    @PhongId UNIQUEIDENTIFIER = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT l.[LichSuId]
        ,l.[PhongId]
        ,p.[SoPhong]
        ,l.[TuTrangThai]
        ,l.[DenTrangThai]
        ,l.[HanhDongNguon]
        ,l.[LuuTruId]
        ,l.[DatPhongId]
        ,l.[GhiChu]
        ,l.[CreateBy]
        ,l.[CreateDate]
    FROM [LT].[LichSuTrangThaiPhong] l WITH (NOLOCK)
    LEFT JOIN [DM].[Phong] p WITH (NOLOCK) ON l.[PhongId] = p.[PhongId]
    WHERE (@PhongId IS NULL OR l.[PhongId] = @PhongId)
);

GO
/****** Object:  Table [GS].[NhatKyHoatDong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [GS].[NhatKyHoatDong](
	[NhatKyId] [uniqueidentifier] NOT NULL,
	[TenBang] [nvarchar](50) NOT NULL,
	[BanGhiId] [uniqueidentifier] NULL,
	[HanhDong] [nvarchar](50) NOT NULL,
	[NoiDung] [nvarchar](1000) NOT NULL,
	[DuLieuCu] [nvarchar](max) NULL,
	[DuLieuMoi] [nvarchar](max) NULL,
	[CreateBy] [nvarchar](50) NOT NULL,
	[CreateDate] [datetime] NOT NULL,
 CONSTRAINT [PK_NhatKyHoatDong] PRIMARY KEY CLUSTERED 
(
	[NhatKyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [GS].[GetListNhatKyHoatDong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 11. NhatKyHoatDong
CREATE OR ALTER FUNCTION [GS].[GetListNhatKyHoatDong]
(
    @TuNgay        DATE          = NULL,
    @DenNgay       DATE          = NULL,
    @TenBang       NVARCHAR(50)  = NULL,
    @NguoiThucHien NVARCHAR(50)  = NULL,
    @TuKhoa        NVARCHAR(100) = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT [NhatKyId]
        ,[TenBang]
        ,[BanGhiId]
        ,[HanhDong]
        ,[NoiDung]
        ,[DuLieuCu]
        ,[DuLieuMoi]
        ,[CreateBy]
        ,[CreateDate]
    FROM [GS].[NhatKyHoatDong] WITH (NOLOCK)
    WHERE (@TuNgay IS NULL OR CAST([CreateDate] AS DATE) >= @TuNgay)
      AND (@DenNgay IS NULL OR CAST([CreateDate] AS DATE) <= @DenNgay)
      AND (@TenBang IS NULL OR [TenBang] = @TenBang)
      AND (@NguoiThucHien IS NULL OR [CreateBy] = @NguoiThucHien)
      AND (@TuKhoa IS NULL OR [NoiDung] LIKE N'%' + @TuKhoa + N'%' OR [HanhDong] LIKE N'%' + @TuKhoa + N'%')
);

GO
/****** Object:  Index [UX_CanhBaoDoiSoat_OpenPhongLoai]    Script Date: 11/27/2026 11:17:15 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_CanhBaoDoiSoat_OpenPhongLoai] ON [GS].[CanhBaoDoiSoat]
(
	[PhongId] ASC,
	[LoaiCanhBao] ASC
)
WHERE ([TrangThai]=(1))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UX_CaThuNgan_OpenUser]    Script Date: 11/27/2026 11:17:15 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_CaThuNgan_OpenUser] ON [TC].[CaThuNgan]
(
	[NguoiDung] ASC
)
WHERE ([TrangThai]=(1))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_LichSuTrangThaiPhong_PhongId]    Script Date: 11/27/2026 11:17:15 AM ******/
CREATE NONCLUSTERED INDEX [IX_LichSuTrangThaiPhong_PhongId] ON [LT].[LichSuTrangThaiPhong]
(
	[PhongId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UX_LuuTru_ActivePhong]    Script Date: 11/27/2026 11:17:15 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_LuuTru_ActivePhong] ON [LT].[LuuTru]
(
	[PhongId] ASC
)
WHERE ([TrangThai]=(1))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UX_LuuTruKhach_Chinh]    Script Date: 11/27/2026 11:17:15 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_LuuTruKhach_Chinh] ON [LT].[LuuTruKhach]
(
	[LuuTruId] ASC
)
WHERE ([LaKhachChinh]=(1))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_NhatKyHoatDong_CreateDate]    Script Date: 11/27/2026 11:17:15 AM ******/
CREATE NONCLUSTERED INDEX [IX_NhatKyHoatDong_CreateDate] ON [GS].[NhatKyHoatDong]
(
	[CreateDate] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Phong_LoaiPhongId]    Script Date: 11/27/2026 11:17:15 AM ******/
CREATE NONCLUSTERED INDEX [IX_Phong_LoaiPhongId] ON [DM].[Phong]
(
	[LoaiPhongId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UX_ThanhToan_HoanTienGoc]    Script Date: 11/27/2026 11:17:15 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_ThanhToan_HoanTienGoc] ON [TC].[ThanhToan]
(
	[GiaoDichGocId] ASC
)
WHERE ([GiaoDichGocId] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [GS].[CanhBaoDoiSoat] ADD  CONSTRAINT [DF_CanhBaoDoiSoat_Id]  DEFAULT (newid()) FOR [CanhBaoId]
GO
ALTER TABLE [GS].[CanhBaoDoiSoat] ADD  CONSTRAINT [DF_CanhBaoDoiSoat_MucDo]  DEFAULT ((2)) FOR [MucDo]
GO
ALTER TABLE [GS].[CanhBaoDoiSoat] ADD  CONSTRAINT [DF_CanhBaoDoiSoat_TrangThai]  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [GS].[CanhBaoDoiSoat] ADD  CONSTRAINT [DF_CanhBaoDoiSoat_ThoiGianPhatHien]  DEFAULT (getdate()) FOR [ThoiGianPhatHien]
GO
ALTER TABLE [GS].[CanhBaoDoiSoat] ADD  CONSTRAINT [DF_CanhBaoDoiSoat_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [TC].[CaThuNgan] ADD  CONSTRAINT [DF_CaThuNgan_Id]  DEFAULT (newid()) FOR [CaThuNganId]
GO
ALTER TABLE [TC].[CaThuNgan] ADD  CONSTRAINT [DF_CaThuNgan_ThoiGianMo]  DEFAULT (getdate()) FOR [ThoiGianMo]
GO
ALTER TABLE [TC].[CaThuNgan] ADD  CONSTRAINT [DF_CaThuNgan_TienDauCa]  DEFAULT ((0)) FOR [TienDauCa]
GO
ALTER TABLE [TC].[CaThuNgan] ADD  CONSTRAINT [DF_CaThuNgan_TienMatDuKien]  DEFAULT ((0)) FOR [TienMatDuKien]
GO
ALTER TABLE [TC].[CaThuNgan] ADD  CONSTRAINT [DF_CaThuNgan_TrangThai]  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [TC].[CaThuNgan] ADD  CONSTRAINT [DF_CaThuNgan_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [DP].[ChiTietDatPhong] ADD  CONSTRAINT [DF_ChiTietDatPhong_Id]  DEFAULT (newid()) FOR [ChiTietDatPhongId]
GO
ALTER TABLE [DP].[ChiTietDatPhong] ADD  CONSTRAINT [DF_ChiTietDatPhong_HinhThucThue]  DEFAULT ((3)) FOR [HinhThucThue]
GO
ALTER TABLE [DP].[ChiTietDatPhong] ADD  CONSTRAINT [DF_ChiTietDatPhong_DonGiaDuKien]  DEFAULT ((0)) FOR [DonGiaDuKien]
GO
ALTER TABLE [DP].[ChiTietDatPhong] ADD  CONSTRAINT [DF_ChiTietDatPhong_TrangThai]  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [DP].[ChiTietDatPhong] ADD  CONSTRAINT [DF_ChiTietDatPhong_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [TC].[ChiTietPhieuTinhTien] ADD  CONSTRAINT [DF_ChiTietPhieuTinhTien_Id]  DEFAULT (newid()) FOR [ChiTietPhieuTinhTienId]
GO
ALTER TABLE [TC].[ChiTietPhieuTinhTien] ADD  CONSTRAINT [DF_ChiTietPhieuTinhTien_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [DP].[DatPhong] ADD  CONSTRAINT [DF_DatPhong_DatPhongId]  DEFAULT (newid()) FOR [DatPhongId]
GO
ALTER TABLE [DP].[DatPhong] ADD  CONSTRAINT [DF_DatPhong_NguonDat]  DEFAULT ((1)) FOR [NguonDat]
GO
ALTER TABLE [DP].[DatPhong] ADD  CONSTRAINT [DF_DatPhong_TongTienCoc]  DEFAULT ((0)) FOR [TongTienCoc]
GO
ALTER TABLE [DP].[DatPhong] ADD  CONSTRAINT [DF_DatPhong_TrangThai]  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [DP].[DatPhong] ADD  CONSTRAINT [DF_DatPhong_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [DM].[DichVu] ADD  CONSTRAINT [DF_DichVu_DichVuId]  DEFAULT (newid()) FOR [DichVuId]
GO
ALTER TABLE [DM].[DichVu] ADD  CONSTRAINT [DF_DichVu_DonGia]  DEFAULT ((0)) FOR [DonGia]
GO
ALTER TABLE [DM].[DichVu] ADD  CONSTRAINT [DF_DichVu_NhomDichVu]  DEFAULT ((1)) FOR [NhomDichVu]
GO
ALTER TABLE [DM].[DichVu] ADD  CONSTRAINT [DF_DichVu_TrangThai]  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [DM].[DichVu] ADD  CONSTRAINT [DF_DichVu_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [TC].[PhieuTinhTien] ADD  CONSTRAINT [DF_PhieuTinhTien_Id]  DEFAULT (newid()) FOR [PhieuTinhTienId]
GO
ALTER TABLE [TC].[PhieuTinhTien] ADD  CONSTRAINT [DF_PhieuTinhTien_TrangThai]  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [TC].[PhieuTinhTien] ADD  CONSTRAINT [DF_PhieuTinhTien_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [DP].[KhachHang] ADD  CONSTRAINT [DF_KhachHang_KhachHangId]  DEFAULT (newid()) FOR [KhachHangId]
GO
ALTER TABLE [DP].[KhachHang] ADD  CONSTRAINT [DF_KhachHang_QuocTich]  DEFAULT (N'Việt Nam') FOR [QuocTich]
GO
ALTER TABLE [DP].[KhachHang] ADD  CONSTRAINT [DF_KhachHang_TrangThai]  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [DP].[KhachHang] ADD  CONSTRAINT [DF_KhachHang_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [LT].[LichSuDoiPhong] ADD  CONSTRAINT [DF_LichSuDoiPhong_Id]  DEFAULT (newid()) FOR [LichSuDoiPhongId]
GO
ALTER TABLE [LT].[LichSuDoiPhong] ADD  CONSTRAINT [DF_LichSuDoiPhong_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [LT].[LichSuTrangThaiPhong] ADD  CONSTRAINT [DF_LichSuTrangThaiPhong_LichSuId]  DEFAULT (newid()) FOR [LichSuId]
GO
ALTER TABLE [DM].[LoaiPhong] ADD  CONSTRAINT [DF_LoaiPhong_LoaiPhongId]  DEFAULT (newid()) FOR [LoaiPhongId]
GO
ALTER TABLE [DM].[LoaiPhong] ADD  CONSTRAINT [DF_LoaiPhong_Gia1Phan3QuaDem]  DEFAULT ((0)) FOR [Gia1Phan3QuaDem]
GO
ALTER TABLE [DM].[LoaiPhong] ADD  CONSTRAINT [DF_LoaiPhong_Gia1Phan2QuaDem]  DEFAULT ((0)) FOR [Gia1Phan2QuaDem]
GO
ALTER TABLE [LT].[LuuTru] ADD  CONSTRAINT [DF_LuuTru_LuuTruId]  DEFAULT (newid()) FOR [LuuTruId]
GO
ALTER TABLE [LT].[LuuTru] ADD  CONSTRAINT [DF_LuuTru_DonGiaApDung]  DEFAULT ((0)) FOR [DonGiaApDung]
GO
ALTER TABLE [LT].[LuuTru] ADD  CONSTRAINT [DF_LuuTru_GioNhanPhong]  DEFAULT (getdate()) FOR [GioNhanPhong]
GO
ALTER TABLE [LT].[LuuTru] ADD  CONSTRAINT [DF_LuuTru_SoNguoiO]  DEFAULT ((1)) FOR [SoNguoiO]
GO
ALTER TABLE [LT].[LuuTru] ADD  CONSTRAINT [DF_LuuTru_CoXuatHoaDon]  DEFAULT ((0)) FOR [CoXuatHoaDon]
GO
ALTER TABLE [LT].[LuuTru] ADD  CONSTRAINT [DF_LuuTru_TrangThai]  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [LT].[LuuTru] ADD  CONSTRAINT [DF_LuuTru_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [LT].[LuuTruKhach] ADD  CONSTRAINT [DF_LuuTruKhach_Id]  DEFAULT (newid()) FOR [LuuTruKhachId]
GO
ALTER TABLE [LT].[LuuTruKhach] ADD  CONSTRAINT [DF_LuuTruKhach_LaKhachChinh]  DEFAULT ((0)) FOR [LaKhachChinh]
GO
ALTER TABLE [LT].[LuuTruKhach] ADD  CONSTRAINT [DF_LuuTruKhach_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [GS].[NhatKyHoatDong] ADD  CONSTRAINT [DF_NhatKyHoatDong_Id]  DEFAULT (newid()) FOR [NhatKyId]
GO
ALTER TABLE [GS].[NhatKyHoatDong] ADD  CONSTRAINT [DF_NhatKyHoatDong_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [TC].[PhanBoCoc] ADD  CONSTRAINT [DF_PhanBoCoc_Id]  DEFAULT (newid()) FOR [PhanBoCocId]
GO
ALTER TABLE [TC].[PhanBoCoc] ADD  CONSTRAINT [DF_PhanBoCoc_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [DM].[Phong] ADD  CONSTRAINT [DF_Phong_PhongId]  DEFAULT (newid()) FOR [PhongId]
GO
ALTER TABLE [TC].[ThanhToan] ADD  CONSTRAINT [DF_ThanhToan_Id]  DEFAULT (newid()) FOR [ThanhToanId]
GO
ALTER TABLE [TC].[ThanhToan] ADD  CONSTRAINT [DF_ThanhToan_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [dbo].[UserAccount] ADD  CONSTRAINT [DF_UserAccount_SecurityStamp]  DEFAULT (newid()) FOR [SecurityStamp]
GO
ALTER TABLE [dbo].[UserRole] ADD  CONSTRAINT [DF_UserRole_UserRoleId]  DEFAULT (newid()) FOR [UserRoleId]
GO
ALTER TABLE [GS].[CanhBaoDoiSoat]  WITH CHECK ADD  CONSTRAINT [FK_CanhBaoDoiSoat_Phong] FOREIGN KEY([PhongId])
REFERENCES [DM].[Phong] ([PhongId])
GO
ALTER TABLE [GS].[CanhBaoDoiSoat] CHECK CONSTRAINT [FK_CanhBaoDoiSoat_Phong]
GO
ALTER TABLE [TC].[CaThuNgan]  WITH CHECK ADD  CONSTRAINT [FK_CaThuNgan_UserAccount] FOREIGN KEY([NguoiDung])
REFERENCES [dbo].[UserAccount] ([UserName])
GO
ALTER TABLE [TC].[CaThuNgan] CHECK CONSTRAINT [FK_CaThuNgan_UserAccount]
GO
ALTER TABLE [DP].[ChiTietDatPhong]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietDatPhong_DatPhong] FOREIGN KEY([DatPhongId])
REFERENCES [DP].[DatPhong] ([DatPhongId])
GO
ALTER TABLE [DP].[ChiTietDatPhong] CHECK CONSTRAINT [FK_ChiTietDatPhong_DatPhong]
GO
ALTER TABLE [DP].[ChiTietDatPhong]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietDatPhong_Phong] FOREIGN KEY([PhongId])
REFERENCES [DM].[Phong] ([PhongId])
GO
ALTER TABLE [DP].[ChiTietDatPhong] CHECK CONSTRAINT [FK_ChiTietDatPhong_Phong]
GO
ALTER TABLE [TC].[ChiTietPhieuTinhTien]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuTinhTien_DichVu] FOREIGN KEY([DichVuId])
REFERENCES [DM].[DichVu] ([DichVuId])
GO
ALTER TABLE [TC].[ChiTietPhieuTinhTien] CHECK CONSTRAINT [FK_ChiTietPhieuTinhTien_DichVu]
GO
ALTER TABLE [TC].[ChiTietPhieuTinhTien]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuTinhTien_PhieuTinhTien] FOREIGN KEY([PhieuTinhTienId])
REFERENCES [TC].[PhieuTinhTien] ([PhieuTinhTienId])
GO
ALTER TABLE [TC].[ChiTietPhieuTinhTien] CHECK CONSTRAINT [FK_ChiTietPhieuTinhTien_PhieuTinhTien]
GO
ALTER TABLE [DP].[DatPhong]  WITH CHECK ADD  CONSTRAINT [FK_DatPhong_KhachHang] FOREIGN KEY([KhachHangId])
REFERENCES [DP].[KhachHang] ([KhachHangId])
GO
ALTER TABLE [DP].[DatPhong] CHECK CONSTRAINT [FK_DatPhong_KhachHang]
GO
ALTER TABLE [TC].[PhieuTinhTien]  WITH CHECK ADD  CONSTRAINT [FK_PhieuTinhTien_LuuTru] FOREIGN KEY([LuuTruId])
REFERENCES [LT].[LuuTru] ([LuuTruId])
GO
ALTER TABLE [TC].[PhieuTinhTien] CHECK CONSTRAINT [FK_PhieuTinhTien_LuuTru]
GO
ALTER TABLE [LT].[LichSuDoiPhong]  WITH CHECK ADD  CONSTRAINT [FK_LichSuDoiPhong_DenPhong] FOREIGN KEY([DenPhongId])
REFERENCES [DM].[Phong] ([PhongId])
GO
ALTER TABLE [LT].[LichSuDoiPhong] CHECK CONSTRAINT [FK_LichSuDoiPhong_DenPhong]
GO
ALTER TABLE [LT].[LichSuDoiPhong]  WITH CHECK ADD  CONSTRAINT [FK_LichSuDoiPhong_LuuTru] FOREIGN KEY([LuuTruId])
REFERENCES [LT].[LuuTru] ([LuuTruId])
GO
ALTER TABLE [LT].[LichSuDoiPhong] CHECK CONSTRAINT [FK_LichSuDoiPhong_LuuTru]
GO
ALTER TABLE [LT].[LichSuDoiPhong]  WITH CHECK ADD  CONSTRAINT [FK_LichSuDoiPhong_TuPhong] FOREIGN KEY([TuPhongId])
REFERENCES [DM].[Phong] ([PhongId])
GO
ALTER TABLE [LT].[LichSuDoiPhong] CHECK CONSTRAINT [FK_LichSuDoiPhong_TuPhong]
GO
ALTER TABLE [LT].[LichSuTrangThaiPhong]  WITH CHECK ADD  CONSTRAINT [FK_LichSuTrangThaiPhong_Phong] FOREIGN KEY([PhongId])
REFERENCES [DM].[Phong] ([PhongId])
GO
ALTER TABLE [LT].[LichSuTrangThaiPhong] CHECK CONSTRAINT [FK_LichSuTrangThaiPhong_Phong]
GO
ALTER TABLE [LT].[LuuTru]  WITH CHECK ADD  CONSTRAINT [FK_LuuTru_DatPhong] FOREIGN KEY([DatPhongId])
REFERENCES [DP].[DatPhong] ([DatPhongId])
GO
ALTER TABLE [LT].[LuuTru] CHECK CONSTRAINT [FK_LuuTru_DatPhong]
GO
ALTER TABLE [LT].[LuuTru]  WITH CHECK ADD  CONSTRAINT [FK_LuuTru_KhachHang] FOREIGN KEY([KhachHangId])
REFERENCES [DP].[KhachHang] ([KhachHangId])
GO
ALTER TABLE [LT].[LuuTru] CHECK CONSTRAINT [FK_LuuTru_KhachHang]
GO
ALTER TABLE [LT].[LuuTru]  WITH CHECK ADD  CONSTRAINT [FK_LuuTru_Phong] FOREIGN KEY([PhongId])
REFERENCES [DM].[Phong] ([PhongId])
GO
ALTER TABLE [LT].[LuuTru] CHECK CONSTRAINT [FK_LuuTru_Phong]
GO
ALTER TABLE [LT].[LuuTruKhach]  WITH CHECK ADD  CONSTRAINT [FK_LuuTruKhach_KhachHang] FOREIGN KEY([KhachHangId])
REFERENCES [DP].[KhachHang] ([KhachHangId])
GO
ALTER TABLE [LT].[LuuTruKhach] CHECK CONSTRAINT [FK_LuuTruKhach_KhachHang]
GO
ALTER TABLE [LT].[LuuTruKhach]  WITH CHECK ADD  CONSTRAINT [FK_LuuTruKhach_LuuTru] FOREIGN KEY([LuuTruId])
REFERENCES [LT].[LuuTru] ([LuuTruId])
GO
ALTER TABLE [LT].[LuuTruKhach] CHECK CONSTRAINT [FK_LuuTruKhach_LuuTru]
GO
ALTER TABLE [TC].[PhanBoCoc]  WITH CHECK ADD  CONSTRAINT [FK_PhanBoCoc_DatPhong] FOREIGN KEY([DatPhongId])
REFERENCES [DP].[DatPhong] ([DatPhongId])
GO
ALTER TABLE [TC].[PhanBoCoc] CHECK CONSTRAINT [FK_PhanBoCoc_DatPhong]
GO
ALTER TABLE [TC].[PhanBoCoc]  WITH CHECK ADD  CONSTRAINT [FK_PhanBoCoc_PhieuTinhTien] FOREIGN KEY([PhieuTinhTienId])
REFERENCES [TC].[PhieuTinhTien] ([PhieuTinhTienId])
GO
ALTER TABLE [TC].[PhanBoCoc] CHECK CONSTRAINT [FK_PhanBoCoc_PhieuTinhTien]
GO
ALTER TABLE [DM].[Phong]  WITH CHECK ADD  CONSTRAINT [FK_Phong_LoaiPhong] FOREIGN KEY([LoaiPhongId])
REFERENCES [DM].[LoaiPhong] ([LoaiPhongId])
GO
ALTER TABLE [DM].[Phong] CHECK CONSTRAINT [FK_Phong_LoaiPhong]
GO
ALTER TABLE [TC].[ThanhToan]  WITH CHECK ADD  CONSTRAINT [FK_ThanhToan_CaThuNgan] FOREIGN KEY([CaThuNganId])
REFERENCES [TC].[CaThuNgan] ([CaThuNganId])
GO
ALTER TABLE [TC].[ThanhToan] CHECK CONSTRAINT [FK_ThanhToan_CaThuNgan]
GO
ALTER TABLE [TC].[ThanhToan]  WITH CHECK ADD  CONSTRAINT [FK_ThanhToan_DatPhong] FOREIGN KEY([DatPhongId])
REFERENCES [DP].[DatPhong] ([DatPhongId])
GO
ALTER TABLE [TC].[ThanhToan] CHECK CONSTRAINT [FK_ThanhToan_DatPhong]
GO
ALTER TABLE [TC].[ThanhToan]  WITH CHECK ADD  CONSTRAINT [FK_ThanhToan_PhieuTinhTien] FOREIGN KEY([PhieuTinhTienId])
REFERENCES [TC].[PhieuTinhTien] ([PhieuTinhTienId])
GO
ALTER TABLE [TC].[ThanhToan] CHECK CONSTRAINT [FK_ThanhToan_PhieuTinhTien]
GO
ALTER TABLE [TC].[ThanhToan]  WITH CHECK ADD  CONSTRAINT [FK_ThanhToan_Goc] FOREIGN KEY([GiaoDichGocId])
REFERENCES [TC].[ThanhToan] ([ThanhToanId])
GO
ALTER TABLE [TC].[ThanhToan] CHECK CONSTRAINT [FK_ThanhToan_Goc]
GO
ALTER TABLE [TC].[ChiTietPhieuTinhTien]  WITH CHECK ADD  CONSTRAINT [CK_ChiTietPhieuTinhTien_LyDoDieuChinh] CHECK  ((NOT ([LoaiDong]=(6) OR [LoaiDong]=(5)) OR [LyDoDieuChinh] IS NOT NULL AND len(ltrim(rtrim([LyDoDieuChinh])))>(0)))
GO
ALTER TABLE [TC].[ChiTietPhieuTinhTien] CHECK CONSTRAINT [CK_ChiTietPhieuTinhTien_LyDoDieuChinh]
GO
ALTER TABLE [TC].[ChiTietPhieuTinhTien]  WITH CHECK ADD  CONSTRAINT [CK_ChiTietPhieuTinhTien_SoLuong] CHECK  (([SoLuong]>(0)))
GO
ALTER TABLE [TC].[ChiTietPhieuTinhTien] CHECK CONSTRAINT [CK_ChiTietPhieuTinhTien_SoLuong]
GO
ALTER TABLE [TC].[ChiTietPhieuTinhTien]  WITH CHECK ADD  CONSTRAINT [CK_ChiTietPhieuTinhTien_ThanhTien] CHECK  (([ThanhTien]=round([SoLuong]*[DonGia],(0))))
GO
ALTER TABLE [TC].[ChiTietPhieuTinhTien] CHECK CONSTRAINT [CK_ChiTietPhieuTinhTien_ThanhTien]
GO
ALTER TABLE [TC].[PhanBoCoc]  WITH CHECK ADD  CONSTRAINT [CK_PhanBoCoc_SoTien] CHECK  (([SoTien]>(0)))
GO
ALTER TABLE [TC].[PhanBoCoc] CHECK CONSTRAINT [CK_PhanBoCoc_SoTien]
GO
ALTER TABLE [TC].[ThanhToan]  WITH CHECK ADD  CONSTRAINT [CK_ThanhToan_LienKet] CHECK  (([PhieuTinhTienId] IS NOT NULL OR [DatPhongId] IS NOT NULL))
GO
ALTER TABLE [TC].[ThanhToan] CHECK CONSTRAINT [CK_ThanhToan_LienKet]
GO
ALTER TABLE [TC].[ThanhToan]  WITH CHECK ADD  CONSTRAINT [CK_ThanhToan_SoTien] CHECK  (([SoTien]>(0)))
GO
ALTER TABLE [TC].[ThanhToan] CHECK CONSTRAINT [CK_ThanhToan_SoTien]
GO
ALTER TABLE [TC].[ThanhToan]  WITH CHECK ADD  CONSTRAINT [CK_ThanhToan_TienMatCanCa] CHECK  (([PhuongThuc]<>(1) OR [CaThuNganId] IS NOT NULL))
GO
ALTER TABLE [TC].[ThanhToan] CHECK CONSTRAINT [CK_ThanhToan_TienMatCanCa]
GO
/****** Object:  StoredProcedure [GS].[CreateItemCanhBaoDoiSoat]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 12. CanhBaoDoiSoat
CREATE OR ALTER PROCEDURE [GS].[CreateItemCanhBaoDoiSoat]
(
    @CanhBaoId   UNIQUEIDENTIFIER OUTPUT,
    @PhongId     UNIQUEIDENTIFIER = NULL,
    @LoaiCanhBao INT              = NULL,
    @MucDo       INT              = NULL,
    @MoTa        NVARCHAR(500)    = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode  INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DECLARE @ExistingId UNIQUEIDENTIFIER;
        SELECT @ExistingId = [CanhBaoId]
        FROM [GS].[CanhBaoDoiSoat]
        WHERE [PhongId] = @PhongId AND [LoaiCanhBao] = ISNULL(@LoaiCanhBao, 1) AND [TrangThai] = 1;

        IF @ExistingId IS NOT NULL
        BEGIN
            UPDATE [GS].[CanhBaoDoiSoat]
            SET [MoTa] = COALESCE(@MoTa, [MoTa]),
                [MucDo] = COALESCE(@MucDo, [MucDo]),
                [NguoiBao] = @CurrentUser,
                [ThoiGianPhatHien] = GETDATE(),
                [ModifyBy] = @CurrentUser,
                [ModifyDate] = GETDATE()
            WHERE [CanhBaoId] = @ExistingId;

            SET @CanhBaoId = @ExistingId;
            SET @ResultCode = 1;
            SET @ResultMessage = N'Đã cập nhật cảnh báo đối soát đang mở của phòng';
            RETURN;
        END

        IF @CanhBaoId IS NULL OR @CanhBaoId = '00000000-0000-0000-0000-000000000000'
            SET @CanhBaoId = NEWID();

        INSERT INTO [GS].[CanhBaoDoiSoat]
            ([CanhBaoId],[PhongId],[LoaiCanhBao],[MucDo],[MoTa],[TrangThai],[NguoiBao],[ThoiGianPhatHien],[CreateBy],[CreateDate])
        VALUES
            (@CanhBaoId,@PhongId,ISNULL(@LoaiCanhBao,1),ISNULL(@MucDo,2),@MoTa,1,@CurrentUser,GETDATE(),@CurrentUser,GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Gửi cảnh báo đối soát thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [TC].[CreateItemCaThuNgan]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 7. CaThuNgan
CREATE OR ALTER PROCEDURE [TC].[CreateItemCaThuNgan]
(
    @CaThuNganId UNIQUEIDENTIFIER OUTPUT,
    @NguoiDung   NVARCHAR(50)  = NULL,
    @TienDauCa   DECIMAL(18,0) = NULL,
    @GhiChu      NVARCHAR(500) = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode  INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DECLARE @Owner NVARCHAR(50) = COALESCE(@NguoiDung, @CurrentUser);
        IF EXISTS (SELECT 1 FROM [TC].[CaThuNgan] WHERE [NguoiDung] = @Owner AND [TrangThai] = 1)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Nhân viên này đang có một ca thu ngân chưa đóng.';
            RETURN;
        END

        IF @CaThuNganId IS NULL OR @CaThuNganId = '00000000-0000-0000-0000-000000000000'
            SET @CaThuNganId = NEWID();

        INSERT INTO [TC].[CaThuNgan]
            ([CaThuNganId],[NguoiDung],[ThoiGianMo],[TienDauCa],[TienMatDuKien],[TrangThai],[GhiChu],[CreateBy],[CreateDate])
        VALUES
            (@CaThuNganId,@Owner,GETDATE(),ISNULL(@TienDauCa,0),ISNULL(@TienDauCa,0),1,@GhiChu,@CurrentUser,GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Mở ca thu ngân thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DP].[CreateItemChiTietDatPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [DP].[CreateItemChiTietDatPhong]
(
    @ChiTietDatPhongId UNIQUEIDENTIFIER OUTPUT,
    @DatPhongId        UNIQUEIDENTIFIER = NULL,
    @PhongId           UNIQUEIDENTIFIER = NULL,
    @HinhThucThue      INT              = NULL,
    @DonGiaDuKien      DECIMAL(18,0)    = NULL,
    @TrangThai         INT              = NULL,
    @CurrentUser       NVARCHAR(50),
    @ResultCode        INT OUTPUT,
    @ResultMessage     NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @ChiTietDatPhongId IS NULL OR @ChiTietDatPhongId = '00000000-0000-0000-0000-000000000000'
            SET @ChiTietDatPhongId = NEWID();

        INSERT INTO [DP].[ChiTietDatPhong]
            ([ChiTietDatPhongId],[DatPhongId],[PhongId],[HinhThucThue],[DonGiaDuKien],[TrangThai],[CreateBy],[CreateDate])
        VALUES
            (@ChiTietDatPhongId,@DatPhongId,@PhongId,ISNULL(@HinhThucThue,3),ISNULL(@DonGiaDuKien,0),ISNULL(@TrangThai,0),@CurrentUser,GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Thêm chi tiết đặt phòng thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [TC].[CreateItemChiTietPhieuTinhTien]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Minh Quân (Sync Hotel)
-- Create date: 2026-11-27
-- Description:	Thêm mới dòng chi tiết Folio
-- =============================================
CREATE OR ALTER PROCEDURE [TC].[CreateItemChiTietPhieuTinhTien]
(
    @ChiTietPhieuTinhTienId UNIQUEIDENTIFIER OUTPUT,
    @PhieuTinhTienId        UNIQUEIDENTIFIER = NULL,
    @LoaiDong       INT              = NULL,
    @DichVuId       UNIQUEIDENTIFIER = NULL,
    @DienGiai       NVARCHAR(200)    = NULL,
    @SoLuong        DECIMAL(10, 2)   = NULL,
    @DonGia         DECIMAL(18, 0)   = NULL,
    @LyDoDieuChinh  NVARCHAR(500)    = NULL,
    @NgayNghiepVu   DATE             = NULL,
    @CurrentUser    NVARCHAR(50)     = NULL,
    @ResultCode     INT OUTPUT,
    @ResultMessage  NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- =====================================
        -- 1. VALIDATION
        -- =====================================
        DECLARE @Qty DECIMAL(10, 2) = ISNULL(@SoLuong, 1);
        IF @Qty <= 0
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Số lượng phải lớn hơn 0.';
            SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
            RETURN;
        END

        -- =====================================
        -- 2. INSERT DATA
        -- =====================================
        IF @ChiTietPhieuTinhTienId IS NULL OR @ChiTietPhieuTinhTienId = '00000000-0000-0000-0000-000000000000'
            SET @ChiTietPhieuTinhTienId = NEWID();

        DECLARE @Price DECIMAL(18, 0) = ISNULL(@DonGia, 0);
        DECLARE @Amount DECIMAL(18, 0) = ROUND(@Qty * @Price, 0);

        INSERT INTO [TC].[ChiTietPhieuTinhTien]
        (
            [ChiTietPhieuTinhTienId],
            [PhieuTinhTienId],
            [LoaiDong],
            [DichVuId],
            [DienGiai],
            [SoLuong],
            [DonGia],
            [ThanhTien],
            [LyDoDieuChinh],
            [NgayNghiepVu],
            [CreateBy],
            [CreateDate]
        )
        VALUES
        (
            @ChiTietPhieuTinhTienId,
            @PhieuTinhTienId,
            ISNULL(@LoaiDong, 1),
            @DichVuId,
            @DienGiai,
            @Qty,
            @Price,
            @Amount,
            @LyDoDieuChinh,
            COALESCE(@NgayNghiepVu, CAST(GETDATE() AS DATE)),
            ISNULL(@CurrentUser, N'system'),
            GETDATE()
        );

        SET @ResultCode = 1;
        SET @ResultMessage = N'Ghi nhận chi tiết phiếu tính tiền thành công';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, @ChiTietPhieuTinhTienId AS NewId;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();

        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(
            N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg,
            200
        );

        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DP].[CreateItemDatPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Minh Quân (Sync Hotel)
-- Create date: 2026-11-27
-- Description:	Tạo phiếu đặt phòng mới (hỗ trợ tự sinh mã qua GetNewMaDatPhong)
-- =============================================
CREATE OR ALTER PROCEDURE [DP].[CreateItemDatPhong]
(
    @DatPhongId     UNIQUEIDENTIFIER OUTPUT,
    @MaDatPhong     NVARCHAR(30)     = NULL OUTPUT,
    @KhachHangId    UNIQUEIDENTIFIER = NULL,
    @NguonDat       INT              = NULL,
    @NgayNhanDuKien DATETIME         = NULL,
    @NgayTraDuKien       DATETIME         = NULL,
    @GioHenMoi           DATETIME         = NULL,
    @TongTienCoc         DECIMAL(18,0)    = NULL,
    @SoPhongDuKien       INT              = NULL,
    @SoNguoiDuKien       INT              = NULL,
    @SoPhongThucTe       INT              = NULL,
    @SoKhachThucTe       INT              = NULL,
    @HinhThucThueDuKien  INT              = NULL,
    @LaDatUocChung       BIT              = NULL,
    @UocChungDaChot      BIT              = NULL,
    @TrangThai           INT              = NULL,
    @GhiChu         NVARCHAR(500)    = NULL,
    @CurrentUser    NVARCHAR(50)     = NULL,
    @ResultCode     INT OUTPUT,
    @ResultMessage  NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- =====================================
        -- 1. VALIDATION
        -- =====================================
        IF NULLIF(LTRIM(RTRIM(@MaDatPhong)), N'') IS NULL
            SET @MaDatPhong = [DP].[GetNewMaDatPhong]();
        ELSE
            SET @MaDatPhong = LTRIM(RTRIM(@MaDatPhong));

        IF EXISTS (SELECT 1 FROM [DP].[DatPhong] WHERE [MaDatPhong] = @MaDatPhong)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Mã đặt phòng đã tồn tại.';
            SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
            RETURN;
        END

        -- =====================================
        -- 2. INSERT DATA
        -- =====================================
        IF @DatPhongId IS NULL OR @DatPhongId = '00000000-0000-0000-0000-000000000000'
            SET @DatPhongId = NEWID();

        INSERT INTO [DP].[DatPhong]
        (
            [DatPhongId],
            [MaDatPhong],
            [KhachHangId],
            [NguonDat],
            [NgayNhanDuKien],
            [NgayTraDuKien],
            [GioHenMoi],
            [TongTienCoc],
            [SoPhongDuKien],
            [SoNguoiDuKien],
            [SoPhongThucTe],
            [SoKhachThucTe],
            [HinhThucThueDuKien],
            [LaDatUocChung],
            [UocChungDaChot],
            [TrangThai],
            [GhiChu],
            [CreateBy],
            [CreateDate]
        )
        VALUES
        (
            @DatPhongId,
            @MaDatPhong,
            @KhachHangId,
            ISNULL(@NguonDat, 1),
            @NgayNhanDuKien,
            @NgayTraDuKien,
            @GioHenMoi,
            ISNULL(@TongTienCoc, 0),
            @SoPhongDuKien,
            @SoNguoiDuKien,
            @SoPhongThucTe,
            @SoKhachThucTe,
            @HinhThucThueDuKien,
            ISNULL(@LaDatUocChung, 0),
            ISNULL(@UocChungDaChot, 0),
            ISNULL(@TrangThai, 0),
            @GhiChu,
            ISNULL(@CurrentUser, N'system'),
            GETDATE()
        );

        SET @ResultCode = 1;
        SET @ResultMessage = N'Tạo phiếu đặt phòng thành công';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, @DatPhongId AS NewId;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();

        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(
            N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg,
            200
        );

        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DM].[CreateItemDichVu]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 1. DichVu
CREATE OR ALTER PROCEDURE [DM].[CreateItemDichVu]
(
    @DichVuId   UNIQUEIDENTIFIER OUTPUT,
    @TenDichVu  NVARCHAR(100) = NULL,
    @DonViTinh  NVARCHAR(30)  = NULL,
    @DonGia     DECIMAL(18,0) = NULL,
    @NhomDichVu INT           = NULL,
    @TrangThai  INT           = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode  INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM [DM].[DichVu] WHERE [TenDichVu] = @TenDichVu)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Tên dịch vụ đã tồn tại.';
            RETURN;
        END

        IF @DichVuId IS NULL OR @DichVuId = '00000000-0000-0000-0000-000000000000'
            SET @DichVuId = NEWID();

        INSERT INTO [DM].[DichVu]
            ([DichVuId],[TenDichVu],[DonViTinh],[DonGia],[NhomDichVu],[TrangThai],[CreateBy],[CreateDate])
        VALUES
            (@DichVuId,@TenDichVu,@DonViTinh,ISNULL(@DonGia,0),ISNULL(@NhomDichVu,1),ISNULL(@TrangThai,1),@CurrentUser,GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Thêm mới dịch vụ thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [TC].[CreateItemPhieuTinhTien]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 8. Folio
CREATE OR ALTER PROCEDURE [TC].[CreateItemPhieuTinhTien]
(
    @PhieuTinhTienId      UNIQUEIDENTIFIER OUTPUT,
    @LuuTruId     UNIQUEIDENTIFIER = NULL,
    @NgayNghiepVu DATE             = NULL,
    @GhiChu       NVARCHAR(500)    = NULL,
    @CurrentUser  NVARCHAR(50),
    @ResultCode   INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM [TC].[PhieuTinhTien] WHERE [LuuTruId] = @LuuTruId)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Hồ sơ lưu trú này đã có phiếu tính tiền.';
            RETURN;
        END

        IF @PhieuTinhTienId IS NULL OR @PhieuTinhTienId = '00000000-0000-0000-0000-000000000000'
            SET @PhieuTinhTienId = NEWID();

        INSERT INTO [TC].[PhieuTinhTien]
            ([PhieuTinhTienId],[LuuTruId],[NgayNghiepVu],[TrangThai],[GhiChu],[CreateBy],[CreateDate])
        VALUES
            (@PhieuTinhTienId,@LuuTruId,COALESCE(@NgayNghiepVu, CAST(GETDATE() AS DATE)),1,@GhiChu,@CurrentUser,GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Tạo phiếu tính tiền thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DP].[CreateItemKhachHang]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 2. KhachHang
CREATE OR ALTER PROCEDURE [DP].[CreateItemKhachHang]
(
    @KhachHangId  UNIQUEIDENTIFIER OUTPUT,
    @HoTen        NVARCHAR(120)  = NULL,
    @SoDienThoai  NVARCHAR(20)   = NULL,
    @SoGiayTo     NVARCHAR(30)   = NULL,
    @GioiTinh     INT            = NULL,
    @QuocTich     NVARCHAR(60)   = NULL,
    @DiaChi       NVARCHAR(MAX)  = NULL,
    @CccdMatTruoc VARBINARY(MAX) = NULL,
    @CccdMatSau   VARBINARY(MAX) = NULL,
    @GhiChu       NVARCHAR(500)  = NULL,
    @TrangThai    INT            = NULL,
    @CurrentUser  NVARCHAR(50),
    @ResultCode   INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @SoGiayTo IS NOT NULL AND LTRIM(RTRIM(@SoGiayTo)) <> N''
           AND EXISTS (SELECT 1 FROM [DP].[KhachHang] WHERE [SoGiayTo] = @SoGiayTo)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Số CCCD/giấy tờ đã tồn tại trong hệ thống.';
            RETURN;
        END

        IF @KhachHangId IS NULL OR @KhachHangId = '00000000-0000-0000-0000-000000000000'
            SET @KhachHangId = NEWID();

        INSERT INTO [DP].[KhachHang]
            ([KhachHangId],[HoTen],[SoDienThoai],[SoGiayTo],[GioiTinh],[QuocTich],[DiaChi],[CccdMatTruoc],[CccdMatSau],[GhiChu],[TrangThai],[CreateBy],[CreateDate])
        VALUES
            (@KhachHangId,@HoTen,@SoDienThoai,@SoGiayTo,@GioiTinh,COALESCE(@QuocTich, N'Việt Nam'),@DiaChi,@CccdMatTruoc,@CccdMatSau,@GhiChu,ISNULL(@TrangThai,1),@CurrentUser,GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Thêm mới khách hàng thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [LT].[CreateItemLichSuDoiPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 6. LichSuDoiPhong (bat bien)
CREATE OR ALTER PROCEDURE [LT].[CreateItemLichSuDoiPhong]
(
    @LichSuDoiPhongId UNIQUEIDENTIFIER OUTPUT,
    @LuuTruId         UNIQUEIDENTIFIER = NULL,
    @TuPhongId        UNIQUEIDENTIFIER = NULL,
    @DenPhongId       UNIQUEIDENTIFIER = NULL,
    @LyDo             NVARCHAR(500)    = NULL,
    @CurrentUser      NVARCHAR(50),
    @ResultCode       INT OUTPUT,
    @ResultMessage    NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @LichSuDoiPhongId IS NULL OR @LichSuDoiPhongId = '00000000-0000-0000-0000-000000000000'
            SET @LichSuDoiPhongId = NEWID();

        INSERT INTO [LT].[LichSuDoiPhong]
            ([LichSuDoiPhongId],[LuuTruId],[TuPhongId],[DenPhongId],[LyDo],[CreateBy],[CreateDate])
        VALUES
            (@LichSuDoiPhongId,@LuuTruId,@TuPhongId,@DenPhongId,@LyDo,@CurrentUser,GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Ghi lịch sử đổi phòng thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [LT].[CreateItemLichSuTrangThaiPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO

CREATE OR ALTER PROCEDURE [LT].[CreateItemLichSuTrangThaiPhong]
(
    @LichSuId UNIQUEIDENTIFIER OUTPUT,
    @PhongId UNIQUEIDENTIFIER = NULL,
    @TuTrangThai INT = NULL,
    @DenTrangThai INT = NULL,
    @HanhDongNguon NVARCHAR(50) = NULL,
    @LuuTruId UNIQUEIDENTIFIER = NULL,
    @DatPhongId UNIQUEIDENTIFIER = NULL,
    @GhiChu NVARCHAR(500) = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @LichSuId IS NULL OR @LichSuId = '00000000-0000-0000-0000-000000000000'
            SET @LichSuId = NEWID();

        INSERT INTO [LT].[LichSuTrangThaiPhong]
            ([LichSuId]
            ,[PhongId]
            ,[TuTrangThai]
            ,[DenTrangThai]
            ,[HanhDongNguon]
            ,[LuuTruId]
            ,[DatPhongId]
            ,[GhiChu]
            ,[CreateBy]
            ,[CreateDate])
        VALUES
            (@LichSuId,
            @PhongId,
            @TuTrangThai,
            @DenTrangThai,
            @HanhDongNguon,
            @LuuTruId,
            @DatPhongId,
            @GhiChu,
            @CurrentUser,
            GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Ghi lịch sử trạng thái phòng thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DM].[CreateItemLoaiPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO

CREATE OR ALTER PROCEDURE [DM].[CreateItemLoaiPhong]
(
    @LoaiPhongId UNIQUEIDENTIFIER OUTPUT,
    @TenLoaiPhong NVARCHAR(100) = NULL,
    @GiaGio DECIMAL(18, 0) = NULL,
    @GiaQuaDem DECIMAL(18, 0) = NULL,
    @GiaNgay DECIMAL(18, 0) = NULL,
    @GiaPhuThuQuaGio DECIMAL(18, 0) = NULL,
    @Gia1Phan3QuaDem DECIMAL(18, 0) = NULL,
    @Gia1Phan2QuaDem DECIMAL(18, 0) = NULL,
    @SoKhachToiDa INT = NULL,
    @MoTa NVARCHAR(500) = NULL,
    @TrangThai INT = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM [DM].[LoaiPhong] WHERE [TenLoaiPhong] = @TenLoaiPhong)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Tên loại phòng đã tồn tại.';
            RETURN;
        END

        IF @LoaiPhongId IS NULL OR @LoaiPhongId = '00000000-0000-0000-0000-000000000000'
            SET @LoaiPhongId = NEWID();

        INSERT INTO [DM].[LoaiPhong]
            ([LoaiPhongId]
            ,[TenLoaiPhong]
            ,[GiaGio]
            ,[GiaQuaDem]
            ,[GiaNgay]
            ,[GiaPhuThuQuaGio]
            ,[Gia1Phan3QuaDem]
            ,[Gia1Phan2QuaDem]
            ,[SoKhachToiDa]
            ,[MoTa]
            ,[TrangThai]
            ,[CreateBy]
            ,[CreateDate])
        VALUES
            (@LoaiPhongId,
            @TenLoaiPhong,
            ISNULL(@GiaGio, 0),
            ISNULL(@GiaQuaDem, 0),
            ISNULL(@GiaNgay, 0),
            ISNULL(@GiaPhuThuQuaGio, 0),
            ISNULL(@Gia1Phan3QuaDem, 0),
            ISNULL(@Gia1Phan2QuaDem, 0),
            ISNULL(@SoKhachToiDa, 2),
            @MoTa,
            ISNULL(@TrangThai, 1),
            @CurrentUser,
            GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Thêm mới loại phòng thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [LT].[CreateItemLuuTru]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 5. LuuTru (khong co DeleteItemLuuTru - moi luot nhan phong deu phai luu vet)
CREATE OR ALTER PROCEDURE [LT].[CreateItemLuuTru]
(
    @LuuTruId     UNIQUEIDENTIFIER OUTPUT,
    @DatPhongId   UNIQUEIDENTIFIER = NULL,
    @PhongId      UNIQUEIDENTIFIER = NULL,
    @KhachHangId  UNIQUEIDENTIFIER = NULL,
    @HinhThucThue INT              = NULL,
    @DonGiaApDung DECIMAL(18,0)    = NULL,
    @GioNhanPhong DATETIME         = NULL,
    @GioTraDuKien DATETIME         = NULL,
    @SoNguoiO     INT              = NULL,
    @CoXuatHoaDon BIT              = NULL,
    @TrangThai    INT              = NULL,
    @GhiChu       NVARCHAR(500)    = NULL,
    @CurrentUser  NVARCHAR(50),
    @ResultCode   INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM [LT].[LuuTru] WHERE [PhongId] = @PhongId AND [TrangThai] = 1)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Phòng này đang có khách lưu trú chưa trả phòng.';
            RETURN;
        END

        IF @LuuTruId IS NULL OR @LuuTruId = '00000000-0000-0000-0000-000000000000'
            SET @LuuTruId = NEWID();

        INSERT INTO [LT].[LuuTru]
            ([LuuTruId],[DatPhongId],[PhongId],[KhachHangId],[HinhThucThue],[DonGiaApDung],[GioNhanPhong],[GioTraDuKien],[SoNguoiO],[CoXuatHoaDon],[TrangThai],[GhiChu],[CreateBy],[CreateDate])
        VALUES
            (@LuuTruId,@DatPhongId,@PhongId,@KhachHangId,ISNULL(@HinhThucThue,3),ISNULL(@DonGiaApDung,0),COALESCE(@GioNhanPhong,GETDATE()),@GioTraDuKien,ISNULL(@SoNguoiO,1),ISNULL(@CoXuatHoaDon,0),ISNULL(@TrangThai,1),@GhiChu,@CurrentUser,GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Tạo hồ sơ lưu trú thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [LT].[CreateItemLuuTruKhach]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 13. LuuTruKhach
CREATE OR ALTER PROCEDURE [LT].[CreateItemLuuTruKhach]
(
    @LuuTruKhachId UNIQUEIDENTIFIER OUTPUT,
    @LuuTruId      UNIQUEIDENTIFIER = NULL,
    @KhachHangId   UNIQUEIDENTIFIER = NULL,
    @LaKhachChinh  BIT              = NULL,
    @CurrentUser   NVARCHAR(50),
    @ResultCode    INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM [LT].[LuuTruKhach] WHERE [LuuTruId] = @LuuTruId AND [KhachHangId] = @KhachHangId)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Khách hàng này đã có trong danh sách khách ở của phòng.';
            RETURN;
        END

        IF @LuuTruKhachId IS NULL OR @LuuTruKhachId = '00000000-0000-0000-0000-000000000000'
            SET @LuuTruKhachId = NEWID();

        INSERT INTO [LT].[LuuTruKhach]
            ([LuuTruKhachId],[LuuTruId],[KhachHangId],[LaKhachChinh],[CreateBy],[CreateDate])
        VALUES
            (@LuuTruKhachId,@LuuTruId,@KhachHangId,ISNULL(@LaKhachChinh, 0),@CurrentUser,GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Đã xếp khách hàng vào phòng thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [GS].[CreateItemNhatKyHoatDong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 11. NhatKyHoatDong (bat bien - chi co Create)
CREATE OR ALTER PROCEDURE [GS].[CreateItemNhatKyHoatDong]
(
    @NhatKyId    UNIQUEIDENTIFIER OUTPUT,
    @TenBang     NVARCHAR(50)   = NULL,
    @BanGhiId    UNIQUEIDENTIFIER = NULL,
    @HanhDong    NVARCHAR(50)   = NULL,
    @NoiDung     NVARCHAR(1000) = NULL,
    @DuLieuCu    NVARCHAR(MAX)  = NULL,
    @DuLieuMoi   NVARCHAR(MAX)  = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode  INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @NhatKyId IS NULL OR @NhatKyId = '00000000-0000-0000-0000-000000000000'
            SET @NhatKyId = NEWID();

        INSERT INTO [GS].[NhatKyHoatDong]
            ([NhatKyId],[TenBang],[BanGhiId],[HanhDong],[NoiDung],[DuLieuCu],[DuLieuMoi],[CreateBy],[CreateDate])
        VALUES
            (@NhatKyId,@TenBang,@BanGhiId,@HanhDong,@NoiDung,@DuLieuCu,@DuLieuMoi,@CurrentUser,GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Ghi nhật ký hoạt động thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [TC].[CreateItemPhanBoCoc]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 14. PhanBoCoc
CREATE OR ALTER PROCEDURE [TC].[CreateItemPhanBoCoc]
(
    @PhanBoCocId UNIQUEIDENTIFIER OUTPUT,
    @DatPhongId  UNIQUEIDENTIFIER = NULL,
    @PhieuTinhTienId     UNIQUEIDENTIFIER = NULL,
    @SoTien      DECIMAL(18, 0)   = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode  INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @PhanBoCocId IS NULL OR @PhanBoCocId = '00000000-0000-0000-0000-000000000000'
            SET @PhanBoCocId = NEWID();

        INSERT INTO [TC].[PhanBoCoc]
            ([PhanBoCocId],[DatPhongId],[PhieuTinhTienId],[SoTien],[CreateBy],[CreateDate])
        VALUES
            (@PhanBoCocId,@DatPhongId,@PhieuTinhTienId,ISNULL(@SoTien, 0),@CurrentUser,GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Phân bổ tiền cọc vào phiếu tính tiền thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DM].[CreateItemPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO

CREATE OR ALTER PROCEDURE [DM].[CreateItemPhong]
(
    @PhongId UNIQUEIDENTIFIER OUTPUT,
    @SoPhong NVARCHAR(20) = NULL,
    @Tang INT = NULL,
    @LoaiPhongId UNIQUEIDENTIFIER = NULL,
    @TrangThaiPhong INT = NULL,
    @GhiChu NVARCHAR(500) = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (
            SELECT 1 FROM [DM].[Phong]
            WHERE [SoPhong] = @SoPhong
              AND ISNULL([Tang], -1) = ISNULL(@Tang, -1)
        )
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Số phòng tại tầng này đã tồn tại.';
            RETURN;
        END

        IF @PhongId IS NULL OR @PhongId = '00000000-0000-0000-0000-000000000000'
            SET @PhongId = NEWID();

        INSERT INTO [DM].[Phong]
            ([PhongId]
            ,[SoPhong]
            ,[Tang]
            ,[LoaiPhongId]
            ,[TrangThaiPhong]
            ,[GhiChu]
            ,[CreateBy]
            ,[CreateDate])
        VALUES
            (@PhongId,
            @SoPhong,
            @Tang,
            @LoaiPhongId,
            ISNULL(@TrangThaiPhong, 0),
            @GhiChu,
            @CurrentUser,
            GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Thêm mới phòng thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[CreateItemRole]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Minh Quân (Sync Hotel)
-- Create date: 2026-11-25
-- Description:	Thêm mới bản ghi vào [dbo].[Role]
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[CreateItemRole]
(
    @RoleName NVARCHAR(255),
    @Status INT = 1,
    @CurrentUser NVARCHAR(50),
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM [dbo].[Role] WHERE [RoleName] = @RoleName)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Bản ghi với RoleName ' + @RoleName + N' đã tồn tại.';
            RETURN;
        END
        INSERT INTO [dbo].[Role]
        (
            [RoleName],
            [Status],
            [CreateBy],
            [CreateDate]
        )
        VALUES
        (
            @RoleName,
            ISNULL(@Status, 1),
            @CurrentUser,
            GETDATE()
        );
        DECLARE @NewRoleId INT = SCOPE_IDENTITY();
        SET @ResultCode = 1;
        SET @ResultMessage = N'Thêm mới thành công';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, @NewRoleId AS NewId;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg;
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END
GO
/****** Object:  StoredProcedure [TC].[CreateItemThanhToan]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 10. ThanhToan (bat bien - chi co Create)
CREATE OR ALTER PROCEDURE [TC].[CreateItemThanhToan]
(
    @ThanhToanId   UNIQUEIDENTIFIER OUTPUT,
    @PhieuTinhTienId       UNIQUEIDENTIFIER = NULL,
    @DatPhongId    UNIQUEIDENTIFIER = NULL,
    @CaThuNganId   UNIQUEIDENTIFIER = NULL,
    @LoaiGiaoDich  INT              = NULL,
    @PhuongThuc    INT              = NULL,
    @SoTien        DECIMAL(18, 0)   = NULL,
    @GiaoDichGocId UNIQUEIDENTIFIER = NULL,
    @GhiChu          NVARCHAR(500)    = NULL,
    @NgayNghiepVu  DATE             = NULL,
    @CurrentUser   NVARCHAR(50),
    @ResultCode    INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @ThanhToanId IS NULL OR @ThanhToanId = '00000000-0000-0000-0000-000000000000'
            SET @ThanhToanId = NEWID();

        INSERT INTO [TC].[ThanhToan]
            ([ThanhToanId],[PhieuTinhTienId],[DatPhongId],[CaThuNganId],[LoaiGiaoDich],[PhuongThuc],[SoTien],[GiaoDichGocId],[GhiChu],[NgayNghiepVu],[CreateBy],[CreateDate])
        VALUES
            (@ThanhToanId,@PhieuTinhTienId,@DatPhongId,@CaThuNganId,ISNULL(@LoaiGiaoDich,1),ISNULL(@PhuongThuc,1),ISNULL(@SoTien,0),@GiaoDichGocId,@GhiChu,COALESCE(@NgayNghiepVu, CAST(GETDATE() AS DATE)),@CurrentUser,GETDATE());

        SET @ResultCode = 1;
        SET @ResultMessage = N'Ghi nhận giao dịch thanh toán thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[CreateItemUserAccount]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Minh Quân (Sync Hotel)
-- Create date: 2026-11-25
-- Description:	Thêm mới bản ghi vào [dbo].[UserAccount]
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[CreateItemUserAccount]
(
    @UserName NVARCHAR(50),
    @PasswordHash NVARCHAR(500),
    @Status INT = NULL,
    @LastLogin DATETIME = NULL,
    @AccessFailedCount INT = NULL,
    @LockoutEnd DATETIME = NULL,
    @LastFailedLoginAt DATETIME = NULL,
    @PasswordChangedAt DATETIME = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM [dbo].[UserAccount] WHERE [UserName] = @UserName)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Bản ghi với khóa ' + CAST(@UserName AS NVARCHAR(100)) + N' đã tồn tại.';
            RETURN;
        END
        INSERT INTO [dbo].[UserAccount]
        (
            [UserName],
            [PasswordHash],
            [Status],
            [SecurityStamp],
            [LastLogin],
            [AccessFailedCount],
            [LockoutEnd],
            [LastFailedLoginAt],
            [PasswordChangedAt],
            [CreateBy],
            [CreateDate]
        )
        VALUES
        (
            @UserName,
            @PasswordHash,
            ISNULL(@Status, 1),
            NEWID(),
            @LastLogin,
            ISNULL(@AccessFailedCount, 0),
            @LockoutEnd,
            @LastFailedLoginAt,
            @PasswordChangedAt,
            @CurrentUser,
            GETDATE()
        );
        SET @ResultCode = 1;
        SET @ResultMessage = N'Thêm mới thành công';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, @UserName AS NewId;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg;
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[CreateItemUserRole]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Minh Quân (Sync Hotel)
-- Create date: 2026-11-25
-- Description:	Thêm mới bản ghi vào [dbo].[UserRole]
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[CreateItemUserRole]
(
    @UserRoleId UNIQUEIDENTIFIER = NULL,
    @UserName NVARCHAR(50),
    @RoleId INT = NULL,
    @RoleName NVARCHAR(255) = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @UserRoleId IS NULL SET @UserRoleId = NEWID();
        IF @RoleId IS NULL AND ISNULL(@RoleName, N'') <> N''
        BEGIN
            SELECT @RoleId = [RoleId]
            FROM [dbo].[Role]
            WHERE [RoleName] = LTRIM(RTRIM(@RoleName)) AND [Status] = 1;
        END
        IF @RoleId IS NULL OR NOT EXISTS (SELECT 1 FROM [dbo].[Role] WHERE [RoleId] = @RoleId AND [Status] = 1)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy Role hợp lệ.';
            RETURN;
        END
        IF EXISTS (SELECT 1 FROM [dbo].[UserRole] WHERE [UserRoleId] = @UserRoleId)
           OR EXISTS (SELECT 1 FROM [dbo].[UserRole] WHERE [UserName] = @UserName AND [RoleId] = @RoleId)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Bản ghi phân quyền đã tồn tại.';
            RETURN;
        END
        INSERT INTO [dbo].[UserRole]
        (
            [UserRoleId],
            [UserName],
            [RoleId],
            [CreateBy],
            [CreateDate]
        )
        VALUES
        (
            @UserRoleId,
            @UserName,
            @RoleId,
            @CurrentUser,
            GETDATE()
        );
        UPDATE [dbo].[UserAccount]
        SET [SecurityStamp] = NEWID(),
            [ModifyBy] = @CurrentUser,
            [ModifyDate] = GETDATE()
        WHERE [UserName] = @UserName;
        SET @ResultCode = 1;
        SET @ResultMessage = N'Thêm mới thành công';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, @UserRoleId AS NewId;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg;
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END
GO
/****** Object:  StoredProcedure [TC].[DeleteItemChiTietPhieuTinhTien]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Minh Quân (Sync Hotel)
-- Create date: 2026-11-27
-- Description:	Xóa dòng chi tiết Folio
-- =============================================
CREATE OR ALTER PROCEDURE [TC].[DeleteItemChiTietPhieuTinhTien]
(
    @ChiTietPhieuTinhTienId UNIQUEIDENTIFIER,
    @CurrentUser    NVARCHAR(50)  = NULL,
    @ResultCode     INT OUTPUT,
    @ResultMessage  NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- =====================================
        -- 1. VALIDATION
        -- =====================================
        IF NOT EXISTS (SELECT 1 FROM [TC].[ChiTietPhieuTinhTien] WHERE [ChiTietPhieuTinhTienId] = @ChiTietPhieuTinhTienId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy dòng chi tiết phiếu tính tiền cần xóa.';
            SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
            RETURN;
        END

        -- =====================================
        -- 2. DELETE DATA
        -- =====================================
        DELETE FROM [TC].[ChiTietPhieuTinhTien]
        WHERE [ChiTietPhieuTinhTienId] = @ChiTietPhieuTinhTienId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Xóa dòng chi tiết phiếu tính tiền thành công.';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();

        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(
            N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg,
            200
        );

        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DM].[DeleteItemDichVu]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [DM].[DeleteItemDichVu]
(
    @DichVuId UNIQUEIDENTIFIER,
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [DM].[DichVu] WHERE [DichVuId] = @DichVuId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy dịch vụ cần xóa';
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM [TC].[ChiTietPhieuTinhTien] WHERE [DichVuId] = @DichVuId)
        BEGIN
            SET @ResultCode = -3;
            SET @ResultMessage = N'Dịch vụ đã phát sinh hóa đơn, không thể xóa.';
            RETURN;
        END

        DELETE [DM].[DichVu] WHERE [DichVuId] = @DichVuId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Xóa dịch vụ thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DP].[DeleteItemKhachHang]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [DP].[DeleteItemKhachHang]
(
    @KhachHangId UNIQUEIDENTIFIER,
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [DP].[KhachHang] WHERE [KhachHangId] = @KhachHangId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy khách hàng cần xóa';
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM [DP].[DatPhong] WHERE [KhachHangId] = @KhachHangId)
           OR EXISTS (SELECT 1 FROM [LT].[LuuTru] WHERE [KhachHangId] = @KhachHangId)
           OR EXISTS (SELECT 1 FROM [LT].[LuuTruKhach] WHERE [KhachHangId] = @KhachHangId)
        BEGIN
            SET @ResultCode = -3;
            SET @ResultMessage = N'Khách hàng đã có lịch sử đặt phòng hoặc lưu trú, không thể xóa.';
            RETURN;
        END

        DELETE [DP].[KhachHang] WHERE [KhachHangId] = @KhachHangId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Xóa khách hàng thành công';
    END TRY
    BEGIN CATCH
        SET @ResultCode = -99;
        SET @ResultMessage = N'Không thể xóa khách hàng do ràng buộc dữ liệu. Vui lòng thử lại hoặc liên hệ quản trị.';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DM].[DeleteItemLoaiPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO

CREATE OR ALTER PROCEDURE [DM].[DeleteItemLoaiPhong]
(
    @LoaiPhongId UNIQUEIDENTIFIER,
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [DM].[LoaiPhong] WHERE [LoaiPhongId] = @LoaiPhongId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy bản ghi cần xóa';
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM [DM].[Phong] WHERE [LoaiPhongId] = @LoaiPhongId)
        BEGIN
            SET @ResultCode = -3;
            SET @ResultMessage = N'Loại phòng đang có phòng sử dụng, không thể xóa.';
            RETURN;
        END

        DELETE [DM].[LoaiPhong]
        WHERE [LoaiPhongId] = @LoaiPhongId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Xóa thành công';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END CATCH
END

GO
/****** Object:  StoredProcedure [LT].[DeleteItemLuuTruKhach]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [LT].[DeleteItemLuuTruKhach]
(
    @LuuTruKhachId UNIQUEIDENTIFIER,
    @ResultCode    INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [LT].[LuuTruKhach] WHERE [LuuTruKhachId] = @LuuTruKhachId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy khách trong lượt lưu trú';
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM [LT].[LuuTruKhach] WHERE [LuuTruKhachId] = @LuuTruKhachId AND [LaKhachChinh] = 1)
        BEGIN
            SET @ResultCode = -3;
            SET @ResultMessage = N'Không thể gỡ khách đại diện chính của phòng.';
            RETURN;
        END

        DELETE [LT].[LuuTruKhach] WHERE [LuuTruKhachId] = @LuuTruKhachId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Đã gỡ khách ở cùng khỏi danh sách phòng';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DM].[DeleteItemPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO

CREATE OR ALTER PROCEDURE [DM].[DeleteItemPhong]
(
    @PhongId UNIQUEIDENTIFIER,
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [DM].[Phong] WHERE [PhongId] = @PhongId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy bản ghi cần xóa';
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM [LT].[LichSuTrangThaiPhong] WHERE [PhongId] = @PhongId)
           OR EXISTS (SELECT 1 FROM [DP].[ChiTietDatPhong] WHERE [PhongId] = @PhongId)
           OR EXISTS (SELECT 1 FROM [LT].[LuuTru] WHERE [PhongId] = @PhongId)
           OR EXISTS (SELECT 1 FROM [LT].[LichSuDoiPhong] WHERE [TuPhongId] = @PhongId OR [DenPhongId] = @PhongId)
           OR EXISTS (SELECT 1 FROM [GS].[CanhBaoDoiSoat] WHERE [PhongId] = @PhongId)
        BEGIN
            SET @ResultCode = -3;
            SET @ResultMessage = N'Phòng đã phát sinh lịch sử đặt phòng, lưu trú hoặc cảnh báo, không thể xóa.';
            RETURN;
        END

        DELETE [DM].[Phong]
        WHERE [PhongId] = @PhongId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Xóa thành công';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END TRY
    BEGIN CATCH
        SET @ResultCode = -99;
        SET @ResultMessage = N'Không thể xóa phòng do ràng buộc dữ liệu. Vui lòng ngưng sử dụng thay vì xóa.';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[DeleteRolesUserAccount]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Minh Tiến (Sync Hotel)
-- Create date: 2026-11-25
-- Description:	Xoá toàn bộ vai trò của tài khoản
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[DeleteRolesUserAccount]
    @UserName NVARCHAR(50),
    @CurrentUser NVARCHAR(50),
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE [dbo].[UserRole]
        SET ModifyBy = @CurrentUser,
            ModifyDate = GETDATE()
        WHERE UserName = @UserName;
        DELETE [dbo].[UserRole] WHERE UserName = @UserName;
        UPDATE [dbo].[UserAccount]
        SET SecurityStamp = NEWID(),
            ModifyBy = @CurrentUser,
            ModifyDate = GETDATE()
        WHERE UserName = @UserName;
        SET @ResultCode = 1;
        SET @ResultMessage = N'Xoá role thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[PatchItemUserAccount]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Create date: 2026-11-25
-- Description:	Cập nhật một trường thông tin bản ghi [dbo].[UserAccount]
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[PatchItemUserAccount]
(
    @UserName NVARCHAR(50),
    @ColName SYSNAME,
    @ColValue NVARCHAR(MAX),
    @CurrentUser NVARCHAR(50),
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [dbo].[UserAccount] WHERE [UserName] = @UserName)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy bản ghi [dbo].[UserAccount]';
            RETURN;
        END
        IF NOT EXISTS (
            SELECT 1
            FROM sys.columns
            WHERE object_id = OBJECT_ID('dbo.UserAccount')
              AND name = @ColName
              AND name NOT IN ('UserName', 'CreateBy', 'CreatedBy', 'CreateDate', 'CreatedDate', 'ModifyBy', 'ModifyDate')
        )
        BEGIN
            SET @ResultCode = -3;
            SET @ResultMessage = N'Cột không tồn tại hoặc không được phép sửa đổi.';
            RETURN;
        END
        SET @ColValue = CASE WHEN @ColValue = N'' THEN NULL ELSE @ColValue END;
        DECLARE @SQL NVARCHAR(MAX) = N'
            UPDATE [dbo].[UserAccount]
            SET ' + QUOTENAME(@ColName) + N' = @ColValue,
                ' + CASE WHEN @ColName IN (N'Status', N'PasswordHash') THEN N'[SecurityStamp] = NEWID(),' ELSE N'' END + N'
                [ModifyBy] = @CurrentUser,
                [ModifyDate] = GETDATE()
            WHERE [UserName] = @UserName
        ';
        EXEC sp_executesql
            @SQL,
            N'@UserName NVARCHAR(50), @ColValue NVARCHAR(MAX), @CurrentUser NVARCHAR(50)',
            @UserName = @UserName,
            @ColValue = @ColValue,
            @CurrentUser = @CurrentUser;
        SET @ResultCode = 1;
        SET @ResultMessage = N'Cập nhật cột ' + @ColName + N' thành công.';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg;
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[PatchItemUserRole]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Minh Quân (Sync Hotel)
-- Create date: 2026-11-25
-- Description:	Cập nhật một trường thông tin bản ghi [dbo].[UserRole]
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[PatchItemUserRole]
(
    @UserRoleId UNIQUEIDENTIFIER,
    @ColName SYSNAME,
    @ColValue NVARCHAR(MAX),
    @CurrentUser NVARCHAR(50),
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [dbo].[UserRole] WHERE [UserRoleId] = @UserRoleId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy bản ghi [dbo].[UserRole]';
            RETURN;
        END
        IF NOT EXISTS (
            SELECT 1
            FROM sys.columns
            WHERE object_id = OBJECT_ID('dbo.UserRole')
              AND name = @ColName
              AND name NOT IN ('UserRoleId', 'CreateBy', 'CreatedBy', 'CreateDate', 'CreatedDate', 'ModifyBy', 'ModifyDate')
        )
        BEGIN
            SET @ResultCode = -3;
            SET @ResultMessage = N'Cột không tồn tại hoặc không được phép sửa đổi.';
            RETURN;
        END
        SET @ColValue = CASE WHEN @ColValue = N'' THEN NULL ELSE @ColValue END;
        DECLARE @SQL NVARCHAR(MAX) = N'
            UPDATE [dbo].[UserRole]
            SET ' + QUOTENAME(@ColName) + N' = @ColValue,
                [ModifyBy] = @CurrentUser,
                [ModifyDate] = GETDATE()
            WHERE [UserRoleId] = @UserRoleId
        ';
        EXEC sp_executesql
            @SQL,
            N'@UserRoleId UNIQUEIDENTIFIER, @ColValue NVARCHAR(MAX), @CurrentUser NVARCHAR(50)',
            @UserRoleId = @UserRoleId,
            @ColValue = @ColValue,
            @CurrentUser = @CurrentUser;
        SET @ResultCode = 1;
        SET @ResultMessage = N'Cập nhật cột ' + @ColName + N' thành công.';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg;
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SeedItemRoleDefault]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Minh Quân (Sync Hotel)
-- Create date: 2026-11-27
-- Description:	Khởi tạo vai trò mặc định vào [dbo].[Role]
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[SeedItemRoleDefault]
(
    @RoleName      NVARCHAR(255),
    @CurrentUser   NVARCHAR(50)  = N'system',
    @ResultCode    INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- =====================================
        -- 1. VALIDATION
        -- =====================================
        IF NULLIF(LTRIM(RTRIM(@RoleName)), N'') IS NULL
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Tên vai trò không được để trống.';
            SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
            RETURN;
        END

        -- =====================================
        -- 2. INSERT DATA IF NOT EXISTS
        -- =====================================
        IF NOT EXISTS (SELECT 1 FROM [dbo].[Role] WHERE [RoleName] = @RoleName)
        BEGIN
            DECLARE @NextRoleId INT = ISNULL((SELECT MAX([RoleId]) FROM [dbo].[Role]), 0) + 1;

            INSERT INTO [dbo].[Role]
            (
                [RoleId],
                [RoleName],
                [Status],
                [CreateBy],
                [CreateDate]
            )
            VALUES
            (
                @NextRoleId,
                LTRIM(RTRIM(@RoleName)),
                1,
                ISNULL(@CurrentUser, N'system'),
                GETDATE()
            );
        END

        SET @ResultCode = 1;
        SET @ResultMessage = N'Khởi tạo vai trò thành công.';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();

        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(
            N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg,
            200
        );

        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END CATCH
END

GO
/****** Object:  StoredProcedure [GS].[UpdateItemCanhBaoDoiSoat]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [GS].[UpdateItemCanhBaoDoiSoat]
(
    @CanhBaoId   UNIQUEIDENTIFIER,
    @TrangThai   INT           = NULL,
    @GhiChuXuLy  NVARCHAR(500) = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode  INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [GS].[CanhBaoDoiSoat] WHERE [CanhBaoId] = @CanhBaoId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy cảnh báo đối soát';
            RETURN;
        END

        UPDATE [GS].[CanhBaoDoiSoat]
        SET [TrangThai]    = COALESCE(@TrangThai, [TrangThai]),
            [GhiChuXuLy]   = COALESCE(@GhiChuXuLy, [GhiChuXuLy]),
            [NguoiXuLy]    = @CurrentUser,
            [ThoiGianXuLy] = GETDATE(),
            [ModifyBy]     = @CurrentUser,
            [ModifyDate]   = GETDATE()
        WHERE [CanhBaoId] = @CanhBaoId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Đã xử lý cảnh báo đối soát';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [TC].[UpdateItemCaThuNgan]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TC].[UpdateItemCaThuNgan]
(
    @CaThuNganId   UNIQUEIDENTIFIER,
    @TienMatThucTe DECIMAL(18,0) = NULL,
    @GhiChu        NVARCHAR(500) = NULL,
    @CurrentUser   NVARCHAR(50),
    @ResultCode    INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [TC].[CaThuNgan] WHERE [CaThuNganId] = @CaThuNganId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy ca thu ngân';
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM [TC].[CaThuNgan] WHERE [CaThuNganId] = @CaThuNganId AND [TrangThai] <> 1)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Ca thu ngân này đã được đóng trước đó.';
            RETURN;
        END

        DECLARE @TienDauCa DECIMAL(18,0);
        SELECT @TienDauCa = [TienDauCa] FROM [TC].[CaThuNgan] WHERE [CaThuNganId] = @CaThuNganId;

        DECLARE @PhatSinhTienMat DECIMAL(18,0) = ISNULL((
            SELECT SUM(CASE WHEN [LoaiGiaoDich] = 3 THEN -[SoTien] ELSE [SoTien] END)
            FROM [TC].[ThanhToan]
            WHERE [CaThuNganId] = @CaThuNganId AND [PhuongThuc] = 1
        ), 0);

        DECLARE @DuKien DECIMAL(18,0) = @TienDauCa + @PhatSinhTienMat;
        DECLARE @ThucTe DECIMAL(18,0) = ISNULL(@TienMatThucTe, @DuKien);

        UPDATE [TC].[CaThuNgan]
        SET [ThoiGianDong]  = GETDATE(),
            [TienMatDuKien] = @DuKien,
            [TienMatThucTe] = @ThucTe,
            [ChenhLech]     = @ThucTe - @DuKien,
            [TrangThai]     = 2,
            [GhiChu]        = COALESCE(@GhiChu, [GhiChu]),
            [ModifyBy]      = @CurrentUser,
            [ModifyDate]    = GETDATE()
        WHERE [CaThuNganId] = @CaThuNganId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Đóng ca thu ngân thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DP].[UpdateItemChiTietDatPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [DP].[UpdateItemChiTietDatPhong]
(
    @ChiTietDatPhongId UNIQUEIDENTIFIER,
    @HinhThucThue      INT           = NULL,
    @DonGiaDuKien      DECIMAL(18,0) = NULL,
    @TrangThai         INT           = NULL,
    @CurrentUser       NVARCHAR(50),
    @ResultCode        INT OUTPUT,
    @ResultMessage     NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [DP].[ChiTietDatPhong] WHERE [ChiTietDatPhongId] = @ChiTietDatPhongId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy chi tiết đặt phòng cần cập nhật';
            RETURN;
        END

        UPDATE [DP].[ChiTietDatPhong]
        SET [HinhThucThue] = COALESCE(@HinhThucThue, [HinhThucThue]),
            [DonGiaDuKien] = COALESCE(@DonGiaDuKien, [DonGiaDuKien]),
            [TrangThai]    = COALESCE(@TrangThai, [TrangThai]),
            [ModifyBy]     = @CurrentUser,
            [ModifyDate]   = GETDATE()
        WHERE [ChiTietDatPhongId] = @ChiTietDatPhongId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Cập nhật chi tiết đặt phòng thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [TC].[UpdateItemChiTietPhieuTinhTien]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Minh Quân (Sync Hotel)
-- Create date: 2026-11-27
-- Description:	Cập nhật dòng chi tiết Folio (giữ COALESCE & tính lại Thành tiền)
-- =============================================
CREATE OR ALTER PROCEDURE [TC].[UpdateItemChiTietPhieuTinhTien]
(
    @ChiTietPhieuTinhTienId UNIQUEIDENTIFIER,
    @DienGiai       NVARCHAR(200)  = NULL,
    @SoLuong        DECIMAL(10, 2) = NULL,
    @DonGia         DECIMAL(18, 0) = NULL,
    @LyDoDieuChinh  NVARCHAR(500)  = NULL,
    @CurrentUser    NVARCHAR(50)   = NULL,
    @ResultCode     INT OUTPUT,
    @ResultMessage  NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- =====================================
        -- 1. VALIDATION
        -- =====================================
        DECLARE @ExistingLoaiDong INT;
        DECLARE @ExistingQty DECIMAL(10, 2);
        DECLARE @ExistingPrice DECIMAL(18, 0);
        DECLARE @ExistingLyDo NVARCHAR(500);

        SELECT
            @ExistingLoaiDong = [LoaiDong],
            @ExistingQty      = [SoLuong],
            @ExistingPrice    = [DonGia],
            @ExistingLyDo     = [LyDoDieuChinh]
        FROM [TC].[ChiTietPhieuTinhTien]
        WHERE [ChiTietPhieuTinhTienId] = @ChiTietPhieuTinhTienId;

        IF @ExistingLoaiDong IS NULL
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy dòng chi tiết phiếu tính tiền cần cập nhật.';
            SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
            RETURN;
        END

        DECLARE @NewQty DECIMAL(10, 2) = COALESCE(@SoLuong, @ExistingQty);
        IF @NewQty <= 0
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Số lượng phải lớn hơn 0.';
            SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
            RETURN;
        END

        DECLARE @NewPrice DECIMAL(18, 0) = COALESCE(@DonGia, @ExistingPrice);
        DECLARE @NewLyDo NVARCHAR(500) = NULLIF(LTRIM(RTRIM(COALESCE(@LyDoDieuChinh, @ExistingLyDo))), N'');

        IF @ExistingLoaiDong IN (5, 6) AND @NewLyDo IS NULL
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Giảm giá hoặc điều chỉnh doanh thu bắt buộc phải nhập lý do.';
            SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
            RETURN;
        END

        -- =====================================
        -- 2. UPDATE DATA
        -- =====================================
        UPDATE [TC].[ChiTietPhieuTinhTien]
        SET [DienGiai]      = COALESCE(NULLIF(LTRIM(RTRIM(@DienGiai)), N''), [DienGiai]),
            [SoLuong]       = @NewQty,
            [DonGia]        = @NewPrice,
            [ThanhTien]     = ROUND(@NewQty * @NewPrice, 0),
            [LyDoDieuChinh] = @NewLyDo
        WHERE [ChiTietPhieuTinhTienId] = @ChiTietPhieuTinhTienId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Cập nhật chi tiết phiếu tính tiền thành công.';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();

        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(
            N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg,
            200
        );

        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DP].[UpdateItemDatPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [DP].[UpdateItemDatPhong]
(
    @DatPhongId          UNIQUEIDENTIFIER,
    @NgayNhanDuKien      DATETIME      = NULL,
    @NgayTraDuKien       DATETIME      = NULL,
    @GioHenMoi           DATETIME      = NULL,
    @TongTienCoc         DECIMAL(18,0) = NULL,
    @SoPhongDuKien       INT           = NULL,
    @SoNguoiDuKien       INT           = NULL,
    @SoPhongThucTe       INT           = NULL,
    @SoKhachThucTe       INT           = NULL,
    @HinhThucThueDuKien  INT           = NULL,
    @LaDatUocChung       BIT           = NULL,
    @UocChungDaChot      BIT           = NULL,
    @TrangThai           INT           = NULL,
    @LyDoHuy        NVARCHAR(500) = NULL,
    @GhiChu         NVARCHAR(500) = NULL,
    @CurrentUser    NVARCHAR(50),
    @ResultCode     INT OUTPUT,
    @ResultMessage  NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [DP].[DatPhong] WHERE [DatPhongId] = @DatPhongId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy phiếu đặt phòng cần cập nhật';
            RETURN;
        END

        UPDATE [DP].[DatPhong]
        SET [NgayNhanDuKien]     = COALESCE(@NgayNhanDuKien, [NgayNhanDuKien]),
            [NgayTraDuKien]      = COALESCE(@NgayTraDuKien, [NgayTraDuKien]),
            [GioHenMoi]          = COALESCE(@GioHenMoi, [GioHenMoi]),
            [TongTienCoc]        = COALESCE(@TongTienCoc, [TongTienCoc]),
            [SoPhongDuKien]      = COALESCE(@SoPhongDuKien, [SoPhongDuKien]),
            [SoNguoiDuKien]      = COALESCE(@SoNguoiDuKien, [SoNguoiDuKien]),
            [SoPhongThucTe]      = COALESCE(@SoPhongThucTe, [SoPhongThucTe]),
            [SoKhachThucTe]      = COALESCE(@SoKhachThucTe, [SoKhachThucTe]),
            [HinhThucThueDuKien] = COALESCE(@HinhThucThueDuKien, [HinhThucThueDuKien]),
            [LaDatUocChung]      = COALESCE(@LaDatUocChung, [LaDatUocChung]),
            [UocChungDaChot]     = COALESCE(@UocChungDaChot, [UocChungDaChot]),
            [TrangThai]          = COALESCE(@TrangThai, [TrangThai]),
            [LyDoHuy]        = COALESCE(@LyDoHuy, [LyDoHuy]),
            [GhiChu]         = COALESCE(@GhiChu, [GhiChu]),
            [ModifyBy]       = @CurrentUser,
            [ModifyDate]     = GETDATE()
        WHERE [DatPhongId] = @DatPhongId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Cập nhật đặt phòng thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DM].[UpdateItemDichVu]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [DM].[UpdateItemDichVu]
(
    @DichVuId   UNIQUEIDENTIFIER,
    @TenDichVu  NVARCHAR(100) = NULL,
    @DonViTinh  NVARCHAR(30)  = NULL,
    @DonGia     DECIMAL(18,0) = NULL,
    @NhomDichVu INT           = NULL,
    @TrangThai  INT           = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode  INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [DM].[DichVu] WHERE [DichVuId] = @DichVuId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy dịch vụ cần cập nhật';
            RETURN;
        END

        IF @TenDichVu IS NOT NULL AND EXISTS (SELECT 1 FROM [DM].[DichVu] WHERE [TenDichVu] = @TenDichVu AND [DichVuId] <> @DichVuId)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Tên dịch vụ đã tồn tại.';
            RETURN;
        END

        UPDATE [DM].[DichVu]
        SET [TenDichVu]  = COALESCE(@TenDichVu, [TenDichVu]),
            [DonViTinh]  = COALESCE(@DonViTinh, [DonViTinh]),
            [DonGia]     = COALESCE(@DonGia, [DonGia]),
            [NhomDichVu] = COALESCE(@NhomDichVu, [NhomDichVu]),
            [TrangThai]  = COALESCE(@TrangThai, [TrangThai]),
            [ModifyBy]   = @CurrentUser,
            [ModifyDate] = GETDATE()
        WHERE [DichVuId] = @DichVuId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Cập nhật dịch vụ thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [TC].[UpdateItemPhieuTinhTien]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TC].[UpdateItemPhieuTinhTien]
(
    @PhieuTinhTienId     UNIQUEIDENTIFIER,
    @TrangThai   INT           = NULL,
    @GhiChu      NVARCHAR(500) = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode  INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [TC].[PhieuTinhTien] WHERE [PhieuTinhTienId] = @PhieuTinhTienId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy phiếu tính tiền cần cập nhật';
            RETURN;
        END

        UPDATE [TC].[PhieuTinhTien]
        SET [TrangThai]  = COALESCE(@TrangThai, [TrangThai]),
            [GhiChu]     = COALESCE(@GhiChu, [GhiChu]),
            [ModifyBy]   = @CurrentUser,
            [ModifyDate] = GETDATE()
        WHERE [PhieuTinhTienId] = @PhieuTinhTienId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Cập nhật phiếu tính tiền thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DP].[UpdateItemKhachHang]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [DP].[UpdateItemKhachHang]
(
    @KhachHangId  UNIQUEIDENTIFIER,
    @HoTen        NVARCHAR(120)  = NULL,
    @SoDienThoai  NVARCHAR(20)   = NULL,
    @SoGiayTo     NVARCHAR(30)   = NULL,
    @GioiTinh     INT            = NULL,
    @QuocTich     NVARCHAR(60)   = NULL,
    @DiaChi       NVARCHAR(MAX)  = NULL,
    @CccdMatTruoc VARBINARY(MAX) = NULL,
    @CccdMatSau   VARBINARY(MAX) = NULL,
    @GhiChu       NVARCHAR(500)  = NULL,
    @TrangThai    INT            = NULL,
    @CurrentUser  NVARCHAR(50),
    @ResultCode   INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [DP].[KhachHang] WHERE [KhachHangId] = @KhachHangId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy khách hàng cần cập nhật';
            RETURN;
        END

        IF @SoGiayTo IS NOT NULL AND LTRIM(RTRIM(@SoGiayTo)) <> N''
           AND EXISTS (SELECT 1 FROM [DP].[KhachHang] WHERE [SoGiayTo] = @SoGiayTo AND [KhachHangId] <> @KhachHangId)
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Số CCCD/giấy tờ đã thuộc về khách hàng khác.';
            RETURN;
        END

        UPDATE [DP].[KhachHang]
        SET [HoTen]        = COALESCE(@HoTen, [HoTen]),
            [SoDienThoai]  = COALESCE(@SoDienThoai, [SoDienThoai]),
            [SoGiayTo]     = COALESCE(@SoGiayTo, [SoGiayTo]),
            [GioiTinh]     = COALESCE(@GioiTinh, [GioiTinh]),
            [QuocTich]     = COALESCE(@QuocTich, [QuocTich]),
            [DiaChi]       = COALESCE(@DiaChi, [DiaChi]),
            [CccdMatTruoc] = COALESCE(@CccdMatTruoc, [CccdMatTruoc]),
            [CccdMatSau]   = COALESCE(@CccdMatSau, [CccdMatSau]),
            [GhiChu]       = COALESCE(@GhiChu, [GhiChu]),
            [TrangThai]    = COALESCE(@TrangThai, [TrangThai]),
            [ModifyBy]     = @CurrentUser,
            [ModifyDate]   = GETDATE()
        WHERE [KhachHangId] = @KhachHangId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Cập nhật khách hàng thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DM].[UpdateItemLoaiPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO

CREATE OR ALTER PROCEDURE [DM].[UpdateItemLoaiPhong]
(
    @LoaiPhongId UNIQUEIDENTIFIER,
    @TenLoaiPhong NVARCHAR(100) = NULL,
    @GiaGio DECIMAL(18, 0) = NULL,
    @GiaQuaDem DECIMAL(18, 0) = NULL,
    @GiaNgay DECIMAL(18, 0) = NULL,
    @GiaPhuThuQuaGio DECIMAL(18, 0) = NULL,
    @Gia1Phan3QuaDem DECIMAL(18, 0) = NULL,
    @Gia1Phan2QuaDem DECIMAL(18, 0) = NULL,
    @SoKhachToiDa INT = NULL,
    @MoTa NVARCHAR(500) = NULL,
    @TrangThai INT = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [DM].[LoaiPhong] WHERE [LoaiPhongId] = @LoaiPhongId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy bản ghi cần cập nhật';
            RETURN;
        END

        IF @TenLoaiPhong IS NOT NULL AND EXISTS (
            SELECT 1 FROM [DM].[LoaiPhong]
            WHERE [TenLoaiPhong] = @TenLoaiPhong AND [LoaiPhongId] <> @LoaiPhongId
        )
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Tên loại phòng đã tồn tại.';
            RETURN;
        END

        UPDATE [DM].[LoaiPhong]
        SET TenLoaiPhong = COALESCE(@TenLoaiPhong, TenLoaiPhong),
            GiaGio = COALESCE(@GiaGio, GiaGio),
            GiaQuaDem = COALESCE(@GiaQuaDem, GiaQuaDem),
            GiaNgay = COALESCE(@GiaNgay, GiaNgay),
            GiaPhuThuQuaGio = COALESCE(@GiaPhuThuQuaGio, GiaPhuThuQuaGio),
            Gia1Phan3QuaDem = COALESCE(@Gia1Phan3QuaDem, Gia1Phan3QuaDem),
            Gia1Phan2QuaDem = COALESCE(@Gia1Phan2QuaDem, Gia1Phan2QuaDem),
            SoKhachToiDa = COALESCE(@SoKhachToiDa, SoKhachToiDa),
            MoTa = COALESCE(@MoTa, MoTa),
            TrangThai = COALESCE(@TrangThai, TrangThai),
            ModifyBy = @CurrentUser,
            ModifyDate = GETDATE()
        WHERE LoaiPhongId = @LoaiPhongId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Cập nhật loại phòng thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [LT].[UpdateItemLuuTru]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [LT].[UpdateItemLuuTru]
(
    @LuuTruId     UNIQUEIDENTIFIER,
    @PhongId      UNIQUEIDENTIFIER = NULL,
    @HinhThucThue INT              = NULL,
    @DonGiaApDung DECIMAL(18,0)    = NULL,
    @GioTraDuKien DATETIME         = NULL,
    @GioTraThucTe DATETIME         = NULL,
    @SoNguoiO     INT              = NULL,
    @CoXuatHoaDon BIT              = NULL,
    @TrangThai    INT              = NULL,
    @GhiChu       NVARCHAR(500)    = NULL,
    @CurrentUser  NVARCHAR(50),
    @ResultCode   INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [LT].[LuuTru] WHERE [LuuTruId] = @LuuTruId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy hồ sơ lưu trú cần cập nhật';
            RETURN;
        END

        UPDATE [LT].[LuuTru]
        SET [PhongId]      = COALESCE(@PhongId, [PhongId]),
            [HinhThucThue] = COALESCE(@HinhThucThue, [HinhThucThue]),
            [DonGiaApDung] = COALESCE(@DonGiaApDung, [DonGiaApDung]),
            [GioTraDuKien] = COALESCE(@GioTraDuKien, [GioTraDuKien]),
            [GioTraThucTe] = COALESCE(@GioTraThucTe, [GioTraThucTe]),
            [SoNguoiO]     = COALESCE(@SoNguoiO, [SoNguoiO]),
            [CoXuatHoaDon] = COALESCE(@CoXuatHoaDon, [CoXuatHoaDon]),
            [TrangThai]    = COALESCE(@TrangThai, [TrangThai]),
            [GhiChu]       = COALESCE(@GhiChu, [GhiChu]),
            [ModifyBy]     = @CurrentUser,
            [ModifyDate]   = GETDATE()
        WHERE [LuuTruId] = @LuuTruId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Cập nhật lưu trú thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'') + N' dòng ' + CAST(@ErrLine AS NVARCHAR) + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [DM].[UpdateItemPhong]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO

CREATE OR ALTER PROCEDURE [DM].[UpdateItemPhong]
(
    @PhongId UNIQUEIDENTIFIER,
    @SoPhong NVARCHAR(20) = NULL,
    @Tang INT = NULL,
    @LoaiPhongId UNIQUEIDENTIFIER = NULL,
    @TrangThaiPhong INT = NULL,
    @GhiChu NVARCHAR(500) = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DECLARE @TargetSoPhong NVARCHAR(20);
        DECLARE @TargetTang INT;

        SELECT @TargetSoPhong = COALESCE(@SoPhong, [SoPhong]),
               @TargetTang = COALESCE(@Tang, [Tang])
        FROM [DM].[Phong]
        WHERE [PhongId] = @PhongId;

        IF @TargetSoPhong IS NULL AND NOT EXISTS (SELECT 1 FROM [DM].[Phong] WHERE [PhongId] = @PhongId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy bản ghi cần cập nhật';
            RETURN;
        END

        IF EXISTS (
            SELECT 1 FROM [DM].[Phong]
            WHERE [SoPhong] = @TargetSoPhong
              AND ISNULL([Tang], -1) = ISNULL(@TargetTang, -1)
              AND [PhongId] <> @PhongId
        )
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = N'Số phòng tại tầng này đã tồn tại.';
            RETURN;
        END

        UPDATE [DM].[Phong]
        SET SoPhong = COALESCE(@SoPhong, SoPhong),
            Tang = COALESCE(@Tang, Tang),
            LoaiPhongId = COALESCE(@LoaiPhongId, LoaiPhongId),
            TrangThaiPhong = COALESCE(@TrangThaiPhong, TrangThaiPhong),
            GhiChu = COALESCE(@GhiChu, GhiChu),
            ModifyBy = @CurrentUser,
            ModifyDate = GETDATE()
        WHERE PhongId = @PhongId;

        SET @ResultCode = 1;
        SET @ResultMessage = N'Cập nhật phòng thành công';
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = LEFT(N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg, 200);
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage, NULL AS NewId;
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[UpdateItemUserAccount]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Minh Quân (Sync Hotel)
-- Create date: 2026-11-25
-- Description:	Cập nhật thông tin bản ghi [dbo].[UserAccount]
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[UpdateItemUserAccount]
(
    @UserName NVARCHAR(50),
    @PasswordHash NVARCHAR(500) = NULL,
    @Status INT = NULL,
    @LastLogin DATETIME = NULL,
    @AccessFailedCount INT = NULL,
    @LockoutEnd DATETIME = NULL,
    @LastFailedLoginAt DATETIME = NULL,
    @PasswordChangedAt DATETIME = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [dbo].[UserAccount] WHERE [UserName] = @UserName)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy bản ghi [dbo].[UserAccount] cần cập nhật';
            RETURN;
        END
        UPDATE [dbo].[UserAccount]
        SET
            [PasswordHash] = COALESCE(@PasswordHash, [PasswordHash]),
            [Status] = COALESCE(@Status, [Status]),
            [LastLogin] = COALESCE(@LastLogin, [LastLogin]),
            [AccessFailedCount] = COALESCE(@AccessFailedCount, [AccessFailedCount]),
            [LockoutEnd] = COALESCE(@LockoutEnd, [LockoutEnd]),
            [LastFailedLoginAt] = COALESCE(@LastFailedLoginAt, [LastFailedLoginAt]),
            [PasswordChangedAt] = COALESCE(@PasswordChangedAt, [PasswordChangedAt]),
            [SecurityStamp] = CASE
                                  WHEN @Status = 2 OR @PasswordHash IS NOT NULL THEN NEWID()
                                  ELSE [SecurityStamp]
                              END,
            [ModifyBy] = @CurrentUser,
            [ModifyDate] = GETDATE()
        WHERE [UserName] = @UserName;
        SET @ResultCode = 1;
        SET @ResultMessage = N'Cập nhật thành công';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg;
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[UpdateItemUserRole]    Script Date: 11/27/2026 11:17:15 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Minh Quân (Sync Hotel)
-- Create date: 2026-11-25
-- Description:	Cập nhật thông tin bản ghi [dbo].[UserRole]
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[UpdateItemUserRole]
(
    @UserRoleId UNIQUEIDENTIFIER,
    @UserName NVARCHAR(50) = NULL,
    @RoleId INT = NULL,
    @CurrentUser NVARCHAR(50),
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(200) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [dbo].[UserRole] WHERE [UserRoleId] = @UserRoleId)
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = N'Không tìm thấy bản ghi [dbo].[UserRole] cần cập nhật';
            RETURN;
        END
        UPDATE [dbo].[UserRole]
        SET
            [UserName] = COALESCE(@UserName, [UserName]),
            [RoleId] = COALESCE(@RoleId, [RoleId]),
            [ModifyBy] = @CurrentUser,
            [ModifyDate] = GETDATE()
        WHERE [UserRoleId] = @UserRoleId;
        SET @ResultCode = 1;
        SET @ResultMessage = N'Cập nhật thành công';
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT = ERROR_LINE();
        DECLARE @ErrProc NVARCHAR(200) = ERROR_PROCEDURE();
        SET @ResultCode = -99;
        SET @ResultMessage = N'Thất bại | ' + ISNULL(@ErrProc, N'')
            + N' dòng ' + CAST(@ErrLine AS NVARCHAR)
            + N': ' + @ErrMsg;
        SELECT @ResultCode AS ResultCode, @ResultMessage AS ResultMessage;
    END CATCH
END
GO
USE [master]
GO
ALTER DATABASE [Hotel] SET  READ_WRITE 
GO
