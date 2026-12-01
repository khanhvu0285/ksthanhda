using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

namespace Hotel.Services.Printing;

/// <summary>Thông tin một máy in đã cài trên Windows.</summary>
public sealed record WindowsPrinterInfo(
    string Name,
    string PortName,
    string DriverName,
    bool IsDefault,
    bool WorkOffline,
    bool IsOffline,
    bool IsPaused,
    bool HasError,
    bool IsPaperOut,
    bool IsBusy,
    string StatusText)
{
    public bool IsReady => !WorkOffline && !IsOffline && !HasError && !IsPaperOut;
}

/// <summary>
/// Truy cập Windows Print Spooler: liệt kê máy in, đọc trạng thái và gửi dữ liệu RAW (ESC/POS).
/// </summary>
public static class WindowsSpooler
{
    private const int PrinterEnumLocal = 0x00000002;
    private const int PrinterEnumConnections = 0x00000004;

    private const uint PrinterAttributeDefault = 0x00000004;
    private const uint PrinterAttributeWorkOffline = 0x00000400;

    private const uint StatusPaused = 0x00000001;
    private const uint StatusError = 0x00000002;
    private const uint StatusPaperJam = 0x00000008;
    private const uint StatusPaperOut = 0x00000010;
    private const uint StatusPaperProblem = 0x00000040;
    private const uint StatusOffline = 0x00000080;
    private const uint StatusBusy = 0x00000200;
    private const uint StatusPrinting = 0x00000400;
    private const uint StatusNotAvailable = 0x00001000;
    private const uint StatusDoorOpen = 0x00400000;
    private const uint StatusNoToner = 0x00040000;
    private const uint StatusUserIntervention = 0x00100000;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct PrinterInfo4
    {
        public IntPtr PrinterName;
        public IntPtr ServerName;
        public uint Attributes;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct PrinterInfo2
    {
        public IntPtr ServerName;
        public IntPtr PrinterName;
        public IntPtr ShareName;
        public IntPtr PortName;
        public IntPtr DriverName;
        public IntPtr Comment;
        public IntPtr Location;
        public IntPtr DevMode;
        public IntPtr SepFile;
        public IntPtr PrintProcessor;
        public IntPtr Datatype;
        public IntPtr Parameters;
        public IntPtr SecurityDescriptor;
        public uint Attributes;
        public uint Priority;
        public uint DefaultPriority;
        public uint StartTime;
        public uint UntilTime;
        public uint Status;
        public uint JobCount;
        public uint AveragePpm;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DocInfo1
    {
        [MarshalAs(UnmanagedType.LPWStr)] public string DocumentName;
        [MarshalAs(UnmanagedType.LPWStr)] public string? OutputFile;
        [MarshalAs(UnmanagedType.LPWStr)] public string DataType;
    }

    [DllImport("winspool.drv", EntryPoint = "EnumPrintersW", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern bool EnumPrinters(int flags, string? name, int level, IntPtr buffer, int bufferSize, out int needed, out int returned);

    [DllImport("winspool.drv", EntryPoint = "OpenPrinterW", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern bool OpenPrinter(string printerName, out IntPtr handle, IntPtr defaults);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool ClosePrinter(IntPtr handle);

    [DllImport("winspool.drv", EntryPoint = "GetPrinterW", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern bool GetPrinter(IntPtr handle, int level, IntPtr buffer, int bufferSize, out int needed);

    [DllImport("winspool.drv", EntryPoint = "GetDefaultPrinterW", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern bool GetDefaultPrinter(StringBuilder? buffer, ref int size);

    [DllImport("winspool.drv", EntryPoint = "StartDocPrinterW", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int StartDocPrinter(IntPtr handle, int level, ref DocInfo1 docInfo);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool StartPagePrinter(IntPtr handle);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool EndPagePrinter(IntPtr handle);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool EndDocPrinter(IntPtr handle);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool WritePrinter(IntPtr handle, IntPtr buffer, int count, out int written);

    public static string? GetDefaultPrinterName()
    {
        var size = 0;
        GetDefaultPrinter(null, ref size);
        if (size <= 1)
        {
            return null;
        }

        var buffer = new StringBuilder(size);
        return GetDefaultPrinter(buffer, ref size) ? buffer.ToString() : null;
    }

    public static IReadOnlyList<WindowsPrinterInfo> ListPrinters()
    {
        var names = EnumeratePrinterNames();
        if (names.Count == 0)
        {
            return Array.Empty<WindowsPrinterInfo>();
        }

        var defaultName = GetDefaultPrinterName();
        var result = new List<WindowsPrinterInfo>(names.Count);

        foreach (var name in names)
        {
            result.Add(ReadPrinterInfo(name) ?? new WindowsPrinterInfo(
                Name: name,
                PortName: string.Empty,
                DriverName: string.Empty,
                IsDefault: string.Equals(name, defaultName, StringComparison.OrdinalIgnoreCase),
                WorkOffline: false,
                IsOffline: false,
                IsPaused: false,
                HasError: false,
                IsPaperOut: false,
                IsBusy: false,
                StatusText: "Không đọc được trạng thái"));
        }

        return result
            .OrderByDescending(p => p.IsDefault)
            .ThenBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    /// <summary>Gửi nguyên khối byte RAW (ESC/POS) tới hàng đợi in của máy in.</summary>
    public static void SendRaw(string printerName, byte[] data, string documentName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(printerName);
        ArgumentNullException.ThrowIfNull(data);

        if (!OpenPrinter(printerName, out var handle, IntPtr.Zero))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), $"Không mở được máy in “{printerName}”.");
        }

        try
        {
            var docInfo = new DocInfo1
            {
                DocumentName = string.IsNullOrWhiteSpace(documentName) ? "Hotel PMS" : documentName,
                OutputFile = null,
                DataType = "RAW"
            };

            if (StartDocPrinter(handle, 1, ref docInfo) == 0)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error(), $"Không tạo được lệnh in tới “{printerName}”.");
            }

            try
            {
                if (!StartPagePrinter(handle))
                {
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "Không bắt đầu được trang in.");
                }

                try
                {
                    const int chunkSize = 16 * 1024;
                    var offset = 0;
                    while (offset < data.Length)
                    {
                        var count = Math.Min(chunkSize, data.Length - offset);
                        var unmanaged = Marshal.AllocHGlobal(count);
                        try
                        {
                            Marshal.Copy(data, offset, unmanaged, count);
                            if (!WritePrinter(handle, unmanaged, count, out var written) || written != count)
                            {
                                throw new Win32Exception(Marshal.GetLastWin32Error(), "Máy in từ chối dữ liệu (kiểm tra cáp nguồn/USB và trạng thái máy in).");
                            }
                        }
                        finally
                        {
                            Marshal.FreeHGlobal(unmanaged);
                        }

                        offset += count;
                    }
                }
                finally
                {
                    EndPagePrinter(handle);
                }
            }
            finally
            {
                EndDocPrinter(handle);
            }
        }
        finally
        {
            ClosePrinter(handle);
        }
    }

    private static List<string> EnumeratePrinterNames()
    {
        const int flags = PrinterEnumLocal | PrinterEnumConnections;

        EnumPrinters(flags, null, 4, IntPtr.Zero, 0, out var needed, out _);
        if (needed <= 0)
        {
            return [];
        }

        var buffer = Marshal.AllocHGlobal(needed);
        try
        {
            if (!EnumPrinters(flags, null, 4, buffer, needed, out _, out var returned) || returned <= 0)
            {
                return [];
            }

            var structSize = Marshal.SizeOf<PrinterInfo4>();
            var names = new List<string>(returned);
            for (var i = 0; i < returned; i++)
            {
                var item = Marshal.PtrToStructure<PrinterInfo4>(IntPtr.Add(buffer, i * structSize));
                var name = Marshal.PtrToStringUni(item.PrinterName);
                if (!string.IsNullOrWhiteSpace(name))
                {
                    names.Add(name);
                }
            }

            return names;
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    private static WindowsPrinterInfo? ReadPrinterInfo(string name)
    {
        if (!OpenPrinter(name, out var handle, IntPtr.Zero))
        {
            return null;
        }

        try
        {
            GetPrinter(handle, 2, IntPtr.Zero, 0, out var needed);
            if (needed <= 0)
            {
                return null;
            }

            var buffer = Marshal.AllocHGlobal(needed);
            try
            {
                if (!GetPrinter(handle, 2, buffer, needed, out _))
                {
                    return null;
                }

                var info = Marshal.PtrToStructure<PrinterInfo2>(buffer);
                var status = info.Status;
                var workOffline = (info.Attributes & PrinterAttributeWorkOffline) != 0;

                var isPaused = (status & StatusPaused) != 0;
                var isOffline = (status & (StatusOffline | StatusNotAvailable)) != 0;
                var hasError = (status & (StatusError | StatusPaperJam | StatusPaperProblem | StatusDoorOpen
                                           | StatusNoToner | StatusUserIntervention)) != 0;
                var isPaperOut = (status & StatusPaperOut) != 0;
                var isBusy = (status & (StatusBusy | StatusPrinting)) != 0;

                return new WindowsPrinterInfo(
                    Name: name,
                    PortName: Marshal.PtrToStringUni(info.PortName) ?? string.Empty,
                    DriverName: Marshal.PtrToStringUni(info.DriverName) ?? string.Empty,
                    IsDefault: (info.Attributes & PrinterAttributeDefault) != 0,
                    WorkOffline: workOffline,
                    IsOffline: isOffline,
                    IsPaused: isPaused,
                    HasError: hasError,
                    IsPaperOut: isPaperOut,
                    IsBusy: isBusy,
                    StatusText: BuildStatusText(workOffline, isOffline, isPaused, hasError, isPaperOut, isBusy));
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }
        finally
        {
            ClosePrinter(handle);
        }
    }

    private static string BuildStatusText(bool workOffline, bool isOffline, bool isPaused, bool hasError, bool isPaperOut, bool isBusy)
    {
        if (workOffline)
        {
            return "Đang bật chế độ “Use Printer Offline”";
        }

        if (isOffline)
        {
            return "Ngoại tuyến — kiểm tra cáp USB / nguồn máy in";
        }

        if (isPaperOut)
        {
            return "Hết giấy in";
        }

        if (hasError)
        {
            return "Máy in đang báo lỗi (kẹt giấy / mở nắp / lỗi đầu in)";
        }

        if (isPaused)
        {
            return "Hàng đợi in đang tạm dừng";
        }

        if (isBusy)
        {
            return "Đang in";
        }

        return "Sẵn sàng";
    }
}
