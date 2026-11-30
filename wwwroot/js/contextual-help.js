// @ts-nocheck
(function () {
    const PAGE_GUIDES = {
        'home:index': {
            title: 'Dashboard Tổng Quan',
            role: 'Tất cả vai trò',
            summary: 'Theo dõi nhanh công suất phòng, số lượt nhận/trả trong ngày, doanh thu thực thu và cảnh báo đối soát theo đúng quyền của tài khoản đang đăng nhập.',
            steps: [
                'Quan sát hàng thẻ KPI phía trên để nắm ngay số phòng Trống/Sẵn sàng, Đang có khách, Chờ dọn và Bảo trì.',
                'Xem khung "Sơ đồ phòng nhanh" ở giữa để kiểm tra nhanh tình trạng các phòng tiêu biểu hoặc bấm "Mở sơ đồ phòng đầy đủ".',
                'Sử dụng cột "Thao tác nhanh" bên phải để đi thẳng tới nghiệp vụ chính trong ca trực của bạn.'
            ],
            tip: 'Ngày nghiệp vụ (BusinessDate) tính từ 06:00 sáng hôm nay đến 05:59 sáng hôm sau để phù hợp khách lưu trú qua đêm.',
            sectionUrl: '/HuongDan#sec-quy-trinh-ca',
            tour: [
                { selector: '.page-banner', title: 'Thông tin ca & Ngày nghiệp vụ', text: 'Hiển thị ngày nghiệp vụ hiện tại (tính từ 06:00 sáng) và vai trò của tài khoản đang đăng nhập.' },
                { selector: '.app-content .row.g-3.mb-3', title: 'Chỉ số vận hành thời gian thực', text: 'Tổng hợp tức thời số lượng phòng theo từng trạng thái, doanh thu và cảnh báo đang mở.' },
                { selector: '.app-content .col-xl-8 .app-card', title: 'Sơ đồ phòng rút gọn', text: 'Xem nhanh hiện trạng các phòng. Bấm "Mở sơ đồ phòng đầy đủ" để thực hiện Nhận phòng hoặc đổi trạng thái.' },
                { selector: '.app-content .col-xl-4 .app-card', title: 'Lối tắt thao tác nhanh', text: 'Truy cập ngay các chức năng thường dùng nhất theo vai trò của bạn.' },
                { selector: '.app-sidebar', title: 'Menu điều hướng phân hệ', text: 'Thanh menu tự động hiển thị đúng các chức năng mà tài khoản của bạn được cấp quyền.' }
            ]
        },
        'phong:index': {
            title: 'Sơ Đồ Phòng & Trạng Thái',
            role: 'Lễ tân • Buồng phòng • Admin',
            summary: 'Trung tâm điều phối phòng theo tầng: tìm phòng trống, nhận phòng nhanh (Check-in), xem phiếu tiền khách đang ở và cập nhật vệ sinh/bảo trì.',
            steps: [
                'Dùng thanh lọc phía trên để lọc nhanh theo Số phòng, Loại phòng hoặc Trạng thái (VD: Sẵn sàng đón khách, Chờ dọn phòng).',
                'Với phòng Trống / Sẵn sàng / Đã đặt: Lễ tân bấm nút "Nhận phòng" ngay trên thẻ phòng để làm thủ tục Check-in.',
                'Với phòng Chờ dọn / Đang vệ sinh: bấm đổi trạng thái sang "Sẵn sàng đón khách" ngay sau khi dọn xong.',
                'Bấm "Lịch sử đổi trạng thái" ở góc phải tiêu đề nếu cần tra cứu ai vừa cập nhật trạng thái phòng.'
            ],
            tip: 'Nhân viên Buồng phòng chỉ thấy trạng thái phòng để dọn dẹp, toàn bộ họ tên và thông tin khách lưu trú được ẩn bảo mật.',
            sectionUrl: '/HuongDan#sec-trang-thai-phong',
            tour: [
                { selector: '.page-banner', title: 'Thanh công cụ Sơ đồ phòng', text: 'Xem lịch sử đổi trạng thái của toàn bộ phòng hoặc thêm phòng mới (dành cho Admin).' },
                { selector: '#phongFilterForm', title: 'Bộ lọc phòng tức thời', text: 'Tìm nhanh phòng theo số phòng, hạng phòng hoặc lọc riêng các phòng Sẵn sàng đón khách / Chờ dọn.' },
                { selector: '.app-card .border-top', title: 'Thống kê nhanh 8 trạng thái', text: 'Đếm số lượng phòng hiện tại ở từng trạng thái màu sắc để nắm công suất ngay lập tức.' },
                { selector: '.row.g-3 .app-card.border-start', title: 'Thẻ phòng trực quan', text: 'Mỗi thẻ hiển thị số phòng, bảng giá, trạng thái màu sắc và các nút Nhận phòng / Phiếu tiền / Đổi trạng thái.' }
            ]
        },
        'datphong:index': {
            title: 'Quản Lý Đặt Phòng (Booking)',
            role: 'Lễ tân & Admin',
            summary: 'Quản lý khách đặt trước 1 hoặc nhiều phòng qua điện thoại, Zalo, OTA hoặc trực tiếp; ghi nhận tiền cọc và chuyển sang Nhận phòng.',
            steps: [
                'Bấm nút "+ Tạo phiếu đặt phòng" ở góc phải trên cùng, chọn khách hàng hoặc nhập tên + SĐT khách mới.',
                'Chọn giờ nhận - trả dự kiến, tích chọn 1 hoặc nhiều phòng muốn giữ và nhập Tiền cọc (nếu có).',
                'Khi khách đến quầy: tìm phiếu đặt trong bảng và bấm nút xanh "Nhận phòng" cạnh số phòng tương ứng.',
                'Nếu khách báo hủy khi chưa nhận phòng: bấm "Hủy phiếu" và nhập lý do hủy rõ ràng.'
            ],
            tip: 'Nếu thu tiền cọc bằng Tiền mặt, bạn cần mở Ca thu ngân trước. Tiền cọc sẽ tự động khấu trừ vào Folio khi khách Check-in.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.js-open-create-datphong', title: 'Tạo phiếu đặt phòng mới', text: 'Bấm vào đây để giữ trước 1 hoặc nhiều phòng cho khách và ghi nhận tiền đặt cọc.' },
                { selector: '#datPhongFilterForm', title: 'Tra cứu Booking', text: 'Tìm nhanh theo mã đặt phòng, tên khách, số điện thoại hoặc lọc các phiếu đang "Chờ nhận phòng".' },
                { selector: '.table-responsive', title: 'Danh sách & Nhận phòng từ Booking', text: 'Tại cột "Các phòng đặt", bấm nút xanh "Nhận phòng" ngay khi khách tới quầy để chuyển sang lưu trú.' }
            ]
        },
        'luutru:index': {
            title: 'Quản Lý Lưu Trú & Check-in/Out',
            role: 'Lễ tân & Admin',
            summary: 'Theo dõi toàn bộ lượt khách đang ở và đã trả phòng, kiểm tra công nợ Folio, thực hiện Đổi phòng hoặc Trả phòng (Check-out).',
            steps: [
                'Dùng bộ lọc để xem riêng các phòng "Đang lưu trú" hoặc lọc theo tiêu chí Có/Không xuất hóa đơn.',
                'Bấm "Phiếu tiền" trên dòng khách để thêm nước uống, phụ thu quá giờ hoặc thu tiền thanh toán.',
                'Nếu khách muốn chuyển phòng khác: bấm "Đổi phòng", chọn phòng mới và ghi rõ lý do.',
                'Khi khách trả chìa khóa: kiểm tra cột Công nợ Folio = 0đ rồi bấm nút đỏ "Trả phòng".'
            ],
            tip: 'Mọi lượt khách vào ở (kể cả thuê theo giờ không lấy hóa đơn) đều bắt buộc tạo Lưu trú để tránh cảnh báo đối soát.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.page-banner a.btn-warning', title: 'Check-in nhanh từ Sơ đồ phòng', text: 'Chuyển nhanh sang Sơ đồ phòng để chọn phòng trống và làm thủ tục nhận phòng cho khách mới.' },
                { selector: '#luuTruFilterForm', title: 'Lọc hồ sơ lưu trú', text: 'Tra cứu theo số phòng, tên khách, trạng thái đang ở/đã trả hoặc trạng thái xuất hóa đơn.' },
                { selector: '.table-responsive', title: 'Thao tác Phiếu tiền • Đổi phòng • Trả phòng', text: 'Theo dõi công nợ ngay trên bảng và bấm Phiếu tiền, Đổi phòng hoặc Trả phòng trên từng lượt lưu trú.' }
            ]
        },
        'luutru:nhanphong': {
            title: 'Thủ Tục Nhận Phòng (Check-in)',
            role: 'Lễ tân & Admin',
            summary: 'Đăng ký thông tin thuê phòng, người đại diện, ảnh chụp CCCD 2 mặt và danh sách khách ở cùng trước khi giao phòng.',
            steps: [
                'Ở khung "1. Thông Tin Thuê Phòng": chọn Hình thức thuê (Theo giờ / Qua đêm / Theo ngày), số người ở và giờ trả dự kiến.',
                'Tích chọn "Khách yêu cầu xuất hóa đơn" nếu khách cần xuất hóa đơn.',
                'Ở khung "2. Người Đại Diện": chọn khách quen có sẵn hoặc nhập mới Họ tên, SĐT, số CCCD kèm ảnh CCCD mặt trước/mặt sau.',
                'Nếu phòng có từ 2 khách trở lên: điền thêm thông tin khách ở cùng ở cột bên phải rồi bấm Xác nhận Check-in.'
            ],
            tip: 'Hệ thống cảnh báo khi số người ở vượt sức chứa tiêu chuẩn của loại phòng (hỗ trợ xác nhận cho trẻ em/người đi cùng) và tự khởi tạo Folio ngay khi lưu.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.page-banner', title: 'Bảng giá niêm yết của phòng', text: 'Đối chiếu nhanh giá Giờ, Qua đêm, Theo ngày và Phụ thu quá giờ của phòng đang làm thủ tục.' },
                { selector: '#nhanPhongForm .col-lg-5 .app-card:first-child', title: 'Bước 1: Chọn hình thức thuê', text: 'Chọn thuê Theo giờ, Qua đêm hoặc Theo ngày; đơn giá sẽ tự động điền theo bảng giá chuẩn.' },
                { selector: '#nhanPhongForm .col-lg-5 .app-card:nth-child(2)', title: 'Bước 2: Khách đại diện & CCCD', text: 'Chọn khách cũ hoặc nhập thông tin khách mới kèm ảnh chụp CCCD 2 mặt.' },
                { selector: '#nhanPhongForm .col-lg-7', title: 'Bước 3: Khách ở cùng & Hoàn tất', text: 'Khai báo khách đi cùng (nếu có) và bấm nút xác nhận Nhận phòng ở cuối biểu mẫu.' }
            ]
        },
        'phieutinhtien:index': {
            title: 'Danh Sách Phiếu Tính Tiền',
            role: 'Lễ tân & Admin',
            summary: 'Tra cứu toàn bộ phiếu tính tiền của khách đang lưu trú và lịch sử các phiếu đã quyết toán, kiểm soát các phiếu còn công nợ.',
            steps: [
                'Lọc theo trạng thái Folio (Đang mở / Đã quyết toán) hoặc tìm theo số phòng, tên khách.',
                'Quan sát cột "Còn nợ" màu đỏ để nhận biết các phòng chưa thanh toán đủ.',
                'Bấm "Chi tiết / Thu tiền" để mở màn hình cập nhật dịch vụ, phụ thu và ghi nhận thanh toán.'
            ],
            tip: 'Sau khi khách Check-out và công nợ bằng 0đ, Folio sẽ tự động khóa chỉnh sửa để bảo toàn dữ liệu kế toán.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.page-banner', title: 'Quản lý tập trung Folio', text: 'Mỗi lượt lưu trú có duy nhất 1 Phiếu tính tiền (Folio) theo dõi mọi khoản thu chi.' },
                { selector: '.app-card', title: 'Bảng đối chiếu chi phí & công nợ', text: 'Kiểm tra Tổng chi phí, Đã thu, Còn nợ và mở chi tiết từng phòng để thao tác thu ngân.' }
            ]
        },
        'phieutinhtien:chitiet': {
            title: 'Chi Tiết Phiếu Tính Tiền',
            role: 'Lễ tân & Admin',
            summary: 'Ghi nhận dịch vụ phát sinh (nước uống, giặt ủi), phụ thu quá giờ, giảm giá/điều chỉnh và thu tiền thanh toán cho phòng.',
            steps: [
                'Kiểm tra 3 thẻ tổng kết trên cùng: Tổng chi phí phát sinh — Tổng tiền đã thu — Còn phải thu (Công nợ).',
                'Khung trái trên: chọn Loại dòng (Dịch vụ / Phụ thu quá giờ / Giảm giá...), nhập số lượng và bấm "Ghi vào Folio".',
                'Khung trái dưới: nhập số tiền khách thanh toán, chọn Tiền mặt / Chuyển khoản / Thẻ để ghi nhận thu tiền.',
                'Khi khách rời đi và Còn phải thu = 0đ: bấm nút đỏ "Trả phòng (Check-out)" ở góc phải trên cùng.'
            ],
            tip: 'Giảm giá hoặc Điều chỉnh doanh thu bắt buộc nhập Lý do. Khoản điều chỉnh > 200.000đ chỉ tài khoản Admin mới được phép duyệt.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.row.g-3.mb-3', title: '3 chỉ số tài chính của phòng', text: 'Theo dõi tức thời Tổng chi phí, Tổng đã thu và Số tiền còn phải thu trước khi cho khách trả phòng.' },
                { selector: '#themDongFolioForm', title: 'Thêm Dịch vụ / Phụ thu / Giảm giá', text: 'Chọn nước uống, phụ thu quá giờ hoặc giảm giá để cộng/trừ trực tiếp vào hóa đơn phòng.' },
                { selector: '.col-lg-7, .col-12:last-child', title: 'Chi tiết các dòng phí & Lịch sử thu tiền', text: 'Mọi khoản phí phát sinh và từng lần thu/hoàn tiền đều được liệt kê minh bạch theo thời gian.' }
            ]
        },
        'cathungan:index': {
            title: 'Ca Thu Ngân & Quỹ Tiền Mặt',
            role: 'Lễ tân & Admin',
            summary: 'Quản lý tiền mặt đầu ca, theo dõi tiền mặt thu/chi phát sinh trong ca và chốt bàn giao két tiền cuối ca trực.',
            steps: [
                'Đầu ca: nhập "Quỹ tiền mặt đầu ca" thực tế nhận bàn giao và bấm "Mở ca thu ngân".',
                'Trong ca: hệ thống tự động tính "Tiền mặt dự kiến trong két" sau mỗi lần thu tiền mặt hoặc hoàn tiền mặt.',
                'Cuối ca: bấm "Chốt ca & Bàn giao quỹ", đếm tiền mặt thực tế trong ngăn kéo và nhập số tiền kiểm đếm để khóa ca.'
            ],
            tip: 'Lễ tân chỉ mở/đóng ca của chính mình. Nếu ca trước quên đóng ca (ca treo), Admin có thể đóng hộ kèm ghi chú lý do.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.col-lg-4 .ops-panel', title: 'Trạng thái ca của bạn', text: 'Thực hiện Mở ca đầu giờ trực, xem số tiền mặt dự kiến hiện có trong két và Chốt ca khi hết giờ.' },
                { selector: '.col-lg-8 .ops-panel', title: 'Lịch sử đối soát các ca', text: 'Theo dõi thời gian mở/đóng, tiền đầu ca, dự kiến, thực tế kiểm đếm và chênh lệch thừa/thiếu.' }
            ]
        },
        'khachhang:index': {
            title: 'Hồ Sơ Khách Hàng & CCCD',
            role: 'Lễ tân & Admin',
            summary: 'Lưu trữ danh sách khách lưu trú và ảnh giấy tờ tùy thân 2 mặt, đồng thời bảo vệ thông tin nhạy cảm (PII) theo quy định.',
            steps: [
                'Cột trái: nhập Họ tên, SĐT, số CCCD/Hộ chiếu và tải ảnh chụp 2 mặt để tạo trước hồ sơ khách.',
                'Cột phải: tìm kiếm khách quen theo tên/SĐT, cập nhật thông tin hoặc xem chi tiết giấy tờ khi được phép.'
            ],
            tip: 'Sau khi khách đã Check-out, số CCCD đầy đủ sẽ tự động được che (mask) đối với Lễ tân; mọi lượt mở xem CCCD gốc đều lưu nhật ký.',
            sectionUrl: '/HuongDan#sec-phan-quyen-bao-mat',
            tour: [
                { selector: '#createKhachHangForm', title: 'Tiếp nhận hồ sơ khách mới', text: 'Nhập thông tin khách và tải ảnh CCCD mặt trước/mặt sau (hỗ trợ JPG, PNG, WEBP tối đa 5MB).' },
                { selector: '.col-lg-8 .app-card', title: 'Danh sách & Bảo mật CCCD', text: 'Tra cứu nhanh khách hàng. Dữ liệu số giấy tờ được tự động che bảo mật theo trạng thái lưu trú.' }
            ]
        },
        'canhbao:vesinh': {
            title: 'Vệ Sinh Buồng Phòng & Báo Bất Thường',
            role: 'Buồng phòng & Admin',
            summary: 'Giao diện 1 chạm giúp nhân viên Buồng phòng cập nhật tiến độ dọn phòng và gửi cảnh báo khi phát hiện phòng có dấu hiệu bất thường.',
            steps: [
                'Xem thẻ đỏ "Chờ dọn phòng" hoặc lọc theo Tầng đang phụ trách để ưu tiên dọn các phòng khách vừa trả.',
                'Khi vào dọn: bấm "Bắt đầu dọn". Khi hoàn tất sạch sẽ: bấm "Đã dọn xong" để mở bán phòng cho Lễ tân.',
                'Nếu phòng báo Trống nhưng thấy có người ở hoặc dấu hiệu đã sử dụng: bấm ngay "+ Báo phòng bất thường".'
            ],
            tip: 'Cảnh báo bất thường từ Buồng phòng được chuyển thẳng tới Admin kiểm tra, không nhân viên nào có thể tự ý xóa.',
            sectionUrl: '/HuongDan#sec-buong-phong',
            tour: [
                { selector: '.js-open-report-anomaly', title: 'Báo cáo phòng bất thường', text: 'Bấm ngay nút này nếu phát hiện phòng báo Trống trên phần mềm nhưng thực tế có người ở hoặc đồ đạc xáo trộn.' },
                { selector: '#veSinhFilterForm', title: 'Lọc theo Tầng & Trạng thái', text: 'Chọn tầng bạn phụ trách hoặc lọc riêng các phòng "Chờ dọn phòng" để xử lý lần lượt.' },
                { selector: '.col-lg-7 .ops-panel', title: 'Cập nhật vệ sinh 1 chạm', text: 'Bấm "Bắt đầu dọn" khi vào phòng và "Đã dọn xong" ngay khi phòng sẵn sàng đón khách mới.' }
            ]
        },
        'canhbao:index': {
            title: 'Trung Tâm Cảnh Báo Đối Soát',
            role: 'Admin (Xử lý) & Lễ tân (Xem)',
            summary: 'Phát hiện tự động và tập trung mọi sai lệch giữa trạng thái phòng vật lý, hồ sơ lưu trú (Stay) và công nợ Folio.',
            steps: [
                'Admin có thể bấm "Quét đối soát hệ thống ngay" để rà soát toàn bộ phòng, thời hạn trả phòng và số dư Folio tức thời.',
                'Lọc danh sách cảnh báo theo Loại cảnh báo hoặc trạng thái "Đang mở" để ưu tiên xử lý mức độ Cao trước.',
                'Sau khi kiểm tra thực tế, Admin bấm xử lý / đóng cảnh báo kèm ghi chú xác minh.'
            ],
            tip: 'Cảnh báo do hệ thống sinh có thể tự đóng khi khắc phục xong nguyên nhân, riêng cảnh báo từ Buồng phòng bắt buộc Admin xác minh.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '.page-banner', title: 'Quét đối soát chủ động', text: 'Admin bấm "Quét đối soát hệ thống ngay" bất kỳ lúc nào để phát hiện lệch phòng hoặc quá giờ trả.' },
                { selector: '#canhBaoFilterForm', title: 'Phân loại cảnh báo', text: 'Lọc theo 5 nhóm sai lệch nghiệp vụ và trạng thái xử lý.' },
                { selector: '.table-responsive', title: 'Danh sách cảnh báo chi tiết', text: 'Xem phòng vi phạm, người báo, thời điểm phát sinh và kết quả xử lý của Admin.' }
            ]
        },
        'baocao:index': {
            title: 'Kiểm Tra Đột Xuất & Báo Cáo Quản Trị',
            role: 'Chỉ Admin',
            summary: 'Công cụ kiểm soát nội bộ dành riêng cho Chủ khách sạn: đối chiếu hiện trạng từng phòng ngay lúc kiểm tra, doanh thu ca và chống thất thoát.',
            steps: [
                'Chọn khoảng thời gian Từ ngày - Đến ngày để tổng hợp doanh thu phát sinh, thực thu, hoàn tiền và áp cọc.',
                'Tab 1 (Kiểm tra đột xuất phòng): cầm bảng này đi kiểm tra thực tế từng tầng hoặc bấm "In biên bản kiểm tra".',
                'Tab 2 & Tab 3: rà soát chênh lệch các ca thu ngân, các lượt lưu trú Không xuất hóa đơn và mọi dòng Giảm giá/Điều chỉnh.'
            ],
            tip: 'Các dòng tô đỏ/vàng ở Tab 1 chỉ ra ngay phòng đang lệch đối soát hoặc đã quá giờ trả dự kiến cần kiểm tra ngay.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '#btnPrintBaoCao', title: 'In biên bản kiểm tra đột xuất', text: 'Xuất bản in sạch đẹp để đối chiếu trực tiếp hiện trạng các tầng phòng với dữ liệu trên máy.' },
                { selector: '#baoCaoTabs', title: '3 góc nhìn kiểm soát chuyên sâu', text: 'Chuyển đổi giữa Kiểm tra đột xuất phòng, Doanh thu & Ca thu ngân, và Kiểm soát chống thất thoát.' },
                { selector: '.tab-content', title: 'Bảng dữ liệu đối soát chi tiết', text: 'Làm nổi bật bằng màu sắc các phòng bất thường, quá giờ trả hoặc các giao dịch điều chỉnh nhạy cảm.' }
            ]
        },
        'adminusers:index': {
            title: 'Quản Lý Tài Khoản & Phân Quyền',
            role: 'Chỉ Admin',
            summary: 'Cấp tài khoản nhân viên mới, phân vai trò (Admin / Receptionist / Housekeeping), đặt lại mật khẩu hoặc khóa tài khoản.',
            steps: [
                'Cột trái: nhập Username viết liền không dấu, chọn Vai trò chính và bấm "Khởi tạo User".',
                'Cột phải: dùng các nút thao tác trên từng dòng để Đổi vai trò, Reset mật khẩu hoặc Khóa/Mở khóa tài khoản.'
            ],
            tip: 'Ngay khi Admin đổi vai trò hoặc khóa tài khoản, phiên đăng nhập hiện tại của nhân viên đó sẽ bị đăng xuất tức thì nhờ SecurityStamp.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '#createUserForm', title: 'Cấp tài khoản nhân sự mới', text: 'Tạo nhanh tài khoản với mật khẩu khởi tạo mặc định và gán đúng vai trò công việc.' },
                { selector: '.col-lg-8 .ops-panel', title: 'Quản trị quyền & Trạng thái hoạt động', text: 'Theo dõi lần đăng nhập cuối, đổi quyền, đặt lại mật khẩu hoặc khóa nhân sự nghỉ việc chỉ với 1 cú nhấp.' }
            ]
        },
        'loaiphong:index': {
            title: 'Danh Mục Loại Phòng & Bảng Giá',
            role: 'Admin (Quản lý) & Lễ tân (Tra cứu)',
            summary: 'Thiết lập các hạng phòng cùng 4 đơn giá tiêu chuẩn (Giá giờ, Qua đêm, Theo ngày, Phụ thu quá giờ) và sức chứa tối đa.',
            steps: [
                'Admin điền thông tin hạng phòng mới ở khung bên trái và bấm "Tạo loại phòng".',
                'Lễ tân tra cứu nhanh đơn giá niêm yết và số khách tối đa của từng hạng phòng ở bảng danh sách.'
            ],
            tip: 'Cần tạo ít nhất 1 Loại phòng trước khi thêm các số phòng cụ thể trong mục Quản lý danh mục phòng.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '.page-banner', title: 'Bảng giá niêm yết theo hạng phòng', text: 'Đơn giá cấu hình tại đây sẽ tự động áp dụng khi Lễ tân làm thủ tục Đặt phòng và Nhận phòng.' },
                { selector: '.table-responsive', title: 'Danh sách hạng phòng & 4 khung giá', text: 'Hiển thị rõ Giá giờ, Giá qua đêm, Giá ngày, Phụ thu quá giờ và số khách tối đa.' }
            ]
        },
        'dichvu:index': {
            title: 'Danh Mục Dịch Vụ & Phụ Thu',
            role: 'Admin (Quản lý) & Lễ tân (Tra cứu)',
            summary: 'Quản lý bảng giá đồ uống, ăn nhẹ, giặt ủi và phụ thu để Lễ tân chọn nhanh chính xác khi ghi vào Folio.',
            steps: [
                'Admin thêm mặt hàng/dịch vụ mới theo nhóm, đơn vị tính và đơn giá niêm yết.',
                'Khi mặt hàng tạm hết hoặc ngừng bán, chuyển trạng thái sang "Ngưng hoạt động".'
            ],
            tip: 'Chuẩn hóa danh mục dịch vụ giúp Lễ tân thao tác nhanh và tránh nhập nhầm đơn giá trên Folio.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '.page-banner', title: 'Danh mục hàng hóa & dịch vụ phòng', text: 'Cung cấp dữ liệu chọn nhanh trong màn hình Phiếu tính tiền (Folio).' },
                { selector: '.table-responsive', title: 'Bảng giá dịch vụ niêm yết', text: 'Tra cứu hoặc cập nhật đơn giá theo nhóm Đồ uống & Ăn nhẹ, Giặt ủi và Phụ thu.' }
            ]
        },
        'nhatky:index': {
            title: 'Nhật Ký Hoạt Động Hệ Thống',
            role: 'Chỉ Admin',
            summary: 'Lưu vết kiểm toán (Audit Log) bất biến cho mọi thao tác nhạy cảm về đặt phòng, lưu trú, thu hoàn tiền và điều chỉnh doanh thu.',
            steps: [
                'Chọn khoảng ngày, Phân hệ (Đặt phòng, Lưu trú, Chi phí & Điều chỉnh, Thu/Hoàn tiền, Ca thu ngân) hoặc tên nhân viên.',
                'Kiểm tra các dòng nhãn đỏ (HuyDatPhong, HoanTien, DieuChinhDoanhThu) để rà soát các giao dịch nhạy cảm.'
            ],
            tip: 'Dữ liệu nhật ký chỉ cho phép tra cứu, không ai có quyền chỉnh sửa hay xóa bỏ lịch sử đã ghi.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: 'form.row.g-2', title: 'Bộ lọc truy vết đa chiều', text: 'Lọc chính xác theo thời gian, phân hệ nghiệp vụ, tài khoản nhân viên thực hiện và từ khóa nội dung.' },
                { selector: '.table-responsive', title: 'Dòng thời gian hành động bất biến', text: 'Các thao tác nhạy cảm như Hoàn tiền, Hủy đặt phòng, Điều chỉnh doanh thu được tô nổi bật màu đỏ.' }
            ]
        },
        'account:changepassword': {
            title: 'Đổi Mật Khẩu Cá Nhân',
            role: 'Tất cả nhân viên',
            summary: 'Cập nhật mật khẩu bảo mật riêng cho tài khoản của bạn.',
            steps: [
                'Nhập mật khẩu hiện tại, mật khẩu mới và xác nhận lại mật khẩu mới.',
                'Sau khi đổi mật khẩu thành công, hệ thống làm mới mã bảo mật để vô hiệu hóa các phiên đăng nhập cũ trên thiết bị khác.'
            ],
            tip: 'Không chia sẻ tài khoản cá nhân cho người khác vì mọi giao dịch tiền mặt và nhật ký đều gắn với tên tài khoản đăng nhập.',
            sectionUrl: '/HuongDan#sec-phan-quyen-bao-mat',
            tour: [
                { selector: '.app-card, form', title: 'Biểu mẫu đổi mật khẩu an toàn', text: 'Thay đổi mật khẩu định kỳ để bảo vệ quyền hạn và ca thu ngân cá nhân của bạn.' }
            ]
        },
        'huongdan:index': {
            title: 'Trung Tâm Hướng Dẫn Sử Dụng',
            role: 'Tất cả nhân viên',
            summary: 'Trang cẩm nang toàn diện tích hợp bộ lọc vai trò, tìm kiếm không dấu và lối tắt đi thẳng vào từng màn hình thực tế.',
            steps: [
                'Gõ từ khóa bất kỳ (có dấu hoặc không dấu) vào ô Tìm kiếm để lọc ngay mục hướng dẫn cần xem.',
                'Bấm chọn nút Vai trò (Lễ tân / Buồng phòng / Admin) để chỉ hiển thị đúng phần việc của bạn.',
                'Sử dụng Mục lục bên trái để nhảy nhanh tới 7 chuyên đề hoặc bấm "In sổ tay" để xuất tài liệu giấy/PDF.'
            ],
            tip: 'Trên mọi màn hình khác, chỉ cần nhấn nút "? Hướng dẫn" trên thanh trên cùng (hoặc Alt + H) để mở trợ giúp ngữ cảnh.',
            sectionUrl: '/HuongDan',
            tour: [
                { selector: '#guideBanner', title: 'Thanh công cụ Sổ tay hướng dẫn', text: 'Bật dẫn hướng trực quan, mở rộng toàn bộ các mục chi tiết hoặc in sổ tay hướng dẫn ra giấy/PDF.' },
                { selector: '#guideFilterBar', title: 'Tìm kiếm thông minh & Lọc vai trò', text: 'Hỗ trợ tìm tiếng Việt có dấu lẫn không dấu, đồng thời lọc nội dung theo đúng vị trí công việc.' },
                { selector: '.guide-toc-sticky', title: 'Mục lục nhảy nhanh', text: 'Chuyển nhanh giữa Quy trình ca trực, 8 trạng thái phòng, Nghiệp vụ chi tiết và FAQ.' },
                { selector: '#sec-quy-trinh-ca', title: 'Lộ trình chuẩn kèm lối tắt mở màn hình', text: 'Mỗi bước đều gắn nút đi thẳng tới màn hình nghiệp vụ thật để bạn vừa xem vừa thực hành.' },
                { selector: '#openContextualHelpBtn', title: 'Nút Trợ giúp mọi lúc mọi nơi', text: 'Ở bất kỳ trang nào trong phần mềm, bấm nút "? Hướng dẫn" này để xem chỉ dẫn riêng cho trang đó!' }
            ]
        }
    };

    const FALLBACK_GUIDE = {
        title: 'Hướng Dẫn Màn Hình Hiện Tại',
        role: 'Nhân viên hệ thống',
        summary: 'Sử dụng thanh menu bên trái để chuyển phân hệ, thanh lọc phía trên bảng để tra cứu dữ liệu và các nút màu nổi bật để thực hiện thao tác chính.',
        steps: [
            'Kiểm tra tiêu đề trang (khung xanh dương trên cùng) để xác nhận phân hệ và các nút tạo mới nhanh.',
            'Sử dụng các ô tìm kiếm / bộ lọc ngay đầu bảng để thu hẹp dữ liệu cần xử lý.',
            'Mở Sổ tay Hướng dẫn đầy đủ nếu cần tra cứu quy trình phối hợp liên bộ phận.'
        ],
        tip: 'Mọi thông báo kết quả thành công hoặc cảnh báo lỗi đều hiển thị ở góc trên bên phải màn hình.',
        sectionUrl: '/HuongDan',
        tour: [
            { selector: '.app-sidebar', title: 'Menu điều hướng chính', text: 'Chọn các phân hệ chức năng phù hợp với vai trò được phân quyền của bạn.' },
            { selector: '.app-navbar', title: 'Thanh tác vụ trên cùng', text: 'Thu gọn menu, mở Trợ giúp nhanh (Alt + H), đổi mật khẩu hoặc đăng xuất ca làm việc.' },
            { selector: '.page-banner, .app-content', title: 'Khu vực làm việc chính', text: 'Thực hiện tra cứu, cập nhật trạng thái và xử lý nghiệp vụ trên dữ liệu thời gian thực.' }
        ]
    };

    function getCurrentKey(drawerEl) {
        if (!drawerEl) return '';
        const ctrl = (drawerEl.dataset.controller || '').toLowerCase();
        const act = (drawerEl.dataset.action || '').toLowerCase();
        return ctrl + ':' + act;
    }

    function resolveGuide(drawerEl) {
        const key = getCurrentKey(drawerEl);
        if (PAGE_GUIDES[key]) return PAGE_GUIDES[key];
        const ctrlOnly = key.split(':')[0] + ':index';
        return PAGE_GUIDES[ctrlOnly] || FALLBACK_GUIDE;
    }

    function populateHelpDrawer() {
        const drawerEl = document.getElementById('contextualHelpDrawer');
        if (!drawerEl) return;

        const guide = resolveGuide(drawerEl);
        const titleEl = document.getElementById('contextualHelpDrawerLabel');
        const roleEl = document.getElementById('helpDrawerRoleBadge');
        const summaryEl = document.getElementById('helpDrawerSummary');
        const stepsEl = document.getElementById('helpDrawerSteps');
        const tipEl = document.getElementById('helpDrawerTip');
        const fullLinkEl = document.getElementById('helpDrawerFullGuideLink');

        if (titleEl) titleEl.textContent = guide.title;
        if (roleEl) roleEl.textContent = guide.role;
        if (summaryEl) summaryEl.textContent = guide.summary;
        if (tipEl) tipEl.textContent = guide.tip;
        if (fullLinkEl && guide.sectionUrl) {
            fullLinkEl.setAttribute('href', guide.sectionUrl);
        }

        if (stepsEl) {
            stepsEl.innerHTML = '';
            guide.steps.forEach(function (stepText, idx) {
                const row = document.createElement('div');
                row.className = 'help-quick-step small';

                const badge = document.createElement('span');
                badge.className = 'guide-step-num';
                badge.textContent = String(idx + 1);

                const body = document.createElement('div');
                body.className = 'text-dark';
                body.textContent = stepText;

                row.appendChild(badge);
                row.appendChild(body);
                stepsEl.appendChild(row);
            });
        }
    }

    // =========================================================
    // Interactive Spotlight Tour Engine
    // =========================================================
    let activeSteps = [];
    let currentIndex = -1;
    let currentHighlightedEl = null;
    let popoverEl = null;
    let backdropFallbackEl = null;

    function isElementVisible(el) {
        if (!el) return false;
        const style = window.getComputedStyle(el);
        if (style.display === 'none' || style.visibility === 'hidden') return false;
        const rect = el.getBoundingClientRect();
        return rect.width > 0 && rect.height > 0;
    }

    function clearHighlight() {
        if (currentHighlightedEl) {
            currentHighlightedEl.classList.remove('hotel-tour-TargetActive');
            currentHighlightedEl = null;
        }
        if (backdropFallbackEl) {
            backdropFallbackEl.remove();
            backdropFallbackEl = null;
        }
    }

    function stopTour() {
        clearHighlight();
        if (popoverEl) {
            popoverEl.remove();
            popoverEl = null;
        }
        activeSteps = [];
        currentIndex = -1;
        document.removeEventListener('keydown', handleTourKeydown);
        window.removeEventListener('resize', repositionCurrentStep);
    }

    function positionPopover(targetEl) {
        if (!popoverEl) return;

        if (!targetEl) {
            popoverEl.style.top = '50%';
            popoverEl.style.left = '50%';
            popoverEl.style.transform = 'translate(-50%, -50%)';
            return;
        }

        popoverEl.style.transform = 'none';
        const rect = targetEl.getBoundingClientRect();
        const popRect = popoverEl.getBoundingClientRect();
        const margin = 14;
        const vw = window.innerWidth;
        const vh = window.innerHeight;

        let top = rect.bottom + margin;
        if (top + popRect.height > vh - 12) {
            top = rect.top - popRect.height - margin;
        }
        if (top < 12) {
            top = Math.max(12, Math.min(vh - popRect.height - 12, rect.top + 12));
        }

        let left = rect.left;
        if (left + popRect.width > vw - 12) {
            left = vw - popRect.width - 12;
        }
        if (left < 12) {
            left = 12;
        }

        popoverEl.style.top = Math.round(top) + 'px';
        popoverEl.style.left = Math.round(left) + 'px';
    }

    function renderStep(index) {
        if (index < 0 || index >= activeSteps.length) {
            stopTour();
            return;
        }

        currentIndex = index;
        clearHighlight();

        const step = activeSteps[index];
        const target = step.el;

        if (target) {
            target.scrollIntoView({ behavior: 'smooth', block: 'center', inline: 'nearest' });
            target.classList.add('hotel-tour-TargetActive');
            currentHighlightedEl = target;
        } else {
            backdropFallbackEl = document.createElement('div');
            backdropFallbackEl.className = 'hotel-tour-backdrop-fallback';
            backdropFallbackEl.addEventListener('click', stopTour);
            document.body.appendChild(backdropFallbackEl);
        }

        if (!popoverEl) {
            popoverEl = document.createElement('div');
            popoverEl.className = 'hotel-tour-popover';
            popoverEl.setAttribute('role', 'dialog');
            popoverEl.setAttribute('aria-live', 'polite');
            document.body.appendChild(popoverEl);
        }

        popoverEl.innerHTML = '';

        const header = document.createElement('div');
        header.className = 'd-flex justify-content-between align-items-center mb-2';

        const counter = document.createElement('span');
        counter.className = 'badge bg-primary-subtle text-primary-emphasis';
        counter.textContent = 'Bước ' + (index + 1) + ' / ' + activeSteps.length;

        const closeBtn = document.createElement('button');
        closeBtn.type = 'button';
        closeBtn.className = 'btn-close small';
        closeBtn.setAttribute('aria-label', 'Đóng hướng dẫn');
        closeBtn.addEventListener('click', stopTour);

        header.appendChild(counter);
        header.appendChild(closeBtn);

        const title = document.createElement('div');
        title.className = 'fw-bold text-dark mb-1';
        title.textContent = step.title;

        const desc = document.createElement('div');
        desc.className = 'small text-secondary mb-3';
        desc.textContent = step.text;

        const footer = document.createElement('div');
        footer.className = 'd-flex justify-content-between align-items-center gap-2';

        const skipBtn = document.createElement('button');
        skipBtn.type = 'button';
        skipBtn.className = 'btn btn-sm btn-link text-muted text-decoration-none px-0';
        skipBtn.textContent = 'Kết thúc';
        skipBtn.addEventListener('click', stopTour);

        const navGroup = document.createElement('div');
        navGroup.className = 'd-flex gap-2';

        if (index > 0) {
            const prevBtn = document.createElement('button');
            prevBtn.type = 'button';
            prevBtn.className = 'btn btn-sm btn-outline-secondary';
            prevBtn.textContent = '← Trước';
            prevBtn.addEventListener('click', function () {
                renderStep(currentIndex - 1);
            });
            navGroup.appendChild(prevBtn);
        }

        const nextBtn = document.createElement('button');
        nextBtn.type = 'button';
        nextBtn.className = 'btn btn-sm btn-primary fw-semibold';
        const isLast = index === activeSteps.length - 1;
        nextBtn.textContent = isLast ? 'Hoàn tất ✓' : 'Tiếp theo →';
        nextBtn.addEventListener('click', function () {
            if (isLast) {
                stopTour();
            } else {
                renderStep(currentIndex + 1);
            }
        });
        navGroup.appendChild(nextBtn);

        footer.appendChild(skipBtn);
        footer.appendChild(navGroup);

        popoverEl.appendChild(header);
        popoverEl.appendChild(title);
        popoverEl.appendChild(desc);
        popoverEl.appendChild(footer);

        window.setTimeout(function () {
            positionPopover(target);
        }, 180);
    }

    function repositionCurrentStep() {
        if (currentIndex >= 0 && currentIndex < activeSteps.length) {
            positionPopover(activeSteps[currentIndex].el);
        }
    }

    function handleTourKeydown(e) {
        if (e.key === 'Escape') {
            stopTour();
        } else if (e.key === 'ArrowRight') {
            if (currentIndex < activeSteps.length - 1) renderStep(currentIndex + 1);
        } else if (e.key === 'ArrowLeft') {
            if (currentIndex > 0) renderStep(currentIndex - 1);
        }
    }

    function startTourForCurrentPage() {
        stopTour();
        const drawerEl = document.getElementById('contextualHelpDrawer');
        const guide = resolveGuide(drawerEl);
        const rawSteps = guide.tour || FALLBACK_GUIDE.tour;

        const resolved = [];
        rawSteps.forEach(function (s) {
            const found = document.querySelector(s.selector);
            if (found && isElementVisible(found)) {
                resolved.push({ el: found, title: s.title, text: s.text });
            }
        });

        if (resolved.length === 0) {
            FALLBACK_GUIDE.tour.forEach(function (s) {
                const found = document.querySelector(s.selector);
                if (found && isElementVisible(found)) {
                    resolved.push({ el: found, title: s.title, text: s.text });
                }
            });
        }

        if (resolved.length === 0) {
            if (window.HotelToast) {
                window.HotelToast.show('Không có thành phần giao diện cần dẫn hướng trên màn hình này.', 'error');
            }
            return;
        }

        activeSteps = resolved;
        document.addEventListener('keydown', handleTourKeydown);
        window.addEventListener('resize', repositionCurrentStep);
        renderStep(0);
    }

    window.HotelGuideTour = {
        startForCurrentPage: startTourForCurrentPage,
        stop: stopTour
    };

    // Initialize Contextual Help Drawer & Keyboard Shortcut (Alt + H)
    populateHelpDrawer();

    const startContextualBtn = document.getElementById('btnStartContextualTour');
    if (startContextualBtn) {
        startContextualBtn.addEventListener('click', function () {
            const drawerEl = document.getElementById('contextualHelpDrawer');
            if (drawerEl && window.bootstrap) {
                const instance = window.bootstrap.Offcanvas.getInstance(drawerEl);
                if (instance) {
                    drawerEl.addEventListener('hidden.bs.offcanvas', function onHidden() {
                        drawerEl.removeEventListener('hidden.bs.offcanvas', onHidden);
                        startTourForCurrentPage();
                    });
                    instance.hide();
                    return;
                }
            }
            startTourForCurrentPage();
        });
    }

    document.addEventListener('keydown', function (e) {
        if (e.altKey && (e.key === 'h' || e.key === 'H')) {
            const drawerEl = document.getElementById('contextualHelpDrawer');
            if (drawerEl && window.bootstrap) {
                e.preventDefault();
                const instance = window.bootstrap.Offcanvas.getOrCreateInstance(drawerEl);
                instance.toggle();
            }
        }
    });
})();
