// @ts-nocheck
(function () {
    const themDongFormEl = document.getElementById('themDongFolioForm');
    const loaiDongEl = document.getElementById('folioLoaiDong');
    const dichVuGroup = document.getElementById('folioDichVuGroup');
    const nhomDichVuSelect = document.getElementById('folioNhomDichVuFilter');
    const dichVuSearchInput = document.getElementById('folioDichVuSearch');
    const dichVuIdInput = document.getElementById('folioDichVuId');
    const clearDichVuBtn = document.getElementById('folioClearDichVuBtn');
    const dichVuEmptyRow = document.getElementById('folioDichVuEmptyRow');
    const dichVuRows = Array.from(document.querySelectorAll('.js-folio-dv-row'));
    const dienGiaiInput = document.getElementById('folioDienGiai');
    const soLuongLabel = document.getElementById('folioSoLuongLabel');
    const soLuongInput = document.getElementById('folioSoLuong');
    const donGiaInput = document.getElementById('folioDonGia');
    const thanhTienPreview = document.getElementById('folioThanhTienPreview');
    const lyDoGroup = document.getElementById('folioLyDoGroup');
    const lyDoInput = document.getElementById('folioLyDoDieuChinh');

    const overtimeRate = Number((themDongFormEl && themDongFormEl.dataset.phuthuquagio) || 0);
    const roomNumber = (themDongFormEl && themDongFormEl.dataset.sophong) || '';

    function updateTotalPreview() {
        if (!thanhTienPreview || !soLuongInput || !donGiaInput) return;
        const sl = Number(soLuongInput.value || 0);
        let gia = Number(donGiaInput.value || 0);
        if (loaiDongEl && loaiDongEl.value === '5' && gia > 0) {
            gia = -gia;
        }
        const total = Math.round(sl * gia);
        thanhTienPreview.value = total.toLocaleString('vi-VN') + ' đ';
    }

    function normalizeSearchText(str) {
        return String(str || '')
            .toLowerCase()
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '')
            .replace(/đ/g, 'd')
            .trim();
    }

    function filterDichVuRows() {
        const nhom = nhomDichVuSelect ? (nhomDichVuSelect.value || '') : '';
        const kw = normalizeSearchText(dichVuSearchInput ? dichVuSearchInput.value : '');
        let visibleCount = 0;

        dichVuRows.forEach(function (row) {
            const rowNhom = row.dataset.nhom || '';
            const matchNhom = !nhom || rowNhom === nhom;
            const matchKw = !kw || normalizeSearchText(row.dataset.search || '').indexOf(kw) !== -1;
            const visible = matchNhom && matchKw;
            row.classList.toggle('d-none', !visible);
            if (visible) visibleCount++;
        });

        if (dichVuEmptyRow) {
            dichVuEmptyRow.classList.toggle('d-none', visibleCount > 0 || dichVuRows.length === 0);
        }
    }

    function clearDichVuSelection(focusCustom) {
        if (dichVuIdInput) dichVuIdInput.value = '';
        dichVuRows.forEach(function (r) {
            r.classList.remove('is-selected');
            const badge = r.querySelector('.fo-dv-pick-badge');
            if (badge) badge.textContent = 'Chọn';
        });
        if (clearDichVuBtn) clearDichVuBtn.classList.add('d-none');

        if (donGiaInput) {
            donGiaInput.readOnly = false;
            donGiaInput.classList.remove('bg-light');
        }
        if (loaiDongEl && loaiDongEl.value === '3') {
            if (dienGiaiInput) dienGiaiInput.value = '';
            if (donGiaInput) donGiaInput.value = '0';
        }
        if (focusCustom && dienGiaiInput) {
            dienGiaiInput.focus();
        }
        updateTotalPreview();
    }

    function selectDichVuRow(row) {
        if (!row) {
            clearDichVuSelection(false);
            return;
        }
        const id = row.dataset.id || '';
        const ten = row.dataset.ten || '';
        const gia = row.dataset.dongia || '0';

        if (dichVuIdInput) dichVuIdInput.value = id;
        dichVuRows.forEach(function (r) {
            const active = r === row;
            r.classList.toggle('is-selected', active);
            const badge = r.querySelector('.fo-dv-pick-badge');
            if (badge) badge.textContent = active ? 'Đã chọn' : 'Chọn';
        });
        if (clearDichVuBtn) clearDichVuBtn.classList.remove('d-none');

        if (dienGiaiInput) dienGiaiInput.value = ten;
        if (donGiaInput) {
            donGiaInput.value = gia;
            donGiaInput.readOnly = true;
            donGiaInput.classList.add('bg-light');
        }
        if (soLuongInput) {
            soLuongInput.focus();
            if (typeof soLuongInput.select === 'function') soLuongInput.select();
        }
        updateTotalPreview();
    }

    function syncLoaiDongMode() {
        if (!loaiDongEl) return;
        const val = loaiDongEl.value;
        const isService = val === '3';
        const isOvertime = val === '2';
        const needsReason = val === '5' || val === '6';

        if (dichVuGroup) dichVuGroup.classList.toggle('d-none', !isService);
        if (lyDoGroup) lyDoGroup.classList.toggle('d-none', !needsReason);
        if (lyDoInput) lyDoInput.required = needsReason;

        if (soLuongLabel) {
            soLuongLabel.textContent = isOvertime ? 'SỐ GIỜ PHỤ THU' : 'SL';
        }

        if (isOvertime) {
            clearDichVuSelection(false);
            if (dienGiaiInput) {
                const label = roomNumber.startsWith('P.') ? roomNumber : ('P.' + roomNumber);
                dienGiaiInput.value = 'Phụ thu quá giờ ' + label;
            }
            if (donGiaInput) {
                donGiaInput.value = String(overtimeRate);
                donGiaInput.readOnly = overtimeRate > 0;
                donGiaInput.classList.toggle('bg-light', overtimeRate > 0);
            }
            if (soLuongInput) soLuongInput.focus();
        } else if (isService) {
            filterDichVuRows();
            const activeRow = dichVuIdInput && dichVuIdInput.value
                ? dichVuRows.find(function (r) { return r.dataset.id === dichVuIdInput.value; })
                : null;
            if (activeRow) {
                selectDichVuRow(activeRow);
            } else {
                clearDichVuSelection(false);
            }
        } else {
            clearDichVuSelection(false);
            if (dienGiaiInput) dienGiaiInput.value = '';
            if (donGiaInput) {
                donGiaInput.value = '0';
                donGiaInput.readOnly = false;
                donGiaInput.classList.remove('bg-light');
            }
        }

        updateTotalPreview();
    }

    if (nhomDichVuSelect) nhomDichVuSelect.addEventListener('change', filterDichVuRows);
    if (dichVuSearchInput) dichVuSearchInput.addEventListener('input', filterDichVuRows);
    if (clearDichVuBtn) {
        clearDichVuBtn.addEventListener('click', function () {
            clearDichVuSelection(true);
        });
    }
    dichVuRows.forEach(function (row) {
        row.addEventListener('click', function () {
            if (row.classList.contains('is-selected')) {
                clearDichVuSelection(true);
                return;
            }
            selectDichVuRow(row);
        });
    });
    if (loaiDongEl) loaiDongEl.addEventListener('change', syncLoaiDongMode);
    if (soLuongInput) soLuongInput.addEventListener('input', updateTotalPreview);
    if (donGiaInput) donGiaInput.addEventListener('input', updateTotalPreview);
    updateTotalPreview();

    const themDongForm = document.getElementById('themDongFolioForm');
    const themDongError = document.getElementById('themDongError');
    const themDongBtn = document.getElementById('themDongSubmitBtn');

    const ttForm = document.getElementById('thanhToanFolioForm');
    const ttError = document.getElementById('thanhToanError');
    const ttBtn = document.getElementById('thanhToanSubmitBtn');

    const bs = window.bootstrap;
    const fcoModalEl = document.getElementById('folioCheckOutModal');
    const fcoForm = document.getElementById('folioCheckOutForm');
    const fcoError = document.getElementById('folioCoError');
    const fcoBtn = document.getElementById('folioCoSubmitBtn');
    const fcoModal = (bs && bs.Modal && fcoModalEl) ? bs.Modal.getOrCreateInstance(fcoModalEl) : null;

    if (window.HotelCompanyInvoice) {
        window.HotelCompanyInvoice.bind({
            checkboxId: 'ttCoXuatHoaDon',
            prefix: 'tt',
            loaiGiaoDichSelectId: 'ttLoaiGiaoDich',
            wrapperId: 'ttCoXuatHoaDonWrap'
        });
    }
    const fcoInvoiceCtrl = window.HotelCompanyInvoice
        ? window.HotelCompanyInvoice.bind({ checkboxId: 'fcoXuatHd', prefix: 'fco' })
        : null;

    let baseDebt = 0;
    let fcoPreviewSeq = 0;
    const fcoPhuThu = document.getElementById('fcoPhuThu');
    const fcoThuThem = document.getElementById('fcoThuThem');
    if (fcoPhuThu && fcoThuThem) {
        fcoPhuThu.addEventListener('input', function () {
            fcoThuThem.value = String(Math.max(0, baseDebt + Number(fcoPhuThu.value || 0)));
        });
    }

    document.querySelectorAll('.js-open-folio-checkout').forEach(function (btn) {
        btn.addEventListener('click', async function () {
            baseDebt = Number(btn.dataset.conno || 0);
            if (fcoError) { fcoError.textContent = ''; fcoError.classList.add('d-none'); }
            if (fcoModal) fcoModal.show();

            const luuTruId = btn.dataset.luutruid || '';
            if (!luuTruId) return;

            const reqSeq = ++fcoPreviewSeq;
            try {
                const res = await fetch('/LuuTru/CheckOutPreview?luuTruId=' + encodeURIComponent(luuTruId), {
                    method: 'GET',
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                const payload = await res.json().catch(function () { return null; });
                if (reqSeq !== fcoPreviewSeq || !res.ok || !payload || !payload.success || !payload.data) return;

                const d = payload.data;
                baseDebt = Number(d.conNo || 0);
                const suggestedSurcharge = Number(d.goiYPhuThuQuaGio || 0);

                const durEl = document.getElementById('fcoDurationLabel');
                const totPaidEl = document.getElementById('fcoTotalPaidLabel');
                const baseDebtEl = document.getElementById('fcoBaseDebtLabel');
                const overtimeEl = document.getElementById('fcoOvertimeHint');

                if (durEl) {
                    durEl.textContent = (d.thoiGianDaO || '---') + ' (Tính ' + (d.soLuongTinhTien || 1) + ' ' + (d.donViText || 'ngày') + ')';
                }
                if (totPaidEl) {
                    totPaidEl.textContent = Number(d.tongChiPhi || 0).toLocaleString('vi-VN') + ' đ / '
                        + Number(d.tongDaThu || 0).toLocaleString('vi-VN') + ' đ';
                }
                if (baseDebtEl) {
                    baseDebtEl.textContent = baseDebt.toLocaleString('vi-VN') + ' đ';
                }
                if (overtimeEl) {
                    if (d.isOvertime) {
                        let msg = 'Quá giờ dự kiến ' + (d.quaGioText || '');
                        if (suggestedSurcharge > 0) {
                            msg += ' • Gợi ý phụ thu: ' + suggestedSurcharge.toLocaleString('vi-VN') + ' đ';
                        }
                        overtimeEl.textContent = msg;
                        overtimeEl.classList.remove('d-none');
                    } else {
                        overtimeEl.textContent = '';
                        overtimeEl.classList.add('d-none');
                    }
                }

                if (fcoPhuThu) fcoPhuThu.value = String(Math.max(0, suggestedSurcharge));
                if (fcoThuThem) fcoThuThem.value = String(Math.max(0, baseDebt + suggestedSurcharge));

                const fcoXuatHdEl = document.getElementById('fcoXuatHd');
                if (fcoXuatHdEl) fcoXuatHdEl.checked = !!d.coXuatHoaDon;
                if (fcoInvoiceCtrl) {
                    fcoInvoiceCtrl.setValues({
                        tenDonVi: d.tenDonVi || '',
                        maSoThue: d.maSoThue || '',
                        diaChi: d.diaChi || '',
                        emailNhan: d.emailNhan || ''
                    });
                }
            } catch {
                // Keep initial server-rendered values on network failure
            }
        });
    });

    async function submitAjax(form, errBox, btn, customFormData) {
        if (!form) return;
        if (errBox) { errBox.textContent = ''; errBox.classList.add('d-none'); }
        if (btn) btn.disabled = true;
        try {
            const fd = customFormData || new FormData(form);
            const res = await fetch(form.action, {
                method: 'POST',
                body: fd,
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });
            const payload = await res.json().catch(function () { return null; });
            if (!res.ok || !payload || !payload.success) {
                if (payload && Array.isArray(payload.errors) && payload.errors.includes('OVER_CAPACITY')) {
                    const msg = (payload.message || 'Phòng vượt số khách tối đa tiêu chuẩn.') + ' Bạn có chắc chắn muốn tiếp tục không?';
                    const ok = window.HotelConfirm
                        ? await window.HotelConfirm.ask({
                            title: 'Cảnh báo vượt số khách tiêu chuẩn',
                            message: msg,
                            confirmText: 'Xác nhận tiếp tục',
                            cancelText: 'Hủy'
                        })
                        : window.confirm(msg);
                    if (ok) {
                        const retryFd = new FormData(form);
                        retryFd.set('XacNhanVuotSucChua', 'true');
                        return submitAjax(form, errBox, btn, retryFd);
                    }
                    return;
                }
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

    if (themDongForm) themDongForm.addEventListener('submit', function (e) { e.preventDefault(); submitAjax(themDongForm, themDongError, themDongBtn); });
    if (ttForm) ttForm.addEventListener('submit', function (e) { e.preventDefault(); submitAjax(ttForm, ttError, ttBtn); });
    if (fcoForm) fcoForm.addEventListener('submit', function (e) { e.preventDefault(); submitAjax(fcoForm, fcoError, fcoBtn); });

    const editCtModalEl = document.getElementById('editChiTietFolioModal');
    const editCtForm = document.getElementById('editChiTietFolioForm');
    const editCtError = document.getElementById('editCtError');
    const editCtBtn = document.getElementById('editCtSubmitBtn');
    const editCtModal = (bs && bs.Modal && editCtModalEl) ? bs.Modal.getOrCreateInstance(editCtModalEl) : null;
    const editCtSoLuong = document.getElementById('editCtSoLuong');
    const editCtDonGia = document.getElementById('editCtDonGia');
    const editCtPreview = document.getElementById('editCtThanhTienPreview');
    const editCtLoaiDongVal = document.getElementById('editCtLoaiDongVal');

    function updateEditCtPreview() {
        if (!editCtPreview || !editCtSoLuong || !editCtDonGia) return;
        const sl = Number(editCtSoLuong.value || 0);
        let gia = Number(editCtDonGia.value || 0);
        if (editCtLoaiDongVal && editCtLoaiDongVal.value === '5' && gia > 0) {
            gia = -gia;
        }
        const total = Math.round(sl * gia);
        editCtPreview.value = total.toLocaleString('vi-VN') + ' đ';
    }

    if (editCtSoLuong) editCtSoLuong.addEventListener('input', updateEditCtPreview);
    if (editCtDonGia) editCtDonGia.addEventListener('input', updateEditCtPreview);

    document.querySelectorAll('.js-open-edit-ct').forEach(function (btn) {
        btn.addEventListener('click', function () {
            if (editCtError) { editCtError.textContent = ''; editCtError.classList.add('d-none'); }

            const idEl = document.getElementById('editCtId');
            const folioIdEl = document.getElementById('editCtFolioId');
            const loaiTextEl = document.getElementById('editCtLoaiText');
            const metaInfoEl = document.getElementById('editCtMetaInfo');
            const dvRowEl = document.getElementById('editCtDichVuRow');
            const dvNameEl = document.getElementById('editCtTenDichVu');
            const dienGiaiEl = document.getElementById('editCtDienGiai');
            const soLuongLabelEl = document.getElementById('editCtSoLuongLabel');
            const lyDoGroupEl = document.getElementById('editCtLyDoGroup');
            const lyDoEl = document.getElementById('editCtLyDo');

            const loai = btn.dataset.loaidong || '';
            const tenDv = btn.dataset.tendichvu || '';
            const dvt = btn.dataset.dvt || '';
            const lockPrice = btn.dataset.lockprice === 'true';
            const lyDo = btn.dataset.lydo || '';

            if (idEl) idEl.value = btn.dataset.id || '';
            if (folioIdEl) folioIdEl.value = btn.dataset.phieutinhtienid || btn.dataset.folioid || '';
            if (editCtLoaiDongVal) editCtLoaiDongVal.value = loai;
            if (loaiTextEl) loaiTextEl.textContent = btn.dataset.loaitext || '';
            if (metaInfoEl) {
                const tg = btn.dataset.thoigian || '';
                const ng = btn.dataset.nguoighi || '';
                metaInfoEl.textContent = [tg, ng ? 'bởi ' + ng : ''].filter(Boolean).join(' • ');
            }

            if (dvRowEl && dvNameEl) {
                if (tenDv) {
                    dvNameEl.textContent = dvt ? (tenDv + ' (' + dvt + ')') : tenDv;
                    dvRowEl.classList.remove('d-none');
                } else {
                    dvRowEl.classList.add('d-none');
                }
            }

            if (dienGiaiEl) {
                dienGiaiEl.value = btn.dataset.diengiai || '';
                dienGiaiEl.readOnly = lockPrice && loai === '3';
                dienGiaiEl.classList.toggle('bg-light', lockPrice && loai === '3');
            }

            if (soLuongLabelEl) {
                if (loai === '2') {
                    soLuongLabelEl.textContent = 'SỐ GIỜ PHỤ THU ';
                } else if (dvt) {
                    soLuongLabelEl.textContent = 'SỐ LƯỢNG (' + dvt + ') ';
                } else {
                    soLuongLabelEl.textContent = 'SỐ LƯỢNG ';
                }
                const reqStar = document.createElement('span');
                reqStar.className = 'text-danger';
                reqStar.textContent = '*';
                soLuongLabelEl.appendChild(reqStar);
            }

            if (editCtSoLuong) editCtSoLuong.value = btn.dataset.soluong || '1';
            if (editCtDonGia) {
                editCtDonGia.value = btn.dataset.dongia || '0';
                editCtDonGia.readOnly = lockPrice;
                editCtDonGia.classList.toggle('bg-light', lockPrice);
            }

            const needsReason = loai === '5' || loai === '6';
            if (lyDoGroupEl) lyDoGroupEl.classList.toggle('d-none', !needsReason && !lyDo);
            if (lyDoEl) {
                lyDoEl.value = lyDo;
                lyDoEl.required = needsReason;
            }

            updateEditCtPreview();
            if (editCtModal) {
                editCtModal.show();
                setTimeout(function () { if (editCtSoLuong) editCtSoLuong.focus(); }, 150);
            }
        });
    });

    if (editCtForm) editCtForm.addEventListener('submit', function (e) { e.preventDefault(); submitAjax(editCtForm, editCtError, editCtBtn); });

    const delCtModalEl = document.getElementById('deleteChiTietFolioModal');
    const delCtForm = document.getElementById('deleteChiTietFolioForm');
    const delCtError = document.getElementById('deleteCtError');
    const delCtBtn = document.getElementById('deleteCtSubmitBtn');
    const delCtModal = (bs && bs.Modal && delCtModalEl) ? bs.Modal.getOrCreateInstance(delCtModalEl) : null;

    document.querySelectorAll('.js-open-delete-ct').forEach(function (btn) {
        btn.addEventListener('click', function () {
            if (delCtError) { delCtError.textContent = ''; delCtError.classList.add('d-none'); }
            const idEl = document.getElementById('deleteCtId');
            const folioIdEl = document.getElementById('deleteCtFolioId');
            const dgEl = document.getElementById('deleteCtDienGiai');
            const detailEl = document.getElementById('deleteCtDetail');

            if (idEl) idEl.value = btn.dataset.id || '';
            if (folioIdEl) folioIdEl.value = btn.dataset.phieutinhtienid || btn.dataset.folioid || '';
            if (dgEl) dgEl.textContent = btn.dataset.diengiai || '';
            if (detailEl) {
                detailEl.textContent = 'SL: ' + (btn.dataset.soluong || '1')
                    + ' × ' + (btn.dataset.dongia || '0') + ' đ = '
                    + (btn.dataset.thanhtien || '0 đ');
            }
            if (delCtModal) delCtModal.show();
        });
    });

    if (delCtForm) delCtForm.addEventListener('submit', function (e) { e.preventDefault(); submitAjax(delCtForm, delCtError, delCtBtn); });

    const tkModalEl = document.getElementById('themKhachPhongModal');
    const tkForm = document.getElementById('themKhachPhongForm');
    const tkError = document.getElementById('themKhachError');
    const tkBtn = document.getElementById('themKhachSubmitBtn');
    const tkSelect = document.getElementById('tkKhachHangId');
    const tkBox = document.getElementById('tkQuickGuestBox');
    const tkModal = (bs && bs.Modal && tkModalEl) ? bs.Modal.getOrCreateInstance(tkModalEl) : null;

    if (tkSelect && tkBox) {
        tkSelect.addEventListener('change', function () {
            tkBox.classList.toggle('d-none', !!tkSelect.value);
        });
    }

    const tkXacNhanInput = document.getElementById('tkXacNhanVuotSucChua');
    document.querySelectorAll('.js-open-add-guest').forEach(function (btn) {
        btn.addEventListener('click', async function () {
            if (tkError) { tkError.textContent = ''; tkError.classList.add('d-none'); }
            const currentCount = Number(btn.dataset.currentcount || 0);
            const maxGuests = Number(btn.dataset.maxguests || 2);
            let allowOver = false;

            if (currentCount >= maxGuests) {
                const msg = 'Phòng này quy định tối đa tiêu chuẩn ' + maxGuests + ' khách (hiện đã có ' + currentCount + ' khách). '
                    + 'Bạn có muốn xác nhận thêm người ở (VD: trẻ em đi cùng) và nhập thông tin khách mới không?';
                const ok = window.HotelConfirm
                    ? await window.HotelConfirm.ask({
                        title: 'Cảnh báo vượt số khách tiêu chuẩn',
                        message: msg,
                        confirmText: 'Xác nhận thêm khách',
                        cancelText: 'Hủy'
                    })
                    : window.confirm(msg);
                if (!ok) return;
                allowOver = true;
            }

            if (tkXacNhanInput) tkXacNhanInput.value = allowOver ? 'true' : 'false';
            if (tkModal) tkModal.show();
        });
    });

    if (tkForm) {
        tkForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitAjax(tkForm, tkError, tkBtn);
        });
    }

    if (window.HotelCccdQr) {
        window.HotelCccdQr.bindGuestForm({
            scanBtnEl: document.getElementById('tkQrScanBtn'),
            hoTenEl: document.getElementById('tkTenKhachMoi'),
            soGiayToEl: document.getElementById('tkSoGiayToMoi'),
            fileTruocEl: document.getElementById('tkFileCccdMatTruoc'),
            onBeforeFill: function () {
                if (tkSelect && tkSelect.value) {
                    tkSelect.value = '';
                    tkSelect.dispatchEvent(new Event('change', { bubbles: true }));
                }
            }
        });
    }

    const ddModalEl = document.getElementById('doiDaiDienModal');
    const ddForm = document.getElementById('doiDaiDienForm');
    const ddError = document.getElementById('doiDaiDienError');
    const ddBtn = document.getElementById('doiDaiDienSubmitBtn');
    const ddSelect = document.getElementById('ddKhachHangId');
    const ddBox = document.getElementById('ddQuickGuestBox');
    const ddModal = (bs && bs.Modal && ddModalEl) ? bs.Modal.getOrCreateInstance(ddModalEl) : null;

    if (ddSelect && ddBox) {
        const syncDdBox = function () {
            ddBox.classList.toggle('d-none', !!ddSelect.value);
        };
        ddSelect.addEventListener('change', syncDdBox);
        syncDdBox();
    }

    document.querySelectorAll('.js-open-change-primary').forEach(function (btn) {
        btn.addEventListener('click', function () {
            if (ddError) { ddError.textContent = ''; ddError.classList.add('d-none'); }
            if (ddSelect && ddBox) ddBox.classList.toggle('d-none', !!ddSelect.value);
            if (ddModal) ddModal.show();
        });
    });

    if (ddForm) {
        ddForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitAjax(ddForm, ddError, ddBtn);
        });
    }

    if (window.HotelCccdQr) {
        window.HotelCccdQr.bindGuestForm({
            scanBtnEl: document.getElementById('ddQrScanBtn'),
            hoTenEl: document.getElementById('ddTenKhachMoi'),
            soGiayToEl: document.getElementById('ddSoGiayToMoi'),
            fileTruocEl: document.getElementById('ddFileCccdMatTruoc'),
            onBeforeFill: function () {
                if (ddSelect && ddSelect.value) {
                    ddSelect.value = '';
                    ddSelect.dispatchEvent(new Event('change', { bubbles: true }));
                }
            }
        });
    }

    document.querySelectorAll('.js-set-primary-guest').forEach(function (btn) {
        btn.addEventListener('click', async function () {
            const url = btn.dataset.url || '/LuuTru/DoiDaiDien';
            const khachHangId = btn.dataset.khachhangid || '';
            const luuTruId = btn.dataset.luutruid || '';
            const ten = btn.dataset.ten || 'khách này';
            if (!khachHangId || !luuTruId) return;

            const msg = 'Đặt "' + ten + '" làm người đại diện chính cho phòng này?';
            const ok = window.HotelConfirm
                ? await window.HotelConfirm.ask({
                    title: 'Đổi người đại diện phòng',
                    message: msg,
                    confirmText: 'Xác nhận đổi',
                    cancelText: 'Hủy'
                })
                : window.confirm(msg);
            if (!ok) return;

            const tokenInput = document.querySelector('#doiDaiDienForm input[name="__RequestVerificationToken"]')
                || document.querySelector('#themKhachPhongForm input[name="__RequestVerificationToken"]')
                || document.querySelector('#themDongFolioForm input[name="__RequestVerificationToken"]');
            const fd = new FormData();
            fd.append('LuuTruId', luuTruId);
            fd.append('KhachHangId', khachHangId);
            if (tokenInput) fd.append('__RequestVerificationToken', tokenInput.value);

            btn.disabled = true;
            try {
                const res = await fetch(url, { method: 'POST', body: fd, headers: { 'X-Requested-With': 'XMLHttpRequest' } });
                const payload = await res.json().catch(function () { return null; });
                if (res.ok && payload && payload.success) {
                    window.location.reload();
                } else if (window.HotelToast) {
                    window.HotelToast.show((payload && payload.message) ? payload.message : 'Không thể đổi người đại diện.', 'error');
                }
            } finally {
                btn.disabled = false;
            }
        });
    });

    const cccdModalEl = document.getElementById('folioCccdModal');
    const cccdModal = (bs && bs.Modal && cccdModalEl) ? bs.Modal.getOrCreateInstance(cccdModalEl) : null;
    function setImg(imgId, emptyId, ok, url) {
        const img = document.getElementById(imgId);
        const emp = document.getElementById(emptyId);
        if (!img || !emp) return;
        if (ok) { img.src = url; img.classList.remove('d-none'); emp.classList.add('d-none'); }
        else { img.removeAttribute('src'); img.classList.add('d-none'); emp.classList.remove('d-none'); }
    }

    document.querySelectorAll('.js-open-folio-cccd').forEach(function (btn) {
        btn.addEventListener('click', function () {
            const id = btn.dataset.id || '';
            const baseUrl = btn.dataset.imgurl || '/KhachHang/AnhCccd';
            const bust = Date.now();
            const nameEl = document.getElementById('fCccdName');
            if (nameEl) nameEl.textContent = btn.dataset.ten || '';
            setImg('fCccdFrontImg', 'fCccdFrontEmpty', btn.dataset.front === 'true', baseUrl + '?khachHangId=' + encodeURIComponent(id) + '&matTruoc=true&t=' + bust);
            setImg('fCccdBackImg', 'fCccdBackEmpty', btn.dataset.back === 'true', baseUrl + '?khachHangId=' + encodeURIComponent(id) + '&matTruoc=false&t=' + bust);
            if (cccdModal) cccdModal.show();
        });
    });

    // ---------- Hotkeys thao tác nhanh ----------
    (function () {
        const tabIds = ['foTabCt', 'foTabTt', 'foTabKhach', 'foTabDoiPhong'];

        function activateTab(id) {
            const btn = document.getElementById(id + 'Btn');
            if (!btn || !bs || !bs.Tab) return;
            bs.Tab.getOrCreateInstance(btn).show();
        }

        function focusEl(el) {
            if (!el) return;
            const tabPane = el.closest('.tab-pane');
            if (tabPane && !tabPane.classList.contains('active')) {
                const btn = document.querySelector('.fo-tabs [data-bs-target="#' + tabPane.id + '"]');
                if (btn && bs && bs.Tab) bs.Tab.getOrCreateInstance(btn).show();
            }
            el.focus();
            if (typeof el.select === 'function' && el.tagName === 'INPUT') el.select();
        }

        function submitActiveForm() {
            const active = document.activeElement;
            let form = (active && active.closest) ? active.closest('form') : null;
            if (!form) form = themDongForm || ttForm;
            if (!form) return;
            if (typeof form.requestSubmit === 'function') {
                form.requestSubmit();
            } else {
                form.dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));
            }
        }

        document.addEventListener('keydown', function (e) {
            if ((e.ctrlKey || e.metaKey) && e.key === 'Enter') {
                e.preventDefault();
                submitActiveForm();
                return;
            }

            if (!e.altKey || e.ctrlKey || e.metaKey || e.shiftKey) return;

            if (e.code === 'KeyN') {
                e.preventDefault();
                focusEl(document.getElementById('folioDichVuId') || document.getElementById('folioDienGiai'));
                return;
            }

            if (e.code === 'KeyT') {
                e.preventDefault();
                focusEl(document.querySelector('#thanhToanFolioForm input[name="SoTien"]'));
                return;
            }

            if (e.code === 'KeyC') {
                const coBtn = document.querySelector('.js-open-folio-checkout');
                if (!coBtn) return;
                e.preventDefault();
                coBtn.click();
                return;
            }

            if (e.code === 'Digit1' || e.code === 'Numpad1') { e.preventDefault(); activateTab(tabIds[0]); return; }
            if (e.code === 'Digit2' || e.code === 'Numpad2') { e.preventDefault(); activateTab(tabIds[1]); return; }
            if (e.code === 'Digit3' || e.code === 'Numpad3') { e.preventDefault(); activateTab(tabIds[2]); return; }
            if (e.code === 'Digit4' || e.code === 'Numpad4') { e.preventDefault(); activateTab(tabIds[3]); return; }
        });
    })();

    document.querySelectorAll('.js-remove-folio-guest').forEach(function (btn) {
        btn.addEventListener('click', async function () {
            const url = btn.dataset.url || '/LuuTru/XoaKhach';
            const id = btn.dataset.id || '';
            const luuTruId = btn.dataset.luutruid || '';
            const tokenInput = document.querySelector('#themKhachPhongForm input[name="__RequestVerificationToken"]')
                || document.querySelector('#themDongFolioForm input[name="__RequestVerificationToken"]');
            const fd = new FormData();
            fd.append('luuTruKhachId', id);
            fd.append('luuTruId', luuTruId);
            if (tokenInput) fd.append('__RequestVerificationToken', tokenInput.value);

            btn.disabled = true;
            try {
                const res = await fetch(url, { method: 'POST', body: fd, headers: { 'X-Requested-With': 'XMLHttpRequest' } });
                const payload = await res.json().catch(function () { return null; });
                if (res.ok && payload && payload.success) {
                    window.location.reload();
                } else if (window.HotelToast) {
                    window.HotelToast.show((payload && payload.message) ? payload.message : 'Không thể gỡ khách khỏi phòng.', 'error');
                }
            } finally {
                btn.disabled = false;
            }
        });
    });
})();

