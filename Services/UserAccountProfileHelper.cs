using System.Data.Common;
using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Models.Entities;

namespace Hotel.Services;

/// <summary>
/// Chuẩn hóa và đồng bộ NULL cho các trường thông tin cá nhân trên [dbo].[UserAccount].
/// </summary>
internal static class UserAccountProfileHelper
{
    public static string? NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public static int? NormalizeGender(int? gioiTinh) =>
        gioiTinh is 0 or 1 or 2 ? gioiTinh : null;

    public static async Task<Result> ClearBlankPersonalFieldsAsync(
        IUserAccountRepository userAccounts,
        UserAccount existing,
        UserAccount updated,
        string currentUser,
        DbTransaction? transaction,
        DbConnection? connection,
        CancellationToken cancellationToken)
    {
        // UpdateItemUserAccount dùng COALESCE nên các trường bị xóa trắng cần Patch về NULL.
        var fieldsToClear = new (string Column, bool ShouldClear)[]
        {
            ("HoTen", updated.HoTen is null && !string.IsNullOrEmpty(existing.HoTen)),
            ("SoDienThoai", updated.SoDienThoai is null && !string.IsNullOrEmpty(existing.SoDienThoai)),
            ("Email", updated.Email is null && !string.IsNullOrEmpty(existing.Email)),
            ("SoGiayTo", updated.SoGiayTo is null && !string.IsNullOrEmpty(existing.SoGiayTo)),
            ("NgaySinh", !updated.NgaySinh.HasValue && existing.NgaySinh.HasValue),
            ("GioiTinh", !updated.GioiTinh.HasValue && existing.GioiTinh.HasValue),
            ("DiaChi", updated.DiaChi is null && !string.IsNullOrEmpty(existing.DiaChi)),
            ("GhiChu", updated.GhiChu is null && !string.IsNullOrEmpty(existing.GhiChu))
        };

        foreach (var (column, shouldClear) in fieldsToClear)
        {
            if (!shouldClear) continue;

            var clearRes = await userAccounts.PatchItemUserAccountAsync(
                existing.UserName!,
                column,
                string.Empty,
                currentUser,
                transaction,
                connection,
                cancellationToken);

            if (!clearRes.Success)
            {
                return clearRes;
            }
        }

        return Result.Ok();
    }
}
