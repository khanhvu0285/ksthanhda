// @ts-nocheck
(function () {
    'use strict';

    function normalizeText(value) {
        return String(value || '')
            .toLowerCase()
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '')
            .replace(/đ/g, 'd')
            .replace(/\s+/g, ' ')
            .trim();
    }

    function splitOptionLabel(text) {
        const match = String(text || '').match(/^(.*?)\s*\(([^)]*)\)\s*$/);
        if (match) {
            return { name: match[1].trim(), phone: match[2].trim() };
        }
        return { name: String(text || '').trim(), phone: '' };
    }

    let comboSeq = 0;

    function initSearchableSelect(select) {
        if (!select || select.dataset.dpComboReady === '1') return;

        const placeholder = select.dataset.placeholder || 'Chọn khách hàng có sẵn';
        const options = Array.from(select.options || []).map(function (opt, index) {
            const meta = splitOptionLabel(opt.text);
            return {
                index: index,
                value: opt.value,
                name: meta.name,
                phone: meta.phone,
                isNew: opt.value === ''
            };
        });

        const wrap = document.createElement('div');
        wrap.className = 'dp-combo';

        wrap.innerHTML =
            '<button type="button" class="dp-combo-trigger" aria-haspopup="listbox" aria-expanded="false">' +
                '<span class="dp-combo-avatar dp-combo-avatar--empty" aria-hidden="true">' +
                    '<svg viewBox="0 0 24 24"><circle cx="12" cy="8" r="3.4" /><path d="M5 20c.7-3.5 3.4-5.4 7-5.4s6.3 1.9 7 5.4" /></svg>' +
                '</span>' +
                '<span class="dp-combo-text">' +
                    '<span class="dp-combo-title"></span>' +
                    '<span class="dp-combo-sub">Gõ để tìm nhanh</span>' +
                '</span>' +
                '<span class="dp-combo-caret" aria-hidden="true">' +
                    '<svg viewBox="0 0 24 24"><path d="m6 9 6 6 6-6" /></svg>' +
                '</span>' +
            '</button>' +
            '<div class="dp-combo-pop" hidden>' +
                '<div class="dp-combo-search">' +
                    '<svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="11" cy="11" r="6.5" /><path d="m16 16 4 4" /></svg>' +
                    '<input type="text" class="dp-combo-input" placeholder="Gõ tên hoặc số điện thoại..." autocomplete="off" spellcheck="false" />' +
                    '<span class="dp-combo-esc">Esc</span>' +
                '</div>' +
                '<ul class="dp-combo-list" role="listbox"></ul>' +
                '<div class="dp-combo-none" hidden>Không tìm thấy khách hàng phù hợp</div>' +
                '<div class="dp-combo-foot"><span>↑ ↓ di chuyển</span><span>Enter chọn</span><span>Esc đóng</span></div>' +
            '</div>';

        select.insertAdjacentElement('afterend', wrap);
        select.classList.add('dp-combo-native');
        select.setAttribute('tabindex', '-1');
        select.setAttribute('aria-hidden', 'true');
        select.dataset.dpComboReady = '1';

        const trigger = wrap.querySelector('.dp-combo-trigger');
        const titleEl = wrap.querySelector('.dp-combo-title');
        const subEl = wrap.querySelector('.dp-combo-sub');
        const avatarEl = wrap.querySelector('.dp-combo-avatar');
        const pop = wrap.querySelector('.dp-combo-pop');
        const input = wrap.querySelector('.dp-combo-input');
        const list = wrap.querySelector('.dp-combo-list');
        const noneEl = wrap.querySelector('.dp-combo-none');
        const surface = wrap.closest('.np-card');

        const seq = comboSeq++;
        const items = options.map(function (opt, index) {
            const li = document.createElement('li');
            li.className = 'dp-combo-option' + (opt.isNew ? ' dp-combo-option--new' : '');
            li.id = 'dpComboOpt' + seq + '_' + index;
            li.setAttribute('role', 'option');
            li.setAttribute('aria-selected', 'false');
            li.dataset.value = opt.value;
            li.dataset.index = String(opt.index);
            li.dataset.search = normalizeText(opt.isNew
                ? 'khach moi nhap nhanh thong tin ben duoi'
                : opt.name + ' ' + opt.phone);

            const avatar = document.createElement('span');
            avatar.className = 'dp-combo-avatar' + (opt.isNew ? ' dp-combo-avatar--new' : '');
            avatar.setAttribute('aria-hidden', 'true');
            if (opt.isNew) {
                avatar.innerHTML = '<svg viewBox="0 0 24 24"><path d="M12 5v14" /><path d="M5 12h14" /></svg>';
            } else {
                avatar.textContent = (opt.name.charAt(0) || 'K').toUpperCase();
            }

            const body = document.createElement('span');
            body.className = 'dp-combo-option-body';

            const nameEl = document.createElement('span');
            nameEl.className = 'dp-combo-option-name';
            nameEl.textContent = opt.isNew ? 'Khách mới' : opt.name;

            const subEl2 = document.createElement('span');
            subEl2.className = 'dp-combo-option-sub';
            subEl2.textContent = opt.isNew
                ? 'Nhập nhanh thông tin khách bên dưới'
                : (opt.phone || 'Khách hàng có sẵn');

            body.appendChild(nameEl);
            body.appendChild(subEl2);

            const check = document.createElement('span');
            check.className = 'dp-combo-check';
            check.setAttribute('aria-hidden', 'true');
            check.innerHTML = '<svg viewBox="0 0 24 24"><path d="m5 12 4 4 10-10" /></svg>';

            li.appendChild(avatar);
            li.appendChild(body);
            if (!opt.isNew) li.appendChild(check);
            list.appendChild(li);
            return li;
        });

        let filtered = items.slice();
        let activeIndex = -1;

        function syncBlocked() {
            items.forEach(function (li) {
                const nativeOpt = select.options[Number(li.dataset.index)];
                const blocked = !nativeOpt || nativeOpt.disabled || nativeOpt.hidden;
                li.dataset.blocked = blocked ? '1' : '0';
                li.classList.toggle('is-blocked', blocked);
                li.setAttribute('aria-disabled', blocked ? 'true' : 'false');
            });
        }

        function syncFromSelect() {
            const value = select.value;
            const selected = options.find(function (opt) { return opt.value === value; });
            const isPlaceholder = !value || !selected;

            wrap.classList.toggle('is-placeholder', isPlaceholder);
            titleEl.textContent = isPlaceholder ? placeholder : selected.name;
            subEl.textContent = isPlaceholder
                ? 'Gõ để tìm nhanh'
                : (selected.phone || 'Khách hàng có sẵn');

            if (isPlaceholder) {
                avatarEl.className = 'dp-combo-avatar dp-combo-avatar--empty';
                avatarEl.innerHTML = '<svg viewBox="0 0 24 24"><circle cx="12" cy="8" r="3.4" /><path d="M5 20c.7-3.5 3.4-5.4 7-5.4s6.3 1.9 7 5.4" /></svg>';
            } else {
                avatarEl.className = 'dp-combo-avatar';
                avatarEl.textContent = (selected.name.charAt(0) || 'K').toUpperCase();
            }

            syncBlocked();

            items.forEach(function (li) {
                const on = li.dataset.value === value;
                li.classList.toggle('is-selected', on);
                li.setAttribute('aria-selected', on ? 'true' : 'false');
            });
        }

        function setActive(index) {
            if (!filtered.length) {
                activeIndex = -1;
                input.removeAttribute('aria-activedescendant');
                return;
            }
            activeIndex = (index + filtered.length) % filtered.length;
            items.forEach(function (li) { li.classList.remove('is-active'); });
            const li = filtered[activeIndex];
            li.classList.add('is-active');
            input.setAttribute('aria-activedescendant', li.id);
            li.scrollIntoView({ block: 'nearest' });
        }

        function applyFilter() {
            const q = normalizeText(input.value);
            filtered = items.filter(function (li) {
                if (li.dataset.blocked === '1') return false;
                return !q || li.dataset.search.indexOf(q) !== -1;
            });
            items.forEach(function (li) {
                li.hidden = filtered.indexOf(li) === -1;
            });
            noneEl.hidden = filtered.length > 0;
            activeIndex = -1;
            if (filtered.length) setActive(0);
        }

        function setSurfaceOpen(on) {
            if (!surface) return;
            if (on) {
                surface.classList.add('is-combo-open');
                return;
            }
            if (!surface.querySelector('.dp-combo.is-open')) {
                surface.classList.remove('is-combo-open');
            }
        }

        function positionPop() {
            if (pop.hidden) return;
            const rect = trigger.getBoundingClientRect();
            const spaceBelow = window.innerHeight - rect.bottom;
            const spaceAbove = rect.top;
            const height = pop.offsetHeight;
            const openUp = spaceBelow < height + 12 && spaceAbove > spaceBelow;
            wrap.classList.toggle('dp-combo--up', openUp);
        }

        function openPop() {
            if (!pop.hidden) return;
            pop.hidden = false;
            wrap.classList.add('is-open');
            trigger.setAttribute('aria-expanded', 'true');
            setSurfaceOpen(true);
            input.value = '';
            applyFilter();
            positionPop();
            requestAnimationFrame(function () {
                input.focus({ preventScroll: true });
            });
        }

        function closePop() {
            if (pop.hidden) return;
            pop.hidden = true;
            wrap.classList.remove('is-open', 'dp-combo--up');
            trigger.setAttribute('aria-expanded', 'false');
            input.removeAttribute('aria-activedescendant');
            setSurfaceOpen(false);
        }

        function choose(value) {
            const li = items.find(function (item) {
                return item.dataset.value === value && item.dataset.blocked !== '1';
            });
            if (!li) return;
            select.value = value;
            select.dispatchEvent(new Event('change', { bubbles: true }));
            closePop();
            trigger.focus({ preventScroll: true });
        }

        trigger.addEventListener('click', function () {
            if (pop.hidden) openPop();
            else closePop();
        });

        trigger.addEventListener('keydown', function (e) {
            if (e.key === 'ArrowDown' || e.key === 'Enter' || e.key === ' ') {
                e.preventDefault();
                openPop();
            } else if (e.key === 'Escape') {
                e.preventDefault();
                e.stopPropagation();
                closePop();
            }
        });

        input.addEventListener('input', applyFilter);

        input.addEventListener('keydown', function (e) {
            if (e.key === 'ArrowDown') {
                e.preventDefault();
                setActive(activeIndex + 1);
            } else if (e.key === 'ArrowUp') {
                e.preventDefault();
                setActive(activeIndex - 1);
            } else if (e.key === 'Enter') {
                e.preventDefault();
                if (filtered[activeIndex]) choose(filtered[activeIndex].dataset.value);
            } else if (e.key === 'Escape') {
                e.preventDefault();
                e.stopPropagation();
                closePop();
                trigger.focus({ preventScroll: true });
            } else if (e.key === 'Tab') {
                closePop();
            }
        });

        list.addEventListener('click', function (e) {
            const li = e.target.closest('.dp-combo-option');
            if (!li) return;
            choose(li.dataset.value);
        });

        document.addEventListener('click', function (e) {
            if (!wrap.contains(e.target)) closePop();
        });

        select.addEventListener('change', syncFromSelect);

        window.addEventListener('scroll', function () {
            if (!pop.hidden) positionPop();
        }, true);

        window.addEventListener('resize', function () {
            if (!pop.hidden) positionPop();
        });

        const optionObserver = new MutationObserver(function () {
            syncBlocked();
            if (!pop.hidden) applyFilter();
        });
        optionObserver.observe(select, {
            subtree: true,
            childList: true,
            attributes: true,
            attributeFilter: ['disabled', 'hidden']
        });

        const modal = select.closest('.modal');
        if (modal) modal.addEventListener('hidden.bs.modal', closePop);

        syncFromSelect();
    }

    function initAll(root) {
        if (!root || root.nodeType !== 1) return;
        if (root.matches && root.matches('[data-dp-combo]')) initSearchableSelect(root);
        if (root.querySelectorAll) {
            root.querySelectorAll('[data-dp-combo]').forEach(initSearchableSelect);
        }
    }

    document.querySelectorAll('[data-dp-combo]').forEach(initSearchableSelect);

    const domObserver = new MutationObserver(function (records) {
        records.forEach(function (record) {
            record.addedNodes.forEach(function (node) {
                initAll(node);
            });
        });
    });

    domObserver.observe(document.body, { childList: true, subtree: true });
})();