(function () {
    const printBtn = document.getElementById('btnPrintTamTinh');
    if (!printBtn) return;

    const tokenForm = document.getElementById('pttPrintTokenForm');
    const tokenEl = tokenForm ? tokenForm.querySelector('input[name="__RequestVerificationToken"]') : null;

    printBtn.addEventListener('click', async function () {
        const id = printBtn.dataset.phieuId;
        if (!id) return;

        const originalLabel = printBtn.textContent;
        printBtn.disabled = true;
        printBtn.textContent = 'Đang in...';

        try {
            const fd = new FormData();
            if (tokenEl) fd.append('__RequestVerificationToken', tokenEl.value);
            fd.append('id', id);

            const res = await fetch('/MayIn/InTamTinh', {
                method: 'POST',
                body: fd,
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });
            const payload = await res.json().catch(function () { return null; });

            if (!res.ok || !payload || !payload.success) {
                const message = (payload && payload.message) ? payload.message : 'Không gửi được lệnh in tới máy in.';
                if (window.HotelToast) window.HotelToast.show(message, 'error');

                const openConfig = window.HotelConfirm
                    ? await window.HotelConfirm.ask({
                        title: 'Chưa in được phiếu tạm tính',
                        message: message + ' Mở trang cấu hình máy in để kiểm tra?',
                        confirmText: 'Mở trang Máy in'
                    })
                    : true;

                if (openConfig) {
                    window.location.href = '/MayIn';
                }
                return;
            }

            if (window.HotelToast) {
                window.HotelToast.show(payload.message || 'Đã gửi lệnh in tới máy in.', 'success');
            }
        } catch {
            if (window.HotelToast) window.HotelToast.show('Lỗi kết nối đến máy chủ.', 'error');
        } finally {
            printBtn.disabled = false;
            printBtn.textContent = originalLabel;
        }
    });
})();
