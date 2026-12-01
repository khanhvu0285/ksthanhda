// @ts-nocheck
(function () {
    const form = document.getElementById('miSettingsForm');
    if (!form) return;

    const tokenEl = form.querySelector('input[name="__RequestVerificationToken"]');
    const saveBtn = document.getElementById('miSaveBtn');
    const testBtn = document.getElementById('miTestBtn');
    const printerSelect = form.querySelector('[data-mi-printer-select]');
    const statusBadge = document.getElementById('miStatusBadge');
    const previewImg = document.getElementById('miPreviewImg');
    const refreshBtn = document.getElementById('miRefreshPreviewBtn');

    function toast(message, type) {
        if (window.HotelToast) {
            window.HotelToast.show(message, type);
        }
    }

    function currentPaperWidth() {
        const checked = form.querySelector('[data-mi-paper]:checked');
        return checked ? checked.value : '80';
    }

    function refreshPreview() {
        if (!previewImg) return;
        previewImg.src = '/MayIn/AnhMau?rong=' + encodeURIComponent(currentPaperWidth()) + '&v=' + Date.now();
    }

    if (printerSelect) {
        printerSelect.addEventListener('change', function () {
            const option = printerSelect.options[printerSelect.selectedIndex];
            if (!statusBadge || !option) return;

            const ready = option.dataset.ready === '1';
            statusBadge.textContent = option.dataset.status || 'Chưa xác định máy in';
            statusBadge.classList.toggle('pms-badge--mint', ready);
            statusBadge.classList.toggle('pms-badge--rose', !ready);
        });
    }

    form.querySelectorAll('[data-mi-paper]').forEach(function (radio) {
        radio.addEventListener('change', refreshPreview);
    });

    if (refreshBtn) {
        refreshBtn.addEventListener('click', refreshPreview);
    }

    async function readJson(response) {
        const payload = await response.json().catch(function () { return null; });
        if (!response.ok || !payload || payload.success !== true) {
            throw new Error((payload && payload.message) || 'Thao tác thất bại.');
        }
        return payload;
    }

    async function saveSettings() {
        const response = await fetch('/MayIn/Luu', {
            method: 'POST',
            body: new FormData(form),
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });
        return readJson(response);
    }

    async function sendPrintCommand(url) {
        const fd = new FormData();
        if (tokenEl) fd.append('__RequestVerificationToken', tokenEl.value);

        const response = await fetch(url, {
            method: 'POST',
            body: fd,
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });
        return readJson(response);
    }

    form.addEventListener('submit', async function (event) {
        event.preventDefault();
        if (saveBtn) saveBtn.disabled = true;

        try {
            const result = await saveSettings();
            toast(result.message || 'Đã lưu cấu hình máy in.', 'success');
            refreshPreview();
        } catch (error) {
            toast(error.message, 'error');
        } finally {
            if (saveBtn) saveBtn.disabled = false;
        }
    });

    if (testBtn) {
        testBtn.addEventListener('click', async function () {
            const originalLabel = testBtn.textContent;
            testBtn.disabled = true;
            testBtn.textContent = 'Đang gửi...';

            try {
                await saveSettings();
                const result = await sendPrintCommand('/MayIn/InThu');
                toast(result.message || 'Đã gửi bản in thử.', 'success');
            } catch (error) {
                toast(error.message, 'error');
            } finally {
                testBtn.disabled = false;
                testBtn.textContent = originalLabel;
            }
        });
    }
})();
