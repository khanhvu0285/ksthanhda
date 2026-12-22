// @ts-nocheck
(function () {
    const PAGE_SIZE_OPTIONS = [10, 15, 20, 50, 100];

    const panelControllers = new WeakMap();

    function initTablePagination(panel) {
        if (panelControllers.has(panel)) {
            panelControllers.get(panel).refresh(false);
            return;
        }

        const table = panel.querySelector('table');
        if (!table || !table.tBodies || table.tBodies.length === 0) return;

        const tbody = table.tBodies[0];

        function collectRows() {
            return Array.from(tbody.rows).filter(function (row) {
                return !(row.cells.length === 1 && row.cells[0].colSpan > 1);
            });
        }

        let allRows = collectRows();

        const unit = panel.dataset.pmsUnit || 'dòng';
        const storeKey = 'hotel.pms.pageSize.' + (panel.dataset.pmsPageKey || window.location.pathname);

        let pageSize = parseInt(panel.dataset.pmsPageSize || '15', 10);
        try {
            const saved = parseInt(window.localStorage.getItem(storeKey) || '', 10);
            if (PAGE_SIZE_OPTIONS.includes(saved)) pageSize = saved;
        } catch { /* ignore storage errors */ }

        let currentPage = 1;

        const footer = document.createElement('div');
        footer.className = 'pms-table-footer d-print-none';
        footer.innerHTML =
            '<div class="pms-pager-left">' +
                '<span class="pms-pager-info"></span>' +
                '<span class="pms-pager-sep">•</span>' +
                '<label class="pms-pager-size-label">Số dòng mỗi trang:' +
                    '<select class="form-select form-select-sm pms-page-size-select" aria-label="Số dòng mỗi trang">' +
                        PAGE_SIZE_OPTIONS.map(function (n) {
                            return '<option value="' + n + '"' + (n === pageSize ? ' selected' : '') + '>' + n + ' dòng</option>';
                        }).join('') +
                    '</select>' +
                '</label>' +
            '</div>' +
            '<div class="pms-pager-nav" role="group" aria-label="Phân trang bảng">' +
                '<button type="button" class="pms-pager-btn" data-act="first" title="Trang đầu">«</button>' +
                '<button type="button" class="pms-pager-btn" data-act="prev" title="Trang trước">‹</button>' +
                '<span class="pms-pager-page"></span>' +
                '<button type="button" class="pms-pager-btn" data-act="next" title="Trang sau">›</button>' +
                '<button type="button" class="pms-pager-btn" data-act="last" title="Trang cuối">»</button>' +
            '</div>';

        panel.appendChild(footer);

        const infoEl = footer.querySelector('.pms-pager-info');
        const pageEl = footer.querySelector('.pms-pager-page');
        const sizeSelect = footer.querySelector('.pms-page-size-select');
        const firstBtn = footer.querySelector('[data-act="first"]');
        const prevBtn = footer.querySelector('[data-act="prev"]');
        const nextBtn = footer.querySelector('[data-act="next"]');
        const lastBtn = footer.querySelector('[data-act="last"]');
        const tableWrap = panel.querySelector('.pms-table-wrap, .vs-scroll, .ops-scroll, .kh-table-wrap, .lp-table-wrap, .dv-table-wrap');

        function render() {
            const total = allRows.length;
            const totalPages = Math.max(1, Math.ceil(total / pageSize));
            if (currentPage > totalPages) currentPage = totalPages;
            if (currentPage < 1) currentPage = 1;

            const startIdx = (currentPage - 1) * pageSize;
            const endIdx = Math.min(startIdx + pageSize, total);

            allRows.forEach(function (row, idx) {
                const visible = idx >= startIdx && idx < endIdx;
                row.classList.toggle('pms-page-hidden', !visible);
            });

            if (total === 0) {
                infoEl.innerHTML = 'Hiển thị <strong>0 / 0</strong> ' + unit;
            } else {
                infoEl.innerHTML = 'Hiển thị <strong>' + (startIdx + 1) + '–' + endIdx + ' / ' + total + '</strong> ' + unit;
            }

            pageEl.textContent = 'Trang ' + currentPage + ' / ' + totalPages;
            firstBtn.disabled = currentPage <= 1 || total === 0;
            prevBtn.disabled = currentPage <= 1 || total === 0;
            nextBtn.disabled = currentPage >= totalPages || total === 0;
            lastBtn.disabled = currentPage >= totalPages || total === 0;
        }

        function goTo(p) {
            currentPage = p;
            render();
            if (tableWrap) tableWrap.scrollTop = 0;
        }

        function refresh(resetPage) {
            allRows = collectRows();
            if (resetPage) currentPage = 1;
            render();
        }

        firstBtn.addEventListener('click', function () { goTo(1); });
        prevBtn.addEventListener('click', function () { goTo(currentPage - 1); });
        nextBtn.addEventListener('click', function () { goTo(currentPage + 1); });
        lastBtn.addEventListener('click', function () { goTo(Math.ceil(allRows.length / pageSize)); });

        sizeSelect.addEventListener('change', function () {
            pageSize = parseInt(sizeSelect.value, 10) || 15;
            try { window.localStorage.setItem(storeKey, String(pageSize)); } catch { /* ignore */ }
            goTo(1);
        });

        panelControllers.set(panel, { refresh: refresh, goTo: goTo });
        render();
    }

    function initCollapseToggles() {
        document.querySelectorAll('[data-pms-toggle-target]').forEach(function (btn) {
            const targetSel = btn.getAttribute('data-pms-toggle-target');
            const target = targetSel ? document.querySelector(targetSel) : null;
            if (!target) return;

            const showText = btn.getAttribute('data-label-show') || 'Hiện';
            const hideText = btn.getAttribute('data-label-hide') || 'Ẩn';
            const textEl = btn.querySelector('[data-pms-toggle-text]') || btn;
            const storeKey = btn.getAttribute('data-pms-save-key');

            function syncLabel(isOpen) {
                textEl.textContent = isOpen ? hideText : showText;
                btn.classList.toggle('is-open', isOpen);
                btn.setAttribute('aria-expanded', isOpen ? 'true' : 'false');
            }

            if (storeKey && window.bootstrap && window.bootstrap.Collapse) {
                try {
                    const saved = window.sessionStorage.getItem(storeKey);
                    if (saved === '1' && !target.classList.contains('show')) {
                        target.classList.add('show');
                    } else if (saved === '0' && target.classList.contains('show')) {
                        target.classList.remove('show');
                    }
                } catch { /* ignore */ }
            }

            syncLabel(target.classList.contains('show'));

            target.addEventListener('shown.bs.collapse', function () {
                syncLabel(true);
                if (storeKey) { try { window.sessionStorage.setItem(storeKey, '1'); } catch { /* ignore */ } }
            });
            target.addEventListener('hidden.bs.collapse', function () {
                syncLabel(false);
                if (storeKey) { try { window.sessionStorage.setItem(storeKey, '0'); } catch { /* ignore */ } }
            });
        });
    }

    window.PmsTable = {
        refresh: function (panelOrSelector, resetPage) {
            const panel = typeof panelOrSelector === 'string'
                ? document.querySelector(panelOrSelector)
                : panelOrSelector;
            if (!panel) return;
            const ctrl = panelControllers.get(panel);
            if (ctrl) {
                ctrl.refresh(!!resetPage);
            } else {
                initTablePagination(panel);
            }
        }
    };

    document.addEventListener('DOMContentLoaded', function () {
        document.querySelectorAll('[data-pms-paginate="true"]').forEach(initTablePagination);
        initCollapseToggles();
    });

    document.addEventListener('hotel:content-synced', function () {
        initCollapseToggles();
    });
})();
