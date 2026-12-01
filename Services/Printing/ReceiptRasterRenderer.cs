using System.Globalization;
using Hotel.Common;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.HoaDonTaiChinhs;
using SkiaSharp;

namespace Hotel.Services.Printing;

/// <summary>
/// Dựng biên lai thành ảnh 1-bit ở đúng độ phân giải đầu in nhiệt (203 dpi)
/// để gửi thẳng tới máy in qua lệnh ESC/POS — không phụ thuộc font/codepage của máy in
/// nên hiển thị đúng tiếng Việt.
/// </summary>
public sealed class ReceiptRasterRenderer
{
    private const int Dots80Mm = 576;
    private const int Dots58Mm = 384;
    private const int MaxBitmapHeight = 8000;

    private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

    public static int ResolveWidthDots(int paperWidthMm) => paperWidthMm == 58 ? Dots58Mm : Dots80Mm;

    public SKBitmap RenderInvoice(HoaDonTaiChinhDetailViewModel model, int paperWidthMm)
    {
        ArgumentNullException.ThrowIfNull(model);

        var width = ResolveWidthDots(paperWidthMm);
        var scale = width / (float)Dots80Mm;
        var hd = model.HoaDon;
        var phieu = model.PhieuTinhTien;
        var luuTru = model.LuuTru;

        using var regular = LoadTypeface(false);
        using var bold = LoadTypeface(true);
        using var sheet = new ThermalSheet(width, width == Dots58Mm ? 10f : 14f, regular, bold);

        var roomLabel = RoomDisplayHelper.FormatRoom(luuTru.SoPhong ?? phieu.SoPhong, luuTru.Tang ?? phieu.Tang);
        var roomType = string.IsNullOrWhiteSpace(luuTru.TenLoaiPhong) ? null : luuTru.TenLoaiPhong;

        sheet.Center("KHÁCH SẠN THANH ĐA", 26 * scale, bold: true, gap: 3);
        sheet.Center(roomLabel + (roomType is null ? string.Empty : $" · {roomType}"), 18 * scale, gap: 1);

        var times = new List<string>();
        if (luuTru.GioNhanPhong.HasValue) times.Add($"Vào {luuTru.GioNhanPhong.Value:HH:mm dd/MM}");
        if (luuTru.GioTraThucTe.HasValue) times.Add($"Ra {luuTru.GioTraThucTe.Value:HH:mm dd/MM}");
        if (times.Count > 0) sheet.Center(string.Join(" · ", times), 17 * scale, gap: 4);
        else sheet.Space(4 * scale);

        sheet.DashedLine(6 * scale);
        sheet.Row(
            $"SỐ: {hd.SoHoaDon ?? "CHỜ CẤP"}",
            (hd.NgayLap ?? DateTime.Now).ToString("dd/MM/yyyy HH:mm"),
            20 * scale,
            17 * scale,
            boldLeft: true,
            gap: 4);
        sheet.DashedLine(8 * scale);

        sheet.Center("BIÊN LAI THANH TOÁN", 23 * scale, bold: true, gap: 8);

        sheet.BoxedStart();
        sheet.Label("Khách", string.IsNullOrWhiteSpace(phieu.TenKhachHang) ? "---" : phieu.TenKhachHang, 18 * scale, scale);
        sheet.Label("TT", string.IsNullOrWhiteSpace(hd.HinhThucThanhToanText) ? "TM/CK" : hd.HinhThucThanhToanText, 18 * scale, scale);

        if (!string.IsNullOrWhiteSpace(hd.TenDonVi))
        {
            sheet.Label("Đơn vị", hd.TenDonVi, 17 * scale, scale);
        }

        if (!string.IsNullOrWhiteSpace(hd.MaSoThue))
        {
            sheet.Label("MST", hd.MaSoThue, 17 * scale, scale);
        }

        if (!string.IsNullOrWhiteSpace(hd.DiaChi))
        {
            sheet.Label("Địa chỉ", hd.DiaChi, 17 * scale, scale);
        }

        sheet.BoxedEnd(6 * scale);

        DrawItemsTable(sheet, model, scale);

        sheet.SolidLine(7 * scale);
        sheet.Row(
            "TỔNG THANH TOÁN",
            $"{Money(hd.TongThanhToan)} đ",
            21 * scale,
            25 * scale,
            boldLeft: true,
            boldRight: true,
            gap: 7);
        sheet.SolidLine(7 * scale);

        if (!string.IsNullOrWhiteSpace(model.TongTienBangChu))
        {
            sheet.Paragraph($"Bằng chữ: {model.TongTienBangChu}", 16.5f * scale, gap: 6);
        }

        if (!string.IsNullOrWhiteSpace(hd.GhiChu))
        {
            sheet.Paragraph($"Ghi chú: {hd.GhiChu}", 16.5f * scale, gap: 6);
        }

        var isCancelled = hd.TrangThai == (int)TrangThaiHoaDonTaiChinhEnum.DaHuy;
        if (isCancelled)
        {
            sheet.Space(2 * scale);
            sheet.Center("*** BIÊN LAI ĐÃ HỦY ***", 20 * scale, bold: true, gap: 3);
            if (!string.IsNullOrWhiteSpace(hd.LyDoHuy))
            {
                sheet.Paragraph($"Lý do: {hd.LyDoHuy}", 16.5f * scale, gap: 4);
            }
        }

        sheet.Space(10 * scale);
        sheet.SignatureRow("Khách hàng", "(Ký tên)", "Thu ngân", "(Ký tên)", 16 * scale, scale);

        sheet.Space(6 * scale);
        sheet.Center("Cảm ơn quý khách!", 17 * scale, bold: true, gap: 5);
        sheet.Center($"In lúc {DateTime.Now:HH:mm dd/MM/yyyy}", 14 * scale, gap: 4);

        return sheet.ToBitmap();
    }

