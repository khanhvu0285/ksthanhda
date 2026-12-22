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

    function init() {
        const profileForm = document.getElementById('accountProfileForm');
        if (profileForm) {
            const errorBox = document.getElementById('accountProfileError');
            profileForm.addEventListener('submit', async function (e) {
                e.preventDefault();
                hideError(errorBox);
                if (window.jQuery && typeof window.jQuery(profileForm).valid === 'function' && !window.jQuery(profileForm).valid()) {
                    return;
                }
                const btn = profileForm.querySelector('button[type="submit"]');
                if (btn) btn.disabled = true;
                try {
                    const res = await window.HotelApi.put('/api/account/profile', window.HotelApi.buildFormData(profileForm));
                    if (!res.success) {
                        showError(errorBox, res.message || 'Không thể cập nhật thông tin cá nhân.');
                        return;
                    }
                    if (window.HotelToast) window.HotelToast.show(res.message || 'Đã cập nhật thông tin cá nhân thành công.', 'success');
                    await window.HotelApi.syncContent();
                } finally {
                    if (btn) btn.disabled = false;
                }
            });
        }

        const changePwdForm = document.getElementById('changePasswordForm');
        if (changePwdForm) {
            const errorBox = document.getElementById('changePasswordError');
            changePwdForm.addEventListener('submit', async function (e) {
                e.preventDefault();
                hideError(errorBox);
                if (window.jQuery && typeof window.jQuery(changePwdForm).valid === 'function' && !window.jQuery(changePwdForm).valid()) {
                    return;
                }
                const btn = changePwdForm.querySelector('button[type="submit"]');
                if (btn) btn.disabled = true;
                try {
                    const res = await window.HotelApi.post('/api/account/change-password', window.HotelApi.buildFormData(changePwdForm));
                    if (!res.success) {
                        showError(errorBox, res.message || 'Không thể đổi mật khẩu.');
                        return;
                    }
                    changePwdForm.reset();
                    if (window.HotelToast) window.HotelToast.show(res.message || 'Đổi mật khẩu thành công.', 'success');
                } finally {
                    if (btn) btn.disabled = false;
                }
            });
        }
    }

    init();
    document.addEventListener('hotel:content-synced', init);
})();
