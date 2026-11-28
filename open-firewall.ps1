# Chạy file này với quyền Administrator (Chuột phải -> Run with PowerShell / Run as Administrator)
# Tự động mở cổng TCP 8080 (và cổng 80 nếu dùng) trên Windows Firewall cho mọi mạng (Private, Public, Domain)

param(
    [int]$Port = 8080
)

$isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "Đang yêu cầu quyền Administrator để mở cổng $Port trên Windows Firewall..." -ForegroundColor Yellow
    Start-Process powershell.exe -Verb RunAs -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`" -Port $Port"
    exit
}

$ruleName = "Hotel Web Public Port $Port"
Remove-NetFirewallRule -DisplayName $ruleName -ErrorAction SilentlyContinue
New-NetFirewallRule -DisplayName $ruleName -Direction Inbound -Protocol TCP -LocalPort $Port -Action Allow -Profile Any | Out-Null

Write-Host "[OK] Đã mở cổng TCP $Port trên Windows Firewall cho tất cả Profile (Domain, Private, Public)!" -ForegroundColor Green
Pause
