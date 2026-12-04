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

    const updateEstModalEl = document.getElementById('updateEstimateModal');
    const updateEstForm = document.getElementById('updateEstimateForm');
    const updEstError = document.getElementById('updEstError');
    const updEstSubmitBtn = document.getElementById('updEstSubmitBtn');

    const createModal = createModalEl ? bs.Modal.getOrCreateInstance(createModalEl) : null;
    const huyModal = huyModalEl ? bs.Modal.getOrCreateInstance(huyModalEl) : null;
    const updateEstModal = updateEstModalEl ? bs.Modal.getOrCreateInstance(updateEstModalEl) : null;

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
    const dpSpecificQuotaBanner = document.getElementById('dpSpecificQuotaBanner');
    const dpModeSpecific = document.getElementById('dpModeSpecific');
    const dpModeUnassigned = document.getElementById('dpModeUnassigned');
    const dpModeSpecificLabel = document.getElementById('dpModeSpecificLabel');
    const dpModeUnassignedLabel = document.getElementById('dpModeUnassignedLabel');
    const dpSpecificRoomWrap = document.getElementById('dpSpecificRoomWrap');
    const dpUnassignedRoomWrap = document.getElementById('dpUnassignedRoomWrap');
    const dpSoPhongDuKien = document.getElementById('dpSoPhongDuKien');
    const dpUnassignedMinusBtn = document.getElementById('dpUnassignedMinusBtn');
    const dpUnassignedPlusBtn = document.getElementById('dpUnassignedPlusBtn');
    const dpUnassignedAvailBadge = document.getElementById('dpUnassignedAvailBadge');
    const dpUnassignedAvailWarning = document.getElementById('dpUnassignedAvailWarning');
    const dpUnassignedQuotaStats = document.getElementById('dpUnassignedQuotaStats');
    const dpUnassignedDayBreakdown = document.getElementById('dpUnassignedDayBreakdown');
    const dpUnassignedConflictsList = document.getElementById('dpUnassignedConflictsList');
    const dpUnassignedSummary = document.getElementById('dpUnassignedSummary');
    const dpSoKhachReq = document.getElementById('dpSoKhachReq');
    const dpModalFooterHint = document.getElementById('dpModalFooterHint');

    dpRoomCards.forEach(function (card) {
        const statusEl = card.querySelector('.dp-pick-status');
        if (statusEl) {
            card.dataset.origStatusText = statusEl.textContent || '';
            card.dataset.origStatusClass = statusEl.className || 'dp-pick-status';
        }
    });

    let activeRoomFilter = 'all';
    let currentWindowQuota = null;

    function isUnassignedMode() {
        return !!(dpModeUnassigned && dpModeUnassigned.checked);
    }

    function escapeHtml(str) {
        return String(str || '')
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;');
    }

    function formatMoney(num) {
        return Math.round(Number(num) || 0).toLocaleString('en-US') + ' đ';
    }

    function formatShortDt(isoStr) {
        if (!isoStr) return '';
        const dt = new Date(isoStr);
        if (Number.isNaN(dt.getTime())) return String(isoStr);
        const p = function (n) { return String(n).padStart(2, '0'); };
        return p(dt.getHours()) + ':' + p(dt.getMinutes()) + ' ' + p(dt.getDate()) + '/' + p(dt.getMonth() + 1);
    }

    function formatPhoneNote(phone) {
        const cleaned = String(phone || '').trim();
        return cleaned ? ('SĐT: ' + cleaned) : 'chưa có SĐT — cập nhật trước khi gọi';
    }

    function buildConflictDescription(q) {
        if (!q || !Array.isArray(q.holdingBookings) || q.holdingBookings.length === 0) {
            return '';
        }
        const top = q.holdingBookings.slice(0, 3).map(function (b) {
            return b.maDatPhong + ' - ' + b.tenKhachHang + ' (' + formatPhoneNote(b.soDienThoai) + ', '
                + b.soPhongGiu + ' phòng' + (b.laDatUocChung ? ' giữ chỗ' : ' đã xếp phòng')
                + ', ' + formatShortDt(b.ngayNhanDuKien) + '–' + formatShortDt(b.ngayTraDuKien) + ')';
        });
        return 'Lịch trùng: ' + top.join('; ')
            + (q.holdingBookings.length > 3 ? (' và ' + (q.holdingBookings.length - 3) + ' phiếu khác.') : '.');
    }

    function buildImpactWarning(q, requestedSlots) {
        if (!q) return '';
        const totalOps = Number(q.totalOperationalRooms) || 0;
        const remaining = Number(q.remainingAvailableSlots) || 0;
        const days = Array.isArray(q.dayBreakdowns) ? q.dayBreakdowns : [];
        let lead = '';

        if (!q.isHourlyWindow && days.length > 0 && requestedSlots > 0) {
            const shortfalls = days
                .filter(function (d) { return requestedSlots > Number(d.availableSlots || 0); })
                .map(function (d) {
                    const deficit = requestedSlots - Number(d.availableSlots || 0);
                    return d.label + ' thiếu ' + deficit + ' phòng (còn ' + d.availableSlots + '/' + totalOps + ')';
                });
            if (shortfalls.length > 0) {
                lead = 'Cảnh báo thiếu phòng — đặt ' + requestedSlots + ' phòng sẽ thiếu: ' + shortfalls.join('; ') + '.';
            }
        }
        if (!lead) {
            const deficit = Math.max(0, requestedSlots - remaining);
            lead = 'Cảnh báo thiếu phòng — đặt ' + requestedSlots + ' phòng nhưng khung giờ này chỉ còn '
                + remaining + '/' + totalOps + ' phòng trống'
                + (deficit > 0 ? (' (thiếu ' + deficit + ' phòng)') : '') + '.';
        }

        const conflicts = buildConflictDescription(q);
        return lead + (conflicts ? (' ' + conflicts) : '');
    }

    function getShortConflictBadge(reason) {
        const txt = String(reason || '').trim();
        if (!txt) return 'Đang bận';
        const parenIdx = txt.indexOf('(');
        const head = (parenIdx > 0 ? txt.slice(0, parenIdx) : txt).trim();
        return head.length <= 24 ? head : (head.slice(0, 22) + '…');
    }

    function syncSpecificRoomHardConflicts(q) {
        if (!dpRoomCards || dpRoomCards.length === 0) return;
        const unavailIds = new Set(
            (q && Array.isArray(q.specificUnavailableRoomIds) ? q.specificUnavailableRoomIds : [])
                .map(function (id) { return String(id).toLowerCase(); })
        );
        const reasonMap = {};
        if (q && q.specificConflictReasons && typeof q.specificConflictReasons === 'object') {
            Object.keys(q.specificConflictReasons).forEach(function (k) {
                reasonMap[String(k).toLowerCase()] = q.specificConflictReasons[k];
            });
        }

        let uncheckedAny = false;
        dpRoomCards.forEach(function (card) {
            const chk = card.querySelector('.dp-pick-check');
            const statusEl = card.querySelector('.dp-pick-status');
            let noteEl = card.querySelector('.dp-pick-conflict-note');
            if (!chk) return;
            const pid = String(chk.value || '').toLowerCase();
            if (unavailIds.has(pid)) {
                const fullReason = reasonMap[pid] || 'Đang có khách / đã đặt';
                const shortBadge = getShortConflictBadge(fullReason);
                card.classList.add('is-hard-conflict');
                card.title = fullReason;
                chk.disabled = true;
                if (chk.checked) {
                    chk.checked = false;
                    uncheckedAny = true;
                }
                if (statusEl) {
                    statusEl.className = 'dp-pick-status is-conflict';
                    statusEl.textContent = shortBadge;
                }
                if (fullReason !== shortBadge) {
                    if (!noteEl) {
                        noteEl = document.createElement('div');
                        noteEl.className = 'dp-pick-conflict-note';
                        card.appendChild(noteEl);
                    }
                    noteEl.textContent = fullReason;
                } else if (noteEl) {
                    noteEl.remove();
                }
            } else {
                card.classList.remove('is-hard-conflict');
                card.removeAttribute('title');
                chk.disabled = false;
                if (statusEl) {
                    statusEl.className = card.dataset.origStatusClass || 'dp-pick-status';
                    statusEl.textContent = card.dataset.origStatusText || '';
                }
                if (noteEl) {
                    noteEl.remove();
                }
            }
        });

        if (uncheckedAny) {
            updateBookingSummary();
        }
    }

    function renderQuotaBox(q, roomsVal, els) {
        if (!q || !els) return;
        const totalOps = Number(q.totalOperationalRooms) || 0;
        const specificBusy = Number(q.occupiedOrSpecificBookedCount) || 0;
        const unassignedHeld = Number(q.unassignedHeldSlots) || 0;
        const remaining = Number(q.remainingAvailableSlots) || 0;
        const holdings = Array.isArray(q.holdingBookings) ? q.holdingBookings : [];
        const days = Array.isArray(q.dayBreakdowns) ? q.dayBreakdowns : [];
        const shortage = !!(roomsVal && roomsVal > remaining);

        if (els.badge) {
            els.badge.textContent = 'Còn trống: ' + remaining + ' / ' + totalOps + ' phòng';
            els.badge.className = shortage ? 'dp-picked-badge bg-danger-subtle text-danger border-danger-subtle' : 'dp-picked-badge';
        }

        if (els.stats) {
            const availCls = remaining === 0 || shortage ? 'is-danger' : 'is-avail';
            els.stats.innerHTML =
                '<div class="dp-quota-stat-cell"><span>Tổng phòng</span><strong>' + totalOps + '</strong></div>'
                + '<div class="dp-quota-stat-cell"><span>Đang ở</span><strong>' + specificBusy + '</strong></div>'
                + '<div class="dp-quota-stat-cell"><span>Đang giữ chỗ</span><strong>' + unassignedHeld + '</strong></div>'
                + '<div class="dp-quota-stat-cell ' + availCls + '"><span>Còn trống</span><strong>' + remaining + '</strong></div>';
        }

        if (els.days) {
            if (days.length > 1 && !q.isHourlyWindow) {
                els.days.innerHTML = '<div class="dp-quota-section-title">Chi tiết theo từng ngày</div>'
                    + days.map(function (d) {
                        const occ = Number(d.occupiedCount) || 0;
                        const held = Number(d.estimateHeldCount) || 0;
                        const avail = Number(d.availableSlots) || 0;
                        const isShort = !!(roomsVal && roomsVal > avail);
                        const isWarn = !isShort && (held > 0 || avail <= 2);
                        const cls = 'dp-quota-day-row' + (isShort ? ' is-shortfall' : (isWarn ? ' is-warn' : ''));
                        const detailParts = [];
                        if (occ > 0) detailParts.push(occ + ' đang ở');
                        if (held > 0) detailParts.push(held + ' giữ chỗ');
                        const detailText = detailParts.length > 0 ? detailParts.join(' · ') : 'Chưa có lịch';
                        return '<div class="' + cls + '">'
                            + '<span class="dp-quota-day-date">' + escapeHtml(d.label) + '</span>'
                            + '<span class="dp-quota-day-detail">' + escapeHtml(detailText) + '</span>'
                            + '<span class="dp-quota-day-avail">Trống ' + avail + '/' + totalOps
                            + (isShort ? (' · Thiếu ' + (roomsVal - avail)) : '') + '</span>'
                            + '</div>';
                    }).join('');
                els.days.classList.remove('d-none');
            } else {
                els.days.innerHTML = '';
                els.days.classList.add('d-none');
            }
        }

        if (els.conflicts) {
            if (holdings.length === 0) {
                els.conflicts.innerHTML = '';
                els.conflicts.classList.add('d-none');
            } else {
                const openAttr = shortage ? ' open' : '';
                const summaryTitle = 'Chi tiết ' + holdings.length + ' phiếu đặt trước (đã trừ vào số trống ở trên)';
                els.conflicts.innerHTML =
                    '<details class="dp-quota-details"' + openAttr + '>'
                    + '<summary class="dp-quota-summary"><span>' + escapeHtml(summaryTitle) + '</span></summary>'
                    + '<div class="dp-quota-conflict-list">'
                    + holdings.map(function (b) {
                        const sdtText = String(b.soDienThoai || '').trim() ? ('SĐT: ' + b.soDienThoai.trim()) : 'Chưa có SĐT';
                        const badgeText = b.soPhongGiu + ' phòng · ' + (b.laDatUocChung ? 'Giữ chỗ' : 'Đã xếp phòng');
                        return '<div class="dp-quota-conflict-item">'
                            + '<div class="dp-quota-conflict-top">'
                            + '<div><strong>' + escapeHtml(b.tenKhachHang) + '</strong> <span class="text-muted">· ' + escapeHtml(b.maDatPhong) + '</span></div>'
                            + '<span class="dp-quota-conflict-badge">' + escapeHtml(badgeText) + '</span>'
                            + '</div>'
                            + '<div class="dp-quota-conflict-meta">'
                            + '<span>' + escapeHtml(sdtText) + '</span>'
                            + '<span>' + escapeHtml(formatShortDt(b.ngayNhanDuKien)) + ' → ' + escapeHtml(formatShortDt(b.ngayTraDuKien)) + '</span>'
                            + '</div>'
                            + '</div>';
                    }).join('')
                    + '</div>'
                    + '</details>';
                els.conflicts.classList.remove('d-none');
            }
        }

        if (els.warning) {
            if (shortage) {
                els.warning.textContent = buildImpactWarning(q, roomsVal)
                    + ' (Vẫn có thể lưu — nên gọi xác nhận với khách trước để tránh thiếu phòng).';
                els.warning.classList.remove('d-none');
            } else {
                els.warning.textContent = '';
                els.warning.classList.add('d-none');
            }
        }
    }

    function renderWindowQuota() {
        const q = currentWindowQuota;
        const roomsVal = dpSoPhongDuKien && dpSoPhongDuKien.value.trim() ? Number(dpSoPhongDuKien.value) : null;
        const guestsVal = dpSoNguoi && dpSoNguoi.value.trim() ? Number(dpSoNguoi.value) : null;
        const htLabel = dpHinhThuc && dpHinhThuc.options[dpHinhThuc.selectedIndex]
            ? dpHinhThuc.options[dpHinhThuc.selectedIndex].text.toLowerCase()
            : 'theo ngày';

        if (q) {
            syncSpecificRoomHardConflicts(q);

            const totalOps = Number(q.totalOperationalRooms) || 0;
            const unassignedHeld = Number(q.unassignedHeldSlots) || 0;
            const remaining = Number(q.remainingAvailableSlots) || 0;

            renderQuotaBox(q, roomsVal, {
                badge: dpUnassignedAvailBadge,
                stats: dpUnassignedQuotaStats,
                days: dpUnassignedDayBreakdown,
                conflicts: dpUnassignedConflictsList,
                warning: dpUnassignedAvailWarning
            });

            if (dpSpecificQuotaBanner) {
                const info = getSelectionCapacityAndTotal();
                if (info.count > remaining) {
                    dpSpecificQuotaBanner.textContent = buildImpactWarning(q, info.count)
                        + ' (Xác nhận lại trước khi lưu).';
                    dpSpecificQuotaBanner.className = 'alert alert-danger py-2 px-3 small mb-2';
                } else if (unassignedHeld > 0) {
                    dpSpecificQuotaBanner.textContent = 'Lưu ý: khung giờ này đang có phiếu giữ chỗ '
                        + unassignedHeld + ' phòng — còn trống ' + remaining + '/' + totalOps
                        + ' phòng (chọn quá ' + remaining + ' phòng sẽ cảnh báo). ' + buildConflictDescription(q);
                    dpSpecificQuotaBanner.className = 'alert alert-warning py-2 px-3 small mb-2';
                } else {
                    dpSpecificQuotaBanner.textContent = '';
                    dpSpecificQuotaBanner.className = 'alert alert-warning d-none py-2 px-3 small mb-2';
                }
            }
        }

        if (!dpUnassignedSummary) return;
        const parts = [];
        if (roomsVal && roomsVal > 0) parts.push(roomsVal + ' phòng (chọn phòng khi khách đến)');
        if (guestsVal && guestsVal > 0) parts.push(guestsVal + ' khách');

        if (!roomsVal || roomsVal < 1) {
            dpUnassignedSummary.className = 'dp-room-summary is-warning mt-auto';
            dpUnassignedSummary.textContent = 'Vui lòng nhập số phòng dự kiến từ 1 phòng trở lên.';
            return;
        }
        const hasShortage = q && roomsVal > Number(q.remainingAvailableSlots || 0);
        dpUnassignedSummary.className = hasShortage ? 'dp-room-summary is-warning mt-auto' : 'dp-room-summary is-selected mt-auto';
        dpUnassignedSummary.textContent = 'Dự kiến giữ chỗ: ' + parts.join(' • ') + ' (' + htLabel + ').';
    }

    async function refreshWindowQuota() {
        if (!dpUnassignedRoomWrap) return;
        const urlBase = dpUnassignedRoomWrap.dataset.quotaUrl;
        if (!urlBase) return;
        const nhanVal = nhanEl ? nhanEl.value : '';
        const traVal = traEl ? traEl.value : '';
        const htVal = dpHinhThuc ? dpHinhThuc.value : '3';
        if (!nhanVal || !traVal) return;

        try {
            const url = urlBase + '?ngayNhan=' + encodeURIComponent(nhanVal)
                + '&ngayTra=' + encodeURIComponent(traVal)
                + '&hinhThucThue=' + encodeURIComponent(htVal);
            const res = await fetch(url, { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
            const payload = await res.json().catch(function () { return null; });
            if (res.ok && payload && payload.success && payload.data) {
                currentWindowQuota = payload.data;
            }
        } catch {
            // Ignore transient fetch errors; server validates definitively on submit
        }
        renderWindowQuota();
    }

    function updateUnassignedSummary() {
        renderWindowQuota();
    }

    function syncRoomModeUi() {
        const unassigned = isUnassignedMode();
        if (dpModeSpecificLabel) dpModeSpecificLabel.classList.toggle('is-active', !unassigned);
        if (dpModeUnassignedLabel) dpModeUnassignedLabel.classList.toggle('is-active', unassigned);
        if (dpSpecificRoomWrap) dpSpecificRoomWrap.classList.toggle('d-none', unassigned);
        if (dpUnassignedRoomWrap) dpUnassignedRoomWrap.classList.toggle('d-none', !unassigned);
        if (dpSoKhachReq) dpSoKhachReq.classList.toggle('d-none', unassigned);
        if (dpSoNguoi) dpSoNguoi.required = !unassigned;
        if (dpSoPhongDuKien) {
            dpSoPhongDuKien.required = unassigned;
            if (unassigned && !dpSoPhongDuKien.value.trim()) {
                dpSoPhongDuKien.value = '1';
            }
        }
        if (dpModalFooterHint) {
            dpModalFooterHint.textContent = unassigned
                ? 'Chưa cần chọn phòng ngay — khi khách đến nhận mới chọn phòng thực tế.'
                : 'Nhấn vào thẻ phòng để chọn nhanh nhiều phòng cùng lúc.';
        }
        refreshWindowQuota();
    }

    if (dpModeSpecific) dpModeSpecific.addEventListener('change', syncRoomModeUi);
    if (dpModeUnassigned) dpModeUnassigned.addEventListener('change', syncRoomModeUi);
    if (dpSoPhongDuKien) dpSoPhongDuKien.addEventListener('input', updateUnassignedSummary);
    if (dpUnassignedMinusBtn) {
        dpUnassignedMinusBtn.addEventListener('click', function () {
            if (!dpSoPhongDuKien) return;
            const cur = Number(dpSoPhongDuKien.value || '1');
            dpSoPhongDuKien.value = String(Math.max(1, cur - 1));
            renderWindowQuota();
        });
    }
    if (dpUnassignedPlusBtn) {
        dpUnassignedPlusBtn.addEventListener('click', function () {
            if (!dpSoPhongDuKien) return;
            const cur = Number(dpSoPhongDuKien.value || '0');
            const next = Math.min(50, Math.max(1, cur + 1));
            dpSoPhongDuKien.value = String(next);
            renderWindowQuota();
        });
    }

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
            chk.addEventListener('change', function () {
                updateBookingSummary();
                renderWindowQuota();
            });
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
            renderWindowQuota();
        });
    }

    if (dpHinhThuc) dpHinhThuc.addEventListener('change', function () {
        traManuallyEdited = false;
        applySuggestedCheckout(true);
        updateBookingSummary();
        refreshWindowQuota();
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
            refreshWindowQuota();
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
            refreshWindowQuota();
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
            refreshWindowQuota();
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
        if (endDt <= startDt) {
            showCreateError('Ngày trả dự kiến phải sau ngày nhận dự kiến.');
            return;
        }

        const rawRooms = dpSoPhongDuKien ? dpSoPhongDuKien.value.trim() : '';
        const rawGuests = dpSoNguoi ? dpSoNguoi.value.trim() : '';
        const roomEst = rawRooms ? Number(rawRooms) : null;
        const guestCount = rawGuests ? Number(rawGuests) : null;

        if (unassigned) {
            if (roomEst === null || roomEst < 1 || roomEst > 50 || !Number.isInteger(roomEst)) {
                showCreateError('Vui lòng nhập số phòng dự kiến từ 1 đến 50.');
                return;
            }
            if (guestCount !== null && (guestCount < 1 || guestCount > 50 || !Number.isInteger(guestCount))) {
                showCreateError('Số khách dự kiến phải từ 1 đến 50.');
                return;
            }
        } else {
            if (!guestCount || guestCount < 1 || guestCount > 50) {
                showCreateError('Số khách dự kiến phải từ 1 đến 50.');
                return;
            }
        }

        const requestedSlots = unassigned ? (roomEst || 0) : info.count;
        let quotaOverrideConfirmed = false;
        if (currentWindowQuota && requestedSlots > 0 && requestedSlots > Number(currentWindowQuota.remainingAvailableSlots || 0)) {
            const conflictMsg = buildImpactWarning(currentWindowQuota, requestedSlots)
                + ' Bạn vẫn muốn tiếp tục lưu phiếu đặt phòng này không?';
            const keepGoing = window.HotelConfirm
                ? await window.HotelConfirm.ask({
                    title: 'Cảnh báo xung đột quỹ phòng',
                    message: conflictMsg,
                    confirmText: 'Vẫn tạo phiếu đặt',
                    cancelText: 'Quay lại chỉnh'
                })
                : window.confirm(conflictMsg);
            if (!keepGoing) return;
            quotaOverrideConfirmed = true;
        }

        const fd = new FormData(createForm);
        if (quotaOverrideConfirmed) {
            fd.set('XacNhanBoQuaCanhBao', 'true');
        }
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

    const updEstSoPhongEl = document.getElementById('updEstSoPhong');
    const updEstMinusBtn = document.getElementById('updEstMinusBtn');
    const updEstPlusBtn = document.getElementById('updEstPlusBtn');
    const updEstQuotaStats = document.getElementById('updEstQuotaStats');
    const updEstDayBreakdown = document.getElementById('updEstDayBreakdown');
    const updEstConflictsList = document.getElementById('updEstConflictsList');
    const updEstAvailWarning = document.getElementById('updEstAvailWarning');
    let currentUpdateEstQuota = null;

    function renderUpdateEstimateQuota() {
        if (!currentUpdateEstQuota) return;
        const roomsVal = updEstSoPhongEl && updEstSoPhongEl.value.trim() ? Number(updEstSoPhongEl.value) : null;
        renderQuotaBox(currentUpdateEstQuota, roomsVal, {
            stats: updEstQuotaStats,
            days: updEstDayBreakdown,
            conflicts: updEstConflictsList,
            warning: updEstAvailWarning
        });
    }

    if (updEstSoPhongEl) {
        updEstSoPhongEl.addEventListener('input', renderUpdateEstimateQuota);
    }
    if (updEstMinusBtn && updEstSoPhongEl) {
        updEstMinusBtn.addEventListener('click', function () {
            const cur = Number(updEstSoPhongEl.value || '1');
            updEstSoPhongEl.value = String(Math.max(1, cur - 1));
            renderUpdateEstimateQuota();
        });
    }
    if (updEstPlusBtn && updEstSoPhongEl) {
        updEstPlusBtn.addEventListener('click', function () {
            const cur = Number(updEstSoPhongEl.value || '0');
            updEstSoPhongEl.value = String(Math.min(50, Math.max(1, cur + 1)));
            renderUpdateEstimateQuota();
        });
    }

    document.querySelectorAll('.js-open-update-estimate').forEach(function (btn) {
        btn.addEventListener('click', async function () {
            if (updEstError) { updEstError.textContent = ''; updEstError.classList.add('d-none'); }
            if (updEstAvailWarning) { updEstAvailWarning.textContent = ''; updEstAvailWarning.classList.add('d-none'); }
            currentUpdateEstQuota = null;

            const idEl = document.getElementById('updEstId');
            const maEl = document.getElementById('updEstMa');
            const khachEl = document.getElementById('updEstKhach');
            const sdtEl = document.getElementById('updEstSdt');
            const tgEl = document.getElementById('updEstThoiGian');
            const htEl = document.getElementById('updEstHinhThuc');
            const cocEl = document.getElementById('updEstCoc');
            const hienTaiEl = document.getElementById('updEstHienTai');
            const snEl = document.getElementById('updEstSoNguoi');
            const gcEl = document.getElementById('updEstGhiChu');

            const dpId = btn.dataset.id || '';
            const curRooms = btn.dataset.sophong || '1';
            const curGuests = btn.dataset.songuoi || '';
            const sdt = (btn.dataset.sdt || '').trim();

            if (idEl) idEl.value = dpId;
            if (maEl) maEl.textContent = btn.dataset.ma || '';
            if (khachEl) khachEl.textContent = btn.dataset.khach || '—';
            if (sdtEl) sdtEl.textContent = sdt ? ('SĐT: ' + sdt) : 'Chưa có SĐT';
            if (tgEl) tgEl.textContent = (btn.dataset.nhanText || '—') + ' → ' + (btn.dataset.traText || '—');
            if (htEl) htEl.textContent = btn.dataset.hinhthucText || 'Theo ngày';
            if (cocEl) cocEl.textContent = 'Tiền cọc: ' + (btn.dataset.coc || '0 đ');
            if (hienTaiEl) hienTaiEl.textContent = curRooms + ' phòng' + (curGuests ? (' · ' + curGuests + ' khách') : '');

            if (updEstSoPhongEl) updEstSoPhongEl.value = curRooms;
            if (snEl) snEl.value = curGuests;
            if (gcEl) gcEl.value = btn.dataset.ghichu || '';

            if (updEstQuotaStats) updEstQuotaStats.textContent = 'Đang kiểm tra lượng phòng trống trong khung giờ của phiếu...';
            if (updEstDayBreakdown) { updEstDayBreakdown.innerHTML = ''; updEstDayBreakdown.classList.add('d-none'); }
            if (updEstConflictsList) { updEstConflictsList.innerHTML = ''; updEstConflictsList.classList.add('d-none'); }

            if (updateEstModal) updateEstModal.show();

            const urlBase = updateEstForm ? updateEstForm.dataset.quotaUrl : '';
            const nhanIso = btn.dataset.nhanIso || '';
            const traIso = btn.dataset.traIso || '';
            const ht = btn.dataset.hinhthuc || '3';
            if (!urlBase || !nhanIso || !traIso) return;

            try {
                const url = urlBase
                    + '?ngayNhan=' + encodeURIComponent(nhanIso)
                    + '&ngayTra=' + encodeURIComponent(traIso)
                    + '&hinhThucThue=' + encodeURIComponent(ht)
                    + '&excludeDatPhongId=' + encodeURIComponent(dpId);
                const res = await fetch(url, { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
                const payload = await res.json().catch(function () { return null; });
                if (res.ok && payload && payload.success && payload.data) {
                    currentUpdateEstQuota = payload.data;
                    renderUpdateEstimateQuota();
                } else if (updEstQuotaStats) {
                    updEstQuotaStats.textContent = 'Không tải được thống kê phòng trống.';
                }
            } catch {
                if (updEstQuotaStats) updEstQuotaStats.textContent = 'Không tải được thống kê phòng trống.';
            }
        });
    });
    if (updateEstForm) {
        updateEstForm.addEventListener('submit', async function (e) {
            e.preventDefault();
            const newRooms = updEstSoPhongEl && updEstSoPhongEl.value.trim() ? Number(updEstSoPhongEl.value) : 0;
            if (currentUpdateEstQuota && newRooms > Number(currentUpdateEstQuota.remainingAvailableSlots || 0)) {
                const msg = buildImpactWarning(currentUpdateEstQuota, newRooms)
                    + ' Bạn vẫn muốn cập nhật số phòng giữ chỗ này không?';
                const ok = window.HotelConfirm
                    ? await window.HotelConfirm.ask({
                        title: 'Cảnh báo thiếu phòng',
                        message: msg,
                        confirmText: 'Vẫn lưu thay đổi',
                        cancelText: 'Quay lại chỉnh'
                    })
                    : window.confirm(msg);
                if (!ok) return;
            }
            submitAjax(updateEstForm, updEstError, updEstSubmitBtn);
        });
    }

    const pickRoomModalEl = document.getElementById('pickRoomCheckInModal');
    const pickRoomModal = pickRoomModalEl ? bs.Modal.getOrCreateInstance(pickRoomModalEl) : null;
    const pickRoomBody = document.getElementById('pickRoomModalBody');
    const pickRoomGrid = document.getElementById('pickRoomGrid');
    const pickRoomSearchInput = document.getElementById('pickRoomSearchInput');
    const pickRoomEmpty = document.getElementById('pickRoomEmpty');
    const pickRoomError = document.getElementById('pickRoomError');
    const pickRoomSelectedBadge = document.getElementById('pickRoomSelectedBadge');
    const pickRoomClearAllBtn = document.getElementById('pickRoomClearAllBtn');
    const pickRoomFloorTabs = document.getElementById('pickRoomFloorTabs');
    const pickRoomSelectedStrip = document.getElementById('pickRoomSelectedStrip');
    const pickRoomShortfallBanner = document.getElementById('pickRoomShortfallBanner');
    const pickBatchHinhThuc = document.getElementById('pickBatchHinhThuc');
    const pickBatchGioTra = document.getElementById('pickBatchGioTra');
    const pickBatchSoKhach = document.getElementById('pickBatchSoKhach');
    const pickBatchXuatHd = document.getElementById('pickBatchXuatHd');
    const pickRoomAdjustBtn = document.getElementById('pickRoomAdjustBtn');
    const pickAdjustCountLabel = document.getElementById('pickAdjustCountLabel');
    const pickRoomDetailLink = document.getElementById('pickRoomDetailLink');
    const pickRoomBatchCheckInBtn = document.getElementById('pickRoomBatchCheckInBtn');
    const pickBatchCountLabel = document.getElementById('pickBatchCountLabel');

    let pickState = {
        datPhongId: '',
        checkedInCount: 0,
        soPhongDuKien: 0,
        soNguoiDuKien: null,
        laDatUocChung: false,
        uocChungDaChot: false,
        activeFloorTab: 'all',
        rooms: [],
        selectedIds: []
    };

    function getPickAntiForgeryToken() {
        const inp = (pickRoomBody && pickRoomBody.querySelector('input[name="__RequestVerificationToken"]'))
            || document.querySelector('input[name="__RequestVerificationToken"]');
        return inp ? inp.value : '';
    }

    function showPickError(msg) {
        if (!pickRoomError) return;
        pickRoomError.textContent = msg || '';
        pickRoomError.classList.toggle('d-none', !msg);
    }

    function shortenRoomTypeName(name) {
        return String(name || '').replace(/^phòng\s+/i, '').trim() || String(name || '').trim();
    }

    async function fetchBatchScheduleWarnings(hinhThuc, gioTra) {
        const warnUrl = pickRoomBody && pickRoomBody.dataset.schedulewarnUrl;
        if (!warnUrl || !pickState.datPhongId || pickState.selectedIds.length === 0) {
            return { hard: [], notice: [] };
        }

        const results = await Promise.all(pickState.selectedIds.map(async function (pid) {
            const params = new URLSearchParams({
                phongId: pid,
                datPhongId: pickState.datPhongId,
                hinhThucThue: String(hinhThuc)
            });
            if (gioTra) params.set('gioTraDuKien', gioTra);
            try {
                const res = await fetch(warnUrl + '?' + params.toString(), {
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                const payload = await res.json().catch(function () { return null; });
                return payload && payload.success && payload.data ? payload.data : null;
            } catch {
                return null;
            }
        }));

        const hard = [];
        const notice = [];
        results.forEach(function (w) {
            if (!w) return;
            if (w.hasHardRoomConflict) {
                if (w.message) hard.push(w.message);
            } else if ((w.hasConflict || w.hasTightScheduleNotice) && w.message) {
                notice.push(w.message);
            }
        });
        return { hard: hard, notice: notice };
    }

    function getSelectablePickRooms() {
        return pickState.rooms.filter(function (r) { return !!r.isReadyForCheckIn; });
    }

    function filterPickRoomCards() {
        if (!pickRoomGrid) return;
        const kw = normalizeText(pickRoomSearchInput ? pickRoomSearchInput.value : '');
        const activeFloor = pickState.activeFloorTab || 'all';
        const cards = Array.from(pickRoomGrid.querySelectorAll('.js-pick-room-toggle'));
        let visible = 0;
        cards.forEach(function (card) {
            const matchFloor = activeFloor === 'all' || String(card.dataset.floor || '') === activeFloor;
            const matchKw = !kw || normalizeText(card.dataset.search || '').indexOf(kw) !== -1;
            const ok = matchFloor && matchKw;
            card.classList.toggle('d-none', !ok);
            if (ok) visible++;
        });
        if (pickRoomEmpty) pickRoomEmpty.classList.toggle('d-none', visible > 0);
        pickRoomGrid.classList.toggle('d-none', visible === 0);
    }

    function renderPickFloorTabs(selectedSet) {
        if (!pickRoomFloorTabs) return;
        const rooms = pickState.rooms || [];
        if (rooms.length === 0) {
            pickRoomFloorTabs.innerHTML = '';
            pickRoomFloorTabs.classList.add('d-none');
            return;
        }

        const floorMap = new Map();
        rooms.forEach(function (r) {
            const flKey = String(r.tang ?? '');
            if (!floorMap.has(flKey)) {
                floorMap.set(flKey, { floor: Number(r.tang) || 0, key: flKey, types: [], readyCount: 0, totalCount: 0, pickedCount: 0 });
            }
            const g = floorMap.get(flKey);
            g.totalCount++;
            if (r.isReadyForCheckIn) g.readyCount++;
            if (selectedSet.has(String(r.phongId))) g.pickedCount++;
            const shortType = shortenRoomTypeName(r.tenLoaiPhong);
            if (shortType && g.types.indexOf(shortType) === -1) {
                g.types.push(shortType);
            }
        });

        const floors = Array.from(floorMap.values()).sort(function (a, b) { return a.floor - b.floor; });
        const totalReady = rooms.filter(function (r) { return !!r.isReadyForCheckIn; }).length;
        const activeKey = pickState.activeFloorTab || 'all';

        let html = '<button type="button" class="dp-floor-tab' + (activeKey === 'all' ? ' is-active' : '') + '" data-pick-floor="all">'
            + 'Tất cả (' + totalReady + ')'
            + (selectedSet.size > 0 ? (' <span class="dp-floor-tab-picked">' + selectedSet.size + '</span>') : '')
            + '</button>';

        floors.forEach(function (g) {
            const typeText = g.types.length > 0 ? (' (' + g.types.join(', ') + ')') : '';
            html += '<button type="button" class="dp-floor-tab' + (activeKey === g.key ? ' is-active' : '') + '" data-pick-floor="' + escapeHtml(g.key) + '">'
                + 'Lầu ' + escapeHtml(g.key) + escapeHtml(typeText) + ' · ' + g.readyCount
                + (g.pickedCount > 0 ? (' <span class="dp-floor-tab-picked">' + g.pickedCount + '</span>') : '')
                + '</button>';
        });

        pickRoomFloorTabs.innerHTML = html;
        pickRoomFloorTabs.classList.remove('d-none');

        pickRoomFloorTabs.querySelectorAll('[data-pick-floor]').forEach(function (tab) {
            tab.addEventListener('click', function () {
                pickState.activeFloorTab = tab.dataset.pickFloor || 'all';
                pickRoomFloorTabs.querySelectorAll('[data-pick-floor]').forEach(function (t) {
                    t.classList.toggle('is-active', t === tab);
                });
                filterPickRoomCards();
            });
        });
    }

    function renderPickSelectedStrip(selectedSet) {
        if (!pickRoomSelectedStrip) return;
        if (selectedSet.size === 0) {
            pickRoomSelectedStrip.innerHTML = '';
            pickRoomSelectedStrip.classList.add('d-none');
            return;
        }

        const roomById = new Map();
        pickState.rooms.forEach(function (r) { roomById.set(String(r.phongId), r); });

        pickRoomSelectedStrip.innerHTML = '<span class="fw-semibold">Phòng đã chọn:</span>'
            + pickState.selectedIds.map(function (pid) {
                const r = roomById.get(pid);
                const label = r
                    ? ('P.' + r.soPhong + ' · Lầu ' + r.tang + ' (' + shortenRoomTypeName(r.tenLoaiPhong) + ')')
                    : pid;
                return '<button type="button" class="dp-pick-selected-chip js-remove-picked-room" data-phongid="' + escapeHtml(pid) + '" title="Bấm để bỏ chọn phòng này">'
                    + escapeHtml(label) + ' <span aria-hidden="true">×</span></button>';
            }).join('');
        pickRoomSelectedStrip.classList.remove('d-none');

        pickRoomSelectedStrip.querySelectorAll('.js-remove-picked-room').forEach(function (chip) {
            chip.addEventListener('click', function () {
                const pid = chip.dataset.phongid || '';
                const idx = pickState.selectedIds.indexOf(pid);
                if (idx !== -1) {
                    pickState.selectedIds.splice(idx, 1);
                    renderPickRoomModal();
                }
            });
        });
    }

    function renderPickRoomModal() {
        const selectable = getSelectablePickRooms();
        const selectedSet = new Set(pickState.selectedIds);
        const selCount = selectedSet.size;
        const isOpenEstimate = pickState.laDatUocChung && !pickState.uocChungDaChot;
        const estRooms = Number(pickState.soPhongDuKien) || 0;

        if (pickRoomSelectedBadge) {
            if (isOpenEstimate && estRooms > 0) {
                pickRoomSelectedBadge.textContent = 'Đã chọn: ' + selCount + ' / ' + estRooms + ' phòng giữ chỗ (trống ' + selectable.length + ')';
            } else {
                pickRoomSelectedBadge.textContent = 'Đã chọn: ' + selCount + ' / ' + selectable.length + ' phòng sẵn sàng';
            }
        }
        if (pickRoomClearAllBtn) {
            pickRoomClearAllBtn.classList.toggle('d-none', selCount === 0);
        }
        if (pickAdjustCountLabel) pickAdjustCountLabel.textContent = String(selCount);
        if (pickBatchCountLabel) pickBatchCountLabel.textContent = String(selCount);
        if (pickRoomAdjustBtn) {
            pickRoomAdjustBtn.classList.toggle('d-none', isOpenEstimate);
            pickRoomAdjustBtn.disabled = isOpenEstimate || (selCount === 0 && pickState.checkedInCount === 0);
        }
        if (pickRoomBatchCheckInBtn) {
            pickRoomBatchCheckInBtn.disabled = selCount === 0;
        }

        renderPickFloorTabs(selectedSet);
        renderPickSelectedStrip(selectedSet);

        if (pickRoomShortfallBanner) {
            if (isOpenEstimate && estRooms > 0) {
                if (selectable.length < estRooms) {
                    pickRoomShortfallBanner.textContent = 'Hiện chỉ có ' + selectable.length + '/' + estRooms
                        + ' phòng sẵn sàng đón khách (thiếu ' + (estRooms - selectable.length)
                        + ' phòng so với số đã giữ chỗ).';
                    pickRoomShortfallBanner.className = 'alert alert-danger py-2 px-3 small mb-2';
                } else if (selCount > estRooms) {
                    pickRoomShortfallBanner.textContent = 'Đang chọn ' + selCount + ' phòng (nhiều hơn số giữ chỗ ban đầu '
                        + estRooms + ' phòng).';
                    pickRoomShortfallBanner.className = 'alert alert-warning py-2 px-3 small mb-2';
                } else if (selCount > 0 && selCount < estRooms) {
                    pickRoomShortfallBanner.textContent = 'Đang chọn ' + selCount + '/' + estRooms
                        + ' phòng — khi chốt nhận, ' + (estRooms - selCount) + ' phòng còn dư sẽ tự giải phóng.';
                    pickRoomShortfallBanner.className = 'alert alert-info py-2 px-3 small mb-2';
                } else {
                    pickRoomShortfallBanner.textContent = '';
                    pickRoomShortfallBanner.className = 'alert alert-warning d-none py-2 px-3 small mb-2';
                }
            } else {
                pickRoomShortfallBanner.textContent = '';
                pickRoomShortfallBanner.className = 'alert alert-warning d-none py-2 px-3 small mb-2';
            }
        }

        if (pickRoomDetailLink && pickRoomBody) {
            if (selCount === 1) {
                const onlyPid = pickState.selectedIds[0];
                const baseUrl = pickRoomBody.dataset.nhanphongUrl || '/LuuTru/NhanPhong';
                const returnUrl = pickRoomBody.dataset.returnUrl || '/DatPhong';
                pickRoomDetailLink.href = baseUrl
                    + '?phongId=' + encodeURIComponent(onlyPid)
                    + '&datPhongId=' + encodeURIComponent(pickState.datPhongId)
                    + '&returnUrl=' + encodeURIComponent(returnUrl);
                pickRoomDetailLink.classList.remove('d-none');
            } else {
                pickRoomDetailLink.classList.add('d-none');
            }
        }

        if (!pickRoomGrid) return;
        if (pickState.rooms.length === 0) {
            pickRoomGrid.innerHTML = '';
            if (pickRoomEmpty) {
                pickRoomEmpty.textContent = 'Hiện không có phòng trống / sẵn sàng đón khách.';
                pickRoomEmpty.classList.remove('d-none');
            }
            pickRoomGrid.classList.add('d-none');
            return;
        }

        pickRoomGrid.classList.remove('d-none');
        pickRoomGrid.innerHTML = pickState.rooms.map(function (r) {
            const pid = String(r.phongId);
            const isSel = selectedSet.has(pid);
            const disabled = !r.isReadyForCheckIn;
            const statusText = r.isLockedForThisBooking
                ? (disabled ? 'Đã giữ (' + (r.trangThaiText || 'bận') + ')' : 'Đã xếp cho phiếu')
                : (r.trangThaiText || 'Sẵn sàng');
            const statusClass = disabled ? '' : (r.isLockedForThisBooking ? 'is-locked' : 'is-ready');
            const searchKey = normalizeText('p.' + r.soPhong + ' ' + r.soPhong + ' lau ' + r.tang + ' tang ' + r.tang + ' ' + r.tenLoaiPhong + ' ' + statusText);
            return '<button type="button"'
                + ' class="dp-pick-room text-start js-pick-room-toggle' + (isSel ? ' is-selected' : '') + (disabled ? ' is-disabled' : '') + '"'
                + ' data-phongid="' + escapeHtml(pid) + '"'
                + ' data-floor="' + escapeHtml(r.tang) + '"'
                + ' data-search="' + escapeHtml(searchKey) + '"'
                + (disabled ? ' disabled' : '') + '>'
                + '<div class="dp-pick-room-top">'
                + '<div class="dp-pick-room-id">'
                + '<span class="dp-pick-room-num">' + escapeHtml(r.soPhong) + '</span>'
                + '<span class="dp-pick-room-floor">Lầu ' + escapeHtml(r.tang) + '</span>'
                + '</div>'
                + '<span class="dp-pick-status ' + statusClass + '">' + escapeHtml(statusText) + '</span>'
                + '</div>'
                + '<div class="dp-pick-room-bottom">'
                + '<div class="dp-pick-meta">'
                + '<span class="dp-pick-type">' + escapeHtml(r.tenLoaiPhong) + '</span>'
                + '<span class="dp-pick-cap">Tối đa ' + escapeHtml(r.soKhachToiDa) + ' khách</span>'
                + '</div>'
                + '<div class="dp-pick-price">' + formatMoney(r.giaNgay) + '/ngày</div>'
                + '</div>'
                + '</button>';
        }).join('');

        pickRoomGrid.querySelectorAll('.js-pick-room-toggle').forEach(function (card) {
            card.addEventListener('click', function () {
                if (card.disabled) return;
                const pid = card.dataset.phongid || '';
                if (!pid) return;
                const idx = pickState.selectedIds.indexOf(pid);
                if (idx === -1) {
                    pickState.selectedIds.push(pid);
                } else {
                    pickState.selectedIds.splice(idx, 1);
                }
                renderPickRoomModal();
            });
        });

        filterPickRoomCards();
    }

    if (pickRoomSearchInput) {
        pickRoomSearchInput.addEventListener('input', filterPickRoomCards);
    }
    if (pickRoomClearAllBtn) {
        pickRoomClearAllBtn.addEventListener('click', function () {
            pickState.selectedIds = [];
            renderPickRoomModal();
        });
    }

    document.querySelectorAll('.js-open-pick-room-checkin').forEach(function (btn) {
        btn.addEventListener('click', async function () {
            const datPhongId = btn.dataset.datphongid || '';
            if (!datPhongId || !pickRoomBody) return;

            showPickError('');
            const maEl = document.getElementById('pickRoomDpMa');
            const khachEl = document.getElementById('pickRoomDpKhach');
            const estEl = document.getElementById('pickRoomDpEstimate');
            if (maEl) maEl.textContent = btn.dataset.ma || '';
            if (khachEl) khachEl.textContent = btn.dataset.khach || '';
            if (estEl) estEl.textContent = ' • Đang tải danh sách phòng...';
            if (pickRoomSearchInput) pickRoomSearchInput.value = '';
            if (pickRoomGrid) pickRoomGrid.innerHTML = '';
            if (pickRoomFloorTabs) { pickRoomFloorTabs.innerHTML = ''; pickRoomFloorTabs.classList.add('d-none'); }
            if (pickRoomSelectedStrip) { pickRoomSelectedStrip.innerHTML = ''; pickRoomSelectedStrip.classList.add('d-none'); }
            pickState.activeFloorTab = 'all';
            if (pickRoomModal) pickRoomModal.show();

            try {
                const url = (pickRoomBody.dataset.pickdataUrl || '/DatPhong/PickRoomData')
                    + '?datPhongId=' + encodeURIComponent(datPhongId);
                const res = await fetch(url, { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
                const payload = await res.json().catch(function () { return null; });
                if (!res.ok || !payload || !payload.success || !payload.data) {
                    showPickError((payload && payload.message) ? payload.message : 'Không tải được dữ liệu phòng.');
                    return;
                }

                const d = payload.data;
                pickState.datPhongId = String(d.datPhongId);
                pickState.checkedInCount = Number(d.checkedInCount) || 0;
                pickState.soPhongDuKien = Number(d.soPhongDuKien) || 0;
                pickState.soNguoiDuKien = d.soNguoiDuKien != null ? Number(d.soNguoiDuKien) : null;
                pickState.laDatUocChung = !!d.laDatUocChung;
                pickState.uocChungDaChot = !!d.uocChungDaChot;
                pickState.activeFloorTab = 'all';
                pickState.rooms = Array.isArray(d.rooms) ? d.rooms : [];

                const lockedReady = pickState.rooms
                    .filter(function (r) { return r.isLockedForThisBooking && r.isReadyForCheckIn; })
                    .map(function (r) { return String(r.phongId); });

                // Chọn thủ công: không tự chọn sẵn phòng đối với phiếu ước chừng; chỉ giữ sẵn nếu phiếu đã xếp đích danh trước đó.
                if (!pickState.laDatUocChung && lockedReady.length > 0) {
                    pickState.selectedIds = lockedReady;
                } else {
                    pickState.selectedIds = [];
                }

                const estParts = [];
                if (d.soPhongDuKien) estParts.push('Giữ chỗ: ' + d.soPhongDuKien + ' phòng');
                if (d.checkedInCount > 0) estParts.push('Đã nhận: ' + d.checkedInCount + ' phòng');
                if (d.soNguoiDuKien) estParts.push(d.soNguoiDuKien + ' khách');
                if (estEl) estEl.textContent = estParts.length ? (' • ' + estParts.join(' • ')) : '';

                if (pickBatchHinhThuc && d.hinhThucThueDuKien) {
                    pickBatchHinhThuc.value = String(d.hinhThucThueDuKien);
                }
                if (pickBatchGioTra && d.ngayTraDuKien) {
                    const dt = new Date(d.ngayTraDuKien);
                    if (!Number.isNaN(dt.getTime())) {
                        pickBatchGioTra.value = toLocalInputValue(dt);
                    }
                }
                if (pickBatchSoKhach) {
                    pickBatchSoKhach.value = d.soNguoiDuKien ? String(d.soNguoiDuKien) : '';
                }
                if (pickBatchXuatHd) pickBatchXuatHd.checked = false;

                renderPickRoomModal();
            } catch {
                showPickError('Lỗi kết nối khi tải danh sách phòng.');
            }
        });
    });

    async function postPickAction(url, bodyObj, triggerBtn) {
        if (!url) return;
        showPickError('');
        if (pickRoomAdjustBtn) pickRoomAdjustBtn.disabled = true;
        if (pickRoomBatchCheckInBtn) pickRoomBatchCheckInBtn.disabled = true;
        if (triggerBtn) triggerBtn.disabled = true;

        try {
            const res = await fetch(url, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': getPickAntiForgeryToken(),
                    'X-Requested-With': 'XMLHttpRequest'
                },
                body: JSON.stringify(bodyObj)
            });
            const payload = await res.json().catch(function () { return null; });
            if (!res.ok || !payload || !payload.success) {
                showPickError((payload && payload.message) ? payload.message : 'Thao tác thất bại.');
                renderPickRoomModal();
                return;
            }
            window.location.reload();
        } catch {
            showPickError('Lỗi kết nối đến máy chủ.');
            renderPickRoomModal();
        }
    }

    if (pickRoomAdjustBtn) {
        pickRoomAdjustBtn.addEventListener('click', function () {
            if (!pickRoomBody || !pickState.datPhongId) return;
            postPickAction(
                pickRoomBody.dataset.adjustUrl || '/DatPhong/AdjustRooms',
                {
                    DatPhongId: pickState.datPhongId,
                    PhongIds: pickState.selectedIds
                },
                pickRoomAdjustBtn
            );
        });
    }

    if (pickRoomBatchCheckInBtn) {
        pickRoomBatchCheckInBtn.addEventListener('click', async function () {
            if (!pickRoomBody || !pickState.datPhongId || pickState.selectedIds.length === 0) return;

            const isOpenEstimate = pickState.laDatUocChung && !pickState.uocChungDaChot;
            const estRooms = Number(pickState.soPhongDuKien) || 0;
            const selCount = pickState.selectedIds.length;
            let overrideConfirmed = false;

            if (isOpenEstimate && estRooms > 0 && selCount !== estRooms) {
                const diffText = selCount < estRooms
                    ? ('Chốt nhận ' + selCount + '/' + estRooms + ' phòng sẽ giải phóng ngay ' + (estRooms - selCount) + ' phòng còn dư.')
                    : ('Đang chốt nhận ' + selCount + ' phòng (nhiều hơn số giữ chỗ ban đầu ' + estRooms + ' phòng).');
                const ok = window.HotelConfirm
                    ? await window.HotelConfirm.ask({
                        title: 'Xác nhận chốt phòng giữ chỗ',
                        message: diffText + ' Bạn xác nhận nhận ' + selCount + ' phòng đã chọn?',
                        confirmText: 'Chốt & Nhận phòng',
                        cancelText: 'Quay lại chỉnh'
                    })
                    : window.confirm(diffText + ' Xác nhận?');
                if (!ok) return;
                overrideConfirmed = true;
            }

            const batchHinhThuc = pickBatchHinhThuc ? Number(pickBatchHinhThuc.value) : 3;
            const batchGioTra = pickBatchGioTra && pickBatchGioTra.value ? pickBatchGioTra.value : null;
            const scheduleWarnings = await fetchBatchScheduleWarnings(batchHinhThuc, batchGioTra);
            if (scheduleWarnings.hard.length || scheduleWarnings.notice.length) {
                const warningText = scheduleWarnings.hard.concat(scheduleWarnings.notice).join(' ');
                const ok = window.HotelConfirm
                    ? await window.HotelConfirm.ask({
                        title: scheduleWarnings.hard.length ? 'Cảnh báo trùng lịch đặt phòng' : 'Cảnh báo lịch phòng',
                        message: warningText + ' Bạn vẫn muốn tiếp tục nhận phòng?',
                        confirmText: 'Vẫn nhận phòng',
                        cancelText: 'Quay lại chỉnh'
                    })
                    : window.confirm(warningText + ' Vẫn tiếp tục?');
                if (!ok) return;
                if (scheduleWarnings.hard.length) overrideConfirmed = true;
            }

            const rawGuests = pickBatchSoKhach ? pickBatchSoKhach.value.trim() : '';
            const parsedGuests = rawGuests ? Number(rawGuests) : null;

            postPickAction(
                pickRoomBody.dataset.batchcheckinUrl || '/DatPhong/BatchCheckIn',
                {
                    DatPhongId: pickState.datPhongId,
                    PhongIds: pickState.selectedIds,
                    HinhThucThue: batchHinhThuc,
                    GioTraDuKien: batchGioTra,
                    SoKhachThucTe: (parsedGuests && parsedGuests >= 1) ? parsedGuests : null,
                    CoXuatHoaDon: !!(pickBatchXuatHd && pickBatchXuatHd.checked),
                    XacNhanBoQuaCanhBao: overrideConfirmed
                },
                pickRoomBatchCheckInBtn
            );
        });
    }
})();
