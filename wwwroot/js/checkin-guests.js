// @ts-nocheck
(function (global) {
    function createRosterManager(opts) {
        const prefix = opts.prefix;
        const maxGuests = Math.max(1, Number(opts.maxGuests || 20));
        const soNguoiEl = document.getElementById(opts.soNguoiInputId);
        const primarySelectEl = opts.primarySelectId ? document.getElementById(opts.primarySelectId) : null;
        const primaryNameInputEl = opts.primaryNameInputId ? document.getElementById(opts.primaryNameInputId) : null;
        const primarySdtInputEl = opts.primarySdtInputId ? document.getElementById(opts.primarySdtInputId) : null;
        const primaryCccdInputEl = opts.primaryCccdInputId ? document.getElementById(opts.primaryCccdInputId) : null;

        const countBadge = document.getElementById(prefix + 'RosterCountBadge');
        const primaryNameTd = document.getElementById(prefix + 'PrimaryGuestName');
        const primaryContactTd = document.getElementById(prefix + 'PrimaryGuestContact');
        const coGuestTbody = document.getElementById(prefix + 'CoGuestTbody');
        const addBtn = document.getElementById(prefix + 'AddCoGuestBtn');
        const cardsContainer = document.getElementById(prefix + 'CoGuestCards');
        const optionsSourceEl = document.getElementById(prefix + 'CgSelect');

        // Each item: { khachHangId, displayName, hoTen, soDienThoai, soGiayTo, fileTruoc, fileSau, cardEl, titleEl, selectEl, manualBox, hoTenEl, sdtEl, cccdEl, fileTruocEl, fileSauEl }
        let coGuests = [];
        let bookingPrimaryText = '';

        function setPrimaryBookingLabel(label) {
            bookingPrimaryText = label || '';
            renderPrimaryRow();
        }

        function renderPrimaryRow() {
            if (!primaryNameTd || !primaryContactTd) return;

            let nameText = '(Chưa nhập tên đại diện)';
            const contactParts = [];

            if (primarySelectEl && primarySelectEl.value) {
                const selectedOpt = primarySelectEl.options[primarySelectEl.selectedIndex];
                nameText = selectedOpt ? selectedOpt.text : (bookingPrimaryText || '(Khách đã chọn)');
                contactParts.push('Hồ sơ có sẵn');
            } else if (bookingPrimaryText && (!primarySelectEl || primarySelectEl.disabled)) {
                nameText = bookingPrimaryText;
                contactParts.push('Theo phiếu đặt');
            } else if (primaryNameInputEl && primaryNameInputEl.value.trim()) {
                nameText = primaryNameInputEl.value.trim();
                const sdt = primarySdtInputEl ? primarySdtInputEl.value.trim() : '';
                const cccd = primaryCccdInputEl ? primaryCccdInputEl.value.trim() : '';
                if (sdt) contactParts.push('SĐT: ' + sdt);
                if (cccd) contactParts.push('CCCD: ' + cccd);
            }

            primaryNameTd.textContent = nameText;
            primaryContactTd.textContent = contactParts.length > 0 ? contactParts.join(' • ') : '---';
        }

        function updateCapacityUi(displayCount) {
            const count = Math.min(maxGuests, Math.max(1, displayCount || (1 + coGuests.length)));
            if (countBadge) {
                countBadge.textContent = count + ' / ' + maxGuests + ' người';
            }
            if (addBtn) {
                const isFull = (1 + coGuests.length) >= maxGuests;
                addBtn.disabled = isFull;
                addBtn.title = isFull ? ('Đã đạt tối đa ' + maxGuests + ' khách/phòng') : '';
            }
        }

        function syncSoNguoiCount() {
            const total = Math.min(maxGuests, Math.max(1, 1 + coGuests.length));
            if (soNguoiEl) {
                const currentVal = Number(soNguoiEl.value || 1);
                if (currentVal !== total) {
                    soNguoiEl.value = String(total);
                }
            }
            updateCapacityUi(total);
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

            const removeBtn = document.createElement('button');
            removeBtn.type = 'button';
            removeBtn.className = 'btn btn-sm btn-action-lock';
            removeBtn.textContent = 'Xóa khách này';
            removeBtn.addEventListener('click', function () {
                const idx = coGuests.indexOf(guest);
                if (idx >= 0) removeGuestAt(idx);
            });

            header.appendChild(titleEl);
            header.appendChild(removeBtn);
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

            function makeInputCol(colClass, labelText, requiredStar, maxLength, placeholder) {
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
                inp.type = 'text';
                inp.className = 'form-control form-control-sm';
                if (maxLength) inp.maxLength = maxLength;
                if (placeholder) inp.placeholder = placeholder;
                col.appendChild(lbl);
                col.appendChild(inp);
                return { col: col, input: inp };
            }

            const nameField = makeInputCol('col-12 col-md-4', 'HỌ VÀ TÊN', true, 120, 'Nhập họ tên khách...');
            const sdtField = makeInputCol('col-6 col-md-4', 'SỐ ĐIỆN THOẠI', false, 20, '');
            const cccdField = makeInputCol('col-6 col-md-4', 'SỐ CCCD / GIẤY TỜ', false, 30, '');
            row1.appendChild(nameField.col);
            row1.appendChild(sdtField.col);
            row1.appendChild(cccdField.col);
            manualBox.appendChild(row1);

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
            guest.sdtEl = sdtField.input;
            guest.cccdEl = cccdField.input;
            guest.fileTruocEl = fTruoc.input;
            guest.fileSauEl = fSau.input;

            function onFieldChanged() {
                guest.khachHangId = selectEl.value || '';
                if (guest.khachHangId) {
                    const opt = selectEl.options[selectEl.selectedIndex];
                    guest.displayName = opt ? opt.textContent : 'Khách có sẵn';
                    manualBox.classList.add('d-none');
                } else {
                    guest.displayName = '';
                    manualBox.classList.remove('d-none');
                }
                guest.hoTen = guest.khachHangId ? '' : nameField.input.value.trim();
                guest.soDienThoai = guest.khachHangId ? '' : sdtField.input.value.trim();
                guest.soGiayTo = guest.khachHangId ? '' : cccdField.input.value.trim();
                guest.fileTruoc = (!guest.khachHangId && fTruoc.input.files && fTruoc.input.files[0]) || null;
                guest.fileSau = (!guest.khachHangId && fSau.input.files && fSau.input.files[0]) || null;
                syncExistingGuestExclusion();
                renderCoGuestRows();
            }

            selectEl.addEventListener('change', onFieldChanged);
            nameField.input.addEventListener('input', onFieldChanged);
            sdtField.input.addEventListener('input', onFieldChanged);
            cccdField.input.addEventListener('input', onFieldChanged);
            fTruoc.input.addEventListener('change', onFieldChanged);
            fSau.input.addEventListener('change', onFieldChanged);

            return card;
        }

        function addGuestCard(focusNew) {
            if ((1 + coGuests.length) >= maxGuests) return null;
            const guest = {
                khachHangId: '',
                displayName: '',
                hoTen: '',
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

                const tdContact = document.createElement('td');
                if (g.khachHangId) {
                    tdContact.className = 'text-muted';
                    tdContact.textContent = 'Hồ sơ có sẵn';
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
                tdAction.className = 'text-center text-nowrap';
                const wrap = document.createElement('div');
                wrap.className = 'd-inline-flex gap-1';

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

                wrap.appendChild(focusBtn);
                wrap.appendChild(delBtn);
                tdAction.appendChild(wrap);

                tr.appendChild(tdStt);
                tr.appendChild(tdName);
                tr.appendChild(tdContact);
                tr.appendChild(tdRole);
                tr.appendChild(tdAction);
                coGuestTbody.appendChild(tr);
            });
        }

        function handleSoNguoiUpdate(focusFirstBlank) {
            if (!soNguoiEl) return;
            const raw = (soNguoiEl.value || '').trim();
            if (raw === '') return;

            let count = parseInt(raw, 10);
            if (isNaN(count) || count < 1) count = 1;
            if (count > maxGuests) {
                count = maxGuests;
                soNguoiEl.value = String(count);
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

        if (addBtn) {
            addBtn.addEventListener('click', function () {
                if ((1 + coGuests.length) >= maxGuests) return;
                addGuestCard(true);
                syncSoNguoiCount();
            });
        }

        if (soNguoiEl) {
            soNguoiEl.addEventListener('input', function () { handleSoNguoiUpdate(false); });
            soNguoiEl.addEventListener('change', function () { handleSoNguoiUpdate(true); });
        }

        if (primarySelectEl) primarySelectEl.addEventListener('change', function () { renderPrimaryRow(); syncExistingGuestExclusion(); });
        if (primaryNameInputEl) primaryNameInputEl.addEventListener('input', renderPrimaryRow);
        if (primarySdtInputEl) primarySdtInputEl.addEventListener('input', renderPrimaryRow);
        if (primaryCccdInputEl) primaryCccdInputEl.addEventListener('input', renderPrimaryRow);

        return {
            reset: function (initialCount) {
                const startCount = Math.min(maxGuests, Math.max(1, initialCount || 1));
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
            },
            setPrimaryBookingLabel: setPrimaryBookingLabel,
            refreshPrimary: renderPrimaryRow,
            appendToFormData: function (fd) {
                const finalTotal = Math.max(soNguoiEl ? Number(soNguoiEl.value || 1) : 1, 1 + coGuests.length);
                if (finalTotal > maxGuests) {
                    return {
                        ok: false,
                        message: 'Loại phòng này chỉ cho phép tối đa ' + maxGuests + ' khách/phòng (đang có ' + finalTotal + ' khách).'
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
                    if (g.soDienThoai) fd.append(p + '.SoDienThoai', g.soDienThoai);
                    if (g.soGiayTo) fd.append(p + '.SoGiayTo', g.soGiayTo);
                    if (g.fileTruoc) fd.append(p + '.FileCccdMatTruoc', g.fileTruoc, g.fileTruoc.name);
                    if (g.fileSau) fd.append(p + '.FileCccdMatSau', g.fileSau, g.fileSau.name);
                });

                if (soNguoiEl) {
                    fd.set('SoNguoiO', String(finalTotal));
                }

                return { ok: true };
            }
        };
    }

    global.HotelCheckInRoster = { create: createRosterManager };
})(window);
