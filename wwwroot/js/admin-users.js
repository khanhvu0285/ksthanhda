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
        if (el) el.value = value;
    }

    function setText(id, value) {
        const el = document.getElementById(id);
        if (el) el.textContent = value;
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
        const filterForm = document.getElementById('filterForm');
        if (filterForm) {
            filterForm.querySelectorAll('select').forEach(function (selectEl) {
                selectEl.addEventListener('change', function () {
                    filterForm.requestSubmit();
                });
            });
        }

        const createForm = document.getElementById('createUserForm');
        if (createForm) {
            const createError = ensureErrorBox(createForm, 'createUserError');
            createForm.addEventListener('submit', async function (e) {
                e.preventDefault();
                hideError(createError);
                if (window.jQuery && typeof window.jQuery(createForm).valid === 'function' && !window.jQuery(createForm).valid()) {
                    return;
                }
                const submitBtn = createForm.querySelector('button[type="submit"]');
                if (submitBtn) submitBtn.disabled = true;
                try {
                    const res = await window.HotelApi.post('/api/adminusers', window.HotelApi.buildFormData(createForm, 'CreateForm'));
                    if (!res.success) {
                        showError(createError, res.message || 'Không thể tạo tài khoản.');
                        return;
                    }
                    if (window.HotelToast) window.HotelToast.show(res.message || 'Tạo tài khoản thành công.', 'success');
                    await window.HotelApi.syncContent();
                } finally {
                    if (submitBtn) submitBtn.disabled = false;
                }
            });
        }

        const bs = window.bootstrap;
        if (!bs || !bs.Modal) return;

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

        document.querySelectorAll('.js-open-edit-modal').forEach(function (btn) {
            btn.addEventListener('click', function () {
                hideError(editError);
                const userName = btn.dataset.username || '';
                setValue('editUserNameHidden', userName);
                setValue('editUserNameDisplay', userName);
                setValue('editRoleName', btn.dataset.role || '');
                setValue('editStatus', btn.dataset.status || '1');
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

        async function submitApiForm(method, url, form, modal, errorBox, submitBtn, fallbackMsg) {
            if (!form) return;
            hideError(errorBox);
            if (submitBtn) submitBtn.disabled = true;
            try {
                const res = await window.HotelApi.request(method, url, { body: window.HotelApi.buildFormData(form) });
                if (!res.success) {
                    showError(errorBox, res.message || fallbackMsg);
                    return;
                }
                if (modal) modal.hide();
                if (window.HotelToast) window.HotelToast.show(res.message || 'Thao tác thành công.', 'success');
                await window.HotelApi.syncContent();
            } finally {
                if (submitBtn) submitBtn.disabled = false;
            }
        }

        if (editForm) {
            editForm.addEventListener('submit', function (e) {
                e.preventDefault();
                submitApiForm('PUT', '/api/adminusers', editForm, editModal, editError, editSubmitBtn, 'Không thể lưu thay đổi.');
            });
        }

        if (resetForm) {
            resetForm.addEventListener('submit', function (e) {
                e.preventDefault();
                submitApiForm('POST', '/api/adminusers/reset-password', resetForm, resetModal, resetError, resetSubmitBtn, 'Không thể đặt lại mật khẩu.');
            });
        }

        if (lockForm) {
            lockForm.addEventListener('submit', function (e) {
                e.preventDefault();
                submitApiForm('POST', '/api/adminusers/lock', lockForm, lockModal, lockError, lockSubmitBtn, 'Không thể khóa tài khoản.');
            });
        }

        if (unlockForm) {
            unlockForm.addEventListener('submit', function (e) {
                e.preventDefault();
                submitApiForm('POST', '/api/adminusers/unlock', unlockForm, unlockModal, unlockError, unlockSubmitBtn, 'Không thể mở khóa tài khoản.');
            });
        }
    }

    init();
    document.addEventListener('hotel:content-synced', init);
})();
