// @ts-nocheck
(function () {
    const VALID_MODES = ['same-tab', 'new-tab-per-click', 'new-tab-per-menu'];
    const DEFAULTS = {
        menuOpenMode: 'same-tab',
        showNewTabIcon: true,
        defaultSidebarCollapsed: false
    };

    function getUserKey() {
        const sidebar = document.getElementById('appSidebar');
        const raw = sidebar ? (sidebar.dataset.user || 'anon') : 'anon';
        return raw.trim().toLowerCase() || 'anon';
    }

    function getStorageKey() {
        return 'hotel.userSettings.v1:' + getUserKey();
    }

    function normalize(raw) {
        const src = raw && typeof raw === 'object' ? raw : {};
        const mode = VALID_MODES.indexOf(src.menuOpenMode) >= 0 ? src.menuOpenMode : DEFAULTS.menuOpenMode;
        return {
            menuOpenMode: mode,
            showNewTabIcon: src.showNewTabIcon !== false,
            defaultSidebarCollapsed: !!src.defaultSidebarCollapsed
        };
    }

    function readSettings() {
        try {
            const raw = window.localStorage.getItem(getStorageKey());
            if (!raw) return Object.assign({}, DEFAULTS);
            return normalize(JSON.parse(raw));
        } catch {
            return Object.assign({}, DEFAULTS);
        }
    }

    function writeSettings(settings) {
        const normalized = normalize(settings);
        try {
            window.localStorage.setItem(getStorageKey(), JSON.stringify(normalized));
        } catch { }
        return normalized;
    }

    function buildMenuTabName(link) {
        const rawId = (link.dataset && link.dataset.menuId) ? link.dataset.menuId : '';
        let suffix = rawId.replace(/[^a-zA-Z0-9_-]/g, '');
        if (!suffix) {
            try {
                const url = new URL(link.href, window.location.origin);
                suffix = url.pathname.replace(/[^a-zA-Z0-9_-]/g, '_') || 'item';
            } catch {
                suffix = 'item';
            }
        }
        return 'hotel_tab_' + suffix;
    }

    function applySidebarBehavior(settings) {
        const sidebar = document.getElementById('appSidebar');
        const nav = document.getElementById('appSidebarNav');
        if (!sidebar || !nav) return;

        const opensNewTab = settings.menuOpenMode !== 'same-tab';
        sidebar.classList.toggle('sb-open-new-tab', opensNewTab);
        sidebar.classList.toggle('sb-show-tab-ico', opensNewTab && settings.showNewTabIcon);

        const settingsBtn = document.getElementById('sbUserSettingsBtn');
        if (settingsBtn) {
            settingsBtn.classList.toggle('is-active', opensNewTab || settings.defaultSidebarCollapsed);
        }

        const modeBadge = document.getElementById('sbSettingsModeBadge');
        if (modeBadge) {
            modeBadge.textContent = settings.menuOpenMode === 'new-tab-per-click'
                ? 'Tab mới'
                : (settings.menuOpenMode === 'new-tab-per-menu' ? '1 tab/mục' : 'Cùng tab');
        }

        nav.querySelectorAll('.sb-group-link, .sb-child-link').forEach(function (link) {
            const hrefAttr = (link.getAttribute('href') || '').trim();
            if (!hrefAttr || hrefAttr === '#') {
                link.removeAttribute('target');
                link.removeAttribute('rel');
                return;
            }

            if (settings.menuOpenMode === 'new-tab-per-click') {
                link.setAttribute('target', '_blank');
                link.setAttribute('rel', 'noopener');
            } else if (settings.menuOpenMode === 'new-tab-per-menu') {
                link.setAttribute('target', buildMenuTabName(link));
                try {
                    const resolved = new URL(link.href, window.location.origin);
                    if (resolved.origin === window.location.origin) {
                        link.removeAttribute('rel');
                    } else {
                        link.setAttribute('rel', 'noopener');
                    }
                } catch {
                    link.removeAttribute('rel');
                }
            } else {
                link.removeAttribute('target');
                link.removeAttribute('rel');
            }
        });
    }

    function applyCollapsedPreference(settings) {
        if (window.innerWidth >= 992) {
            document.body.classList.toggle('sidebar-collapsed', !!settings.defaultSidebarCollapsed);
        }
    }

    function applyAll(settings, applyCollapse) {
        const normalized = normalize(settings);
        applySidebarBehavior(normalized);
        if (applyCollapse) {
            applyCollapsedPreference(normalized);
        }
        return normalized;
    }

    function initModal() {
        const modalEl = document.getElementById('userSettingsModal');
        if (!modalEl) return;

        const showIconEl = document.getElementById('usShowNewTabIcon');
        const collapsedEl = document.getElementById('usDefaultSidebarCollapsed');
        const saveBtn = document.getElementById('usSaveBtn');
        const resetBtn = document.getElementById('usResetDefaultsBtn');
        const modeInputs = modalEl.querySelectorAll('input[name="usMenuOpenMode"]');

        function getSelectedMode() {
            for (let i = 0; i < modeInputs.length; i++) {
                if (modeInputs[i].checked) return modeInputs[i].value;
            }
            return DEFAULTS.menuOpenMode;
        }

        function syncSwitchAvailability() {
            if (!showIconEl) return;
            const isSameTab = getSelectedMode() === 'same-tab';
            showIconEl.disabled = isSameTab;
        }

        function syncForm(settings) {
            const current = normalize(settings);
            modeInputs.forEach(function (input) {
                input.checked = input.value === current.menuOpenMode;
            });
            if (showIconEl) showIconEl.checked = current.showNewTabIcon;
            if (collapsedEl) collapsedEl.checked = current.defaultSidebarCollapsed;
            syncSwitchAvailability();
        }

        modeInputs.forEach(function (input) {
            input.addEventListener('change', syncSwitchAvailability);
        });

        modalEl.addEventListener('show.bs.modal', function () {
            syncForm(readSettings());
        });

        document.querySelectorAll('[data-open-user-settings="true"]').forEach(function (trigger) {
            trigger.addEventListener('click', function () {
                const bs = window.bootstrap;
                if (bs && bs.Modal) {
                    bs.Modal.getOrCreateInstance(modalEl).show();
                }
            });
        });

        if (saveBtn) {
            saveBtn.addEventListener('click', function () {
                const previous = readSettings();
                const next = writeSettings({
                    menuOpenMode: getSelectedMode(),
                    showNewTabIcon: showIconEl ? showIconEl.checked : DEFAULTS.showNewTabIcon,
                    defaultSidebarCollapsed: collapsedEl ? collapsedEl.checked : DEFAULTS.defaultSidebarCollapsed
                });

                const collapseChanged = previous.defaultSidebarCollapsed !== next.defaultSidebarCollapsed;
                applyAll(next, collapseChanged || next.defaultSidebarCollapsed);
                window.dispatchEvent(new CustomEvent('hotel:settings-changed', { detail: next }));

                const bs = window.bootstrap;
                if (bs && bs.Modal) {
                    bs.Modal.getOrCreateInstance(modalEl).hide();
                }

                if (window.HotelToast) {
                    window.HotelToast.show('Đã lưu cài đặt thao tác.', 'success');
                }
            });
        }

        if (resetBtn) {
            resetBtn.addEventListener('click', function () {
                const next = writeSettings(DEFAULTS);
                syncForm(next);
                applyAll(next, true);
                window.dispatchEvent(new CustomEvent('hotel:settings-changed', { detail: next }));

                if (window.HotelToast) {
                    window.HotelToast.show('Đã khôi phục cài đặt mặc định.', 'success');
                }
            });
        }
    }

    const initial = readSettings();
    applyAll(initial, initial.defaultSidebarCollapsed);
    initModal();

    window.addEventListener('storage', function (e) {
        if (e.key !== getStorageKey()) return;
        applyAll(readSettings(), false);
    });

    window.HotelUserSettings = {
        defaults: Object.assign({}, DEFAULTS),
        get: readSettings,
        save: function (partial) {
            const merged = Object.assign({}, readSettings(), partial || {});
            const saved = writeSettings(merged);
            applyAll(saved, true);
            window.dispatchEvent(new CustomEvent('hotel:settings-changed', { detail: saved }));
            return saved;
        },
        apply: function () {
            return applyAll(readSettings(), false);
        }
    };
})();
