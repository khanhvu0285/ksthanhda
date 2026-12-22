// @ts-nocheck
(function () {
    function showError(box, message) {
        if (!box) return;
        box.textContent = message || 'Có lỗi xảy ra.';
        box.classList.remove('d-none');
    }

    function hideError(box) {
        if (!box) return;
        box.textContent = '';
        box.classList.add('d-none');
    }

    function setValue(id, value) {
        const el = document.getElementById(id);
        if (el) el.value = value ?? '';
    }

    function setText(id, value) {
        const el = document.getElementById(id);
        if (el) el.textContent = value ?? '';
    }

    function ensureErrorBox(form, id) {
        let box = document.getElementById(id);
        if (!box && form) {
            box = document.createElement('div');
            box.id = id;
            box.className = 'alert alert-danger d-none py-2 small mb-2';
            form.prepend(box);
        }
        return box;
    }

    function init() {
        const filterForm = document.getElementById('menuFilterForm');
        if (filterForm) {
            filterForm.querySelectorAll('select').forEach(function (selectEl) {
                selectEl.addEventListener('change', function () {
                    filterForm.requestSubmit();
                });
            });
        }

        function bindIconPresetSelect(selectId, svgInputId) {
            const selectEl = document.getElementById(selectId);
            const svgEl = document.getElementById(svgInputId);
            if (!selectEl || !svgEl) return;

            selectEl.addEventListener('change', function () {
                const option = selectEl.options[selectEl.selectedIndex];
                const path = option ? (option.dataset.svg || '') : '';
                if (path) {
                    svgEl.value = path;
                }
            });
        }

        bindIconPresetSelect('createMenuIcon', 'createMenuSvgPath');
        bindIconPresetSelect('editMenuIcon', 'editMenuSvgPath');

        const createForm = document.getElementById('createMenuForm');
        if (createForm) {
            const createError = ensureErrorBox(createForm, 'createMenuError');
            createForm.addEventListener('submit', async function (e) {
                e.preventDefault();
                hideError(createError);
                if (window.jQuery && typeof window.jQuery(createForm).valid === 'function' && !window.jQuery(createForm).valid()) {
                    return;
                }
                const submitBtn = createForm.querySelector('button[type="submit"]');
                if (submitBtn) submitBtn.disabled = true;
                try {
                    const payload = await window.HotelApi.post(
                        createForm.getAttribute('action') || '/api/menusetting/create',
                        window.HotelApi.buildFormData(createForm, 'CreateForm')
                    );
                    if (!payload || !payload.success) {
                        showError(createError, (payload && payload.message) ? payload.message : 'Không thể thêm mới menu.');
                        return;
                    }
                    if (window.HotelToast) window.HotelToast.show(payload.message || 'Thêm mới menu thành công.', 'success');
                    await window.HotelApi.syncContent();
                } finally {
                    if (submitBtn) submitBtn.disabled = false;
                }
            });
        }

        const bs = window.bootstrap;
        if (!bs || !bs.Modal) return;

        const editModalEl = document.getElementById('editMenuModal');
        const editForm = document.getElementById('editMenuForm');
        const editError = document.getElementById('editMenuError');
        const editSubmitBtn = document.getElementById('editMenuSubmitBtn');

        const basicEditModalEl = document.getElementById('editBasicMenuModal');
        const basicEditForm = document.getElementById('editBasicMenuForm');
        const basicEditError = document.getElementById('editBasicMenuError');
        const basicEditSubmitBtn = document.getElementById('editBasicMenuSubmitBtn');
        const basicIconSelect = document.getElementById('basicMenuIcon');
        const basicIconPreview = document.getElementById('basicMenuIconPreview');

        const rolesModalEl = document.getElementById('patchRolesModal');
        const rolesForm = document.getElementById('patchRolesForm');
        const rolesError = document.getElementById('patchRolesError');
        const rolesSubmitBtn = document.getElementById('patchRolesSubmitBtn');

        const deleteModalEl = document.getElementById('deleteMenuModal');
        const deleteForm = document.getElementById('deleteMenuForm');
        const deleteError = document.getElementById('deleteMenuError');
        const deleteSubmitBtn = document.getElementById('deleteMenuSubmitBtn');

        const editModal = editModalEl ? bs.Modal.getOrCreateInstance(editModalEl) : null;
        const basicEditModal = basicEditModalEl ? bs.Modal.getOrCreateInstance(basicEditModalEl) : null;
        const rolesModal = rolesModalEl ? bs.Modal.getOrCreateInstance(rolesModalEl) : null;
        const deleteModal = deleteModalEl ? bs.Modal.getOrCreateInstance(deleteModalEl) : null;

        function applyRoleCheckboxes(containerSelector, rolesCsv, lockedRole) {
            const selected = (rolesCsv || '')
                .split(/[,;|]/)
                .map(function (r) { return r.trim().toLowerCase(); })
                .filter(Boolean);

            const normalizedLock = (lockedRole || '').trim().toLowerCase();

            document.querySelectorAll(containerSelector + ' input[type="checkbox"]').forEach(function (cb) {
                const val = (cb.value || '').trim().toLowerCase();
                const isLocked = !!normalizedLock && val === normalizedLock;
                cb.checked = selected.includes(val) || isLocked;
                cb.disabled = isLocked;
            });
        }

        function syncDisabledAdminBeforeSubmit(form) {
            form.querySelectorAll('input[type="checkbox"]:disabled').forEach(function (cb) {
                if (cb.checked) {
                    const hidden = document.createElement('input');
                    hidden.type = 'hidden';
                    hidden.name = cb.name;
                    hidden.value = cb.value;
                    hidden.dataset.tempRole = '1';
                    form.appendChild(hidden);
                }
            });
        }

        function clearTempRoleHiddens(form) {
            form.querySelectorAll('input[data-temp-role="1"]').forEach(function (el) {
                el.remove();
            });
        }

        function syncParentSelfOption(selectEl, parentId, selfServiceType) {
            if (!selectEl) return;
            const ownServiceType = parentId ? '' : (selfServiceType || '');
            Array.from(selectEl.options).forEach(function (opt) {
                const isSelfGroup = !!ownServiceType && opt.value === ownServiceType;
                opt.hidden = isSelfGroup;
                opt.disabled = isSelfGroup;
            });
        }

        function resolveIconKey(selectEl, iconKey, svgPath) {
            if (!selectEl) return '';
            if (iconKey) {
                const match = Array.from(selectEl.options).find(function (opt) {
                    return opt.value.toLowerCase() === iconKey.toLowerCase();
                });
                if (match) return match.value;
            }
            if (svgPath) {
                const matchBySvg = Array.from(selectEl.options).find(function (opt) {
                    return (opt.dataset.svg || '').trim() === svgPath.trim();
                });
                if (matchBySvg) return matchBySvg.value;
            }
            return '';
        }

        function updateBasicIconPreview(fallbackSvg) {
            if (!basicIconPreview || !basicIconSelect) return;
            const opt = basicIconSelect.options[basicIconSelect.selectedIndex];
            const svgPath = (opt && opt.dataset.svg) || fallbackSvg || 'M4 6h16M4 12h16M4 18h10';
            const pathEl = basicIconPreview.querySelector('path');
            if (pathEl) pathEl.setAttribute('d', svgPath);
        }

        if (basicIconSelect) {
            basicIconSelect.addEventListener('change', function () {
                updateBasicIconPreview('');
            });
        }

        document.querySelectorAll('.js-open-basic-edit-menu').forEach(function (btn) {
            btn.addEventListener('click', function () {
                hideError(basicEditError);
                setValue('basicMenuId', btn.dataset.id);
                setValue('basicMenuItemName', btn.dataset.name);
                setValue('basicMenuSequence', btn.dataset.seq || '0');
                setValue('basicMenuParent', btn.dataset.parent || '');
                syncParentSelfOption(document.getElementById('basicMenuParent'), btn.dataset.parent, btn.dataset.servicetype);
                const resolvedKey = resolveIconKey(basicIconSelect, btn.dataset.icon || '', btn.dataset.svg || '');
                setValue('basicMenuIcon', resolvedKey);
                updateBasicIconPreview(btn.dataset.svg || '');
                if (basicEditModal) basicEditModal.show();
            });
        });

        document.querySelectorAll('.js-open-edit-menu').forEach(function (btn) {
            btn.addEventListener('click', function () {
                hideError(editError);
                const lockedRole = btn.dataset.lockedRole || '';
                setValue('editMenuId', btn.dataset.id);
                setValue('editMenuItemName', btn.dataset.name);
                setValue('editMenuDescription', btn.dataset.desc);
                setValue('editMenuUrl', btn.dataset.url);
                setValue('editMenuController', btn.dataset.controller);
                setValue('editMenuAction', btn.dataset.action);
                setValue('editMenuSequence', btn.dataset.seq || '0');
                setValue('editMenuParent', btn.dataset.parent || '');
                setValue('editMenuServiceType', btn.dataset.servicetype || '');
                syncParentSelfOption(document.getElementById('editMenuParent'), btn.dataset.parent, btn.dataset.servicetype);
                setValue('editMenuIcon', resolveIconKey(document.getElementById('editMenuIcon'), btn.dataset.icon || '', btn.dataset.svg || ''));
                setValue('editMenuSvgPath', btn.dataset.svg || '');
                applyRoleCheckboxes('#editMenuRolesBox', btn.dataset.roles || '', lockedRole);
                if (editModal) editModal.show();
            });
        });

        document.querySelectorAll('.js-open-roles-modal').forEach(function (btn) {
            btn.addEventListener('click', function () {
                hideError(rolesError);
                const lockedRole = btn.dataset.lockedRole || '';
                setValue('patchRolesMenuId', btn.dataset.id);
                setText('patchRolesMenuName', btn.dataset.name);
                applyRoleCheckboxes('#patchRolesBox', btn.dataset.roles || '', lockedRole);
                if (rolesModal) rolesModal.show();
            });
        });

        document.querySelectorAll('.js-open-delete-menu').forEach(function (btn) {
            btn.addEventListener('click', function () {
                hideError(deleteError);
                setValue('deleteMenuId', btn.dataset.id);
                setText('deleteMenuName', btn.dataset.name);
                if (deleteModal) deleteModal.show();
            });
        });

        async function submitModalForm(form, modal, errorBox, submitBtn) {
            if (!form) return;
            hideError(errorBox);
            if (submitBtn) submitBtn.disabled = true;
            clearTempRoleHiddens(form);
            syncDisabledAdminBeforeSubmit(form);

            try {
                const payload = await window.HotelApi.post(form.getAttribute('action') || form.action, new FormData(form));
                if (!payload || !payload.success) {
                    showError(errorBox, (payload && payload.message) ? payload.message : 'Không thể lưu thay đổi.');
                    return;
                }
                if (modal) modal.hide();
                if (window.HotelToast) window.HotelToast.show(payload.message || 'Thao tác thành công.', 'success');
                await window.HotelApi.syncContent();
            } finally {
                clearTempRoleHiddens(form);
                if (submitBtn) submitBtn.disabled = false;
            }
        }

        if (editForm) editForm.addEventListener('submit', function (e) { e.preventDefault(); submitModalForm(editForm, editModal, editError, editSubmitBtn); });
        if (basicEditForm) basicEditForm.addEventListener('submit', function (e) { e.preventDefault(); submitModalForm(basicEditForm, basicEditModal, basicEditError, basicEditSubmitBtn); });
        if (rolesForm) rolesForm.addEventListener('submit', function (e) { e.preventDefault(); submitModalForm(rolesForm, rolesModal, rolesError, rolesSubmitBtn); });
        if (deleteForm) deleteForm.addEventListener('submit', function (e) { e.preventDefault(); submitModalForm(deleteForm, deleteModal, deleteError, deleteSubmitBtn); });
    }

    init();
    document.addEventListener('hotel:content-synced', init);
})();
