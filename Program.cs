using System.IO;
using Hotel.Common;
using Hotel.Data;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Hotel.Options;
using Hotel.Services;
using Hotel.Services.Printing;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var keysPath = builder.Configuration["DataProtection:KeysPath"];
if (!string.IsNullOrWhiteSpace(keysPath))
{
    Directory.CreateDirectory(keysPath);
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(keysPath))
        .SetApplicationName("Hotel");
}

builder.Services.Configure<HotelOptions>(
    builder.Configuration.GetSection(HotelOptions.SectionName));

builder.Services.Configure<PrinterSettings>(
    builder.Configuration.GetSection(PrinterSettings.SectionName));

builder.Services.AddMemoryCache();
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});
builder.Services.AddScoped<MenuPermissionFilter>();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.AddService<MenuPermissionFilter>();
}).ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Dữ liệu không hợp lệ." : e.ErrorMessage)
            .Distinct()
            .ToList();

        var fail = Result.Fail(
            StatusCodes.Status400BadRequest,
            errors.FirstOrDefault() ?? "Dữ liệu gửi lên không hợp lệ.",
            errors);

        return new BadRequestObjectResult(fail);
    };
});

// SQL Server connection factory & ADO.NET helpers.
builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<DbHelper>();
builder.Services.AddSingleton<BusinessDateProvider>();
builder.Services.AddScoped<TransactionHelper>();

builder.Services.AddScoped<IUserAccountRepository, UserAccountRepository>();
builder.Services.AddScoped<ILoaiPhongRepository, LoaiPhongRepository>();
builder.Services.AddScoped<IPhongRepository, PhongRepository>();
builder.Services.AddScoped<ILichSuTrangThaiPhongRepository, LichSuTrangThaiPhongRepository>();
builder.Services.AddScoped<IDichVuRepository, DichVuRepository>();
builder.Services.AddScoped<IKhachHangRepository, KhachHangRepository>();
builder.Services.AddScoped<ICaThuNganRepository, CaThuNganRepository>();
builder.Services.AddScoped<IDatPhongRepository, DatPhongRepository>();
builder.Services.AddScoped<ILuuTruRepository, LuuTruRepository>();
builder.Services.AddScoped<IPhieuTinhTienRepository, PhieuTinhTienRepository>();
builder.Services.AddScoped<IHoaDonTaiChinhRepository, HoaDonTaiChinhRepository>();
builder.Services.AddScoped<ICanhBaoDoiSoatRepository, CanhBaoDoiSoatRepository>();
builder.Services.AddScoped<INhatKyHoatDongRepository, NhatKyHoatDongRepository>();
builder.Services.AddScoped<IMenuItemRepository, MenuItemRepository>();
builder.Services.AddScoped<CurrentUserRoleCache>();
builder.Services.AddScoped<RoleScopeResolver>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserManagementService, UserManagementService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<ILoaiPhongService, LoaiPhongService>();
builder.Services.AddScoped<IPhongService, PhongService>();
builder.Services.AddScoped<IDichVuService, DichVuService>();
builder.Services.AddScoped<IKhachHangService, KhachHangService>();
builder.Services.AddScoped<INhatKyService, NhatKyService>();
builder.Services.AddScoped<ICaThuNganService, CaThuNganService>();
builder.Services.AddScoped<IDatPhongService, DatPhongService>();
builder.Services.AddScoped<ILuuTruService, LuuTruService>();
builder.Services.AddScoped<IPhieuTinhTienService, PhieuTinhTienService>();
builder.Services.AddScoped<IHoaDonTaiChinhService, HoaDonTaiChinhService>();
builder.Services.AddScoped<IRoomChargeService, RoomChargeService>();
builder.Services.AddScoped<ICanhBaoDoiSoatService, CanhBaoDoiSoatService>();
builder.Services.AddScoped<IBaoCaoService, BaoCaoService>();
builder.Services.AddScoped<IHuongDanService, HuongDanService>();
builder.Services.AddScoped<IMenuItemService, MenuItemService>();

// In nhiệt trực tiếp (silent print) qua Windows spooler.
builder.Services.AddSingleton<PrintTemplateStore>();
builder.Services.AddSingleton<ThermalTemplateRenderer>();
builder.Services.AddSingleton<HtmlTemplateRenderer>();
builder.Services.AddSingleton<PrintDataFactory>();
builder.Services.AddSingleton<PrinterSettingsStore>();
builder.Services.AddSingleton<ReceiptRasterRenderer>();
builder.Services.AddScoped<IPrintTemplateService, PrintTemplateService>();
builder.Services.AddScoped<IPrinterService, PrinterService>();

builder.Services.AddSingleton<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();

// Cookie authentication with SecurityStamp validation.
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "Hotel.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = Hotel.Services.SecurityStampValidator.ValidatePrincipalAsync,
            OnRedirectToLogin = context =>
            {
                if (context.Request.Path.StartsWithSegments("/api"))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return context.Response.WriteAsJsonAsync(
                        Result.Fail(StatusCodes.Status401Unauthorized, "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại."));
                }

                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = context =>
            {
                if (context.Request.Path.StartsWithSegments("/api"))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return context.Response.WriteAsJsonAsync(
                        Result.Fail(StatusCodes.Status403Forbidden, "Bạn không có quyền thực hiện thao tác này."));
                }

                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(Policies.AdminOnly, policy => policy.RequireRole(Roles.Admin));
    options.AddPolicy(Policies.ITOnly, policy => policy.RequireRole(Roles.IT));
    options.AddPolicy(Policies.AdminOrIT, policy => policy.RequireRole(Roles.Admin, Roles.IT));
    options.AddPolicy(Policies.SupervisorDesk, policy => policy.RequireRole(Roles.Admin, Roles.IT, Roles.DepartmentHead));
    options.AddPolicy(Policies.UserManagement, policy => policy.RequireRole(Roles.Admin, Roles.IT, Roles.UserCreator));
    options.AddPolicy(Policies.FrontDesk, policy => policy.RequireRole(Roles.Admin, Roles.IT, Roles.DepartmentHead, Roles.Receptionist));
    options.AddPolicy(Policies.HousekeepingDesk, policy => policy.RequireRole(Roles.Admin, Roles.IT, Roles.DepartmentHead, Roles.Housekeeping));
    options.AddPolicy(Policies.AllStaff, policy => policy.RequireRole(
        Roles.Admin,
        Roles.IT,
        Roles.DepartmentHead,
        Roles.Receptionist,
        Roles.Housekeeping,
        Roles.UserCreator));

    // Every endpoint requires a signed-in user unless it opts out with [AllowAnonymous].
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

// Ensure default roles (Admin, Receptionist, Housekeeping) exist.
await DbInitializer.InitializeAsync(app.Services);

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

var configuredUrls = builder.Configuration["ASPNETCORE_URLS"] ?? string.Empty;
var httpsPort = builder.Configuration["ASPNETCORE_HTTPS_PORT"] ?? builder.Configuration["HTTPS_PORT"];
if (!string.IsNullOrWhiteSpace(httpsPort) || configuredUrls.Contains("https://", StringComparison.OrdinalIgnoreCase))
{
    if (!app.Environment.IsDevelopment())
    {
        app.UseHsts();
    }
    app.UseHttpsRedirection();
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets().AllowAnonymous();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