    public SKBitmap RenderTestReceipt(int paperWidthMm)
    {
        var sample = BuildSampleInvoice();
        return RenderInvoice(sample, paperWidthMm);
    }

    public byte[] ToPng(SKBitmap bitmap)
    {
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    private static void DrawItemsTable(ThermalSheet sheet, HoaDonTaiChinhDetailViewModel model, float scale)
    {
        var slWidth = 92 * scale;
        var amountWidth = 148 * scale;

        sheet.TableHeader(
            left: "Nội dung",
            middle: "SL",
            right: "Thành tiền",
            fontSize: 16.5f * scale,
            slWidth: slWidth,
            amountWidth: amountWidth,
            gap: 3);

        if (model.ChiTiet.Count == 0)
        {
            sheet.Paragraph("Chưa có dòng chi tiết.", 16.5f * scale, gap: 2);
            return;
        }

        foreach (var ct in model.ChiTiet)
        {
            var unit = ct.LoaiDong == (int)LoaiDongPhieuTinhTienEnum.TienPhong
                ? RoomChargeService.ResolveUnitText(model.LuuTru.HinhThucThue)
                : (string.IsNullOrWhiteSpace(ct.DonViTinh) ? "lượt" : ct.DonViTinh);

            var quantity = (ct.SoLuong ?? 1m).ToString("0.##", ViCulture);
            var amount = ct.ThanhTien ?? ((ct.SoLuong ?? 1m) * (ct.DonGia ?? 0m));

            sheet.TableRow(
                description: string.IsNullOrWhiteSpace(ct.DienGiai) ? "---" : ct.DienGiai,
                middle: $"{quantity} {unit}",
                right: Money(amount),
                fontSize: 16.5f * scale,
                slWidth: slWidth,
                amountWidth: amountWidth,
                gap: 5);
        }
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
            HinhThucThue = (int)HinhThucThueEnum.TheoNgay,
            GioNhanPhong = now.AddDays(-2).Date.AddHours(14),
            GioTraThucTe = now
        };

        var phieu = new PhieuTinhTien
        {
            SoPhong = "101",
            Tang = 1,
            TenKhachHang = "Nguyễn Văn A",
            TongChiPhi = 1080000m,
            TongDaThu = 1080000m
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
                TongThanhToan = 1080000m,
                TrangThai = (int)TrangThaiHoaDonTaiChinhEnum.HieuLuc
            },
            ChiTiet =
            [
                new ChiTietPhieuTinhTien
                {
                    LoaiDong = (int)LoaiDongPhieuTinhTienEnum.TienPhong,
                    DienGiai = "Tiền phòng Standard",
                    SoLuong = 2m,
                    DonGia = 500000m,
                    ThanhTien = 1000000m
                },
                new ChiTietPhieuTinhTien
                {
                    LoaiDong = (int)LoaiDongPhieuTinhTienEnum.DichVu,
                    DienGiai = "Nước suối Lavie",
                    DonViTinh = "chai",
                    SoLuong = 2m,
                    DonGia = 10000m,
                    ThanhTien = 20000m
                },
                new ChiTietPhieuTinhTien
                {
                    LoaiDong = (int)LoaiDongPhieuTinhTienEnum.DichVu,
                    DienGiai = "Giặt ủi",
                    DonViTinh = "kg",
                    SoLuong = 3m,
                    DonGia = 20000m,
                    ThanhTien = 60000m
                }
            ],
            TongTienBangChu = "Một triệu không trăm tám mươi nghìn đồng",
            ThanhToans = []
        };
    }

    private static string Money(decimal value) => value.ToString("#,##0", ViCulture);

    private static SKTypeface LoadTypeface(bool bold)
    {
        var style = bold ? SKFontStyle.Bold : SKFontStyle.Normal;
        return SKTypeface.FromFamilyName("Arial", style)
               ?? SKTypeface.FromFamilyName("Segoe UI", style)
               ?? SKTypeface.FromFamilyName("Tahoma", style)
               ?? SKTypeface.CreateDefault();
    }

}
