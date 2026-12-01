using System.Globalization;
using Hotel.Common;
using Hotel.Models.Entities;
using Hotel.Models.Printing;
using Hotel.Models.ViewModels.HoaDonTaiChinhs;
using Hotel.Models.ViewModels.PhieuTinhTiens;
using Hotel.Options;
using Microsoft.Extensions.Options;

namespace Hotel.Services.Printing;

/// <summary>
/// Chuyển dữ liệu nghiệp vụ thành tập biến cho biểu mẫu in.
/// Đây là nơi duy nhất ánh xạ entity → token, nhờ vậy mọi mẫu JSON dùng chung một "từ điển" biến.
/// </summary>
public sealed class PrintDataFactory
{
    private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");
    private readonly HotelOptions _hotel;

    public PrintDataFactory(IOptions<HotelOptions> hotel)
    {
        _hotel = hotel.Value;
    }

    public PrintData CreateSample(PrintDocumentKind kind) => kind switch
    {
        PrintDocumentKind.BienLai => CreateReceipt(BuildSampleInvoice(), "Lễ tân mẫu"),
        PrintDocumentKind.PhieuTamTinh => CreateProforma(BuildSampleProforma(), "Lễ tân mẫu"),
        PrintDocumentKind.PhieuThu => CreateVoucher(
            PrintDocumentKind.PhieuThu,
            code: "PT261130001",
            date: DateTime.Now,
            amount: 1_500_000m,
            reason: "Thu tiền phòng Deluxe — P.208",
            method: "Tiền mặt",
            party: "Trần Thị Bích Ngọc",
            staff: "Lễ tân mẫu",
            note: "Đã kiểm đếm tiền mặt trước khi ký."),
        PrintDocumentKind.PhieuChi => CreateVoucher(
            PrintDocumentKind.PhieuChi,
            code: "PC261130001",
            date: DateTime.Now,
            amount: 500_000m,
            reason: "Hoàn tiền đặt cọc — P.305",
            method: "Chuyển khoản",
            party: "Nguyễn Văn An",
            staff: "Lễ tân mẫu",
            note: "Khách huỷ đặt phòng trước 24 giờ."),
        _ => CreateReportSample("Quản trị viên mẫu")
    };

    /// <summary>Tập biến cho biên lai thanh toán (dùng cho in thật và xem trước).</summary>
    public PrintData CreateReceipt(HoaDonTaiChinhDetailViewModel model, string? currentUser = null)
    {
        ArgumentNullException.ThrowIfNull(model);

        var hd = model.HoaDon;
        var phieu = model.PhieuTinhTien;
        var luuTru = model.LuuTru;
        var ngay = hd.NgayLap ?? DateTime.Now;

        var data = CreateShell(data =>
        {
            data.Kind = PrintDocumentKind.BienLai;
            data.Set("document.title", "BIÊN LAI THANH TOÁN");
            data.Set("document.code", hd.SoHoaDon ?? "CHỜ CẤP");
            data.Set("document.date", ngay.ToString("dd/MM/yyyy", ViCulture));
            data.Set("document.time", ngay.ToString("HH:mm", ViCulture));
            data.Set("document.paymentMethod", hd.HinhThucThanhToanText ?? "TM/CK");
            data.Set("document.total", Money(hd.TongThanhToan));
            data.Set("document.totalNumber", MoneyNumber(hd.TongThanhToan));
            data.Set("document.totalWords", model.TongTienBangChu);
            data.Set("document.note", hd.GhiChu);
            data.Set("document.cancelled", hd.TrangThai == (int)TrangThaiHoaDonTaiChinhEnum.DaHuy ? "1" : string.Empty);
            data.Set("document.cancelReason", hd.LyDoHuy);
            data.Set("document.vatRate", hd.ThueSuatVat is > 0 ? $"{hd.ThueSuatVat:0.##}%" : string.Empty);
            data.Set("document.vatAmount", hd.TienThueVat > 0 ? Money(hd.TienThueVat) : string.Empty);
            data.Set("print.user", string.IsNullOrWhiteSpace(currentUser) ? "Hệ thống" : currentUser);

            data.Set("guest.name", phieu.TenKhachHang ?? hd.TenKhachHang);
            data.Set("guest.phone", luuTru.SoDienThoai);

            data.Set("company.name", hd.TenDonVi);
            data.Set("company.taxId", hd.MaSoThue);
            data.Set("company.address", hd.DiaChi);
            data.Set("company.email", hd.EmailNhan);

            var room = RoomDisplayHelper.FormatRoom(luuTru.SoPhong ?? phieu.SoPhong, luuTru.Tang ?? phieu.Tang);
            data.Set("stay.room", room);
            data.Set("stay.roomType", luuTru.TenLoaiPhong);
            data.Set("stay.roomLine", string.IsNullOrWhiteSpace(luuTru.TenLoaiPhong)
                ? room
                : $"{room} · {luuTru.TenLoaiPhong}");

            var times = new List<string>();
            if (luuTru.GioNhanPhong.HasValue)
            {
                times.Add($"Vào {luuTru.GioNhanPhong.Value:HH:mm dd/MM}");
            }

            if (luuTru.GioTraThucTe.HasValue)
            {
                times.Add($"Ra {luuTru.GioTraThucTe.Value:HH:mm dd/MM}");
            }

            data.Set("stay.times", string.Join(" · ", times));
            data.Set("stay.checkIn", luuTru.GioNhanPhong?.ToString("HH:mm dd/MM/yyyy", ViCulture));
            data.Set("stay.checkOut", (luuTru.GioTraThucTe ?? luuTru.GioTraDuKien)?.ToString("HH:mm dd/MM/yyyy", ViCulture));
            data.Set("stay.rentType", EnumExtensions.GetHinhThucThueDescription(luuTru.HinhThucThue));
        });

        data.Items = BuildItems(model.ChiTiet, model.LuuTru.HinhThucThue);
        return data;
    }

