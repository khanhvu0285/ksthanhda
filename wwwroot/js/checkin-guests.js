// @ts-nocheck
(function (global) {
    function createRosterManager(opts) {
        const prefix = opts.prefix;
        const maxGuests = Math.max(1, Number(opts.maxGuests || 20));
        const hardMaxGuests = 20;
        const soNguoiEl = document.getElementById(opts.soNguoiInputId);
        const primarySelectEl = opts.primarySelectId ? document.getElementById(opts.primarySelectId) : null;
        const primaryNameInputEl = opts.primaryNameInputId ? document.getElementById(opts.primaryNameInputId) : null;
        const primaryGioiTinhInputEl = opts.primaryGioiTinhInputId ? document.getElementById(opts.primaryGioiTinhInputId) : null;
        const primaryNamSinhInputEl = opts.primaryNamSinhInputId ? document.getElementById(opts.primaryNamSinhInputId) : null;
        const primaryNgaySinhInputEl = opts.primaryNgaySinhInputId ? document.getElementById(opts.primaryNgaySinhInputId) : null;
        const primarySdtInputEl = opts.primarySdtInputId ? document.getElementById(opts.primarySdtInputId) : null;
        const primaryCccdInputEl = opts.primaryCccdInputId ? document.getElementById(opts.primaryCccdInputId) : null;
        const primaryFileTruocInputEl = opts.primaryFileTruocInputId ? document.getElementById(opts.primaryFileTruocInputId) : null;
        const primaryFileSauInputEl = opts.primaryFileSauInputId ? document.getElementById(opts.primaryFileSauInputId) : null;
        const editPrimaryBtnEl = opts.editPrimaryBtnId ? document.getElementById(opts.editPrimaryBtnId) : null;

        const countBadge = document.getElementById(prefix + 'RosterCountBadge');
        const primaryNameTd = document.getElementById(prefix + 'PrimaryGuestName');
        const primaryDemoTd = document.getElementById(prefix + 'PrimaryGuestDemo');
        const primaryContactTd = document.getElementById(prefix + 'PrimaryGuestContact');
        const coGuestTbody = document.getElementById(prefix + 'CoGuestTbody');
        const addBtn = document.getElementById(prefix + 'AddCoGuestBtn');
        const cardsContainer = document.getElementById(prefix + 'CoGuestCards');
        const optionsSourceEl = document.getElementById(prefix + 'CgSelect');

        // Each item: { khachHangId, displayName, selectedGioiTinh, selectedNamSinh, selectedSdt, selectedCccd, hoTen, gioiTinh, namSinh, ngaySinh, soDienThoai, soGiayTo, fileTruoc, fileSau, cardEl, titleEl, selectEl, manualBox, hoTenEl, gioiTinhEl, namSinhEl, ngaySinhEl, sdtEl, cccdEl, fileTruocEl, fileSauEl }
        let coGuests = [];
        let bookingPrimaryText = '';
        let confirmedOverCapacity = false;
        let confirmPending = false;
        let lastAcceptedCount = 1;
        let isSwappingPrimary = false;
        let lastPrimarySnapshot = null;

        function capturePrimarySnapshot() {
            return {
                khachHangId: primarySelectEl ? (primarySelectEl.value || '') : '',
                hoTen: primaryNameInputEl ? primaryNameInputEl.value : '',
                gioiTinh: primaryGioiTinhInputEl ? primaryGioiTinhInputEl.value : '',
                namSinh: primaryNamSinhInputEl ? primaryNamSinhInputEl.value : '',
                ngaySinh: primaryNgaySinhInputEl ? primaryNgaySinhInputEl.value : '',
                soDienThoai: primarySdtInputEl ? primarySdtInputEl.value : '',
                soGiayTo: primaryCccdInputEl ? primaryCccdInputEl.value : '',
                fileTruoc: (primaryFileTruocInputEl && primaryFileTruocInputEl.files && primaryFileTruocInputEl.files[0]) || null,
                fileSau: (primaryFileSauInputEl && primaryFileSauInputEl.files && primaryFileSauInputEl.files[0]) || null
            };
        }

        function formatGioiTinhLabel(val) {
            if (val === '1') return 'Nam';
            if (val === '2') return 'Nữ';
            if (val === '0') return 'Khác';
            return '';
        }

        function formatDemoText(gioiTinhText, namSinh) {
            const parts = [];
            if (gioiTinhText) parts.push(gioiTinhText);
            if (namSinh) parts.push(String(namSinh));
            return parts.length > 0 ? parts.join(' • ') : '---';
        }

        function setPrimaryBookingLabel(label) {
            bookingPrimaryText = label || '';
            renderPrimaryRow();
        }

        function renderPrimaryRow() {
            if (!primaryNameTd || !primaryContactTd) return;

            let nameText = '(Chưa nhập tên đại diện)';
            let demoText = '---';
            const contactParts = [];

            if (primarySelectEl && primarySelectEl.value) {
                const selectedOpt = primarySelectEl.options[primarySelectEl.selectedIndex];
                nameText = selectedOpt ? selectedOpt.text : (bookingPrimaryText || '(Khách đã chọn)');
                if (selectedOpt && selectedOpt.dataset) {
                    demoText = formatDemoText(selectedOpt.dataset.gioitinh || '', selectedOpt.dataset.namsinh || '');
                    if (selectedOpt.dataset.sdt) contactParts.push('SĐT: ' + selectedOpt.dataset.sdt);
                    if (selectedOpt.dataset.cccd) contactParts.push('CCCD: ' + selectedOpt.dataset.cccd);
                }
                if (contactParts.length === 0) contactParts.push('Hồ sơ có sẵn');
            } else if (bookingPrimaryText && (!primarySelectEl || primarySelectEl.disabled)) {
                nameText = bookingPrimaryText;
                contactParts.push('Theo phiếu đặt');
            } else if (primaryNameInputEl && primaryNameInputEl.value.trim()) {
                nameText = primaryNameInputEl.value.trim();
                const gtLabel = primaryGioiTinhInputEl ? formatGioiTinhLabel(primaryGioiTinhInputEl.value) : '';
                const namSinh = primaryNamSinhInputEl ? primaryNamSinhInputEl.value.trim() : '';
                demoText = formatDemoText(gtLabel, namSinh);
                const sdt = primarySdtInputEl ? primarySdtInputEl.value.trim() : '';
                const cccd = primaryCccdInputEl ? primaryCccdInputEl.value.trim() : '';
                if (sdt) contactParts.push('SĐT: ' + sdt);
                if (cccd) contactParts.push('CCCD: ' + cccd);
                if ((primaryFileTruocInputEl && primaryFileTruocInputEl.files && primaryFileTruocInputEl.files[0])
                    || (primaryFileSauInputEl && primaryFileSauInputEl.files && primaryFileSauInputEl.files[0])) {
                    contactParts.push('Có ảnh CCCD');
                }
            } else {
                const gtLabel = primaryGioiTinhInputEl ? formatGioiTinhLabel(primaryGioiTinhInputEl.value) : '';
                const namSinh = primaryNamSinhInputEl ? primaryNamSinhInputEl.value.trim() : '';
                demoText = formatDemoText(gtLabel, namSinh);
            }

            primaryNameTd.textContent = nameText;
            if (primaryDemoTd) primaryDemoTd.textContent = demoText;
            primaryContactTd.textContent = contactParts.length > 0 ? contactParts.join(' • ') : '---';
        }

        function updateCapacityUi(displayCount) {
            const count = Math.max(1, displayCount || (1 + coGuests.length));
            const isOver = count > maxGuests;
            if (countBadge) {
                countBadge.textContent = count + ' / ' + maxGuests + ' người' + (isOver ? ' (Vượt chuẩn)' : '');
                countBadge.classList.toggle('is-over', isOver);
            }
            if (addBtn) {
                const isHardFull = (1 + coGuests.length) >= hardMaxGuests;
                addBtn.disabled = isHardFull;
                addBtn.title = isHardFull ? ('Đã đạt giới hạn tối đa ' + hardMaxGuests + ' khách/phòng') : '';
            }
        }

        function syncSoNguoiCount() {
            const total = Math.min(hardMaxGuests, Math.max(1, 1 + coGuests.length));
            lastAcceptedCount = total;
            if (total <= maxGuests) {
                confirmedOverCapacity = false;
            }
            if (soNguoiEl) {
                const currentVal = Number(soNguoiEl.value || 1);
                if (currentVal !== total) {
                    soNguoiEl.value = String(total);
                }
            }
            updateCapacityUi(total);
        }

        async function confirmOverCapacity(targetCount) {
            if (targetCount <= maxGuests) return true;
            if (confirmedOverCapacity) return true;
            if (confirmPending) return false;

            confirmPending = true;
            try {
                const message = 'Loại phòng này quy định tối đa tiêu chuẩn ' + maxGuests + ' khách/phòng. '
                    + 'Bạn đang chọn ' + targetCount + ' người ở (ví dụ có em bé đi cùng hoặc ở thêm người). '
                    + 'Bấm "Xác nhận tiếp tục" để cho phép nhập thông tin đủ ' + targetCount + ' khách.';

                const ok = window.HotelConfirm
                    ? await window.HotelConfirm.ask({
                        title: 'Cảnh báo vượt số khách tiêu chuẩn',
                        message: message,
                        confirmText: 'Xác nhận tiếp tục',
                        cancelText: 'Giữ tối đa ' + maxGuests + ' khách'
                    })
                    : window.confirm(message);

                if (ok) {
                    confirmedOverCapacity = true;
                }
                return ok;
            } finally {
                confirmPending = false;
            }
        }

        function syncExistingGuestExclusion() {
            const primaryId = primarySelectEl ? (primarySelectEl.value || '') : (opts.getBookingPrimaryId ? (opts.getBookingPrimaryId() || '') : '');
            coGuests.forEach(function (g, selfIdx) {
                if (!g.selectEl) return;
                const usedIds = new Set();
                if (primaryId) usedIds.add(primaryId);
                coGuests.forEach(function (other, i) {
                    if (i !== selfIdx && other.khachHangId) usedIds.add(other.khachHangId);
                });

                Array.from(g.selectEl.options).forEach(function (opt) {
                    if (!opt.value) {
                        opt.hidden = false;
                        opt.disabled = false;
                        return;
                    }
                    const blocked = usedIds.has(opt.value);
                    opt.hidden = blocked;
                    opt.disabled = blocked;
                });
            });
        }

        function isGuestBlank(g) {
            return !g.khachHangId
                && !(g.hoTen && g.hoTen.trim())
                && !g.gioiTinh
                && !(g.namSinh && g.namSinh.trim())
                && !(g.ngaySinh && g.ngaySinh.trim())
                && !(g.soDienThoai && g.soDienThoai.trim())
                && !(g.soGiayTo && g.soGiayTo.trim())
                && !g.fileTruoc
                && !g.fileSau;
        }

        function renumberCards() {
            coGuests.forEach(function (g, idx) {
                if (g.titleEl) {
                    g.titleEl.textContent = 'Thông tin Khách #' + (idx + 2) + ' (Khách đi cùng)';
                }
            });
            if (cardsContainer) {
                cardsContainer.classList.toggle('d-none', coGuests.length === 0);
            }
        }

        function buildGuestCard(guest) {
            const card = document.createElement('div');
            card.className = 'border rounded-3 p-3 bg-light';

            const header = document.createElement('div');
            header.className = 'd-flex justify-content-between align-items-center mb-2';

            const titleEl = document.createElement('span');
            titleEl.className = 'small fw-bold text-primary';
            titleEl.textContent = 'Thông tin Khách đi cùng';

            const hdrActions = document.createElement('div');
            hdrActions.className = 'd-inline-flex align-items-center gap-1';

            const qrBtn = document.createElement('button');
            qrBtn.type = 'button';
            qrBtn.className = 'btn btn-sm btn-action-primary';
            qrBtn.textContent = 'Quét QR CCCD';

            const removeBtn = document.createElement('button');
            removeBtn.type = 'button';
            removeBtn.className = 'btn btn-sm btn-action-lock';
            removeBtn.textContent = 'Xóa khách này';
            removeBtn.addEventListener('click', function () {
                const idx = coGuests.indexOf(guest);
                if (idx >= 0) removeGuestAt(idx);
            });

            hdrActions.appendChild(qrBtn);
            hdrActions.appendChild(removeBtn);
            header.appendChild(titleEl);
            header.appendChild(hdrActions);
            card.appendChild(header);

            // Dropdown chon khach co san
            const selectGroup = document.createElement('div');
            selectGroup.className = 'mb-2';
            const selectLabel = document.createElement('label');
            selectLabel.className = 'form-label small fw-bold text-secondary mb-1';
            selectLabel.textContent = 'CHỌN KHÁCH CÓ SẴN (NẾU ĐÃ CÓ HỒ SƠ)';
            const selectEl = document.createElement('select');
            selectEl.className = 'form-select form-select-sm';
            selectEl.setAttribute('data-dp-combo', '');
            selectEl.setAttribute('data-placeholder', 'Chọn khách hàng có sẵn');
            if (optionsSourceEl) {
                Array.from(optionsSourceEl.options).forEach(function (srcOpt) {
                    const opt = document.createElement('option');
                    opt.value = srcOpt.value;
                    opt.textContent = srcOpt.textContent;
                    if (srcOpt.dataset) {
                        if (srcOpt.dataset.gioitinh) opt.dataset.gioitinh = srcOpt.dataset.gioitinh;
                        if (srcOpt.dataset.namsinh) opt.dataset.namsinh = srcOpt.dataset.namsinh;
                        if (srcOpt.dataset.sdt) opt.dataset.sdt = srcOpt.dataset.sdt;
                        if (srcOpt.dataset.cccd) opt.dataset.cccd = srcOpt.dataset.cccd;
                    }
                    selectEl.appendChild(opt);
                });
            }
            selectGroup.appendChild(selectLabel);
            selectGroup.appendChild(selectEl);
            card.appendChild(selectGroup);

            // Khung nhap thong tin khach moi
            const manualBox = document.createElement('div');

            const row1 = document.createElement('div');
            row1.className = 'row g-2 mb-2';

            function makeInputCol(colClass, labelText, requiredStar, maxLength, placeholder, inputType) {
                const col = document.createElement('div');
                col.className = colClass;
                const lbl = document.createElement('label');
                lbl.className = 'form-label small fw-bold text-secondary mb-1';
                lbl.textContent = labelText + ' ';
                if (requiredStar) {
                    const star = document.createElement('span');
                    star.className = 'text-danger';
                    star.textContent = '*';
                    lbl.appendChild(star);
                }
                const inp = document.createElement('input');
                inp.type = inputType || 'text';
                inp.className = 'form-control form-control-sm';
                if (maxLength) inp.maxLength = maxLength;
                if (placeholder) inp.placeholder = placeholder;
                if (inp.type === 'number') {
                    inp.min = '1900';
                    inp.max = '2100';
                }
                col.appendChild(lbl);
                col.appendChild(inp);
                return { col: col, input: inp };
            }

            function makeGenderCol(colClass) {
                const col = document.createElement('div');
                col.className = colClass;
                const lbl = document.createElement('label');
                lbl.className = 'form-label small fw-bold text-secondary mb-1';
                lbl.textContent = 'GIỚI TÍNH';
                const sel = document.createElement('select');
                sel.className = 'form-select form-select-sm';
                [
                    { value: '', text: '-- Chọn --' },
                    { value: '1', text: 'Nam' },
                    { value: '2', text: 'Nữ' },
                    { value: '0', text: 'Khác' }
                ].forEach(function (item) {
                    const o = document.createElement('option');
                    o.value = item.value;
                    o.textContent = item.text;
                    sel.appendChild(o);
                });
                col.appendChild(lbl);
                col.appendChild(sel);
                return { col: col, select: sel };
            }

            const nameField = makeInputCol('col-12 col-md-6', 'HỌ VÀ TÊN', true, 120, 'Nhập họ tên khách...');
            const genderField = makeGenderCol('col-6 col-md-3');
            const birthYearField = makeInputCol('col-6 col-md-3', 'NĂM SINH', false, null, 'VD: 1995', 'number');
            const ngaySinhHiddenEl = document.createElement('input');
            ngaySinhHiddenEl.type = 'hidden';
            birthYearField.col.appendChild(ngaySinhHiddenEl);

            row1.appendChild(nameField.col);
            row1.appendChild(genderField.col);
            row1.appendChild(birthYearField.col);
            manualBox.appendChild(row1);

            const rowContact = document.createElement('div');
            rowContact.className = 'row g-2 mb-2';
            const sdtField = makeInputCol('col-6', 'SỐ ĐIỆN THOẠI', false, 20, '');
            const cccdField = makeInputCol('col-6', 'SỐ CCCD / GIẤY TỜ', false, 30, '');
            rowContact.appendChild(sdtField.col);
            rowContact.appendChild(cccdField.col);
            manualBox.appendChild(rowContact);

            const row2 = document.createElement('div');
            row2.className = 'row g-2';

            function makeFileCol(labelText) {
                const col = document.createElement('div');
                col.className = 'col-6';
                const lbl = document.createElement('label');
                lbl.className = 'form-label small fw-bold text-secondary mb-1';
                lbl.textContent = labelText;
                const inp = document.createElement('input');
                inp.type = 'file';
                inp.accept = '.jpg,.jpeg,.png,.webp';
                inp.className = 'form-control form-control-sm';
                col.appendChild(lbl);
                col.appendChild(inp);
                return { col: col, input: inp };
            }

            const fTruoc = makeFileCol('ẢNH CCCD MẶT TRƯỚC');
            const fSau = makeFileCol('ẢNH CCCD MẶT SAU');
            row2.appendChild(fTruoc.col);
            row2.appendChild(fSau.col);
            manualBox.appendChild(row2);
            card.appendChild(manualBox);

            guest.cardEl = card;
            guest.titleEl = titleEl;
            guest.selectEl = selectEl;
            guest.manualBox = manualBox;
            guest.hoTenEl = nameField.input;
            guest.gioiTinhEl = genderField.select;
            guest.namSinhEl = birthYearField.input;
            guest.ngaySinhEl = ngaySinhHiddenEl;
            guest.sdtEl = sdtField.input;
            guest.cccdEl = cccdField.input;
            guest.fileTruocEl = fTruoc.input;
            guest.fileSauEl = fSau.input;

            function onFieldChanged() {
                guest.khachHangId = selectEl.value || '';
                if (guest.khachHangId) {
                    const opt = selectEl.options[selectEl.selectedIndex];
                    guest.displayName = opt ? opt.textContent : 'Khách có sẵn';
                    guest.selectedGioiTinh = (opt && opt.dataset && opt.dataset.gioitinh) ? opt.dataset.gioitinh : '';
                    guest.selectedNamSinh = (opt && opt.dataset && opt.dataset.namsinh) ? opt.dataset.namsinh : '';
                    guest.selectedSdt = (opt && opt.dataset && opt.dataset.sdt) ? opt.dataset.sdt : '';
                    guest.selectedCccd = (opt && opt.dataset && opt.dataset.cccd) ? opt.dataset.cccd : '';
                    manualBox.classList.add('d-none');
                } else {
                    guest.displayName = '';
                    guest.selectedGioiTinh = '';
                    guest.selectedNamSinh = '';
                    guest.selectedSdt = '';
                    guest.selectedCccd = '';
                    manualBox.classList.remove('d-none');
                }
                guest.hoTen = guest.khachHangId ? '' : nameField.input.value.trim();
                guest.gioiTinh = guest.khachHangId ? '' : (genderField.select.value || '');
                guest.namSinh = guest.khachHangId ? '' : birthYearField.input.value.trim();
                guest.ngaySinh = guest.khachHangId ? '' : (ngaySinhHiddenEl.value || '');
                guest.soDienThoai = guest.khachHangId ? '' : sdtField.input.value.trim();
                guest.soGiayTo = guest.khachHangId ? '' : cccdField.input.value.trim();
                guest.fileTruoc = (!guest.khachHangId && fTruoc.input.files && fTruoc.input.files[0]) || null;
                guest.fileSau = (!guest.khachHangId && fSau.input.files && fSau.input.files[0]) || null;
                syncExistingGuestExclusion();
                renderCoGuestRows();
            }

            selectEl.addEventListener('change', onFieldChanged);
            nameField.input.addEventListener('input', onFieldChanged);
            genderField.select.addEventListener('change', onFieldChanged);
            birthYearField.input.addEventListener('input', onFieldChanged);
            sdtField.input.addEventListener('input', onFieldChanged);
            cccdField.input.addEventListener('input', onFieldChanged);
            fTruoc.input.addEventListener('change', onFieldChanged);
            fSau.input.addEventListener('change', onFieldChanged);

            if (window.HotelCccdQr) {
                window.HotelCccdQr.bindGuestForm({
                    scanBtnEl: qrBtn,
                    hoTenEl: nameField.input,
                    gioiTinhEl: genderField.select,
                    namSinhEl: birthYearField.input,
                    ngaySinhEl: ngaySinhHiddenEl,
                    soGiayToEl: cccdField.input,
                    fileTruocEl: fTruoc.input,
                    onBeforeFill: function () {
                        if (selectEl.value) {
                            selectEl.value = '';
                            selectEl.dispatchEvent(new Event('change', { bubbles: true }));
                        }
                    }
                });
            }

            return card;
        }

        function addGuestCard(focusNew) {
            if ((1 + coGuests.length) >= hardMaxGuests) return null;
            const guest = {
                khachHangId: '',
                displayName: '',
                selectedGioiTinh: '',
                selectedNamSinh: '',
                selectedSdt: '',
                selectedCccd: '',
                hoTen: '',
                gioiTinh: '',
                namSinh: '',
                ngaySinh: '',
                soDienThoai: '',
                soGiayTo: '',
                fileTruoc: null,
                fileSau: null
            };
            const cardEl = buildGuestCard(guest);
            coGuests.push(guest);
            if (cardsContainer) {
                cardsContainer.appendChild(cardEl);
            }
            renumberCards();
            syncExistingGuestExclusion();
            renderCoGuestRows();
            if (focusNew && guest.hoTenEl) {
                setTimeout(function () { guest.hoTenEl.focus(); }, 40);
            }
            return guest;
        }

        function setInputFile(inputEl, file) {
            if (!inputEl) return;
            if (!file) {
                inputEl.value = '';
                return;
            }
            try {
                const dt = new DataTransfer();
                dt.items.add(file);
                inputEl.files = dt.files;
            } catch {
                // Bỏ qua nếu trình duyệt chặn gán FileList
            }
        }

        function promoteCoGuestToPrimary(idx) {
            if (idx < 0 || idx >= coGuests.length) return;
            const g = coGuests[idx];

            const oldPrimaryId = primarySelectEl ? (primarySelectEl.value || '') : '';
            const oldName = primaryNameInputEl ? primaryNameInputEl.value : '';
            const oldGioiTinh = primaryGioiTinhInputEl ? primaryGioiTinhInputEl.value : '';
            const oldNamSinh = primaryNamSinhInputEl ? primaryNamSinhInputEl.value : '';
            const oldNgaySinh = primaryNgaySinhInputEl ? primaryNgaySinhInputEl.value : '';
            const oldSdt = primarySdtInputEl ? primarySdtInputEl.value : '';
            const oldCccd = primaryCccdInputEl ? primaryCccdInputEl.value : '';
            const oldFileTruoc = (primaryFileTruocInputEl && primaryFileTruocInputEl.files && primaryFileTruocInputEl.files[0]) || null;
            const oldFileSau = (primaryFileSauInputEl && primaryFileSauInputEl.files && primaryFileSauInputEl.files[0]) || null;

            const newPrimaryId = g.khachHangId || '';
            const newName = g.hoTen || '';
            const newGioiTinh = g.gioiTinh || '';
            const newNamSinh = g.namSinh || '';
            const newNgaySinh = g.ngaySinh || '';
            const newSdt = g.soDienThoai || '';
            const newCccd = g.soGiayTo || '';
            const newFileTruoc = g.fileTruoc || null;
            const newFileSau = g.fileSau || null;

            isSwappingPrimary = true;
            try {
                if (primarySelectEl) {
                    Array.from(primarySelectEl.options).forEach(function (opt) {
                        if (newPrimaryId && opt.value === newPrimaryId) {
                            opt.disabled = false;
                            opt.hidden = false;
                        }
                    });
                    primarySelectEl.value = newPrimaryId;
                }
                if (primaryNameInputEl) primaryNameInputEl.value = newPrimaryId ? '' : newName;
                if (primaryGioiTinhInputEl) primaryGioiTinhInputEl.value = newPrimaryId ? '' : newGioiTinh;
                if (primaryNamSinhInputEl) primaryNamSinhInputEl.value = newPrimaryId ? '' : newNamSinh;
                if (primaryNgaySinhInputEl) primaryNgaySinhInputEl.value = newPrimaryId ? '' : newNgaySinh;
                if (primarySdtInputEl) primarySdtInputEl.value = newPrimaryId ? '' : newSdt;
                if (primaryCccdInputEl) primaryCccdInputEl.value = newPrimaryId ? '' : newCccd;
                setInputFile(primaryFileTruocInputEl, newPrimaryId ? null : newFileTruoc);
                setInputFile(primaryFileSauInputEl, newPrimaryId ? null : newFileSau);

                if (g.selectEl) {
                    Array.from(g.selectEl.options).forEach(function (opt) {
                        if (oldPrimaryId && opt.value === oldPrimaryId) {
                            opt.disabled = false;
                            opt.hidden = false;
                        }
                    });
                    g.selectEl.value = oldPrimaryId;
                }
                if (g.hoTenEl) g.hoTenEl.value = oldPrimaryId ? '' : oldName;
                if (g.gioiTinhEl) g.gioiTinhEl.value = oldPrimaryId ? '' : oldGioiTinh;
                if (g.namSinhEl) g.namSinhEl.value = oldPrimaryId ? '' : oldNamSinh;
                if (g.ngaySinhEl) g.ngaySinhEl.value = oldPrimaryId ? '' : oldNgaySinh;
                if (g.sdtEl) g.sdtEl.value = oldPrimaryId ? '' : oldSdt;
                if (g.cccdEl) g.cccdEl.value = oldPrimaryId ? '' : oldCccd;
                setInputFile(g.fileTruocEl, oldPrimaryId ? null : oldFileTruoc);
                setInputFile(g.fileSauEl, oldPrimaryId ? null : oldFileSau);

                if (primarySelectEl) {
                    primarySelectEl.dispatchEvent(new Event('change', { bubbles: true }));
                }
                if (g.selectEl) {
                    g.selectEl.dispatchEvent(new Event('change', { bubbles: true }));
                } else {
                    syncExistingGuestExclusion();
                    renderCoGuestRows();
                }
                renderPrimaryRow();
            } finally {
                isSwappingPrimary = false;
                lastPrimarySnapshot = capturePrimarySnapshot();
            }
        }

        function removeGuestAt(idx) {
            if (idx < 0 || idx >= coGuests.length) return;
            const removed = coGuests.splice(idx, 1)[0];
            if (removed && removed.cardEl && removed.cardEl.parentNode) {
                removed.cardEl.parentNode.removeChild(removed.cardEl);
            }
            renumberCards();
            syncExistingGuestExclusion();
            renderCoGuestRows();
            syncSoNguoiCount();
        }

        function renderCoGuestRows() {
            if (!coGuestTbody) return;
            coGuestTbody.innerHTML = '';

            coGuests.forEach(function (g, idx) {
                const tr = document.createElement('tr');

                const tdStt = document.createElement('td');
                tdStt.className = 'text-center fw-semibold';
                tdStt.textContent = String(idx + 2);

                const tdName = document.createElement('td');
                if (g.khachHangId) {
                    tdName.className = 'fw-semibold text-dark';
                    tdName.textContent = g.displayName || 'Khách có sẵn';
                } else if (g.hoTen) {
                    tdName.className = 'fw-semibold text-dark';
                    tdName.textContent = g.hoTen;
                } else {
                    tdName.className = 'text-muted fst-italic';
                    tdName.textContent = '(Đang nhập ở Khách #' + (idx + 2) + ' bên dưới)';
                }

                const tdDemo = document.createElement('td');
                tdDemo.className = 'text-muted';
                if (g.khachHangId) {
                    tdDemo.textContent = formatDemoText(g.selectedGioiTinh, g.selectedNamSinh);
                } else {
                    tdDemo.textContent = formatDemoText(formatGioiTinhLabel(g.gioiTinh), g.namSinh);
                }

                const tdContact = document.createElement('td');
                if (g.khachHangId) {
                    const selParts = [];
                    if (g.selectedSdt) selParts.push('SĐT: ' + g.selectedSdt);
                    if (g.selectedCccd) selParts.push('CCCD: ' + g.selectedCccd);
                    tdContact.className = 'text-muted';
                    tdContact.textContent = selParts.length > 0 ? selParts.join(' • ') : 'Hồ sơ có sẵn';
                } else {
                    const parts = [];
                    if (g.soDienThoai) parts.push('SĐT: ' + g.soDienThoai);
                    if (g.soGiayTo) parts.push('CCCD: ' + g.soGiayTo);
                    if (g.fileTruoc || g.fileSau) parts.push('Có ảnh CCCD');
                    tdContact.className = 'text-muted';
                    tdContact.textContent = parts.length > 0 ? parts.join(' • ') : '---';
                }

                const tdRole = document.createElement('td');
                const roleBadge = document.createElement('span');
                roleBadge.className = 'badge bg-light text-secondary border';
                roleBadge.textContent = 'Khách đi cùng';
                tdRole.appendChild(roleBadge);

                const tdAction = document.createElement('td');
                tdAction.className = 'text-end text-nowrap';
                const wrap = document.createElement('div');
                wrap.className = 'd-inline-flex gap-1 align-items-center flex-nowrap';

                const makePrimaryBtn = document.createElement('button');
                makePrimaryBtn.type = 'button';
                makePrimaryBtn.className = 'btn btn-sm btn-action-primary';
                makePrimaryBtn.textContent = 'Làm đại diện';
                makePrimaryBtn.title = 'Đổi khách này thành người đại diện (#1)';
                makePrimaryBtn.addEventListener('click', function () {
                    promoteCoGuestToPrimary(idx);
                });

                const focusBtn = document.createElement('button');
                focusBtn.type = 'button';
                focusBtn.className = 'btn btn-sm btn-action-edit';
                focusBtn.textContent = 'Điền';
                focusBtn.addEventListener('click', function () {
                    if (g.cardEl) {
                        g.cardEl.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
                        if (!g.khachHangId && g.hoTenEl) g.hoTenEl.focus();
                        else if (g.selectEl) g.selectEl.focus();
                    }
                });

                const delBtn = document.createElement('button');
                delBtn.type = 'button';
                delBtn.className = 'btn btn-sm btn-action-lock';
                delBtn.textContent = 'Xóa';
                delBtn.addEventListener('click', function () {
                    removeGuestAt(idx);
                });

                wrap.appendChild(makePrimaryBtn);
                wrap.appendChild(focusBtn);
                wrap.appendChild(delBtn);
                tdAction.appendChild(wrap);

                tr.appendChild(tdStt);
                tr.appendChild(tdName);
                tr.appendChild(tdDemo);
                tr.appendChild(tdContact);
                tr.appendChild(tdRole);
                tr.appendChild(tdAction);
                coGuestTbody.appendChild(tr);
            });
        }

        function applySoNguoiCount(count, focusFirstBlank) {
            lastAcceptedCount = count;
            if (count <= maxGuests) {
                confirmedOverCapacity = false;
            }

            const neededCo = count - 1;
            while (coGuests.length < neededCo) {
                addGuestCard(false);
            }
            while (coGuests.length > neededCo) {
                const last = coGuests[coGuests.length - 1];
                if (isGuestBlank(last)) {
                    const popped = coGuests.pop();
                    if (popped && popped.cardEl && popped.cardEl.parentNode) {
                        popped.cardEl.parentNode.removeChild(popped.cardEl);
                    }
                } else {
                    break;
                }
            }

            renumberCards();
            syncExistingGuestExclusion();
            renderCoGuestRows();
            if (focusFirstBlank && Number(soNguoiEl.value || 1) < (1 + coGuests.length)) {
                soNguoiEl.value = String(1 + coGuests.length);
            }
            updateCapacityUi(Math.max(count, 1 + coGuests.length));

            if (focusFirstBlank && coGuests.length > 0) {
                const firstBlank = coGuests.find(isGuestBlank);
                if (firstBlank && firstBlank.hoTenEl && !firstBlank.khachHangId) {
                    setTimeout(function () { firstBlank.hoTenEl.focus(); }, 40);
                }
            }
        }

        async function handleSoNguoiUpdate(focusFirstBlank) {
            if (!soNguoiEl) return;
            const raw = (soNguoiEl.value || '').trim();
            if (raw === '') return;

            let count = parseInt(raw, 10);
            if (isNaN(count) || count < 1) count = 1;
            if (count > hardMaxGuests) {
                count = hardMaxGuests;
                soNguoiEl.value = String(count);
            }

            if (count > maxGuests && !confirmedOverCapacity) {
                if (confirmPending) return;
                const ok = await confirmOverCapacity(count);
                if (!ok) {
                    const fallbackCount = Math.min(maxGuests, Math.max(1, lastAcceptedCount, 1 + coGuests.length));
                    soNguoiEl.value = String(fallbackCount);
                    applySoNguoiCount(fallbackCount, false);
                    return;
                }
            }

            applySoNguoiCount(count, focusFirstBlank);
        }

        if (addBtn) {
            addBtn.addEventListener('click', async function () {
                const nextCount = 1 + coGuests.length + 1;
                if (nextCount > hardMaxGuests) return;
                if (nextCount > maxGuests && !confirmedOverCapacity) {
                    const ok = await confirmOverCapacity(nextCount);
                    if (!ok) return;
                }
                addGuestCard(true);
                syncSoNguoiCount();
            });
        }

        if (soNguoiEl) {
            soNguoiEl.addEventListener('input', function () { handleSoNguoiUpdate(false); });
            soNguoiEl.addEventListener('change', function () { handleSoNguoiUpdate(true); });
        }

        function onPrimaryManualFieldChanged() {
            if (!isSwappingPrimary) {
                lastPrimarySnapshot = capturePrimarySnapshot();
            }
            renderPrimaryRow();
        }

        if (primarySelectEl) primarySelectEl.addEventListener('change', function () {
            const newPrimaryId = primarySelectEl.value || '';
            if (!isSwappingPrimary && newPrimaryId) {
                const dupIdx = coGuests.findIndex(function (g) {
                    return g.khachHangId && g.khachHangId.toLowerCase() === newPrimaryId.toLowerCase();
                });
                if (dupIdx !== -1) {
                    const g = coGuests[dupIdx];
                    const prev = lastPrimarySnapshot || capturePrimarySnapshot();
                    const prevId = prev.khachHangId || '';
                    const canMovePrevToCo = (prevId && prevId.toLowerCase() !== newPrimaryId.toLowerCase())
                        || (!prevId && !!(prev.hoTen || '').trim());

                    isSwappingPrimary = true;
                    try {
                        if (primaryNameInputEl) primaryNameInputEl.value = '';
                        if (primaryGioiTinhInputEl) primaryGioiTinhInputEl.value = '';
                        if (primaryNamSinhInputEl) primaryNamSinhInputEl.value = '';
                        if (primaryNgaySinhInputEl) primaryNgaySinhInputEl.value = '';
                        if (primarySdtInputEl) primarySdtInputEl.value = '';
                        if (primaryCccdInputEl) primaryCccdInputEl.value = '';
                        setInputFile(primaryFileTruocInputEl, null);
                        setInputFile(primaryFileSauInputEl, null);

                        if (g.selectEl) {
                            Array.from(g.selectEl.options).forEach(function (opt) {
                                if (canMovePrevToCo && prevId && opt.value.toLowerCase() === prevId.toLowerCase()) {
                                    opt.disabled = false;
                                    opt.hidden = false;
                                }
                            });
                            g.selectEl.value = canMovePrevToCo ? prevId : '';
                        }
                        if (canMovePrevToCo && !prevId) {
                            if (g.hoTenEl) g.hoTenEl.value = prev.hoTen || '';
                            if (g.gioiTinhEl) g.gioiTinhEl.value = prev.gioiTinh || '';
                            if (g.namSinhEl) g.namSinhEl.value = prev.namSinh || '';
                            if (g.ngaySinhEl) g.ngaySinhEl.value = prev.ngaySinh || '';
                            if (g.sdtEl) g.sdtEl.value = prev.soDienThoai || '';
                            if (g.cccdEl) g.cccdEl.value = prev.soGiayTo || '';
                            setInputFile(g.fileTruocEl, prev.fileTruoc || null);
                            setInputFile(g.fileSauEl, prev.fileSau || null);
                        } else {
                            if (g.hoTenEl) g.hoTenEl.value = '';
                            if (g.gioiTinhEl) g.gioiTinhEl.value = '';
                            if (g.namSinhEl) g.namSinhEl.value = '';
                            if (g.ngaySinhEl) g.ngaySinhEl.value = '';
                            if (g.sdtEl) g.sdtEl.value = '';
                            if (g.cccdEl) g.cccdEl.value = '';
                            setInputFile(g.fileTruocEl, null);
                            setInputFile(g.fileSauEl, null);
                        }

                        if (g.selectEl) {
                            g.selectEl.dispatchEvent(new Event('change', { bubbles: true }));
                        } else {
                            renderCoGuestRows();
                        }
                    } finally {
                        isSwappingPrimary = false;
                    }
                }
            }
            if (!isSwappingPrimary) {
                lastPrimarySnapshot = capturePrimarySnapshot();
            }
            renderPrimaryRow();
            syncExistingGuestExclusion();
        });
        if (primaryNameInputEl) primaryNameInputEl.addEventListener('input', onPrimaryManualFieldChanged);
        if (primaryGioiTinhInputEl) primaryGioiTinhInputEl.addEventListener('change', onPrimaryManualFieldChanged);
        if (primaryNamSinhInputEl) primaryNamSinhInputEl.addEventListener('input', onPrimaryManualFieldChanged);
        if (primarySdtInputEl) primarySdtInputEl.addEventListener('input', onPrimaryManualFieldChanged);
        if (primaryCccdInputEl) primaryCccdInputEl.addEventListener('input', onPrimaryManualFieldChanged);
        if (primaryFileTruocInputEl) primaryFileTruocInputEl.addEventListener('change', onPrimaryManualFieldChanged);
        if (primaryFileSauInputEl) primaryFileSauInputEl.addEventListener('change', onPrimaryManualFieldChanged);
        if (editPrimaryBtnEl) {
            editPrimaryBtnEl.addEventListener('click', function () {
                const target = (primarySelectEl && primarySelectEl.closest('.np-card'))
                    || (primaryNameInputEl && primaryNameInputEl.closest('.np-card'))
                    || primarySelectEl
                    || primaryNameInputEl;
                if (target) target.scrollIntoView({ behavior: 'smooth', block: 'center' });
                setTimeout(function () {
                    if (primarySelectEl && !primarySelectEl.value && primaryNameInputEl) {
                        primaryNameInputEl.focus();
                    } else if (primarySelectEl) {
                        const comboTrigger = primarySelectEl.parentElement && primarySelectEl.parentElement.querySelector('.dp-combo-trigger');
                        if (comboTrigger) comboTrigger.focus();
                        else primarySelectEl.focus();
                    }
                }, 150);
            });
        }

        return {
            reset: function (initialCount) {
                const startCount = Math.min(hardMaxGuests, Math.max(1, initialCount || 1));
                confirmedOverCapacity = startCount > maxGuests;
                lastAcceptedCount = startCount;
                coGuests = [];
                if (cardsContainer) {
                    cardsContainer.innerHTML = '';
                    cardsContainer.classList.add('d-none');
                }
                if (soNguoiEl) soNguoiEl.value = String(startCount);
                for (let i = 1; i < startCount; i++) {
                    addGuestCard(false);
                }
                renderCoGuestRows();
                renderPrimaryRow();
                syncExistingGuestExclusion();
                updateCapacityUi(startCount);
                lastPrimarySnapshot = capturePrimarySnapshot();
            },
            confirmOverCapacity: confirmOverCapacity,
            setPrimaryBookingLabel: setPrimaryBookingLabel,
            refreshPrimary: renderPrimaryRow,
            appendToFormData: function (fd) {
                const finalTotal = Math.max(soNguoiEl ? Number(soNguoiEl.value || 1) : 1, 1 + coGuests.length);
                if (finalTotal > hardMaxGuests) {
                    return {
                        ok: false,
                        message: 'Số người ở tối đa mỗi lượt là ' + hardMaxGuests + ' khách.'
                    };
                }

                if (finalTotal > maxGuests && !confirmedOverCapacity) {
                    return {
                        ok: false,
                        needsConfirm: true,
                        total: finalTotal,
                        message: 'Loại phòng này quy định tối đa ' + maxGuests + ' khách/phòng (đang có ' + finalTotal + ' khách).'
                    };
                }

                for (let i = 0; i < coGuests.length; i++) {
                    const g = coGuests[i];
                    if (!g.khachHangId && !g.hoTen) {
                        if (g.cardEl) g.cardEl.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
                        if (g.hoTenEl) g.hoTenEl.focus();
                        return {
                            ok: false,
                            message: 'Vui lòng nhập họ tên (hoặc chọn khách có sẵn) cho Khách #' + (i + 2) + ', hoặc bấm Xóa nếu không ở cùng.'
                        };
                    }
                }

                coGuests.forEach(function (g, i) {
                    const p = 'KhachDiCung[' + i + ']';
                    if (g.khachHangId) fd.append(p + '.KhachHangId', g.khachHangId);
                    if (g.hoTen) fd.append(p + '.HoTen', g.hoTen);
                    if (g.gioiTinh !== '' && g.gioiTinh !== undefined && g.gioiTinh !== null) fd.append(p + '.GioiTinh', g.gioiTinh);
                    if (g.namSinh) fd.append(p + '.NamSinh', g.namSinh);
                    if (g.ngaySinh) fd.append(p + '.NgaySinh', g.ngaySinh);
                    if (g.soDienThoai) fd.append(p + '.SoDienThoai', g.soDienThoai);
                    if (g.soGiayTo) fd.append(p + '.SoGiayTo', g.soGiayTo);
                    if (g.fileTruoc) fd.append(p + '.FileCccdMatTruoc', g.fileTruoc, g.fileTruoc.name);
                    if (g.fileSau) fd.append(p + '.FileCccdMatSau', g.fileSau, g.fileSau.name);
                });

                if (soNguoiEl) {
                    fd.set('SoNguoiO', String(finalTotal));
                }
                fd.set('XacNhanVuotSucChua', finalTotal > maxGuests && confirmedOverCapacity ? 'true' : 'false');

                return { ok: true };
            }
        };
    }

    global.HotelCheckInRoster = { create: createRosterManager };
})(window);
