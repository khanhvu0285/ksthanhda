# QUY TẮC PHÂN QUYỀN — Hotel v3

Áp dụng cùng `mvc-coding-style-rule.md`. Khi xung đột, quy tắc trong file này thắng.

---

## 1. Nguyên tắc gốc

1. **Deny by default.** Không có `[AllowAnonymous]` ngoài `Login`, `AccessDenied`, static assets. Fallback policy yêu cầu đăng nhập.
2. **Hai lớp, không thay nhau.**
   - Lớp 1 — Route gate: `[Authorize(Policy = ...)]` trên Controller/Action. Chặn truy cập.
   - Lớp 2 — Data scope: Service gọi `GetListUserRole` và lọc dữ liệu, quyết định mask PII.
3. **Controller không phân quyền dữ liệu.** Cấm `if (User.IsInRole(...))`, cấm đọc claims để lọc. Controller chỉ lấy `userName = User.Identity?.Name` và truyền xuống Service.
4. **Từ chối phải tường minh.** Không có quyền → `Result.Fail(403, ...)`, không trả list rỗng. List rỗng che lỗi quyền.
5. **Role name là hằng số.** Cấm chuỗi `"Admin"` rải rác. Dùng `Roles.Admin`.
6. **Không đoán quyền từ dữ liệu.** Không suy ra "là Admin vì thấy tên trong bảng X".

---

## 2. Role & claim

| Role | Mô tả | Claim |
|---|---|---|
| `Admin` | Chủ khách sạn. Toàn quyền, báo cáo, duyệt điều chỉnh, xem PII đầy đủ, đóng alert. | `role=Admin` |
| `Receptionist` | Lễ tân. Booking, check-in/out, thu chi, cash session. Không xem báo cáo kiểm soát, không duyệt vượt ngưỡng. | `role=Receptionist` |
| `Housekeeping` | Buồng phòng. Chỉ trạng thái vệ sinh + báo bất thường. Không thấy tiền, không thấy PII. | `role=Housekeeping` |

Claim bắt buộc trong cookie:

```csharp
new(ClaimTypes.NameIdentifier, account.UserName),
new(ClaimTypes.Name, account.UserName),
new(ClaimTypes.Role, role),                  // một claim cho mỗi role
new("security_stamp", account.SecurityStamp.ToString()),
```

```csharp
public static class Roles
{
    public const string Admin = "Admin";
    public const string Receptionist = "Receptionist";
    public const string Housekeeping = "Housekeeping";

    public static readonly string[] All = [Admin, Receptionist, Housekeeping];
}
```

---

## 3. Policy map

| Policy | Role được vào | Dùng cho |
|---|---|---|
| `AdminOnly` | `Admin` | Báo cáo, ActivityLog, quản lý nhân viên, cấu hình giá, duyệt điều chỉnh, đóng alert |
| `FrontDesk` | `Admin`, `Receptionist` | Booking, Stay, Folio, Payment, Guest, CashSession |
| `HousekeepingDesk` | `Admin`, `Housekeeping` | Sơ đồ phòng, cập nhật vệ sinh, báo bất thường |
| (fallback) | mọi user đã đăng nhập | Trang chủ, đổi mật khẩu, đăng xuất |

```csharp
public static class Policies
{
    public const string AdminOnly = "AdminOnly";
    public const string FrontDesk = "FrontDesk";
    public const string HousekeepingDesk = "HousekeepingDesk";
}

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(Policies.AdminOnly,
        p => p.RequireRole(Roles.Admin));

    options.AddPolicy(Policies.FrontDesk,
        p => p.RequireRole(Roles.Admin, Roles.Receptionist));

    options.AddPolicy(Policies.HousekeepingDesk,
        p => p.RequireRole(Roles.Admin, Roles.Housekeeping));
});
```

Một action phục vụ cả 2 nhóm → đặt cả 2 policy qua `[Authorize(Policy = ...)]` kép hoặc tách action. Không hạ xuống `[Authorize]` trần.

---

## 4. Ma trận quyền theo chức năng

`W` = ghi, `R` = đọc, `–` = không truy cập, `own` = chỉ dữ liệu của mình.