    /// <summary>Tập biến cho phiếu tính tiền / tạm tính.</summary>
    public PrintData CreateProforma(PhieuTinhTienDetailViewModel model, string? currentUser = null)
    {
        ArgumentNullException.ThrowIfNull(model);

        var phieu = model.PhieuTinhTien;
        var luuTru = model.LuuTru;
        var ngay = phieu.NgayNghiepVu ?? DateTime.Now;

        var data = CreateShell(data =>
        {
            data.Kind = PrintDocumentKind.PhieuTamTinh;
            data.Set("document.title", "PHIẾU TÍNH TIỀN");
            data.Set("document.code", BuildProformaCode(phieu.PhieuTinhTienId));
            data.Set("document.date", ngay.ToString("dd/MM/yyyy", ViCulture));
            data.Set("document.time", ngay.ToString("HH:mm", ViCulture));
            data.Set("document.paymentMethod", string.Empty);
            data.Set("document.total", Money(phieu.TongChiPhi));
            data.Set("document.totalNumber", MoneyNumber(phieu.TongChiPhi));
            data.Set("document.totalWords", VietnameseNumberHelper.DocTienBangChu(phieu.TongChiPhi));
            data.Set("document.paid", Money(phieu.TongDaThu));
            data.Set("document.debt", Money(phieu.ConNo));
            data.Set("document.note", phieu.GhiChu);
            data.Set("document.cancelled", string.Empty);
            data.Set("print.user", string.IsNullOrWhiteSpace(currentUser) ? "Hệ thống" : currentUser);

            data.Set("guest.name", phieu.TenKhachHang ?? luuTru.TenKhachHang);
            data.Set("guest.phone", luuTru.SoDienThoai);
            data.Set("company.name", string.Empty);
            data.Set("company.taxId", string.Empty);
            data.Set("company.address", string.Empty);

            var room = RoomDisplayHelper.FormatRoom(luuTru.SoPhong ?? phieu.SoPhong, luuTru.Tang ?? phieu.Tang);
            data.Set("stay.room", room);
            data.Set("stay.roomType", luuTru.TenLoaiPhong);
            data.Set("stay.roomLine", string.IsNullOrWhiteSpace(luuTru.TenLoaiPhong)
                ? room
                : $"{room} · {luuTru.TenLoaiPhong}");
            data.Set("stay.checkIn", luuTru.GioNhanPhong?.ToString("HH:mm dd/MM/yyyy", ViCulture));
            data.Set("stay.checkOut", (luuTru.GioTraThucTe ?? luuTru.GioTraDuKien)?.ToString("HH:mm dd/MM/yyyy", ViCulture));
            data.Set("stay.times", BuildStayTimes(luuTru));
            data.Set("stay.rentType", EnumExtensions.GetHinhThucThueDescription(luuTru.HinhThucThue));
        });

        data.Items = BuildItems(model.ChiTiet, model.LuuTru.HinhThucThue);
        return data;
    }

