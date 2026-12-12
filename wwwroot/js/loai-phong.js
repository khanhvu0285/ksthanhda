// @ts-nocheck
(function () {
    const reduceMotion = window.matchMedia
        && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    function countUp(el) {
        const target = parseInt(el.getAttribute('data-lp-count') || '', 10);
        if (!Number.isFinite(target) || target <= 0 || reduceMotion) return;

        const duration = 700;
        const start = performance.now();
        el.textContent = '0';

        function tick(now) {
            const progress = Math.min((now - start) / duration, 1);
            const eased = 1 - Math.pow(1 - progress, 3);
            el.textContent = Math.round(target * eased).toLocaleString('vi-VN');
            if (progress < 1) requestAnimationFrame(tick);
        }

        requestAnimationFrame(tick);
    }

    document.querySelectorAll('[data-lp-count]').forEach(countUp);

    const filterForm = document.getElementById('loaiPhongFilterForm');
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

    const editModalEl = document.getElementById('editLoaiPhongModal');
    const editForm = document.getElementById('editLoaiPhongForm');
    const editError = document.getElementById('editLoaiPhongError');
    const editSubmitBtn = document.getElementById('editLoaiPhongSubmitBtn');

    const deleteModalEl = document.getElementById('deleteLoaiPhongModal');
    const deleteForm = document.getElementById('deleteLoaiPhongForm');
    const deleteError = document.getElementById('deleteLoaiPhongError');
    const deleteSubmitBtn = document.getElementById('deleteLoaiPhongSubmitBtn');

    const editModal = editModalEl ? bs.Modal.getOrCreateInstance(editModalEl) : null;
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

    document.querySelectorAll('.js-open-edit-loaiphong').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(editError);
            setValue('editLoaiPhongId', btn.dataset.id);
            setValue('editTenLoaiPhong', btn.dataset.ten);
            setValue('editGiaGio', btn.dataset.giagio);
            setValue('editGiaQuaDem', btn.dataset.giaquadem);
            setValue('editGiaNgay', btn.dataset.giangay);
            setValue('editGiaPhuThuQuaGio', btn.dataset.giaphuthu);
            setValue('editGia1Phan3QuaDem', btn.dataset.gia1phan3);
            setValue('editGia1Phan2QuaDem', btn.dataset.gia1phan2);
            setValue('editSoKhachToiDa', btn.dataset.sokhach);
            setValue('editMoTa', btn.dataset.mota);
            setValue('editTrangThai', btn.dataset.trangthai || '1');
            if (editModal) editModal.show();
        });
    });

    document.querySelectorAll('.js-open-delete-loaiphong').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(deleteError);
            setValue('deleteLoaiPhongId', btn.dataset.id);
            setText('deleteLoaiPhongName', btn.dataset.ten);
            if (deleteModal) deleteModal.show();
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
                const msg = (payload && payload.message)
                    ? payload.message
                    : (response.status === 403 ? 'Bạn không có quyền thực hiện thao tác này.' : 'Không thể xử lý yêu cầu.');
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

    if (deleteForm) {
        deleteForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitModalForm(deleteForm, deleteError, deleteSubmitBtn);
        });
    }
})();