| Chức năng | Admin | Receptionist | Housekeeping |
|---|---|---|---|
| Quản lý nhân viên (`UserAccount`, `UserRole`) | W | – | – |
| Đổi mật khẩu cá nhân | W | W | W |
| `RoomType` (giá, hạng phòng) | WR | R | – |
| `Room` (tạo/sửa phòng) | W | R | R (chỉ trạng thái) |
| `Room.OccupancyStatus` | qua workflow | qua workflow | – |
| `Room.HousekeepingStatus` | W | W | W |
| `RoomBlock` (bảo trì, AdminHold) | W | R | R |
| `RoomStatusHistory` | R | R | R (phòng mình phụ trách) |
| `Guest` (tạo, sửa) | WR | WR | – |
| Xem PII đầy đủ | Luôn | Theo điều kiện mục 6 | – |
| `Booking` + `BookingRoom` | WR | WR | – |
| Hủy booking | W | W (không hoàn cọc) | – |
| Hoàn cọc khi hủy | W | W (≤ ngưỡng, có CashSession) | – |
| `Stay` check-in / check-out | W | W | – |
| Check-out với `CloseWithDebt` | W | – | – |
| Đổi phòng, gia hạn, trả sớm | W | W | – |
| `FolioLine` thêm dòng thường | W | W | – |
| Điều chỉnh doanh thu ≤ 200.000đ | W | W (có `Reason`) | – |
| Điều chỉnh doanh thu > 200.000đ | W | – | – |
| `Payment` thu tiền | W | W | – |
| `Payment` hoàn tiền | W | W | – |
| `DepositAllocation` áp cọc | W | W (lúc check-in) | – |
| `DepositAllocation` đảo phân bổ | W | – | – |
| `CashSession` mở/đóng ca | own + mọi ca | own | – |
| Đóng ca hộ (ca treo) | W (có `Reason`) | – | – |
| `ActivityLog` | R | – | – |
| `RoomDiscrepancyAlert` báo | W | R | W (`UnexpectedOccupancy`) |
| Đóng alert hệ thống | W | – | – |
| Đóng `UnexpectedOccupancy` | W | – | – |
| Báo cáo doanh thu / kiểm soát | R | – | – |
| Kiểm tra đột xuất, timeline phòng | R | R | – |

---

## 5. Phạm vi dữ liệu (Data scope)

```csharp
public enum DataScope { None, HousekeepingOnly, All }
```

| Role | Scope | Ghi chú |
|---|---|---|
| `Admin` | `All` | Kèm quyền duyệt và xem PII đầy đủ |
| `Receptionist` | `All` | Không có quyền duyệt vượt ngưỡng, không xem báo cáo kiểm soát |
| `Housekeeping` | `HousekeepingOnly` | Chỉ `Room`, `RoomStatusHistory`, alert do mình báo |
| Không role / `Status <> 1` | `None` | `403` |

Quy tắc:

- Nhiều role → hợp (union). `Admin` thắng mọi role khác.
- Scope resolve **trong Service**, không trong Controller.
- Service nhận `userName`, không nhận `List<string> roles` từ Controller.
- `GetListUserRoleAsync` cache theo request (`CurrentUserRoleCache`, `AddScoped`).

```csharp
public sealed class RoleScopeResolver
{
    private readonly IAccountRepository _accountRepository;
    private readonly CurrentUserRoleCache _cache;

    public async Task<DataScope> ResolveAsync(string userName, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(userName)) return DataScope.None;

        var roles = await _cache.GetAsync(userName, _accountRepository, ct);

        if (roles.Contains(Roles.Admin)) return DataScope.All;
        if (roles.Contains(Roles.Receptionist)) return DataScope.All;
        if (roles.Contains(Roles.Housekeeping)) return DataScope.HousekeepingOnly;

        return DataScope.None;
    }
}
```

```csharp
public async Task<Result<IReadOnlyList<RoomListItem>>> GetListRoomForUserAsync(
    string userName, CancellationToken ct)
{
    var scope = await _roleScopeResolver.ResolveAsync(userName, ct);

    if (scope == DataScope.None)
        return Result<IReadOnlyList<RoomListItem>>.Fail(403, "Không có quyền truy cập.");

    return await _roomRepository.GetListRoomAsync(scope, ct);
}
```

