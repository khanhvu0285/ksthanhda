// @ts-nocheck
(function () {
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

    const bs = window.bootstrap;
    if (!bs || !bs.Modal) {
        return;
    }

    const editModalEl = document.getElementById('editMenuModal');
    const editForm = document.getElementById('editMenuForm');
    const editError = document.getElementById('editMenuError');
    const editSubmitBtn = document.getElementById('editMenuSubmitBtn');

    const rolesModalEl = document.getElementById('patchRolesModal');
    const rolesForm = document.getElementById('patchRolesForm');
    const rolesError = document.getElementById('patchRolesError');
    const rolesSubmitBtn = document.getElementById('patchRolesSubmitBtn');

    const deleteModalEl = document.getElementById('deleteMenuModal');
    const deleteForm = document.getElementById('deleteMenuForm');
    const deleteError = document.getElementById('deleteMenuError');
    const deleteSubmitBtn = document.getElementById('deleteMenuSubmitBtn');

    const editModal = editModalEl ? bs.Modal.getOrCreateInstance(editModalEl) : null;
    const rolesModal = rolesModalEl ? bs.Modal.getOrCreateInstance(rolesModalEl) : null;
    const deleteModal = deleteModalEl ? bs.Modal.getOrCreateInstance(deleteModalEl) : null;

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

    function applyRoleCheckboxes(containerSelector, rolesCsv, isProtectedAdmin) {
        const selected = (rolesCsv || '')
            .split(/[,;|]/)
            .map(function (r) { return r.trim().toLowerCase(); })
            .filter(Boolean);

        document.querySelectorAll(containerSelector + ' input[type="checkbox"]').forEach(function (cb) {
            const val = (cb.value || '').trim().toLowerCase();
            const isAdminRole = val === 'admin';
            cb.checked = selected.includes(val) || (isProtectedAdmin && isAdminRole);
            cb.disabled = isProtectedAdmin && isAdminRole;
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

    document.querySelectorAll('.js-open-edit-menu').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(editError);
            const protectedMenu = btn.dataset.protected === '1';

            setValue('editMenuId', btn.dataset.id);
            setValue('editMenuItemName', btn.dataset.name);
            setValue('editMenuDescription', btn.dataset.desc);
            setValue('editMenuUrl', btn.dataset.url);
            setValue('editMenuController', btn.dataset.controller);
            setValue('editMenuAction', btn.dataset.action);
            setValue('editMenuSequence', btn.dataset.seq || '0');
            setValue('editMenuParent', btn.dataset.parent || '');
            setValue('editMenuServiceType', btn.dataset.servicetype || '');
            const editParentEl = document.getElementById('editMenuParent');
            if (editParentEl) {
                const selfServiceType = btn.dataset.parent ? '' : (btn.dataset.servicetype || '');
                Array.from(editParentEl.options).forEach(function (opt) {
                    const isSelfGroup = !!selfServiceType && opt.value === selfServiceType;
                    opt.hidden = isSelfGroup;
                    opt.disabled = isSelfGroup;
                });
            }
            setValue('editMenuIcon', btn.dataset.icon || '');
            setValue('editMenuSvgPath', btn.dataset.svg || '');

            applyRoleCheckboxes('#editMenuRolesBox', btn.dataset.roles || '', protectedMenu);
            if (editModal) editModal.show();
        });
    });

    document.querySelectorAll('.js-open-roles-modal').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(rolesError);
            const protectedMenu = btn.dataset.protected === '1';

            setValue('patchRolesMenuId', btn.dataset.id);
            setText('patchRolesMenuName', btn.dataset.name);
            applyRoleCheckboxes('#patchRolesBox', btn.dataset.roles || '', protectedMenu);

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

    async function submitModalForm(form, errorBox, submitBtn) {
        if (!form) return;
        hideError(errorBox);
        if (submitBtn) submitBtn.disabled = true;
        clearTempRoleHiddens(form);
        syncDisabledAdminBeforeSubmit(form);

        try {
            const response = await fetch(form.action, {
                method: 'POST',
                body: new FormData(form),
                headers: {
                    'X-Requested-With': 'XMLHttpRequest'
                }
            });

            let payload = null;
            try {
                payload = await response.json();
            } catch {
                payload = null;
            }

            if (!response.ok || !payload || !payload.success) {
                const msg = (payload && payload.message)
                    ? payload.message
                    : (response.status === 403 ? 'Bạn không có quyền thực hiện thao tác này.' : 'Không thể lưu thay đổi.');
                showError(errorBox, msg);
                return;
            }

            window.location.reload();
        } catch {
            showError(errorBox, 'Lỗi kết nối đến máy chủ.');
        } finally {
            clearTempRoleHiddens(form);
            if (submitBtn) submitBtn.disabled = false;
        }
    }

    if (editForm) {
        editForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitModalForm(editForm, editError, editSubmitBtn);
        });
    }

    if (rolesForm) {
        rolesForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitModalForm(rolesForm, rolesError, rolesSubmitBtn);
        });
    }

    if (deleteForm) {
        deleteForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitModalForm(deleteForm, deleteError, deleteSubmitBtn);
        });
    }
})();
