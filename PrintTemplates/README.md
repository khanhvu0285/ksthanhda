# Biểu mẫu in (PrintTemplates)

Thư mục này là **kho biểu mẫu in chuẩn** của ứng dụng. Mỗi file JSON là một biểu mẫu; ứng dụng tự đọc khi khởi động và tự tạo lại các mẫu gốc nếu thiếu file.

- Quản lý trực tiếp trên web: **Biểu mẫu in** (menu Trợ giúp & Tài khoản, chỉ dành cho Admin).
- Có thể backup / commit thư mục này như mã nguồn. Không cần sửa DB khi thêm mẫu.
- Ứng dụng ưu tiên file trong thư mục này; file mặc định được nhúng trong build làm bản khôi phục.

## Cấu trúc file

```json
{
  "id": "bien-lai-chuan",
  "name": "Biên lai thanh toán chuẩn",
  "description": "Mô tả ngắn hiển thị trên trang quản lý",
  "kind": "BienLai",
  "paperWidthMm": 80,
  "version": 1,
  "enabled": true,
  "isDefault": true,
  "blocks": [ /* danh sách khối bố cục, xem bên dưới */ ]
}
```

| Trường | Ý nghĩa |
| --- | --- |
| `id` | Định danh duy nhất, chữ thường/số/gạch ngang, 2–64 ký tự. **Không đổi id** sau khi tạo. |
| `name` | Tên hiển thị (tối đa 120 ký tự). |
| `kind` | Loại chứng từ: `BienLai`, `PhieuTamTinh`, `PhieuThu`, `PhieuChi`, `BaoCaoA4`. |
| `paperWidthMm` | Khổ giấy: `58` hoặc `80` cho máy in nhiệt; `210` cho báo cáo A4. |
| `enabled` | `false` để tạm ẩn mẫu. Không thể tắt mẫu đang là mặc định. |
| `isDefault` | Mẫu dùng khi in thật. Mỗi loại có đúng **một** mẫu mặc định. |
| `version` | Số phiên bản do người dùng tự tăng khi sửa lớn. |
| `blocks` | Danh sách khối, ít nhất một khối. |

## Cú pháp biến

- Trong chuỗi: `{{ten.bien}}`, ví dụ `"SỐ: {{document.code}}"`.
- Trong khối `field` / `total`: dùng tên biến trần ở `variable`, ví dụ `"variable": "document.total"`.
- Điều kiện hiển thị: `"when": "document.note"` — khối chỉ hiện khi biến có giá trị (không rỗng, không `false`, không `0`).
- Biến không tồn tại sẽ được thay bằng chuỗi rỗng.

Trang sửa biểu mẫu liệt kê đầy đủ biến khả dụng theo từng loại chứng từ; bấm vào biến để copy.

## Loại khối

| `type` | Trường chính | Ghi chú |
| --- | --- | --- |
| `text` | `text`, `align` (left/center/right), `size`, `bold`, `gap` | Tiêu đề, đoạn văn. Hỗ trợ `\n`. |
| `field` | `label`, `variable`, `size`, `gap` | Dòng “Nhãn: giá trị”, tự ẩn nếu giá trị rỗng. |
| `row` | `left`, `right`, `size`, `rightSize`, `boldLeft`, `boldRight` | Hai cột trái/phải trên một dòng. |
| `divider` | `style` (solid/dashed/dotted), `gap` | Đường kẻ ngang. |
| `space` | `height` | Khoảng trống dọc (pt). |
| `box` | `blocks` (mảng khối con), `gap` | Khung viền chứa khối con. |
| `items` | `headerLeft`, `headerMiddle`, `headerRight`, `emptyText`, `size` | Bảng dịch vụ: nội dung, số lượng, thành tiền. |
| `total` | `label`, `variable`, `size`, `amountSize`, `style`, `gap` | Dòng tổng tiền, có đường kẻ trên/dưới. |
| `signature` | `leftTitle`, `leftNote`, `rightTitle`, `rightNote`, `size` | Hai ô chữ ký. |
| `table` | `size` | Bảng dữ liệu động, dùng cho báo cáo A4. |

`size`/`gap`/`height` tính theo pt cho bản A4; với ảnh nhiệt, kích thước được co theo độ phân giải đầu in (576 dots cho 80mm, 384 dots cho 58mm).

## Nguyên tắc vận hành

1. Mỗi loại chứng từ luôn có đúng một mẫu mặc định; đặt mặc định mới sẽ tự bỏ mặc định cũ.
2. Không thể xóa/tắt mẫu mặc định hay xóa mẫu cuối cùng của một loại.
3. Nút **Khôi phục** ghi đè file hiện tại bằng bản gốc nhúng trong ứng dụng.
4. Sửa JSON sai sẽ bị từ chối khi lưu và file lỗi hiển thị cảnh báo trên trang quản lý.
5. Bản in nhiệt không mở hộp thoại in của trình duyệt; lệnh in gửi thẳng tới máy in đã cấu hình.
6. Mẫu A4 xem trước/in qua trình duyệt (khổ A4, lề 14–15mm).

## Mẫu có sẵn

| File | Loại | Khổ | Mặc định |
| --- | --- | --- | --- |
| `bien-lai-chuan.json` | Biên lai thanh toán | 80mm | Có |
| `bien-lai-rut-gon.json` | Biên lai rút gọn | 58mm | Không |
| `phieu-tam-tinh-chuan.json` | Phiếu tính tiền / tạm tính | 80mm | Có |
| `phieu-thu-chuan.json` | Phiếu thu tiền | 80mm | Có |
| `phieu-chi-chuan.json` | Phiếu chi tiền | 80mm | Có |
| `bao-cao-a4-chuan.json` | Báo cáo quản trị A4 | 210mm | Có |
