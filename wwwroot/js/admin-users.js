// @ts-nocheck
(function () {
    const filterForm = document.getElementById('filterForm');
    if (filterForm) {
        filterForm.querySelectorAll('select').forEach(function (selectEl) {
            selectEl.addEventListener('change', function () {
                filterForm.requestSubmit();
            });
        });
    }

    const bs = window.bootstrap;
    if (!bs || !bs.Modal) {
        return;
    }

    const editModalEl = document.getElementById('editUserModal');
    const editForm = document.getElementById('editUserForm');
    const editError = document.getElementById('editUserError');
    const editSubmitBtn = document.getElementById('editUserSubmitBtn');

    const resetModalEl = document.getElementById('resetPasswordModal');
    const resetForm = document.getElementById('resetPasswordForm');
    const resetError = document.getElementById('resetPasswordError');
    const resetSubmitBtn = document.getElementById('resetPasswordSubmitBtn');

    const lockModalEl = document.getElementById('lockUserModal');
    const lockForm = document.getElementById('lockUserForm');
    const lockError = document.getElementById('lockUserError');
    const lockSubmitBtn = document.getElementById('lockUserSubmitBtn');

    const unlockModalEl = document.getElementById('unlockUserModal');
    const unlockForm = document.getElementById('unlockUserForm');
    const unlockError = document.getElementById('unlockUserError');
    const unlockSubmitBtn = document.getElementById('unlockUserSubmitBtn');

    const editModal = editModalEl ? bs.Modal.getOrCreateInstance(editModalEl) : null;
    const resetModal = resetModalEl ? bs.Modal.getOrCreateInstance(resetModalEl) : null;
    const lockModal = lockModalEl ? bs.Modal.getOrCreateInstance(lockModalEl) : null;
    const unlockModal = unlockModalEl ? bs.Modal.getOrCreateInstance(unlockModalEl) : null;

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
        if (el) el.value = value;
    }

    function setText(id, value) {
        const el = document.getElementById(id);
        if (el) el.textContent = value;
    }

    document.querySelectorAll('.js-open-edit-modal').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(editError);
            const userName = btn.dataset.username || '';
            const roleName = btn.dataset.role || '';
            const status = btn.dataset.status || '1';

            setValue('editUserNameHidden', userName);
            setValue('editUserNameDisplay', userName);
            setValue('editRoleName', roleName);
            setValue('editStatus', status);
            setValue('editHoTen', btn.dataset.hoten || '');
            setValue('editNgaySinh', btn.dataset.ngaysinh || '');
            setValue('editGioiTinh', btn.dataset.gioitinh || '');
            setValue('editSoDienThoai', btn.dataset.sdt || '');
            setValue('editSoGiayTo', btn.dataset.sogiayto || '');
            setValue('editEmail', btn.dataset.email || '');
            setValue('editDiaChi', btn.dataset.diachi || '');
            setValue('editGhiChu', btn.dataset.ghichu || '');
            if (editModal) editModal.show();
        });
    });

    document.querySelectorAll('.js-open-reset-modal').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(resetError);
            const userName = btn.dataset.username || '';

            setValue('resetUserNameHidden', userName);
            setText('resetUserNameLabel', userName);
            if (resetModal) resetModal.show();
        });
    });

    document.querySelectorAll('.js-lock-user').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(lockError);
            const userName = btn.dataset.username || '';

            setValue('lockUserId', userName);
            setText('lockUserNameLabel', userName);
            if (lockModal) lockModal.show();
        });
    });

    document.querySelectorAll('.js-unlock-user').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(unlockError);
            const userName = btn.dataset.username || '';

            setValue('unlockUserId', userName);
            setText('unlockUserNameLabel', userName);
            if (unlockModal) unlockModal.show();
        });
    });

    async function submitModalForm(form, errorBox, submitBtn) {
        if (!form) return;
        hideError(errorBox);
        if (submitBtn) submitBtn.disabled = true;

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
                const msg = (payload && payload.message) ? payload.message : (response.status === 403
                    ? 'Bạn không có quyền thực hiện thao tác này.'
                    : 'Không thể lưu thay đổi.');
                showError(errorBox, msg);
                return;
            }

            window.location.reload();
        } catch {
            showError(errorBox, 'Lỗi kết nối đến máy chủ.');
        } finally {
            if (submitBtn) submitBtn.disabled = false;
        }
    }

    if (editForm) {
        editForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitModalForm(editForm, editError, editSubmitBtn);
        });
    }

    if (resetForm) {
        resetForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitModalForm(resetForm, resetError, resetSubmitBtn);
        });
    }

    if (lockForm) {
        lockForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitModalForm(lockForm, lockError, lockSubmitBtn);
        });
    }

    if (unlockForm) {
        unlockForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitModalForm(unlockForm, unlockError, unlockSubmitBtn);
        });
    }
})();
