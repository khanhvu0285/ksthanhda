// @ts-nocheck
(function () {
    const PAGE_GUIDES = {
        'home:index': {
            title: 'Bảng Điều Khiển Tổng Quan',
            role: 'Tất cả vai trò',
            summary: 'Theo dõi nhanh công suất phòng, số lượt nhận/trả trong ngày, doanh thu thực thu và cảnh báo đối soát theo đúng quyền của tài khoản đang đăng nhập.',
            steps: [
                'Quan sát hàng thẻ KPI phía trên để nắm ngay số phòng Trống/Sẵn sàng, Đang có khách, Chờ dọn và Bảo trì.',
                'Xem khung "Sơ đồ phòng nhanh" để kiểm tra nhanh tình trạng các phòng tiêu biểu hoặc bấm "Mở sơ đồ phòng đầy đủ".',
                'Sử dụng khu vực "Thao tác nhanh" để đi thẳng tới nghiệp vụ chính trong ca trực của bạn.'
            ],
            tip: 'Ngày nghiệp vụ (BusinessDate) tính từ 06:00 sáng hôm nay đến 05:59 sáng hôm sau để khớp đặc thù lưu trú qua đêm.',
            sectionUrl: '/HuongDan#sec-quy-trinh-ca',
            tour: [
                { selector: '.dash-hero', title: 'Thông tin ca & Ngày nghiệp vụ', text: 'Hiển thị ngày nghiệp vụ hiện tại (tính từ 06:00 sáng), giờ hệ thống và vai trò tài khoản.' },
                { selector: '.dash-kpi-grid', title: 'Chỉ số vận hành thời gian thực', text: 'Tổng hợp tức thời số lượng phòng theo trạng thái, lượt nhận/trả và công suất phòng.' },
                { selector: '.dash-panel--rooms', title: 'Sơ đồ phòng rút gọn', text: 'Xem nhanh hiện trạng từng phòng. Bấm "Mở sơ đồ phòng đầy đủ" để nhận phòng hoặc thu tiền.' },
                { selector: '.dash-actions', title: 'Lối tắt thao tác nhanh', text: 'Truy cập ngay các chức năng thường dùng nhất theo vai trò của bạn.' },
                { selector: '.app-sidebar', title: 'Menu điều hướng phân hệ', text: 'Thanh menu tự động hiển thị đúng các chức năng mà tài khoản của bạn được cấp quyền.' }
            ]
        },
        'phong:index': {
            title: 'Sơ Đồ Phòng & Trạng Thái',
            role: 'Lễ tân • Buồng phòng • Trưởng bộ phận • Admin',
            summary: 'Trung tâm điều phối phòng theo tầng: lọc theo trạng thái, nhận phòng nhanh, bấm vào thẻ phòng xem khách & thời gian ở, hoặc bấm "Thu tiền / Trả phòng" để mở Phiếu tính tiền.',
            steps: [
                'Dùng thanh lọc phía trên hoặc các chip trạng thái để lọc nhanh theo Số phòng, Loại phòng, Trạng thái và chọn tab từng Tầng.',
                'Với phòng Trống / Sẵn sàng / Đã đặt: Lễ tân bấm nút "Nhận phòng" ngay trên thẻ phòng để làm thủ tục nhận phòng.',
                'Với phòng Đang có khách: bấm trực tiếp vào thẻ phòng để xem khách, ảnh CCCD, dịch vụ & thời gian đã ở; bấm "Thu tiền / Trả phòng" để vào Phiếu tính tiền.',
                'Với phòng Chờ dọn / Đang vệ sinh: bấm nút "Trạng thái" để chuyển sang "Sẵn sàng đón khách" ngay sau khi dọn xong.'
            ],
            tip: 'Quản lý danh mục thêm/sửa/xóa phòng nằm ở menu riêng "Quản lý danh mục phòng"; Buồng phòng không nhìn thấy thông tin khách lưu trú.',
            sectionUrl: '/HuongDan#sec-trang-thai-phong',
            tour: [
                { selector: '.pms-head', title: 'Tổng quan Sơ đồ phòng', text: 'Hiển thị tổng số phòng, số tầng, công suất và nút xem Lịch sử đổi trạng thái toàn bộ phòng.' },
                { selector: '#phongFilterForm', title: 'Bộ lọc phòng tức thời', text: 'Tìm nhanh theo số phòng, loại phòng hoặc trạng thái.' },
                { selector: '.pms-status-chips', title: 'Thống kê nhanh 8 trạng thái', text: 'Bấm trực tiếp vào từng chip màu sắc để lọc nhanh phòng Trống, Đang có khách, Chờ dọn...' },
                { selector: '.phong-room-card', title: 'Thẻ phòng trực quan', text: 'Phòng đang có khách cho phép bấm thẳng vào thẻ để xem chi tiết khách & dịch vụ, hoặc bấm "Thu tiền / Trả phòng" để mở Phiếu tính tiền.' }
            ]
        },
        'phong:quanly': {
            title: 'Quản Lý Danh Mục Phòng',
            role: 'Admin & Trưởng bộ phận',
            summary: 'Quản trị danh sách phòng vật lý của khách sạn (Số phòng, Tầng, Loại phòng, Giá áp dụng, Ghi chú) tách riêng khỏi Sơ đồ vận hành.',
            steps: [
                'Bấm "+ Thêm phòng mới" ở góc phải trên để khai báo phòng mới (chọn Số phòng, Tầng, Loại phòng và trạng thái ban đầu).',
                'Ở cột Thao tác trên từng dòng, rê chuột vào các nút icon để hiện tên và bấm Đổi trạng thái / Sửa phòng / Xóa phòng.',
                'Bấm "Xem Sơ đồ phòng" để quay về giao diện điều phối trực quan theo tầng.'
            ],
            tip: 'Cần tạo ít nhất 1 Loại phòng ở mục "Danh mục loại phòng" trước khi thêm phòng mới; phòng đã phát sinh lưu trú hoặc lịch sử trạng thái không thể xóa.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '.pms-head', title: 'Quản trị danh mục phòng', text: 'Thêm phòng mới, xem lịch sử trạng thái hoặc chuyển nhanh sang Sơ đồ phòng.' },
                { selector: '#phongFilterForm', title: 'Lọc danh sách phòng', text: 'Tra cứu nhanh theo số phòng, loại phòng và trạng thái hiện tại.' },
                { selector: '.pms-table-wrap', title: 'Bảng danh mục phòng', text: 'Hiển thị giá giờ / qua đêm / theo ngày theo từng phòng cùng các nút icon Đổi trạng thái, Sửa, Xóa (rê chuột để xem tên).' }
            ]
        },
        'datphong:index': {
            title: 'Quản Lý Đặt Phòng',
            role: 'Lễ tân • Trưởng bộ phận • Admin',
            summary: 'Quản lý phiếu đặt 1 hoặc nhiều phòng theo 2 chế độ: Chọn phòng cụ thể hoặc Đặt giữ chỗ (chưa xếp phòng); ghi nhận tiền cọc và chuyển sang Nhận phòng.',
            steps: [
                'Bấm "+ Tạo phiếu đặt phòng mới", chọn khách hàng có sẵn (hoặc nhập nhanh khách mới) và chọn giờ nhận - giờ trả dự kiến.',
                'Chọn chế độ "Chọn phòng cụ thể" (lọc theo tầng / Trống-Sẵn sàng để bấm thẻ phòng) hoặc "Đặt giữ chỗ (chưa xếp phòng)" rồi nhập Số phòng giữ chỗ; hệ thống tự kiểm tra quỹ phòng trống theo khung giờ.',
                'Trên cột Thao tác (nút icon — rê chuột để hiện tên): phiếu giữ chỗ dùng "Chọn phòng & Nhận" hoặc "Sửa số phòng"; phiếu đã gán phòng dùng "Nhận phòng"; hoặc "Hủy phiếu" nếu khách hủy.'
            ],
            tip: 'Nếu thu tiền cọc bằng Tiền mặt, bạn cần mở Ca thu ngân trước. Tiền cọc sẽ tự động khấu trừ vào Phiếu tính tiền khi khách nhận phòng.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.pms-head', title: 'Quản lý đặt phòng', text: 'Theo dõi tổng quan các phiếu đặt phòng đang chờ nhận, giữ chỗ chưa xếp phòng, đã nhận hoặc đã hủy.' },
                { selector: '.js-open-create-datphong', title: 'Tạo phiếu đặt phòng mới', text: 'Tạo phiếu chọn phòng cụ thể theo tầng hoặc đặt giữ chỗ theo số lượng phòng kèm tiền cọc.' },
                { selector: '#datPhongFilterForm', title: 'Tra cứu phiếu đặt phòng', text: 'Tìm nhanh theo mã đặt phòng, tên khách, SĐT hoặc lọc trạng thái phiếu đặt.' },
                { selector: '.pms-table-wrap', title: 'Danh sách & Thao tác icon nhanh', text: 'Rê chuột vào nút icon ở cột Thao tác để Chọn phòng & Nhận, Sửa số phòng giữ chỗ, Nhận phòng hoặc Hủy phiếu.' }
            ]
        },
        'luutru:index': {
            title: 'Quản Lý Lưu Trú & Nhận / Trả Phòng',
            role: 'Lễ tân • Trưởng bộ phận • Admin',
            summary: 'Theo dõi thời gian đã ở thực tế, đơn vị đang tính tiền (giờ/đêm/ngày), công nợ Phiếu tính tiền, thực hiện Đổi phòng hoặc Trả phòng.',
            steps: [
                'Dùng bộ lọc để xem riêng các phòng "Đang lưu trú" hoặc lọc theo Có/Không xuất hóa đơn.',
                'Cột Thời gian tự động đồng bộ và hiển thị "Đã ở..." cùng số giờ/đêm/ngày đang tính tiền và cảnh báo quá giờ.',
                'Ở cột Thao tác (nút icon — rê chuột để hiện tên): bấm icon "Phiếu tính tiền" để thêm dịch vụ/thu tiền, icon "Đổi phòng" hoặc icon "Trả phòng" khi khách rời đi.'
            ],
            tip: 'Mọi lượt khách vào ở (kể cả thuê theo giờ không lấy hóa đơn) đều bắt buộc tạo Lưu trú để tránh cảnh báo đối soát.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.pms-head', title: 'Quản lý lưu trú & Nhận / Trả phòng', text: 'Tổng quan lượt lưu trú đang ở và đã trả phòng; mọi số liệu tiền phòng được đồng bộ tự động.' },
                { selector: '#luuTruFilterForm', title: 'Lọc hồ sơ lưu trú', text: 'Tra cứu theo số phòng, tên khách, trạng thái đang ở/đã trả hoặc yêu cầu xuất hóa đơn.' },
                { selector: '.pms-table-wrap', title: 'Thời gian ở & Thao tác icon', text: 'Theo dõi thời gian đã ở, công nợ thực tế và rê chuột vào các icon để mở Phiếu tính tiền, Đổi phòng hoặc Trả phòng.' }
            ]
        },
        'luutru:nhanphong': {
            title: 'Thủ Tục Nhận Phòng',
            role: 'Lễ tân • Trưởng bộ phận • Admin',
            summary: 'Đăng ký thông tin thuê phòng, giờ trả dự kiến (cảnh báo trùng lịch đặt giữ chỗ), người đại diện (Quét QR CCCD), ảnh CCCD 2 mặt và khách ở cùng.',
            steps: [
                'Mục 1 (Thông tin thuê phòng): chọn Hình thức thuê (Theo giờ / Qua đêm / Theo ngày), kiểm tra Giờ trả dự kiến (tự gợi ý theo hình thức thuê, có thể chỉnh tay) để hệ thống cảnh báo nếu chạm lịch giữ chỗ, và tích "Khách yêu cầu xuất hóa đơn" nếu cần.',
                'Mục 2 (Người đại diện): chọn khách quen có sẵn, hoặc bấm "Quét QR CCCD" (camera / chọn ảnh) để tự điền Họ tên, CCCD, Giới tính, Năm sinh và đính kèm ảnh 2 mặt.',
                'Nếu phòng có từ 2 khách trở lên: điền thông tin khách ở cùng ở cột bên phải (cũng hỗ trợ Quét QR CCCD) rồi bấm "Xác nhận nhận phòng".'
            ],
            tip: 'Tiền phòng ban đầu bắt đầu từ 1 đơn vị (1 giờ / 1 đêm / 1 ngày) và sẽ tự động tăng theo thời gian lưu trú thực tế.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.np-hero', title: 'Bảng giá niêm yết của phòng', text: 'Đối chiếu nhanh giá Giờ, Qua đêm, Theo ngày, Phụ thu quá giờ và sức chứa chuẩn của phòng.' },
                { selector: '#nhanPhongForm .np-card:first-of-type', title: 'Bước 1: Hình thức thuê & Giờ trả dự kiến', text: 'Chọn thuê Theo giờ/Qua đêm/Theo ngày; chỉnh giờ trả dự kiến để cảnh báo trùng lịch giữ chỗ và tích xuất hóa đơn nếu cần.' },
                { selector: '#npPrimaryQrScanBtn', title: 'Quét QR CCCD nhanh', text: 'Quét mã QR trên thẻ CCCD bằng camera hoặc tải ảnh QR để điền thông tin khách tức thì.' },
                { selector: '#nhanPhongForm .col-lg-7', title: 'Bước 3: Khách ở cùng & Hoàn tất', text: 'Khai báo danh sách khách ở cùng (nếu có) và bấm xác nhận Nhận phòng.' }
            ]
        },
        'phieutinhtien:index': {
            title: 'Danh Sách Phiếu Tính Tiền',
            role: 'Lễ tân • Trưởng bộ phận • Admin',
            summary: 'Tra cứu toàn bộ phiếu tính tiền đã được đồng bộ thời gian ở thực tế, kiểm soát công nợ phòng và truy cập nhanh Biên lai (với phiếu Có HĐ).',
            steps: [
                'Lọc theo Ngày nghiệp vụ hoặc trạng thái (Đang mở / Đã quyết toán).',
                'Quan sát cột "Còn thiếu" màu đỏ để nhận biết các phòng chưa thanh toán đủ.',
                'Rê chuột vào các nút icon ở cột Thao tác để bấm "Mở chi tiết" (thêm dịch vụ, thu tiền, trả phòng) hoặc "Biên lai" (với phiếu Có HĐ).'
            ],
            tip: 'Khi khách đã trả phòng và Còn thiếu = 0đ, Phiếu tính tiền sẽ khóa chỉnh sửa để bảo toàn dữ liệu kế toán.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.pms-head', title: 'Phiếu tính tiền & Công nợ phòng', text: 'Mỗi lượt lưu trú có 1 Phiếu tính tiền theo dõi toàn bộ chi phí phòng, dịch vụ và lịch sử thanh toán.' },
                { selector: '.pms-kpi-strip', title: 'Thống kê nhanh phiếu & công nợ', text: 'Xem ngay tổng số phiếu đang mở, đã quyết toán và tổng tiền còn thiếu.' },
                { selector: '.pms-panel', title: 'Bảng đối chiếu chi phí & công nợ', text: 'Rê chuột vào nút icon ở cột Thao tác để Mở chi tiết tính tiền từng phòng hoặc mở Biên lai xuất HĐĐT.' }
            ]
        },
        'phieutinhtien:chitiet': {
            title: 'Chi Tiết Phiếu Tính Tiền',
            role: 'Lễ tân • Trưởng bộ phận • Admin',
            summary: 'Xem thời gian đã ở & số giờ/đêm/ngày đang tính, thêm dịch vụ/phụ thu, thu tiền (kèm lưu 4 thông tin công ty nếu xuất hóa đơn), quản lý khách ở cùng và Trả phòng.',
            steps: [
                'Phần đầu hiển thị rõ Thời gian đã ở, Đơn vị đang tính và cảnh báo quá giờ (với gói Đêm/Ngày trễ ≤ 6h sẽ gợi ý Phụ thu quá giờ thay vì cộng trùng thêm 1 đêm/ngày).',
                'Khung trái trên: thêm Dịch vụ (Nước uống, Giặt ủi...), Phụ thu quá giờ hoặc Giảm giá/Điều chỉnh (bắt buộc nhập lý do và hệ thống ghi nhật ký).',
                'Khung trái dưới: ghi nhận Thu tiền / Hoàn tiền. Nếu tích "Khách yêu cầu xuất hóa đơn", bắt buộc nhập Tên công ty, MST, Địa chỉ và Email để lưu vào Biên lai.',
                'Khi khách rời đi: bấm "Trả phòng" ở góc phải trên để xem lại tạm tính thời gian thực, gợi ý phụ thu và hoàn tất.'
            ],
            tip: 'Dùng nút "Xuất biên lai" / "Biên lai..." ở thanh tiêu đề để xem, sửa thông tin công ty nhận HĐĐT hoặc in Biên lai thanh toán cho khách.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.pms-head', title: 'Thời gian lưu trú & Biên lai', text: 'Hiển thị rõ khách đã ở bao lâu, đang tính mấy giờ/đêm/ngày và lối tắt mở Biên lai / Trả phòng.' },
                { selector: '.fo-money-strip', title: '3 chỉ số tài chính của phòng', text: 'Theo dõi Tổng chi phí, Đã thu và Số tiền còn thiếu trước khi cho khách trả phòng.' },
                { selector: '#themDongFolioForm', title: 'Thêm Dịch vụ / Phụ thu / Giảm giá', text: 'Ghi nhận nước uống, dịch vụ phòng, phụ thu hoặc điều chỉnh giá trực tiếp vào phiếu.' },
                { selector: '#thanhToanFolioForm', title: 'Thu tiền & Lưu thông tin xuất HĐĐT', text: 'Ghi nhận thanh toán Tiền mặt/Chuyển khoản/Thẻ và nhập 4 thông tin công ty nếu khách lấy hóa đơn.' },
                { selector: '.fo-right-col', title: 'Chi tiết chi phí, Thanh toán & Khách ở cùng', text: 'Kiểm tra từng dòng chi phí (có thể Sửa/Xóa khi đang ở), lịch sử thu tiền và danh sách khách trong phòng.' }
            ]
        },
        'hoadontaichinh:index': {
            title: 'Biên Lai & Thông Tin Xuất Hóa Đơn',
            role: 'Lễ tân • Trưởng bộ phận • Admin',
            summary: 'Quản lý danh sách Biên lai thanh toán (BLyyMMddxxx), các phiếu chờ bổ sung thông tin công ty (Tên công ty, MST, Địa chỉ, Email) để xuất HĐĐT.',
            steps: [
                'Chuyển giữa 2 tab "Biên lai đã lưu" và "Chờ bổ sung thông tin công ty" ngay đầu bảng danh sách.',
                'Dùng thanh lọc theo Từ ngày, Đến ngày, Trạng thái (Đã phát hành / Đã hủy) hoặc tìm theo Số biên lai, Tên công ty, MST, Phòng.',
                'Rê chuột vào nút icon ở cột Thao tác để xem tên và bấm "Xem / In 80×40" hoặc "Nhập thông tin & Xuất biên lai".'
            ],
            tip: 'Biên lai chỉ ghi nhận tổng số tiền thanh toán và 4 thông tin pháp nhân công ty (không tách VAT/trước thuế), tách biệt hoàn toàn với hệ thống HĐĐT sau này.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.pms-head', title: 'Quản lý Biên lai & Xuất HĐ', text: 'Tổng hợp mọi biên lai thanh toán và thông tin công ty nhận hóa đơn điện tử.' },
                { selector: '.pms-kpi-strip', title: 'Thống kê biên lai', text: 'Theo dõi tổng biên lai đang hiệu lực và số lượt còn chờ bổ sung thông tin công ty.' },
                { selector: '.pms-panel', title: 'Danh sách biên lai & Phiếu chờ xuất', text: 'Chuyển tab để xem biên lai đã lưu hoặc phiếu chờ bổ sung MST công ty; rê chuột vào nút icon ở cột Thao tác để in hoặc nhập thông tin.' }
            ]
        },
        'hoadontaichinh:chitiet': {
            title: 'Chi Tiết & In Biên Lai Thanh Toán',
            role: 'Lễ tân • Trưởng bộ phận • Admin',
            summary: 'Xem và in Biên lai thanh toán khổ nhiệt 80×40 mm kèm đầy đủ chi tiết tiền phòng/dịch vụ, số tiền bằng chữ và 4 thông tin công ty nhận HĐĐT.',
            steps: [
                'Nếu chưa lập biên lai: nhập đầy đủ Tên công ty, MST, Địa chỉ, Email công ty và bấm "Lưu thông tin & Xuất biên lai".',
                'Bấm "In máy nhiệt" ở thanh tác vụ trên cùng để gửi lệnh in trực tiếp khổ 80×40 mm.',
                'Nếu khách báo sai MST/tên công ty: bấm "Sửa thông tin công ty" để cập nhật hoặc "Hủy biên lai" (kèm lý do) rồi lập lại.'
            ],
            tip: 'Dòng "Số tiền viết bằng chữ" được hệ thống tự động đọc chuẩn tiếng Việt theo tổng tiền thanh toán của phiếu.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.pms-head', title: 'Tác vụ Biên lai', text: 'In máy nhiệt, sửa thông tin công ty, hủy biên lai hoặc quay lại Phiếu tính tiền.' },
                { selector: '.inv-sheet', title: 'Mẫu Biên lai thanh toán', text: 'Thể hiện đầy đủ thông tin khách hàng/công ty, bảng kê dịch vụ và chữ ký thu ngân — sẵn sàng in nhiệt.' }
            ]
        },
        'cathungan:index': {
            title: 'Ca Thu Ngân & Quỹ Tiền Mặt',
            role: 'Lễ tân • Trưởng bộ phận • Admin',
            summary: 'Quản lý tiền mặt đầu ca, theo dõi tiền mặt thu/chi phát sinh trong ca và chốt bàn giao két tiền cuối ca trực.',
            steps: [
                'Đầu ca: nhập "Quỹ tiền mặt đầu ca" thực tế nhận bàn giao và bấm "Mở ca thu ngân".',
                'Trong ca: hệ thống tự động tính "Tiền mặt dự kiến trong két" sau mỗi lần thu tiền mặt hoặc hoàn tiền mặt.',
                'Cuối ca: bấm "Chốt ca & Bàn giao quỹ", đếm tiền mặt thực tế trong ngăn kéo và nhập số tiền kiểm đếm để khóa ca.'
            ],
            tip: 'Lễ tân chỉ mở/đóng ca của chính mình; Chuyển khoản và Thẻ vẫn thao tác bình thường dù chưa mở ca tiền mặt.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.pms-head', title: 'Tổng quan Ca thu ngân', text: 'Theo dõi quỹ tiền mặt theo ca và lưu vết kiểm đếm bàn giao cuối ca.' },
                { selector: '.col-lg-4 .ops-panel', title: 'Trạng thái ca của bạn', text: 'Thực hiện Mở ca đầu giờ trực, xem số tiền mặt dự kiến và Chốt ca khi hết giờ.' },
                { selector: '.col-lg-8 .ops-panel', title: 'Lịch sử đối soát các ca', text: 'Theo dõi thời gian mở/đóng, tiền đầu ca, dự kiến, thực tế kiểm đếm và chênh lệch thừa/thiếu.' }
            ]
        },
        'khachhang:index': {
            title: 'Hồ Sơ Khách Hàng & CCCD',
            role: 'Lễ tân • Trưởng bộ phận • Admin',
            summary: 'Lưu trữ danh sách khách lưu trú, hỗ trợ Quét / Chọn ảnh QR CCCD và ảnh giấy tờ tùy thân 2 mặt, đồng thời che thông tin nhạy cảm sau khi trả phòng.',
            steps: [
                'Bấm "Quét / Chọn ảnh CCCD" hoặc "+ Thêm khách (F2)" ở góc phải trên để tạo nhanh hồ sơ từ QR CCCD hoặc nhập tay và tải ảnh 2 mặt.',
                'Dùng thanh lọc để tìm nhanh khách quen theo tên/SĐT/CCCD; rê chuột vào các nút icon ở cột Thao tác để Sửa hồ sơ, Xóa (Admin/Trưởng bộ phận) hoặc xem ảnh CCCD.'
            ],
            tip: 'Sau khi khách đã trả phòng, số CCCD đầy đủ sẽ tự động được che đối với Lễ tân; mọi lượt mở xem CCCD gốc đều ghi nhật ký.',
            sectionUrl: '/HuongDan#sec-phan-quyen-bao-mat',
            tour: [
                { selector: '[data-bs-target="#createKhachHangModal"]', title: 'Thêm hồ sơ khách hàng mới', text: 'Mở form tạo nhanh hồ sơ khách, hỗ trợ Quét QR CCCD và tải ảnh CCCD 2 mặt (tối đa 5MB).' },
                { selector: '#khachHangFilterForm', title: 'Tìm kiếm khách hàng', text: 'Tra cứu nhanh theo họ tên, số điện thoại hoặc số CCCD.' },
                { selector: '.kh-table-wrap', title: 'Danh sách & Bảo mật CCCD', text: 'Số giấy tờ được tự động che bảo mật theo trạng thái lưu trú; dùng nút icon ở cột Thao tác để chỉnh sửa.' }
            ]
        },
        'canhbao:vesinh': {
            title: 'Vệ Sinh Buồng Phòng & Báo Bất Thường',
            role: 'Buồng phòng • Trưởng bộ phận • Admin',
            summary: 'Giao diện 1 chạm giúp nhân viên Buồng phòng cập nhật tiến độ dọn phòng, ghi nhận đồ uống/dịch vụ phát sinh vào phiếu và gửi cảnh báo bất thường.',
            steps: [
                'Xem danh sách "Chờ dọn phòng" hoặc lọc theo Tầng đang phụ trách để ưu tiên dọn các phòng khách vừa trả.',
                'Khi vào dọn: bấm "Đang dọn". Khi hoàn tất sạch sẽ: bấm "Đã xong" để mở bán phòng cho Lễ tân.',
                'Rê chuột vào nút icon ở cột Thao tác để bấm "Ghi dịch vụ vào phiếu" (nếu phòng đang có khách) hoặc "Báo bất thường" khi phát hiện sai lệch.'
            ],
            tip: 'Cảnh báo bất thường từ Buồng phòng được chuyển thẳng tới Admin và Trưởng bộ phận kiểm tra; Buồng phòng ghi dịch vụ mà không xem được thông tin cá nhân khách.',
            sectionUrl: '/HuongDan#sec-buong-phong',
            tour: [
                { selector: '.js-open-report-anomaly', title: 'Báo cáo phòng bất thường', text: 'Bấm ngay nút này nếu phát hiện phòng báo Trống trên phần mềm nhưng thực tế có người ở hoặc đồ đạc xáo trộn.' },
                { selector: '#veSinhFilterForm', title: 'Lọc theo Tầng & Trạng thái', text: 'Chọn tầng bạn phụ trách hoặc lọc riêng các phòng "Chờ dọn phòng" để xử lý lần lượt.' },
                { selector: '.vs-table--rooms', title: 'Cập nhật vệ sinh 1 chạm & Icon thao tác', text: 'Chuyển trạng thái dọn phòng trực tiếp, hoặc rê chuột vào các nút icon cuối dòng để ghi dịch vụ / báo bất thường.' }
            ]
        },
        'canhbao:index': {
            title: 'Trung Tâm Cảnh Báo Đối Soát',
            role: 'Admin & Trưởng bộ phận (Xử lý) · Lễ tân (Xem)',
            summary: 'Phát hiện tự động và tập trung mọi sai lệch giữa trạng thái phòng vật lý, hồ sơ lưu trú và công nợ Phiếu tính tiền.',
            steps: [
                'Admin / Trưởng bộ phận bấm "Quét đối soát ngay" để rà soát toàn bộ phòng, thời hạn trả phòng và số dư phiếu tức thời.',
                'Lọc danh sách cảnh báo theo Loại cảnh báo hoặc trạng thái "Đang mở" để ưu tiên xử lý mức độ Cao trước.',
                'Sau khi kiểm tra thực tế, Admin hoặc Trưởng bộ phận rê chuột vào nút icon tích xanh (Xử lý / Đóng) ở cột Thao tác để xác minh và đóng cảnh báo.'
            ],
            tip: 'Cảnh báo do hệ thống sinh có thể tự đóng khi khắc phục xong nguyên nhân, riêng cảnh báo từ Buồng phòng bắt buộc quản lý xác minh.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '.pms-head', title: 'Quét đối soát chủ động', text: 'Admin hoặc Trưởng bộ phận bấm "Quét đối soát ngay" bất kỳ lúc nào để phát hiện lệch phòng hoặc quá giờ trả.' },
                { selector: '#canhBaoFilterForm', title: 'Phân loại cảnh báo', text: 'Lọc theo nhóm sai lệch nghiệp vụ và trạng thái xử lý.' },
                { selector: '.pms-table-wrap', title: 'Danh sách cảnh báo chi tiết', text: 'Xem phòng vi phạm, người báo, thời điểm phát sinh và dùng icon Xử lý / Đóng ở cuối dòng.' }
            ]
        },
        'baocao:index': {
            title: 'Kiểm Tra Đột Xuất & Báo Cáo Quản Trị',
            role: 'Admin & Trưởng bộ phận',
            summary: 'Công cụ kiểm soát nội bộ dành cho Admin và Trưởng bộ phận: đối chiếu hiện trạng từng phòng ngay lúc kiểm tra, doanh thu ca và chống thất thoát.',
            steps: [
                'Chọn khoảng thời gian Từ ngày - Đến ngày để tổng hợp doanh thu phát sinh, thực thu, hoàn tiền và áp cọc.',
                'Tab 1 (Kiểm tra đột xuất phòng): cầm bảng này đi kiểm tra thực tế từng tầng hoặc bấm "In biên bản kiểm tra".',
                'Tab 2 & Tab 3: rà soát chênh lệch các ca thu ngân, các lượt lưu trú Không xuất hóa đơn và mọi dòng Giảm giá/Điều chỉnh.'
            ],
            tip: 'Các dòng tô đỏ/vàng ở Tab 1 chỉ ra ngay phòng đang lệch đối soát hoặc đã quá giờ trả dự kiến cần kiểm tra ngay.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '.pms-head', title: 'Báo cáo kiểm tra đột xuất', text: 'Tổng hợp dữ liệu chống thất thoát theo kỳ thời gian thực.' },
                { selector: '#btnPrintBaoCao', title: 'In biên bản kiểm tra đột xuất', text: 'Xuất bản in sạch đẹp để đối chiếu trực tiếp hiện trạng các tầng phòng với dữ liệu trên máy.' },
                { selector: '#baoCaoTabs', title: '3 góc nhìn kiểm soát chuyên sâu', text: 'Chuyển đổi giữa Kiểm tra đột xuất phòng, Doanh thu & Ca thu ngân, và Kiểm soát chống thất thoát.' },
                { selector: '.tab-content', title: 'Bảng dữ liệu đối soát chi tiết', text: 'Làm nổi bật bằng màu sắc các phòng bất thường, quá giờ trả hoặc các giao dịch điều chỉnh nhạy cảm.' }
            ]
        },
        'adminusers:index': {
            title: 'Quản Lý Tài Khoản & Phân Quyền',
            role: 'Admin & Khởi tạo người dùng',
            summary: 'Cấp tài khoản nhân viên mới, phân vai trò (Admin / Trưởng bộ phận / Lễ tân / Buồng phòng / Khởi tạo người dùng), đặt lại mật khẩu hoặc khóa tài khoản.',
            steps: [
                'Cột trái: nhập tên đăng nhập viết liền không dấu, chọn Vai trò chính và bấm "Khởi tạo tài khoản".',
                'Cột phải: dùng các nút thao tác trên từng dòng để Đổi vai trò, Đặt lại mật khẩu hoặc Khóa/Mở khóa tài khoản.'
            ],
            tip: 'Ngay khi đổi vai trò hoặc khóa tài khoản, phiên đăng nhập hiện tại của nhân viên đó sẽ bị đăng xuất tức thì nhờ cơ chế bảo mật phiên.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '.pms-head', title: 'Quản trị tài khoản', text: 'Theo dõi tổng số tài khoản và phân quyền theo đúng vai trò vận hành.' },
                { selector: '#createUserForm', title: 'Cấp tài khoản nhân sự mới', text: 'Tạo nhanh tài khoản với mật khẩu khởi tạo mặc định và gán đúng vai trò công việc.' },
                { selector: '.col-lg-8 .ops-panel', title: 'Quản trị quyền & Trạng thái hoạt động', text: 'Theo dõi lần đăng nhập cuối, đổi quyền, đặt lại mật khẩu hoặc khóa nhân sự nghỉ việc chỉ với 1 cú nhấp.' }
            ]
        },
        'loaiphong:index': {
            title: 'Danh Mục Loại Phòng & Bảng Giá',
            role: 'Admin & Trưởng bộ phận (Quản lý) · Lễ tân (Tra cứu)',
            summary: 'Thiết lập các hạng phòng cùng 4 đơn giá tiêu chuẩn (Giá giờ, Qua đêm, Theo ngày, Phụ thu quá giờ) và sức chứa tối đa.',
            steps: [
                'Admin hoặc Trưởng bộ phận điền thông tin hạng phòng mới và bấm "Tạo loại phòng", hoặc rê chuột vào nút icon Sửa / Xóa ở cột Thao tác.',
                'Lễ tân chỉ được tra cứu nhanh đơn giá niêm yết và số khách tối đa của từng hạng phòng ở bảng danh sách.'
            ],
            tip: 'Cần tạo ít nhất 1 Loại phòng trước khi thêm các số phòng cụ thể trong mục Quản lý danh mục phòng.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '.lp-hero', title: 'Bảng giá niêm yết theo hạng phòng', text: 'Đơn giá cấu hình tại đây sẽ tự động áp dụng khi Lễ tân làm thủ tục Đặt phòng và Nhận phòng.' },
                { selector: '.pms-table-wrap', title: 'Danh sách hạng phòng & 4 khung giá', text: 'Hiển thị rõ Giá giờ, Giá qua đêm, Giá ngày, Phụ thu quá giờ, số khách tối đa và nút icon Sửa / Xóa (với Admin/Trưởng bộ phận).' }
            ]
        },
        'dichvu:index': {
            title: 'Danh Mục Dịch Vụ & Phụ Thu',
            role: 'Admin & Trưởng bộ phận (Quản lý) · Lễ tân (Tra cứu)',
            summary: 'Quản lý bảng giá đồ uống, ăn nhẹ, giặt ủi và phụ thu để Lễ tân chọn nhanh chính xác khi ghi vào Phiếu tính tiền.',
            steps: [
                'Admin hoặc Trưởng bộ phận thêm mặt hàng/dịch vụ mới theo nhóm, đơn vị tính và đơn giá niêm yết, hoặc rê chuột vào nút icon Sửa / Xóa ở cột Thao tác.',
                'Khi mặt hàng tạm hết hoặc ngừng bán, chuyển trạng thái sang "Ngưng hoạt động". Lễ tân chỉ được tra cứu danh mục giá.'
            ],
            tip: 'Chuẩn hóa danh mục dịch vụ giúp Lễ tân thao tác nhanh và tránh nhập nhầm đơn giá trên Phiếu tính tiền.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '.dv-hero', title: 'Danh mục hàng hóa & dịch vụ phòng', text: 'Cung cấp dữ liệu chọn nhanh trong màn hình Phiếu tính tiền và Vệ sinh buồng phòng.' },
                { selector: '.pms-table-wrap', title: 'Bảng giá dịch vụ niêm yết', text: 'Tra cứu đơn giá hoặc rê chuột vào icon Sửa / Xóa (với Admin/Trưởng bộ phận).' }
            ]
        },
        'nhatky:index': {
            title: 'Nhật Ký Hoạt Động Hệ Thống',
            role: 'Admin & Trưởng bộ phận',
            summary: 'Lưu vết kiểm toán bất biến cho mọi thao tác nhạy cảm về đặt phòng, lưu trú, thu hoàn tiền, biên lai và điều chỉnh doanh thu.',
            steps: [
                'Chọn khoảng ngày, Phân hệ (Đặt phòng, Lưu trú, Chi phí & Điều chỉnh, Thu/Hoàn tiền, Ca thu ngân...) hoặc tên nhân viên.',
                'Kiểm tra các dòng nhãn đỏ (Hủy đặt phòng, Hoàn tiền, Điều chỉnh doanh thu, Hủy hóa đơn) để rà soát các giao dịch nhạy cảm.'
            ],
            tip: 'Dữ liệu nhật ký chỉ cho phép tra cứu, không ai có quyền chỉnh sửa hay xóa bỏ lịch sử đã ghi.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: 'form.pms-filter-row', title: 'Bộ lọc truy vết đa chiều', text: 'Lọc chính xác theo thời gian, phân hệ nghiệp vụ, tài khoản nhân viên thực hiện và từ khóa nội dung.' },
                { selector: '.pms-table-wrap', title: 'Dòng thời gian hành động bất biến', text: 'Các thao tác nhạy cảm như Hoàn tiền, Hủy đặt phòng, Điều chỉnh doanh thu được tô nổi bật.' }
            ]
        },
        'menusetting:index': {
            title: 'Cài Đặt Menu Động',
            role: 'Chỉ Admin',
            summary: 'Xem danh sách menu hệ thống và chỉnh sửa tên hiển thị, nhóm menu, số thứ tự và biểu tượng.',
            steps: [
                'Dùng thanh tìm kiếm hoặc bộ lọc nhóm để tìm nhanh mục menu cần chỉnh.',
                'Rê chuột vào nút icon hình bút (Sửa menu) ở cột Thao tác để cập nhật tên menu, thuộc nhóm, số thứ tự hoặc biểu tượng.'
            ],
            tip: 'Việc khai báo URL, Controller/Action và phân quyền chi tiết thuộc màn hình Dev Menu động (vai trò IT).',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '.pms-head', title: 'Cài đặt Menu động', text: 'Danh sách menu hiển thị trên thanh bên theo nhóm và thứ tự.' },
                { selector: '#menuFilterForm', title: 'Danh sách & Chỉnh sửa nhanh', text: 'Lọc theo nhóm hoặc từ khóa, sau đó bấm icon Sửa menu để đổi tên, nhóm, thứ tự hoặc biểu tượng.' }
            ]
        },
        'menusetting:dev': {
            title: 'Dev Menu Động & Phân Quyền',
            role: 'Chỉ IT',
            summary: 'Khai báo cấu trúc menu thanh bên, gắn URL/Controller/Action, đường nét SVG và phân quyền cho từng vai trò.',
            steps: [
                'Cột trái: tạo nhóm cấp 1 mới hoặc thêm mục chức năng con vào nhóm hiện có và chọn các vai trò được phép xem/truy cập.',
                'Cột phải: lọc theo nhóm/từ khóa, rê chuột vào các nút icon ở cột Thao tác để Phân quyền nhanh, Sửa thông tin kỹ thuật hoặc Xóa mục không dùng.'
            ],
            tip: 'Menu quản lý (/MenuSetting) luôn giữ quyền Admin và Dev Menu động (/MenuSetting/Dev) luôn giữ quyền IT.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '.pms-head', title: 'Dev Menu động', text: 'Quản lý toàn bộ cấu trúc kỹ thuật menu hiển thị trên thanh bên và lớp kiểm tra quyền URL.' },
                { selector: '#createMenuForm', title: 'Thêm mục menu mới', text: 'Khai báo tên menu, nhóm cha, đường dẫn URL/Controller/Action và vai trò được phép truy cập.' },
                { selector: '#menuFilterForm', title: 'Cây cấu hình & Thao tác icon', text: 'Tìm kiếm và dùng các icon Phân quyền, Sửa, Xóa cho từng mục menu.' }
            ]
        },
        'mayin:index': {
            title: 'Cài Đặt Máy In & Biên Lai',
            role: 'Lễ tân • Trưởng bộ phận • Admin',
            summary: 'Chọn máy in nhiệt 80mm mặc định và in thử kiểm tra kết nối trước khi xuất biên lai cho khách.',
            steps: [
                'Chọn đúng tên máy in nhiệt (VD: XP-80C) từ danh sách máy in Windows và bấm lưu cấu hình.',
                'Bấm nút in thử để kiểm tra khổ giấy, độ đậm chữ và dao cắt.'
            ],
            tip: 'Lệnh in máy nhiệt gửi trực tiếp qua bộ đệm in Windows nên không hiện hộp thoại in của trình duyệt.',
            sectionUrl: '/HuongDan#sec-nghiep-vu-le-tan',
            tour: [
                { selector: '.pms-head', title: 'Trạng thái máy in nhiệt', text: 'Hiển thị nhanh trạng thái kết nối của máy in đang chọn.' }
            ]
        },
        'mauin:index': {
            title: 'Quản Lý Biểu Mẫu In',
            role: 'Chỉ Admin',
            summary: 'Tùy chỉnh bố cục biểu mẫu in JSON, xem trước bản in và chọn mẫu mặc định cho từng loại chứng từ.',
            steps: [
                'Chọn biểu mẫu cần chỉnh sửa hoặc xem trước bố cục thực tế.',
                'Lưu thay đổi sau khi chỉnh sửa kích thước hoặc nội dung hiển thị.'
            ],
            tip: 'Có thể khôi phục biểu mẫu về cấu hình mặc định ban đầu nếu cần.',
            sectionUrl: '/HuongDan#sec-quan-tri',
            tour: [
                { selector: '.pms-head', title: 'Kho biểu mẫu in', text: 'Quản lý các mẫu biểu in và phím tắt sang cấu hình máy in.' }
            ]
        },
        'account:profile': {
            title: 'Thông Tin Cá Nhân',
            role: 'Tất cả nhân viên',
            summary: 'Xem thông tin tài khoản hệ thống, vai trò được cấp và tự cập nhật hồ sơ cá nhân (họ tên, SĐT, email, CCCD, địa chỉ).',
            steps: [
                'Bấm vào tên tài khoản ở góc trên bên phải hoặc mục "Thông tin cá nhân" trong menu thả xuống để mở trang hồ sơ.',
                'Kiểm tra tên đăng nhập, vai trò và thời điểm đăng nhập / đổi mật khẩu gần nhất ở thẻ bên trái.',
                'Cập nhật họ tên, ngày sinh, giới tính, số điện thoại, CCCD, email hoặc địa chỉ ở khung bên phải rồi bấm "Lưu thông tin cá nhân".'
            ],
            tip: 'Tên đăng nhập và vai trò do Admin / IT phân quyền; bạn có thể nhấn nút "Đổi mật khẩu" ngay trên màn hình này để bảo mật tài khoản.',
            sectionUrl: '/HuongDan#sec-phan-quyen-bao-mat',
            tour: [
                { selector: '.pms-head', title: 'Hồ sơ tài khoản của bạn', text: 'Theo dõi trạng thái tài khoản và truy cập nhanh chức năng đổi mật khẩu.' },
                { selector: '.ops-panel', title: 'Thông tin hệ thống & Biểu mẫu hồ sơ', text: 'Xem lịch sử đăng nhập/vai trò và cập nhật thông tin liên hệ cá nhân.' }
            ]
        },
        'account:changepassword': {
            title: 'Đổi Mật Khẩu Cá Nhân',
            role: 'Tất cả nhân viên',
            summary: 'Cập nhật mật khẩu bảo mật riêng cho tài khoản của bạn (mở từ menu tên tài khoản ở góc trên bên phải).',
            steps: [
                'Bấm vào biểu tượng tên tài khoản ở góc trên phải thanh công cụ → chọn "Đổi mật khẩu".',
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
            'Kiểm tra tiêu đề trang để xác nhận phân hệ và các nút thao tác chính.',
            'Sử dụng các ô tìm kiếm / bộ lọc ngay đầu trang để thu hẹp dữ liệu cần xử lý.',
            'Mở Sổ tay Hướng dẫn đầy đủ nếu cần tra cứu quy trình phối hợp liên bộ phận.'
        ],
        tip: 'Mọi thông báo kết quả thành công hoặc cảnh báo lỗi đều hiển thị ở góc trên bên phải màn hình.',
        sectionUrl: '/HuongDan',
        tour: [
            { selector: '.app-sidebar', title: 'Menu điều hướng chính', text: 'Chọn các phân hệ chức năng phù hợp với vai trò được phân quyền của bạn.' },
            { selector: '.app-navbar', title: 'Thanh tác vụ trên cùng', text: 'Thu gọn menu, mở Trợ giúp nhanh (Alt + H), đổi mật khẩu hoặc đăng xuất ca làm việc.' },
            { selector: '.app-content', title: 'Khu vực làm việc chính', text: 'Thực hiện tra cứu, cập nhật trạng thái và xử lý nghiệp vụ trên dữ liệu thời gian thực.' }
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