    /// <summary>Tập biến cho phiếu thu / phiếu chi.</summary>
    public PrintData CreateVoucher(
        PrintDocumentKind kind,
        string code,
        DateTime date,
        decimal amount,
        string? reason,
        string? method,
        string? party,
        string? staff,
        string? note = null)
    {
        if (kind is not (PrintDocumentKind.PhieuThu or PrintDocumentKind.PhieuChi))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), "Chỉ hỗ trợ phiếu thu hoặc phiếu chi.");
        }

        var isReceipt = kind == PrintDocumentKind.PhieuThu;
        return CreateShell(data =>
        {
            data.Kind = kind;
            data.Set("document.title", isReceipt ? "PHIẾU THU TIỀN" : "PHIẾU CHI TIỀN");
            data.Set("document.code", code);
            data.Set("document.date", date.ToString("dd/MM/yyyy", ViCulture));
            data.Set("document.time", date.ToString("HH:mm", ViCulture));
            data.Set("document.paymentMethod", method ?? "Tiền mặt");
            data.Set("document.note", note);
            data.Set("document.total", Money(amount));
            data.Set("document.totalNumber", MoneyNumber(amount));
            data.Set("document.totalWords", VietnameseNumberHelper.DocTienBangChu(amount));
            data.Set("voucher.amount", Money(amount));
            data.Set("voucher.amountNumber", MoneyNumber(amount));
            data.Set("voucher.amountWords", VietnameseNumberHelper.DocTienBangChu(amount));
            data.Set("voucher.reason", reason);
            data.Set("voucher.method", method ?? "Tiền mặt");
            data.Set("voucher.party", party);
            data.Set("voucher.partyLabel", isReceipt ? "Người nộp tiền" : "Người nhận tiền");
            data.Set("voucher.staff", staff);
            data.Set("voucher.staffLabel", isReceipt ? "Người thu tiền" : "Người lập phiếu");
            data.Set("print.user", string.IsNullOrWhiteSpace(staff) ? "Hệ thống" : staff);
        });
    }

    /// <summary>Tập biến cho báo cáo A4. Bảng chi tiết do nơi gọi truyền vào.</summary>
    public PrintData CreateReport(
        DateTime from,
        DateTime to,
        string? currentUser,
        PrintDataTable table,
        IReadOnlyDictionary<string, string?>? extra = null)
    {
        var data = CreateShell(data =>
        {
            data.Kind = PrintDocumentKind.BaoCaoA4;
            data.Set("document.title", "BÁO CÁO QUẢN TRỊ");
            data.Set("document.code", $"BC-{from:yyyyMMdd}-{to:yyyyMMdd}");
            data.Set("document.date", DateTime.Now.ToString("dd/MM/yyyy", ViCulture));
            data.Set("document.time", DateTime.Now.ToString("HH:mm", ViCulture));
            data.Set("report.from", from.ToString("dd/MM/yyyy", ViCulture));
            data.Set("report.to", to.ToString("dd/MM/yyyy", ViCulture));
            data.Set("report.period", $"{from:dd/MM/yyyy} – {to:dd/MM/yyyy}");
            data.Set("print.user", string.IsNullOrWhiteSpace(currentUser) ? "Hệ thống" : currentUser);

            if (extra is not null)
            {
                foreach (var (key, value) in extra)
                {
                    data.Set(key, value);
                }
            }
        });

        data.Table = table;
        return data;
    }

    /// <summary>Danh sách biến mẫu để hiển thị hướng dẫn trên trang quản lý.</summary>
    public IReadOnlyList<KeyValuePair<string, string>> DescribeSample(PrintDocumentKind kind)
        => CreateSample(kind).Snapshot();

    private PrintData CreateShell(Action<PrintData> configure)
    {
        var data = new PrintData();
        data.Set("hotel.name", _hotel.Name);
        data.Set("hotel.address", _hotel.Address);
        data.Set("hotel.phone", _hotel.Phone);
        data.Set("hotel.website", _hotel.Website);
        data.Set("hotel.taxId", _hotel.TaxId);

        data.Set("print.date", DateTime.Now.ToString("dd/MM/yyyy", ViCulture));
        data.Set("print.time", DateTime.Now.ToString("HH:mm", ViCulture));
        data.Set("print.dateTime", DateTime.Now.ToString("HH:mm dd/MM/yyyy", ViCulture));
        data.Set("print.user", "Hệ thống");

        configure(data);
        return data;
    }

    private static IReadOnlyList<PrintDataItem> BuildItems(
        IReadOnlyList<ChiTietPhieuTinhTien> details,
        int? hinhThucThue)
    {
        var items = new List<PrintDataItem>(details.Count);
        foreach (var ct in details)
        {
            var unit = ct.LoaiDong == (int)LoaiDongPhieuTinhTienEnum.TienPhong
                ? RoomChargeService.ResolveUnitText(hinhThucThue)
                : (string.IsNullOrWhiteSpace(ct.DonViTinh) ? "lượt" : ct.DonViTinh);

            var quantity = (ct.SoLuong ?? 1m).ToString("0.##", ViCulture);
            var amount = ct.ThanhTien ?? ((ct.SoLuong ?? 1m) * (ct.DonGia ?? 0m));

            items.Add(new PrintDataItem(
                string.IsNullOrWhiteSpace(ct.DienGiai) ? "---" : ct.DienGiai,
                $"{quantity} {unit}".Trim(),
                Money(amount)));
        }

        return items;
    }

    private static string BuildStayTimes(LuuTru luuTru)
    {
        var times = new List<string>();
        if (luuTru.GioNhanPhong.HasValue)
        {
            times.Add($"Vào {luuTru.GioNhanPhong.Value:HH:mm dd/MM}");
        }

        if (luuTru.GioTraThucTe.HasValue)
        {
            times.Add($"Ra {luuTru.GioTraThucTe.Value:HH:mm dd/MM}");
        }

        return string.Join(" · ", times);
    }

    private static string BuildProformaCode(Guid? id)
    {
        if (id is null || id == Guid.Empty)
        {
            return $"PT{DateTime.Now:yyMMddHHmm}";
        }

        return $"PT{id.Value.ToString("N")[..8].ToUpperInvariant()}";
    }

    private static string Money(decimal value) => $"{value.ToString("#,##0", ViCulture)} đ";

    private static string MoneyNumber(decimal value) => value.ToString("#,##0", ViCulture);

    private PrintData CreateReportSample(string user)
    {
        var to = DateTime.Today;
        var from = to.AddDays(-6);
        return CreateReport(
            from,
            to,
            user,
            new PrintDataTable(
                ["Chỉ tiêu", "Số lượng", "Giá trị"],
                [
                    ["Doanh thu lưu trú", "42 lượt", "52.500.000 đ"],
                    ["Doanh thu dịch vụ", "128 lượt", "8.240.000 đ"],
                    ["Thực thu tiền mặt", "—", "35.100.000 đ"],
                    ["Thực thu chuyển khoản", "—", "25.640.000 đ"],
                    ["Công nợ còn lại", "3 phiếu", "1.200.000 đ"]
                ]),
            new Dictionary<string, string?>
            {
                ["report.totalRevenue"] = "60.740.000 đ",
                ["report.totalCollected"] = "60.740.000 đ",
                ["report.totalStays"] = "42",
                ["report.openWarnings"] = "2",
                ["report.noInvoiceCount"] = "1"
            });
    }

    private static HoaDonTaiChinhDetailViewModel BuildSampleInvoice()
    {
        var now = DateTime.Now;
        var luuTru = new LuuTru
        {
            SoPhong = "101",
            Tang = 1,
            TenLoaiPhong = "Phòng Standard",
            TenKhachHang = "Nguyễn Văn A",
            SoDienThoai = "0901 234 567",
            HinhThucThue = (int)HinhThucThueEnum.TheoNgay,
            GioNhanPhong = now.AddDays(-2).Date.AddHours(14),
            GioTraThucTe = now
        };

        var phieu = new PhieuTinhTien
        {
            SoPhong = "101",
            Tang = 1,
            TenKhachHang = "Nguyễn Văn A",
            TongChiPhi = 1_080_000m,
            TongDaThu = 1_080_000m
        };

        return new HoaDonTaiChinhDetailViewModel
        {
            LuuTru = luuTru,
            PhieuTinhTien = phieu,
            HoaDon = new HoaDonTaiChinh
            {
                SoHoaDon = "BL261130001",
                NgayLap = now,
                TenKhachHang = "Nguyễn Văn A",
                HinhThucThanhToanText = "TM/CK",
                TenDonVi = "Công ty TNHH ABC",
                MaSoThue = "0312345678",
                DiaChi = "12 Nguyễn Huệ, Phường Bến Nghé, TP. Hồ Chí Minh",
                EmailNhan = "ketoan@abc.vn",
                TongThanhToan = 1_080_000m,
                TrangThai = (int)TrangThaiHoaDonTaiChinhEnum.HieuLuc
            },
            ChiTiet =
            [
                new ChiTietPhieuTinhTien
                {
                    LoaiDong = (int)LoaiDongPhieuTinhTienEnum.TienPhong,
                    DienGiai = "Tiền phòng Standard",
                    SoLuong = 2m,
                    DonGia = 500_000m,
                    ThanhTien = 1_000_000m
                },
                new ChiTietPhieuTinhTien
                {
                    LoaiDong = (int)LoaiDongPhieuTinhTienEnum.DichVu,
                    DienGiai = "Nước suối Lavie",
                    DonViTinh = "chai",
                    SoLuong = 2m,
                    DonGia = 10_000m,
                    ThanhTien = 20_000m
                },
                new ChiTietPhieuTinhTien
                {
                    LoaiDong = (int)LoaiDongPhieuTinhTienEnum.DichVu,
                    DienGiai = "Giặt ủi",
                    DonViTinh = "kg",
                    SoLuong = 3m,
                    DonGia = 20_000m,
                    ThanhTien = 60_000m
                }
            ],
            TongTienBangChu = "Một triệu không trăm tám mươi nghìn đồng",
            ThanhToans = []
        };
    }

    private static PhieuTinhTienDetailViewModel BuildSampleProforma()
    {
        var now = DateTime.Now;
        return new PhieuTinhTienDetailViewModel
        {
            PhieuTinhTien = new PhieuTinhTien
            {
                PhieuTinhTienId = Guid.NewGuid(),
                SoPhong = "208",
                Tang = 2,
                TenKhachHang = "Trần Thị Bích Ngọc",
                TongChiPhi = 1_250_000m,
                TongDaThu = 700_000m,
                NgayNghiepVu = now,
                GhiChu = "Tạm tính đến thời điểm hiện tại, chưa bao gồm dịch vụ phát sinh sau."
            },
            LuuTru = new LuuTru
            {
                SoPhong = "208",
                Tang = 2,
                TenLoaiPhong = "Deluxe",
                TenKhachHang = "Trần Thị Bích Ngọc",
                SoDienThoai = "0987 654 321",
                HinhThucThue = (int)HinhThucThueEnum.TheoGio,
                GioNhanPhong = now.AddHours(-4),
                GioTraDuKien = now.AddHours(1)
            },
            ChiTiet =
            [
                new ChiTietPhieuTinhTien
                {
                    LoaiDong = (int)LoaiDongPhieuTinhTienEnum.TienPhong,
                    DienGiai = "Tiền phòng Deluxe (giá giờ)",
                    SoLuong = 1m,
                    DonGia = 1_200_000m,
                    ThanhTien = 1_200_000m
                },
                new ChiTietPhieuTinhTien
                {
                    LoaiDong = (int)LoaiDongPhieuTinhTienEnum.DichVu,
                    DienGiai = "Nước ngọt lon",
                    DonViTinh = "lon",
                    SoLuong = 2m,
                    DonGia = 25_000m,
                    ThanhTien = 50_000m
                }
            ]
        };
    }
}
