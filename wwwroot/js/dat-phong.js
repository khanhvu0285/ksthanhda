// @ts-nocheck
(function () {

    const filterForm = document.getElementById('datPhongFilterForm');
    if (filterForm) {
        filterForm.querySelectorAll('select').forEach(function (el) {
            el.addEventListener('change', function () { filterForm.requestSubmit(); });
        });
    }

    const bs = window.bootstrap;
    if (!bs || !bs.Modal) return;

    const createModalEl = document.getElementById('createDatPhongModal');
    const createForm = document.getElementById('createDatPhongForm');
    const createError = document.getElementById('createDatPhongError');
    const createSubmitBtn = document.getElementById('createDatPhongSubmitBtn');

    const huyModalEl = document.getElementById('huyDatPhongModal');
    const huyForm = document.getElementById('huyDatPhongForm');
    const huyError = document.getElementById('huyDatPhongError');
    const huySubmitBtn = document.getElementById('huyDatPhongSubmitBtn');

    const createModal = createModalEl ? bs.Modal.getOrCreateInstance(createModalEl) : null;
    const huyModal = huyModalEl ? bs.Modal.getOrCreateInstance(huyModalEl) : null;

    const khSelect = document.getElementById('dpKhachHangId');
    const quickBox = document.getElementById('dpQuickGuestBox');
    if (khSelect && quickBox) {
        khSelect.addEventListener('change', function () {
            quickBox.classList.toggle('d-none', !!khSelect.value);
        });
    }

    const dpRoomGrid = document.getElementById('dpRoomGrid');
    const dpRoomChecks = dpRoomGrid ? Array.from(dpRoomGrid.querySelectorAll('.dp-pick-check')) : [];
    const dpRoomCards = dpRoomGrid ? Array.from(dpRoomGrid.querySelectorAll('.dp-pick-room')) : [];
    const dpRoomSearchInput = document.getElementById('dpRoomSearchInput');
    const dpRoomFilterTabs = document.getElementById('dpRoomFilterTabs');
    const dpRoomFilterEmpty = document.getElementById('dpRoomFilterEmpty');
    const dpPickedCountBadge = document.getElementById('dpPickedCountBadge');
    const dpClearRoomsBtn = document.getElementById('dpClearRoomsBtn');
    const dpHinhThuc = document.getElementById('dpHinhThucThue');
    const dpSoNguoi = document.getElementById('dpSoNguoiDuKien');
    const dpSummary = document.getElementById('dpRoomSummary');
    const dpModeSpecific = document.getElementById('dpModeSpecific');
    const dpModeUnassigned = document.getElementById('dpModeUnassigned');
    const dpModeSpecificLabel = document.getElementById('dpModeSpecificLabel');
    const dpModeUnassignedLabel = document.getElementById('dpModeUnassignedLabel');
    const dpSpecificRoomWrap = document.getElementById('dpSpecificRoomWrap');
    const dpUnassignedRoomWrap = document.getElementById('dpUnassignedRoomWrap');
    const dpSoPhongDuKien = document.getElementById('dpSoPhongDuKien');
    const dpUnassignedSummary = document.getElementById('dpUnassignedSummary');
    const dpSoKhachReq = document.getElementById('dpSoKhachReq');
    const dpModalFooterHint = document.getElementById('dpModalFooterHint');

    let activeRoomFilter = 'all';

    function isUnassignedMode() {
        return !!(dpModeUnassigned && dpModeUnassigned.checked);
    }

    function updateUnassignedSummary() {
        if (!dpUnassignedSummary) return;
        const roomsVal = dpSoPhongDuKien && dpSoPhongDuKien.value.trim() ? Number(dpSoPhongDuKien.value) : null;
        const guestsVal = dpSoNguoi && dpSoNguoi.value.trim() ? Number(dpSoNguoi.value) : null;
        const htLabel = dpHinhThuc && dpHinhThuc.options[dpHinhThuc.selectedIndex]
            ? dpHinhThuc.options[dpHinhThuc.selectedIndex].text.toLowerCase()
            : 'theo ngày';

        const parts = [];
        if (roomsVal && roomsVal > 0) parts.push(roomsVal + ' phòng');
        if (guestsVal && guestsVal > 0) parts.push(guestsVal + ' khách');

        if (parts.length === 0) {
            dpUnassignedSummary.className = 'dp-room-summary mt-auto';
            dpUnassignedSummary.textContent = 'Nhập số phòng dự kiến hoặc số khách dự kiến để lưu phiếu giữ chỗ.';
            return;
        }
        dpUnassignedSummary.className = 'dp-room-summary is-selected mt-auto';
        dpUnassignedSummary.textContent = 'Dự kiến giữ chỗ: ' + parts.join(' • ') + ' (' + htLabel + ') — sẽ chọn phòng cụ thể khi khách nhận phòng.';
    }

    function syncRoomModeUi() {
        const unassigned = isUnassignedMode();
        if (dpModeSpecificLabel) dpModeSpecificLabel.classList.toggle('is-active', !unassigned);
        if (dpModeUnassignedLabel) dpModeUnassignedLabel.classList.toggle('is-active', unassigned);
        if (dpSpecificRoomWrap) dpSpecificRoomWrap.classList.toggle('d-none', unassigned);
        if (dpUnassignedRoomWrap) dpUnassignedRoomWrap.classList.toggle('d-none', !unassigned);
        if (dpSoKhachReq) dpSoKhachReq.classList.toggle('d-none', unassigned);
        if (dpSoNguoi) dpSoNguoi.required = !unassigned;
        if (dpModalFooterHint) {
            dpModalFooterHint.textContent = unassigned
                ? 'Đặt giữ chỗ theo số phòng / số khách dự kiến — chọn phòng trống khi nhận phòng.'
                : 'Nhấn vào thẻ phòng để chọn nhanh nhiều phòng cùng lúc.';
        }
        if (unassigned) {
            updateUnassignedSummary();
        }
    }

    if (dpModeSpecific) dpModeSpecific.addEventListener('change', syncRoomModeUi);
    if (dpModeUnassigned) dpModeUnassigned.addEventListener('change', syncRoomModeUi);
    if (dpSoPhongDuKien) dpSoPhongDuKien.addEventListener('input', updateUnassignedSummary);

    function normalizeText(str) {
        return String(str || '')
            .toLowerCase()
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '')
            .replace(/đ/g, 'd')
            .trim();
    }

    function getUnitSuffix(ht) {
        if (ht === '1') return '/giờ';
        if (ht === '2') return '/đêm';
        return '/ngày';
    }

    function getPriceByMode(el, ht) {
        if (ht === '1') return Number(el.dataset.giagio || 0);
        if (ht === '2') return Number(el.dataset.giaquadem || 0);
        return Number(el.dataset.giangay || 0);
    }

    function refreshRoomCardPrices() {
        const ht = dpHinhThuc ? dpHinhThuc.value : '3';
        const suffix = getUnitSuffix(ht);
        dpRoomCards.forEach(function (card) {
            const check = card.querySelector('.dp-pick-check');
            const priceEl = card.querySelector('[data-role="room-price"]');
            if (!check || !priceEl) return;
            const price = getPriceByMode(check, ht);
            priceEl.textContent = price.toLocaleString('vi-VN') + ' đ' + suffix;
        });
    }

    function filterRoomCards() {
        if (!dpRoomGrid) return;
        const keyword = normalizeText(dpRoomSearchInput ? dpRoomSearchInput.value : '');
        let visibleCount = 0;

        dpRoomCards.forEach(function (card) {
            const matchesFilter = activeRoomFilter === 'all'
                || (activeRoomFilter === 'ready' && card.dataset.ready === '1')
                || (activeRoomFilter.startsWith('floor-') && ('floor-' + card.dataset.floor) === activeRoomFilter);

            const searchText = normalizeText(card.dataset.search || '');
            const matchesKeyword = !keyword || searchText.indexOf(keyword) !== -1;
            const visible = matchesFilter && matchesKeyword;

            card.classList.toggle('d-none', !visible);
            if (visible) visibleCount++;
        });

        if (dpRoomFilterEmpty) {
            dpRoomFilterEmpty.classList.toggle('d-none', visibleCount > 0);
        }
        dpRoomGrid.classList.toggle('d-none', visibleCount === 0);
    }

    function getSelectionCapacityAndTotal() {
        const ht = dpHinhThuc ? dpHinhThuc.value : '3';
        let maxGuests = 0;
        let totalUnitPrice = 0;
        const labels = [];

        dpRoomChecks.forEach(function (chk) {
            const card = chk.closest('.dp-pick-room');
            if (card) card.classList.toggle('is-selected', chk.checked);
            if (!chk.checked) return;

            maxGuests += Number(chk.dataset.maxguests || 2);
            totalUnitPrice += getPriceByMode(chk, ht);
            if (chk.dataset.roomlabel) labels.push(chk.dataset.roomlabel);
        });

        return { count: labels.length, maxGuests: maxGuests, totalUnitPrice: totalUnitPrice, labels: labels };
    }

    function updateBookingSummary() {
        refreshRoomCardPrices();
        const info = getSelectionCapacityAndTotal();
        if (dpSoNguoi) {
            dpSoNguoi.max = '50';
        }

        if (dpPickedCountBadge) {
            dpPickedCountBadge.classList.toggle('d-none', info.count === 0);
            dpPickedCountBadge.textContent = 'Đã chọn ' + info.count + ' phòng';
        }
        if (dpClearRoomsBtn) {
            dpClearRoomsBtn.classList.toggle('d-none', info.count === 0);
        }

        if (!dpSummary) return;
        if (info.count === 0) {
            dpSummary.className = 'dp-room-summary mt-auto';
            dpSummary.textContent = 'Chọn phòng để xem sức chứa tiêu chuẩn và tổng đơn giá dự kiến.';
            return;
        }

        const ht = dpHinhThuc ? dpHinhThuc.value : '3';
        const htLabel = dpHinhThuc && dpHinhThuc.options[dpHinhThuc.selectedIndex]
            ? dpHinhThuc.options[dpHinhThuc.selectedIndex].text.toLowerCase()
            : 'theo ngày';
        const guestCount = dpSoNguoi ? Number(dpSoNguoi.value || 1) : 1;
        const over = guestCount > info.maxGuests;

        dpSummary.className = over
            ? 'dp-room-summary is-warning mt-auto'
            : 'dp-room-summary is-selected mt-auto';

        dpSummary.innerHTML = '';
        const chipsWrap = document.createElement('div');
        chipsWrap.className = 'dp-summary-chips';
        info.labels.forEach(function (lbl) {
            const chip = document.createElement('span');
            chip.className = 'dp-summary-chip';
            chip.textContent = lbl;
            chipsWrap.appendChild(chip);
        });
        dpSummary.appendChild(chipsWrap);

        const detailLine = document.createElement('div');
        const appendStrong = function (text) {
            const el = document.createElement('strong');
            el.textContent = text;
            detailLine.appendChild(el);
        };
        detailLine.appendChild(document.createTextNode('Tiêu chuẩn tối đa: '));
        appendStrong(info.maxGuests + ' khách');
        detailLine.appendChild(document.createTextNode(' • Tổng đơn giá (' + htLabel + '): '));
        appendStrong(info.totalUnitPrice.toLocaleString('vi-VN') + ' đ' + getUnitSuffix(ht));
        if (over) {
            detailLine.appendChild(document.createTextNode(' — '));
            appendStrong('Vượt sức chứa tiêu chuẩn!');
        }
        dpSummary.appendChild(detailLine);
    }

    dpRoomChecks.forEach(function (chk) {
        chk.addEventListener('change', updateBookingSummary);
    });
    if (dpRoomSearchInput) {
        dpRoomSearchInput.addEventListener('input', filterRoomCards);
    }
    if (dpRoomFilterTabs) {
        dpRoomFilterTabs.querySelectorAll('.dp-floor-tab').forEach(function (tab) {
            tab.addEventListener('click', function () {
                activeRoomFilter = tab.dataset.filter || 'all';
                dpRoomFilterTabs.querySelectorAll('.dp-floor-tab').forEach(function (t) {
                    t.classList.toggle('is-active', t === tab);
                });
                filterRoomCards();
            });
        });
    }
    if (dpClearRoomsBtn) {
        dpClearRoomsBtn.addEventListener('click', function () {
            dpRoomChecks.forEach(function (chk) { chk.checked = false; });
            updateBookingSummary();
        });
    }

    if (dpHinhThuc) dpHinhThuc.addEventListener('change', function () {
        traManuallyEdited = false;
        applySuggestedCheckout(true);
        updateBookingSummary();
        updateUnassignedSummary();
    });
    if (dpSoNguoi) dpSoNguoi.addEventListener('input', function () {
        updateBookingSummary();
        updateUnassignedSummary();
    });

    const nhanEl = document.getElementById('dpNgayNhan');
    const traEl = document.getElementById('dpNgayTra');
    const traHintEl = document.getElementById('dpNgayTraHint');
    let traManuallyEdited = false;

    function toLocalInputValue(dateObj) {
        const pad = function (n) { return String(n).padStart(2, '0'); };
        return dateObj.getFullYear() + '-' + pad(dateObj.getMonth() + 1) + '-' + pad(dateObj.getDate())
            + 'T' + pad(dateObj.getHours()) + ':' + pad(dateObj.getMinutes());
    }

    function parseLocalInputValue(val) {
        if (!val) return null;
        const m = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2})/.exec(String(val));
        if (m) {
            return new Date(Number(m[1]), Number(m[2]) - 1, Number(m[3]), Number(m[4]), Number(m[5]), 0, 0);
        }
        const dt = new Date(val);
        return Number.isNaN(dt.getTime()) ? null : dt;
    }

    function computeSuggestedCheckout(startDt, ht) {
        if (ht === '1') {
            return new Date(startDt.getTime() + 2 * 60 * 60 * 1000);
        }
        if (ht === '2') {
            const checkout = new Date(startDt.getFullYear(), startDt.getMonth(), startDt.getDate(), 12, 0, 0, 0);
            if (startDt.getHours() >= 6) {
                checkout.setDate(checkout.getDate() + 1);
            }
            return checkout;
        }
        return new Date(startDt.getTime() + 24 * 60 * 60 * 1000);
    }

    function updateCheckoutHint() {
        if (!traHintEl) return;
        const ht = dpHinhThuc ? dpHinhThuc.value : '3';
        const startDt = parseLocalInputValue(nhanEl ? nhanEl.value : '');
        const endDt = parseLocalInputValue(traEl ? traEl.value : '');
        if (!startDt || !endDt || endDt <= startDt) {
            traHintEl.textContent = 'Tự gợi ý theo hình thức thuê (có thể chỉnh tay).';
            return;
        }

        const diffMs = endDt.getTime() - startDt.getTime();
        if (ht === '1') {
            const hours = Math.max(1, Math.ceil(diffMs / (60 * 60 * 1000)));
            traHintEl.textContent = 'Dự kiến thuê theo giờ: ' + hours + ' giờ (có thể chỉnh tay).';
            return;
        }
        if (ht === '2') {
            const toBizDay = function (d) {
                const base = new Date(d.getFullYear(), d.getMonth(), d.getDate());
                if (d.getHours() < 6) base.setDate(base.getDate() - 1);
                return base;
            };
            const nights = Math.max(1, Math.round((toBizDay(endDt) - toBizDay(startDt)) / (24 * 60 * 60 * 1000)));
            const hh = String(endDt.getHours()).padStart(2, '0');
            const mm = String(endDt.getMinutes()).padStart(2, '0');
            traHintEl.textContent = 'Dự kiến qua đêm: ' + nights + ' đêm • Trả ' + hh + ':' + mm + ' (có thể chỉnh tay).';
            return;
        }
        const days = Math.max(1, Math.ceil(diffMs / (24 * 60 * 60 * 1000)));
        traHintEl.textContent = 'Dự kiến thuê theo ngày: ' + days + ' ngày (có thể chỉnh tay).';
    }

    function applySuggestedCheckout(forceUpdate) {
        if (!nhanEl || !traEl) return;
        const startDt = parseLocalInputValue(nhanEl.value);
        if (!startDt) return;

        const ht = dpHinhThuc ? dpHinhThuc.value : '3';
        const currentEnd = parseLocalInputValue(traEl.value);
        if (forceUpdate || !traManuallyEdited || !currentEnd || currentEnd <= startDt) {
            traEl.value = toLocalInputValue(computeSuggestedCheckout(startDt, ht));
        }
        updateCheckoutHint();
    }

    if (nhanEl) {
        nhanEl.addEventListener('change', function () {
            applySuggestedCheckout(false);
        });
    }
    if (traEl) {
        traEl.addEventListener('input', function () {
            traManuallyEdited = true;
            updateCheckoutHint();
        });
        traEl.addEventListener('change', function () {
            traManuallyEdited = true;
            updateCheckoutHint();
        });
    }

    document.querySelectorAll('.js-open-create-datphong').forEach(function (btn) {
        btn.addEventListener('click', function () {
            if (createError) { createError.textContent = ''; createError.classList.add('d-none'); }
            if (dpRoomSearchInput) dpRoomSearchInput.value = '';
            activeRoomFilter = 'all';
            if (dpRoomFilterTabs) {
                dpRoomFilterTabs.querySelectorAll('.dp-floor-tab').forEach(function (t) {
                    t.classList.toggle('is-active', t.dataset.filter === 'all');
                });
            }
            if (dpModeSpecific) dpModeSpecific.checked = true;
            if (dpSoPhongDuKien) dpSoPhongDuKien.value = '';
            if (dpSoNguoi && !dpSoNguoi.value) dpSoNguoi.value = '1';
            syncRoomModeUi();
            const now = new Date();
            traManuallyEdited = false;
            if (nhanEl && !nhanEl.value) nhanEl.value = toLocalInputValue(now);
            applySuggestedCheckout(true);
            filterRoomCards();
            updateBookingSummary();
            if (createModal) createModal.show();
        });
    });

    document.querySelectorAll('.js-open-huy-datphong').forEach(function (btn) {
        btn.addEventListener('click', function () {
            if (huyError) { huyError.textContent = ''; huyError.classList.add('d-none'); }
            document.getElementById('huyDpId').value = btn.dataset.id || '';
            document.getElementById('huyDpMaLabel').textContent = btn.dataset.ma || '';
            document.getElementById('huyDpLyDo').value = '';
            if (huyModal) huyModal.show();
        });
    });

    async function submitAjax(form, errBox, btn, customFormData) {
        if (!form) return;
        if (errBox) { errBox.textContent = ''; errBox.classList.add('d-none'); }
        if (btn) btn.disabled = true;
        try {
            const res = await fetch(form.action, {
                method: 'POST',
                body: customFormData || new FormData(form),
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });
            const payload = await res.json().catch(function () { return null; });
            if (!res.ok || !payload || !payload.success) {
                if (errBox) {
                    errBox.textContent = (payload && payload.message) ? payload.message : 'Thao tác thất bại.';
                    errBox.classList.remove('d-none');
                }
                return;
            }
            window.location.reload();
        } catch {
            if (errBox) {
                errBox.textContent = 'Lỗi kết nối đến máy chủ.';
                errBox.classList.remove('d-none');
            }
        } finally {
            if (btn) btn.disabled = false;
        }
    }

    function showCreateError(msg) {
        if (!createError) return;
        createError.textContent = msg;
        createError.classList.remove('d-none');
        createError.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
    }

    if (createForm) createForm.addEventListener('submit', async function (e) {
        e.preventDefault();
        if (createError) { createError.textContent = ''; createError.classList.add('d-none'); }

        const unassigned = isUnassignedMode();
        const info = getSelectionCapacityAndTotal();
        if (!unassigned && info.count === 0) {
            showCreateError('Vui lòng chọn ít nhất một phòng cần đặt.');
            return;
        }

        const startDt = parseLocalInputValue(nhanEl ? nhanEl.value : '');
        const endDt = parseLocalInputValue(traEl ? traEl.value : '');
        if (!startDt || !endDt) {
            showCreateError('Vui lòng chọn đầy đủ ngày nhận và ngày trả dự kiến.');
            return;
        }
        if (endDt < startDt) {
            showCreateError('Ngày trả dự kiến không được nhỏ hơn ngày nhận dự kiến.');
            return;
        }

        const rawRooms = dpSoPhongDuKien ? dpSoPhongDuKien.value.trim() : '';
        const rawGuests = dpSoNguoi ? dpSoNguoi.value.trim() : '';
        const roomEst = rawRooms ? Number(rawRooms) : null;
        const guestCount = rawGuests ? Number(rawGuests) : null;

        if (unassigned) {
            if (roomEst !== null && (roomEst < 1 || roomEst > 50 || !Number.isInteger(roomEst))) {
                showCreateError('Số phòng dự kiến phải từ 1 đến 50.');
                return;
            }
            if (guestCount !== null && (guestCount < 1 || guestCount > 50 || !Number.isInteger(guestCount))) {
                showCreateError('Số khách dự kiến phải từ 1 đến 50.');
                return;
            }
            if ((roomEst === null || roomEst < 1) && (guestCount === null || guestCount < 1)) {
                showCreateError('Vui lòng nhập số phòng dự kiến hoặc số khách dự kiến.');
                return;
            }
        } else {
            if (!guestCount || guestCount < 1 || guestCount > 50) {
                showCreateError('Số khách dự kiến phải từ 1 đến 50.');
                return;
            }
        }

        const fd = new FormData(createForm);
        if (unassigned) {
            fd.delete('PhongIds');
        }
        if (!unassigned && info.count > 0 && guestCount > info.maxGuests) {
            const msg = 'Số khách dự kiến (' + guestCount + ' người) vượt quá sức chứa tiêu chuẩn của các phòng đã chọn ('
                + info.maxGuests + ' người). Bạn có chắc chắn muốn đặt với ' + guestCount + ' khách không?';
            const ok = window.HotelConfirm
                ? await window.HotelConfirm.ask({
                    title: 'Cảnh báo vượt số khách tiêu chuẩn',
                    message: msg,
                    confirmText: 'Xác nhận đặt phòng',
                    cancelText: 'Hủy'
                })
                : window.confirm(msg);
            if (!ok) return;
            fd.set('XacNhanVuotSucChua', 'true');
        }
        submitAjax(createForm, createError, createSubmitBtn, fd);
    });
    if (huyForm) huyForm.addEventListener('submit', function (e) { e.preventDefault(); submitAjax(huyForm, huyError, huySubmitBtn); });

    const pickRoomModalEl = document.getElementById('pickRoomCheckInModal');
    const pickRoomModal = pickRoomModalEl ? bs.Modal.getOrCreateInstance(pickRoomModalEl) : null;
    const pickRoomGrid = document.getElementById('pickRoomGrid');
    const pickRoomSearchInput = document.getElementById('pickRoomSearchInput');
    const pickRoomEmpty = document.getElementById('pickRoomEmpty');
    const pickRoomCards = pickRoomGrid ? Array.from(pickRoomGrid.querySelectorAll('.js-pick-room-go')) : [];
    let activePickDatPhongId = '';

    function filterPickRoomCards() {
        if (!pickRoomGrid) return;
        const kw = normalizeText(pickRoomSearchInput ? pickRoomSearchInput.value : '');
        let visible = 0;
        pickRoomCards.forEach(function (card) {
            const ok = !kw || normalizeText(card.dataset.search || '').indexOf(kw) !== -1;
            card.classList.toggle('d-none', !ok);
            if (ok) visible++;
        });
        if (pickRoomEmpty) pickRoomEmpty.classList.toggle('d-none', visible > 0);
        pickRoomGrid.classList.toggle('d-none', visible === 0);
    }

    if (pickRoomSearchInput) {
        pickRoomSearchInput.addEventListener('input', filterPickRoomCards);
    }

    document.querySelectorAll('.js-open-pick-room-checkin').forEach(function (btn) {
        btn.addEventListener('click', function () {
            activePickDatPhongId = btn.dataset.datphongid || '';
            const maEl = document.getElementById('pickRoomDpMa');
            const khachEl = document.getElementById('pickRoomDpKhach');
            const estEl = document.getElementById('pickRoomDpEstimate');
            if (maEl) maEl.textContent = btn.dataset.ma || '';
            if (khachEl) khachEl.textContent = btn.dataset.khach || '';

            const estParts = [];
            if (btn.dataset.sophong) estParts.push(btn.dataset.sophong + ' phòng');
            if (btn.dataset.songuoi) estParts.push(btn.dataset.songuoi + ' khách');
            if (btn.dataset.hinhthuc) estParts.push(btn.dataset.hinhthuc);
            if (estEl) estEl.textContent = estParts.length ? (' • Dự kiến: ' + estParts.join(' • ')) : '';

            if (pickRoomSearchInput) pickRoomSearchInput.value = '';
            filterPickRoomCards();
            if (pickRoomModal) pickRoomModal.show();
        });
    });

    pickRoomCards.forEach(function (card) {
        card.addEventListener('click', function () {
            const phongId = card.dataset.phongid || '';
            if (!phongId || !activePickDatPhongId || !pickRoomGrid) return;
            const baseUrl = pickRoomGrid.dataset.nhanphongUrl || '/LuuTru/NhanPhong';
            const returnUrl = pickRoomGrid.dataset.returnUrl || '/DatPhong';
            const url = baseUrl
                + '?phongId=' + encodeURIComponent(phongId)
                + '&datPhongId=' + encodeURIComponent(activePickDatPhongId)
                + '&returnUrl=' + encodeURIComponent(returnUrl);
            window.location.href = url;
        });
    });
})();
