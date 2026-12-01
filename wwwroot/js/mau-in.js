// @ts-nocheck
(function () {
    function toast(message, type) {
        if (window.HotelToast) {
            window.HotelToast.show(message, type);
        }
    }

    function tokenOf(form) {
        const input = form ? form.querySelector('input[name="__RequestVerificationToken"]') : null;
        return input ? input.value : '';
    }

    async function postJson(url, data, form) {
        const fd = new FormData();
        fd.append('__RequestVerificationToken', tokenOf(form));
        Object.keys(data || {}).forEach(function (key) {
            fd.append(key, data[key]);
        });

        const response = await fetch(url, {
            method: 'POST',
            body: fd,
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });

        const payload = await response.json().catch(function () { return null; });
        if (!response.ok || !payload || payload.success !== true) {
            const message = (payload && payload.message) ? payload.message : 'Thao tác thất bại.';
            const errors = payload && payload.errors ? ' ' + payload.errors.join(' ') : '';
            throw new Error(message + errors);
        }

        return payload;
    }

    async function confirmAction(options) {
        if (window.HotelConfirm) {
            return window.HotelConfirm.ask(options);
        }

        return window.confirm(options.message || options.title || 'Xác nhận?');
    }

    function initIndex() {
        const tokenForm = document.getElementById('mi2TokenForm');
        if (!tokenForm) return;

        document.addEventListener('click', async function (event) {
            const button = event.target.closest('[data-action]');
            if (!button) return;

            const action = button.dataset.action;
            const id = button.dataset.id;
            if (!action || !id) return;

            const original = button.textContent;
            button.disabled = true;

            try {
                if (action === 'print') {
                    const result = await postJson('/MauIn/InThu', { id: id }, tokenForm);
                    toast(result.message || 'Đã gửi bản in thử.', 'success');
                } else if (action === 'default') {
                    const result = await postJson('/MauIn/MacDinh', { id: id }, tokenForm);
                    toast(result.message || 'Đã đặt mẫu mặc định.', 'success');
                    window.location.reload();
                } else if (action === 'toggle') {
                    const enabled = button.dataset.enabled === 'true';
                    const result = await postJson('/MauIn/BatTat', { id: id, enabled: enabled ? 'false' : 'true' }, tokenForm);
                    toast(result.message || 'Đã cập nhật trạng thái.', 'success');
                    window.location.reload();
                } else if (action === 'duplicate') {
                    const result = await postJson('/MauIn/NhanBan', { id: id }, tokenForm);
                    toast(result.message || 'Đã tạo bản sao.', 'success');
                    window.location.reload();
                } else if (action === 'reset') {
                    const name = button.dataset.name || 'mẫu này';
                    const confirmed = await confirmAction({
                        title: 'Khôi phục bản gốc',
                        message: 'Khôi phục “' + name + '” về bản gốc? Mọi thay đổi đã lưu sẽ mất.',
                        confirmText: 'Khôi phục'
                    });
                    if (!confirmed) return;

                    const result = await postJson('/MauIn/KhoiPhuc', { id: id }, tokenForm);
                    toast(result.message || 'Đã khôi phục mẫu.', 'success');
                    window.location.reload();
                } else if (action === 'delete') {
                    const name = button.dataset.name || 'mẫu này';
                    const confirmed = await confirmAction({
                        title: 'Xóa biểu mẫu',
                        message: 'Xóa vĩnh viễn “' + name + '”? Thao tác này không thể hoàn tác.',
                        confirmText: 'Xóa'
                    });
                    if (!confirmed) return;

                    const result = await postJson('/MauIn/Xoa', { id: id }, tokenForm);
                    toast(result.message || 'Đã xóa mẫu.', 'success');
                    window.location.reload();
                }
            } catch (error) {
                toast(error.message || 'Thao tác thất bại.', 'error');
            } finally {
                button.disabled = false;
                button.textContent = original;
            }
        });
    }

    function initEditor() {
        const root = document.getElementById('mi2Editor');
        if (!root) return;

        const form = document.getElementById('mi2EditorForm');
        const textarea = document.getElementById('mi2Json');
        const saveBtn = document.getElementById('mi2SaveBtn');
        const previewBtn = document.getElementById('mi2PreviewBtn');
        const formatBtn = document.getElementById('mi2FormatBtn');
        const printBtn = document.getElementById('mi2PrintBtn');
        const paperSelect = document.getElementById('mi2PreviewPaper');
        const previewImg = document.getElementById('mi2PreviewImg');
        const previewFrame = document.getElementById('mi2PreviewFrame');
        const id = root.dataset.id;
        const isThermal = root.dataset.thermal === '1';

        function currentPaper() {
            return paperSelect ? paperSelect.value : (root.dataset.paper || '80');
        }

        function refreshPreview() {
            const version = Date.now();
            if (isThermal && previewImg) {
                previewImg.src = '/MauIn/XemTruoc/' + encodeURIComponent(id)
                    + '?rong=' + encodeURIComponent(currentPaper())
                    + '&v=' + version;
            } else if (!isThermal && previewFrame) {
                previewFrame.src = '/MauIn/XemTruocHtml/' + encodeURIComponent(id) + '?v=' + version;
            }
        }

        async function save() {
            if (!textarea) return null;
            const result = await postJson('/MauIn/Luu', { id: id, json: textarea.value }, form);
            toast(result.message || 'Đã lưu biểu mẫu.', 'success');
            refreshPreview();
            return result;
        }

        if (saveBtn) {
            saveBtn.addEventListener('click', async function () {
                const original = saveBtn.textContent;
                saveBtn.disabled = true;
                saveBtn.textContent = 'Đang lưu...';

                try {
                    await save();
                } catch (error) {
                    toast(error.message || 'Không lưu được biểu mẫu.', 'error');
                } finally {
                    saveBtn.disabled = false;
                    saveBtn.textContent = original;
                }
            });
        }

        if (previewBtn) {
            previewBtn.addEventListener('click', refreshPreview);
        }

        if (paperSelect) {
            paperSelect.addEventListener('change', refreshPreview);
        }

        if (formatBtn && textarea) {
            formatBtn.addEventListener('click', function () {
                try {
                    const value = JSON.parse(textarea.value);
                    textarea.value = JSON.stringify(value, null, 2);
                    toast('Đã định dạng JSON.', 'success');
                } catch (error) {
                    toast('JSON không hợp lệ: ' + error.message, 'error');
                }
            });
        }

        if (printBtn) {
            printBtn.addEventListener('click', async function () {
                const original = printBtn.textContent;
                printBtn.disabled = true;
                printBtn.textContent = 'Đang in...';

                try {
                    await save();
                    const result = await postJson('/MauIn/InThu', { id: id }, form);
                    toast(result.message || 'Đã gửi bản in thử.', 'success');
                } catch (error) {
                    toast(error.message || 'Không in thử được.', 'error');
                } finally {
                    printBtn.disabled = false;
                    printBtn.textContent = original;
                }
            });
        }

        document.querySelectorAll('[data-copy]').forEach(function (button) {
            button.addEventListener('click', async function () {
                const text = button.dataset.copy || '';
                try {
                    await navigator.clipboard.writeText(text);
                    toast('Đã copy ' + text, 'success');
                } catch {
                    toast(text, 'success');
                }
            });
        });

        document.addEventListener('keydown', function (event) {
            if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 's') {
                event.preventDefault();
                if (saveBtn) saveBtn.click();
            }
        });
    }

    initIndex();
    initEditor();
})();
