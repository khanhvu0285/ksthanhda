namespace Hotel.Common;

public static class VietnameseNumberHelper
{
    private static readonly string[] ChuSo =
        ["không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín"];

    private static readonly string[] Tien =
        ["", "nghìn", "triệu", "tỷ", "nghìn tỷ", "triệu tỷ"];

    public static string DocTienBangChu(decimal soTien)
    {
        var amount = Math.Abs((long)Math.Round(soTien, 0, MidpointRounding.AwayFromZero));
        if (amount == 0) return "Không đồng";

        var groups = new int[6];
        var len = 0;
        var temp = amount;
        while (temp > 0 && len < groups.Length)
        {
            groups[len++] = (int)(temp % 1000);
            temp /= 1000;
        }

        var parts = new List<string>();
        for (var i = len - 1; i >= 0; i--)
        {
            if (groups[i] == 0) continue;
            var docDayDu = i < len - 1;
            var groupText = DocBaChuSo(groups[i], docDayDu);
            parts.Add(string.IsNullOrEmpty(Tien[i]) ? groupText : $"{groupText} {Tien[i]}");
        }

        var joined = string.Join(" ", parts).Trim();
        var prefix = soTien < 0 ? "Âm " : string.Empty;
        var result = $"{prefix}{char.ToUpperInvariant(joined[0])}{joined[1..]} đồng";
        return result;
    }

    private static string DocBaChuSo(int baSo, bool docDayDu)
    {
        var tram = baSo / 100;
        var chuc = (baSo % 100) / 10;
        var donVi = baSo % 10;
        var sb = new List<string>();

        if (tram > 0 || docDayDu)
        {
            sb.Add($"{ChuSo[tram]} trăm");
            if (chuc == 0 && donVi > 0)
            {
                sb.Add("linh");
            }
        }

        if (chuc > 1)
        {
            sb.Add($"{ChuSo[chuc]} mươi");
        }
        else if (chuc == 1)
        {
            sb.Add("mười");
        }

        switch (donVi)
        {
            case 1:
                sb.Add(chuc > 1 ? "mốt" : "một");
                break;
            case 5:
                sb.Add(chuc > 0 ? "lăm" : "năm");
                break;
            default:
                if (donVi > 0) sb.Add(ChuSo[donVi]);
                break;
        }

        return string.Join(" ", sb);
    }
}