---

## 6. PII (CCCD / Passport)

| Tình huống | Admin | Receptionist | Housekeeping |
|---|---|---|---|
| Nhập mới khách | Full + mask | Full + mask | – |
| `Booking` `Pending`/`Confirmed` | Full | Full | – |
| `Stay` `Active` | Full | Full | – |
| Sau check-out | Full | **Mask** | – |
| Danh sách/tìm kiếm | Mask | Mask | – |
| Log/hiển thị lỗi | Không bao giờ có số gốc | Không bao giờ | Không bao giờ |

- Mỗi lần trả PII đầy đủ phải ghi `ActivityLog(ActionType = 'ViewSensitivePII', CorrelationId)`.
- Service quyết định mask, không View. View chỉ render cái nhận được.
- Không đưa entity `Guest` ra View/JSON. Luôn DTO đã mask.
- Tra cứu theo số: dùng `IdentityNumberHash`, không `LIKE` trên ciphertext.

```csharp
public sealed record GuestView(
    int GuestId,
    string FullName,
    string IdentityMasked,
    string? IdentityFull);   // null khi không được phép
```

---

## 7. Tài chính

### 7.1. Ngưỡng duyệt điều chỉnh

- `Revenue:AdjustmentApprovalThreshold = 200000`.
- `ABS(Amount) > 200000` → chỉ `Admin`, bắt buộc `ApprovedBy`.
- `ABS(Amount) <= 200000` → `Receptionist` được, bắt buộc `Reason`.

```csharp
if (Math.Abs(amount) > _revenueOptions.AdjustmentApprovalThreshold
    && !roles.Contains(Roles.Admin))
{
    return Result.Fail(403, "Điều chỉnh vượt ngưỡng cần Admin duyệt.");
}
```

### 7.2. CashSession

- `Receptionist` chỉ mở/đóng ca của chính mình (`UX_CashSession_OpenUser`).
- Thu/hoàn tiền mặt bắt buộc `CashSessionId` đang `Open` của người thu.
- `Admin` xem mọi ca, đóng ca treo với `Reason`, ghi `ActivityLog`.
- Không ai sửa `ActualCash/ExpectedCash/DiscrepancyAmount` sau khi `Closed`.
- Lệch quá `Cash:DiscrepancyTolerance` → cảnh báo Admin, không tự điều chỉnh sổ.

### 7.3. Hoàn tiền

- `SUM(Refund)` theo `BookingId` ≤ `SUM(Payment)` − `SUM(DepositAllocation Apply)`.
- `SUM(Refund)` theo `FolioId` ≤ `SUM(Payment)` trên folio.
- `ForfeitedDepositAmount + RefundAmount = NetDeposit`.
- Hoàn tiền mặt phải thuộc ca đang mở.
- `ReversalOfPaymentId` unique — không hoàn 2 lần 1 giao dịch.

---

## 8. Cảnh báo đối soát

| AlertType | Ai tạo | Ai đóng |
|---|---|---|
| `UnexpectedOccupancy` | `Housekeeping` | `Admin` |
| `OccupiedWithoutActiveStay` | System | Admin hoặc auto-resolve |
| `ActiveStayRoomNotOccupied` | System | Admin hoặc auto-resolve |
| `OverdueCheckout` | System | Admin hoặc auto-resolve |
| `FolioBalanceMismatch` | System | Admin hoặc auto-resolve |

- `Housekeeping` báo trùng `(RoomId, AlertType)` khi alert đang `Open` → cập nhật `Description`/`ReportedAt`, không insert mới.
- Auto-resolve chỉ áp cho alert hệ thống, không áp `UnexpectedOccupancy`.
- `Housekeeping` không được đóng `UnexpectedOccupancy` — kể cả alert do chính mình báo.

---

## 9. Vòng đời phiên & đổi quyền

Bump `SecurityStamp` (buộc đăng nhập lại) khi:

