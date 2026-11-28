// @ts-nocheck
(function () {
    const filterBar = document.getElementById('guideFilterBar');
    if (!filterBar) return;

    const searchInput = document.getElementById('guideSearchInput');
    const clearSearchBtn = document.getElementById('guideClearSearchBtn');
    const resetFilterBtn = document.getElementById('guideResetFilterBtn');
    const resultSummary = document.getElementById('guideSearchResultSummary');
    const emptyState = document.getElementById('guideEmptyState');
    const roleButtons = Array.from(document.querySelectorAll('[data-role-filter]'));
    const sections = Array.from(document.querySelectorAll('.guide-filter-block'));
    const tocLinks = Array.from(document.querySelectorAll('#guideTocNav .guide-toc-link'));
    const expandAllBtn = document.getElementById('btnExpandAllGuide');
    const printBtn = document.getElementById('btnPrintGuide');
    const startTourBtn = document.getElementById('btnStartPageTour');

    let currentRole = filterBar.dataset.defaultRole || 'all';
    let allExpanded = false;

    function normalizeVi(str) {
        if (!str) return '';
        return str
            .toLowerCase()
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '')
            .replace(/đ/g, 'd')
            .trim();
    }

    function matchesRole(el, role) {
        if (role === 'all') return true;
        const rolesAttr = (el.dataset.roles || 'all').split(/\s+/);
        return rolesAttr.includes('all') || rolesAttr.includes(role);
    }

    function applyFilters() {
        const rawQuery = searchInput ? searchInput.value.trim() : '';
        const query = normalizeVi(rawQuery);

        if (clearSearchBtn) {
            clearSearchBtn.classList.toggle('d-none', rawQuery.length === 0);
        }

        let visibleSections = 0;
        let matchedItems = 0;

        sections.forEach(function (sec) {
            const sectionRoleMatch = matchesRole(sec, currentRole);
            if (!sectionRoleMatch) {
                sec.classList.add('d-none');
                return;
            }

            const items = Array.from(sec.querySelectorAll('.guide-searchable-item'));
            let visibleInSec = 0;

            items.forEach(function (item) {
                const itemRoleOk = matchesRole(item, currentRole);
                const textNorm = normalizeVi(item.textContent);
                const queryOk = !query || textNorm.includes(query);

                if (itemRoleOk && queryOk) {
                    item.classList.remove('d-none');
                    visibleInSec++;
                    matchedItems++;

                    // Auto-open matching accordion items when searching
                    if (query && item.classList.contains('accordion-item')) {
                        const collapseEl = item.querySelector('.accordion-collapse');
                        const btnEl = item.querySelector('.accordion-button');
                        if (collapseEl && !collapseEl.classList.contains('show')) {
                            collapseEl.classList.add('show');
                            if (btnEl) btnEl.classList.remove('collapsed');
                        }
                    }
                } else {
                    item.classList.add('d-none');
                }
            });

            if (visibleInSec > 0) {
                sec.classList.remove('d-none');
                visibleSections++;
            } else {
                sec.classList.add('d-none');
            }
        });

        // Sync TOC visibility with visible sections
        tocLinks.forEach(function (link) {
            const href = link.getAttribute('href');
            if (!href || !href.startsWith('#')) return;
            const targetSec = document.querySelector(href);
            if (targetSec) {
                link.classList.toggle('d-none', targetSec.classList.contains('d-none'));
            }
        });

        if (emptyState) {
            emptyState.classList.toggle('d-none', visibleSections > 0);
        }

        if (resultSummary) {
            if (query) {
                resultSummary.textContent = 'Tìm thấy ' + matchedItems + ' mục hướng dẫn khớp từ khóa "' + rawQuery + '".';
                resultSummary.classList.remove('d-none');
            } else {
                resultSummary.classList.add('d-none');
            }
        }
    }

    roleButtons.forEach(function (btn) {
        btn.addEventListener('click', function () {
            currentRole = btn.dataset.roleFilter || 'all';
            roleButtons.forEach(function (b) {
                b.classList.toggle('active', b === btn);
            });
            applyFilters();
        });
    });

    if (searchInput) {
        searchInput.addEventListener('input', applyFilters);
    }

    if (clearSearchBtn) {
        clearSearchBtn.addEventListener('click', function () {
            if (searchInput) searchInput.value = '';
            applyFilters();
            if (searchInput) searchInput.focus();
        });
    }

    if (resetFilterBtn) {
        resetFilterBtn.addEventListener('click', function () {
            if (searchInput) searchInput.value = '';
            currentRole = 'all';
            roleButtons.forEach(function (b) {
                b.classList.toggle('active', b.dataset.roleFilter === 'all');
            });
            applyFilters();
        });
    }

    if (expandAllBtn) {
        expandAllBtn.addEventListener('click', function () {
            allExpanded = !allExpanded;
            document.querySelectorAll('#guideContentContainer .accordion-collapse').forEach(function (col) {
                col.classList.toggle('show', allExpanded);
            });
            document.querySelectorAll('#guideContentContainer .accordion-button').forEach(function (btn) {
                btn.classList.toggle('collapsed', !allExpanded);
            });
            expandAllBtn.textContent = allExpanded ? 'Thu gọn các mục' : 'Mở rộng tất cả';
        });
    }

    if (printBtn) {
        printBtn.addEventListener('click', function () {
            window.print();
        });
    }

    if (startTourBtn) {
        startTourBtn.addEventListener('click', function () {
            if (window.HotelGuideTour) {
                window.HotelGuideTour.startForCurrentPage();
            }
        });
    }

    tocLinks.forEach(function (link) {
        link.addEventListener('click', function () {
            tocLinks.forEach(function (l) {
                l.classList.toggle('active', l === link);
            });
        });
    });

    // Apply initial role filter and optional section jump
    applyFilters();

    const initialSection = filterBar.dataset.initialSection;
    if (initialSection) {
        const secEl = document.getElementById(initialSection);
        if (secEl && !secEl.classList.contains('d-none')) {
            secEl.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
    }
})();