| Thao tác | Ai làm |
|---|---|
| Đổi mật khẩu tự nguyện | Chính user |
| Admin reset mật khẩu | Admin |
| Bật/tắt `MustChangePassword` | Admin |
| Đổi role | Admin |
| Khóa/mở tài khoản (`Status`) | Admin |
| Role bị xóa khỏi hệ thống | Admin |

- `OnValidatePrincipal` so `security_stamp` trong cookie với DB + kiểm `Status == 1`. Lệch → `RejectPrincipal()` + `SignOutAsync()`.
- Không cache role trong cookie quá 1 request. Revoke phải có hiệu lực ngay sau khi `SecurityStamp` bump.
- Không có "remember me" dài hạn cho tài khoản `Admin` nếu chưa bật 2FA.

---

## 10. Mẫu code chuẩn

Controller:

```csharp
[Authorize(Policy = Policies.FrontDesk)]
public sealed class BookingController : BaseMvcController
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(CancelBookingFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var result = await _bookingService.CancelBookingAsync(
            vm.ToEntity(),
            User.Identity?.Name);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message!);
            return View(vm);
        }

        TempData["Success"] = "Đã hủy đặt phòng.";
        return RedirectToAction(nameof(Details), new { id = vm.BookingId });
    }
}
```

Phân quyền trong Service:

```csharp
public async Task<Result> CancelBookingAsync(CancelBookingRequest request, string userName)
{
    var scope = await _roleScopeResolver.ResolveAsync(userName, ct);
    if (scope == DataScope.None)
        return Result.Fail(403, "Không có quyền truy cập.");

    var roles = await _roleCache.GetAsync(userName, _accountRepository, ct);

    if (request.RefundAmount > 0 && !roles.Contains(Roles.Admin))
    {
        if (request.RefundAmount > _revenueOptions.ReceptionistRefundLimit)
            return Result.Fail(403, "Hoàn cọc vượt hạn mức cần Admin.");
    }

    // ... transaction, SP CancelBooking
}
```

`403` cho MVC trả trang `AccessDenied`; cho AJAX trả `Json(Result.Fail(403, ...))` với HTTP 403. Không redirect về trang chủ (che lỗi).

---

## 11. Cấm

- `[AllowAnonymous]` ngoài `Login`, `AccessDenied`, static assets.
- `[Authorize]` trần cho module tài chính/nhân sự.
- `User.IsInRole(...)` trong Controller để lọc dữ liệu.
- Đọc claim `role` trong Service thay cho `GetListUserRole` (claim có thể lệch DB).
- Trả `List.Empty` thay `403` cho dữ liệu nhạy cảm.
- Trả `Guest` entity hoặc số CCCD gốc ra View/JSON/log.
- Cho `Housekeeping` gọi API `Folio`/`Payment`/`Guest`.
- Cho `Receptionist` duyệt điều chỉnh > 200.000đ.
- Hardcode `"Admin"`/`"Receptionist"` thay `Roles.*`.
- Nới quyền bằng cách xóa policy thay vì thêm role đúng.
- Sửa `Role`/`UserRole` bằng tay trên DB production mà không bump `SecurityStamp`.

---

## 12. Test bắt buộc

1. Chưa đăng nhập → mọi route (trừ `Login`) redirect `Login`.
2. `Housekeeping` gọi `/Booking`, `/Folio`, `/Report` → `403`.
3. `Receptionist` gọi `/Report` → `403`.
4. `Receptionist` tạo điều chỉnh `> 200.000` → `403`.
5. `Admin` cùng thao tác → OK, có `ApprovedBy`.
6. `Housekeeping` đóng alert `UnexpectedOccupancy` → `403`.
7. `Receptionist` xem PII sau check-out → chỉ mask, không có `IdentityFull`.
8. Mỗi lần xem PII đầy đủ → có đúng 1 dòng `ViewSensitivePII`.
9. Admin đổi role user đang online → request kế tiếp bị `SignOut`.
10. Admin khóa tài khoản → request kế tiếp `403`/`SignOut`.
11. `Housekeeping` mở `/CashSession/Open` → `403`.
12. `Receptionist` đóng ca của người khác → `403`; `Admin` đóng hộ có `Reason` → OK + log.
