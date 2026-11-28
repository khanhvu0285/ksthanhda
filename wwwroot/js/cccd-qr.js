// @ts-nocheck
(function (global) {
    'use strict';

    function formatDdMmYyyy(raw) {
        const clean = String(raw || '').replace(/\D/g, '');
        if (clean.length !== 8) return '';
        return clean.slice(0, 2) + '/' + clean.slice(2, 4) + '/' + clean.slice(4, 8);
    }

    function normalizeVietnameseName(name) {
        const clean = String(name || '').replace(/\s+/g, ' ').trim();
        if (!clean) return '';
        const isAllUpper = clean === clean.toLocaleUpperCase('vi-VN') && clean !== clean.toLocaleLowerCase('vi-VN');
        if (!isAllUpper) return clean;
        return clean
            .toLocaleLowerCase('vi-VN')
            .split(' ')
            .filter(Boolean)
            .map(function (w) {
                return w.charAt(0).toLocaleUpperCase('vi-VN') + w.slice(1);
            })
            .join(' ');
    }

    function mapGioiTinh(text) {
        const norm = String(text || '')
            .trim()
            .toLocaleLowerCase('vi-VN')
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '')
            .replace(/đ/g, 'd');
        if (norm === 'nam' || norm === 'male' || norm === 'm' || norm === '1') return '1';
        if (norm === 'nu' || norm === 'female' || norm === 'f' || norm === '2') return '2';
        return '0';
    }

    function parseCccdQr(rawText) {
        const cleaned = String(rawText || '').replace(/[\r\n\u0000-\u001f]+/g, '').trim();
        if (!cleaned || cleaned.indexOf('|') === -1) return null;

        const parts = cleaned.split('|').map(function (p) { return p.trim(); });
        if (parts.length < 5) return null;

        const soCccd = parts[0].replace(/\s+/g, '');
        if (!/^[A-Za-z0-9]{8,20}$/.test(soCccd)) return null;

        let soCmndCu = '';
        let hoTenRaw = '';
        let ngaySinhRaw = '';
        let gioiTinhRaw = '';
        let diaChi = '';
        let ngayCapRaw = '';

        if (parts.length >= 7) {
            soCmndCu = parts[1];
            hoTenRaw = parts[2];
            ngaySinhRaw = parts[3];
            gioiTinhRaw = parts[4];
            diaChi = parts[5];
            ngayCapRaw = parts[6];
        } else if (parts.length === 6 && /^\d{8}$/.test(parts[2]) && !/^\d{8}$/.test(parts[3])) {
            hoTenRaw = parts[1];
            ngaySinhRaw = parts[2];
            gioiTinhRaw = parts[3];
            diaChi = parts[4];
            ngayCapRaw = parts[5];
        } else {
            soCmndCu = parts[1];
            hoTenRaw = parts[2];
            ngaySinhRaw = parts[3] || '';
            gioiTinhRaw = parts[4] || '';
            diaChi = parts[5] || '';
        }

        const hoTen = normalizeVietnameseName(hoTenRaw);
        if (!hoTen) return null;

        const ngaySinh = formatDdMmYyyy(ngaySinhRaw);
        const ngayCap = formatDdMmYyyy(ngayCapRaw);
        const gioiTinh = mapGioiTinh(gioiTinhRaw);

        const noteParts = [];
        if (ngaySinh) noteParts.push('NS: ' + ngaySinh);
        if (diaChi) noteParts.push('ĐC: ' + diaChi);
        if (ngayCap) noteParts.push('Cấp: ' + ngayCap);
        if (soCmndCu) noteParts.push('CMND cũ: ' + soCmndCu);

        return {
            raw: cleaned,
            soGiayTo: soCccd,
            soCmndCu: soCmndCu,
            hoTen: hoTen,
            ngaySinh: ngaySinh,
            gioiTinh: gioiTinh,
            gioiTinhText: gioiTinhRaw,
            diaChi: diaChi,
            ngayCap: ngayCap,
            quocTich: 'Việt Nam',
            ghiChu: noteParts.join(' • ')
        };
    }

    function createCanvasFromSource(src, sx, sy, sw, sh, maxDim, rotateDeg) {
        const canvas = document.createElement('canvas');
        const ctx = canvas.getContext('2d', { willReadFrequently: true });
        if (!ctx) return null;

        const scale = Math.min(2.5, maxDim / Math.max(sw, sh, 1));
        const dw = Math.max(1, Math.round(sw * scale));
        const dh = Math.max(1, Math.round(sh * scale));

        if (rotateDeg === 90 || rotateDeg === 270) {
            canvas.width = dh;
            canvas.height = dw;
            ctx.save();
            ctx.translate(canvas.width / 2, canvas.height / 2);
            ctx.rotate((rotateDeg * Math.PI) / 180);
            ctx.drawImage(src, sx, sy, sw, sh, -dw / 2, -dh / 2, dw, dh);
            ctx.restore();
        } else {
            canvas.width = dw;
            canvas.height = dh;
            ctx.drawImage(src, sx, sy, sw, sh, 0, 0, dw, dh);
        }
        return canvas;
    }

    async function loadBitmapOrImage(file) {
        if (typeof global.createImageBitmap === 'function') {
            try {
                const bmp = await global.createImageBitmap(file);
                return {
                    source: bmp,
                    width: bmp.width,
                    height: bmp.height,
                    cleanup: function () { if (bmp.close) bmp.close(); }
                };
            } catch {
                // fallback below
            }
        }

        return new Promise(function (resolve, reject) {
            const url = URL.createObjectURL(file);
            const img = new Image();
            img.onload = function () {
                resolve({
                    source: img,
                    width: img.naturalWidth || img.width,
                    height: img.naturalHeight || img.height,
                    cleanup: function () { URL.revokeObjectURL(url); }
                });
            };
            img.onerror = function (err) {
                URL.revokeObjectURL(url);
                reject(err);
            };
            img.src = url;
        });
    }

    function boostCanvasContrast(ctx, w, h) {
        const imgData = ctx.getImageData(0, 0, w, h);
        const d = imgData.data;
        let min = 255;
        let max = 0;
        for (let i = 0; i < d.length; i += 4) {
            const lum = (d[i] * 77 + d[i + 1] * 150 + d[i + 2] * 29) >> 8;
            if (lum < min) min = lum;
            if (lum > max) max = lum;
        }
        const span = Math.max(1, max - min);
        if (span < 220) {
            const scale = 255 / span;
            for (let i = 0; i < d.length; i += 4) {
                const lum = ((d[i] * 77 + d[i + 1] * 150 + d[i + 2] * 29) >> 8);
                const stretched = Math.min(255, Math.max(0, Math.round((lum - min) * scale)));
                d[i] = stretched;
                d[i + 1] = stretched;
                d[i + 2] = stretched;
            }
            ctx.putImageData(imgData, 0, 0);
        }
        return imgData;
    }

    async function detectOnCanvas(canvas, detector, withContrastFallback) {
        if (!canvas) return null;

        if (detector) {
            try {
                const results = await detector.detect(canvas);
                for (let i = 0; i < results.length; i++) {
                    if (results[i] && results[i].rawValue) {
                        return results[i].rawValue;
                    }
                }
            } catch {
                // fallback to jsQR
            }
        }

        if (typeof global.jsQR === 'function') {
            const ctx = canvas.getContext('2d', { willReadFrequently: true });
            if (ctx) {
                let imgData = ctx.getImageData(0, 0, canvas.width, canvas.height);
                let code = global.jsQR(imgData.data, canvas.width, canvas.height, {
                    inversionAttempts: 'attemptBoth'
                });
                if (code && code.data) return code.data;

                if (withContrastFallback) {
                    imgData = boostCanvasContrast(ctx, canvas.width, canvas.height);
                    code = global.jsQR(imgData.data, canvas.width, canvas.height, {
                        inversionAttempts: 'attemptBoth'
                    });
                    if (code && code.data) return code.data;
                }
            }
        }
        return null;
    }

    async function decodeFromImageFile(file) {
        if (!file) return null;
        let loaded = null;
        try {
            loaded = await loadBitmapOrImage(file);
            const w = loaded.width;
            const h = loaded.height;
            if (!w || !h) return null;

            const detector = ('BarcodeDetector' in global)
                ? new global.BarcodeDetector({ formats: ['qr_code'] })
                : null;

            const attempts = [
                { sx: 0, sy: 0, sw: w, sh: h, maxDim: 1400, rot: 0 },
                { sx: Math.floor(w * 0.42), sy: 0, sw: Math.ceil(w * 0.58), sh: Math.ceil(h * 0.62), maxDim: 1000, rot: 0 },
                { sx: 0, sy: 0, sw: Math.ceil(w * 0.62), sh: Math.ceil(h * 0.58), maxDim: 1000, rot: 90 },
                { sx: Math.floor(w * 0.38), sy: Math.floor(h * 0.42), sw: Math.ceil(w * 0.62), sh: Math.ceil(h * 0.58), maxDim: 1000, rot: 270 },
                { sx: 0, sy: 0, sw: w, sh: h, maxDim: 1400, rot: 90 }
            ];

            for (let i = 0; i < attempts.length; i++) {
                const a = attempts[i];
                const canvas = createCanvasFromSource(loaded.source, a.sx, a.sy, a.sw, a.sh, a.maxDim, a.rot);
                const raw = await detectOnCanvas(canvas, detector, true);
                if (raw) {
                    const parsed = parseCccdQr(raw);
                    if (parsed) return parsed;
                }
            }
            return null;
        } catch {
            return null;
        } finally {
            if (loaded && loaded.cleanup) loaded.cleanup();
        }
    }

    function applyToForm(opts, parsed) {
        if (!opts || !parsed) return;

        function setField(el, val) {
            if (!el || val === undefined || val === null) return;
            el.value = val;
            el.dispatchEvent(new Event('input', { bubbles: true }));
            el.dispatchEvent(new Event('change', { bubbles: true }));
        }

        if (opts.onBeforeFill) opts.onBeforeFill(parsed);

        setField(opts.hoTenEl, parsed.hoTen);
        setField(opts.soGiayToEl, parsed.soGiayTo);
        if (opts.gioiTinhEl && parsed.gioiTinh) {
            setField(opts.gioiTinhEl, parsed.gioiTinh);
        }
        if (opts.quocTichEl && parsed.quocTich && !opts.quocTichEl.value.trim()) {
            setField(opts.quocTichEl, parsed.quocTich);
        } else if (opts.quocTichEl && parsed.quocTich) {
            setField(opts.quocTichEl, parsed.quocTich);
        }
        if (opts.ghiChuEl && parsed.ghiChu) {
            const cur = (opts.ghiChuEl.value || '').trim();
            if (!cur) {
                setField(opts.ghiChuEl, parsed.ghiChu);
            } else if (cur.indexOf(parsed.ghiChu) === -1) {
                setField(opts.ghiChuEl, cur + '\n' + parsed.ghiChu);
            }
        }

        if (opts.onAfterFill) opts.onAfterFill(parsed);
    }

    // Modal state
    let modalInitialized = false;
    let activeCallback = null;
    let currentStream = null;
    let scanTimer = null;
    let cameraDevices = [];
    let currentDeviceIdx = 0;
    let cameraRunning = false;

    function initScannerModal() {
        if (modalInitialized) return;
        const modalEl = document.getElementById('cccdQrScanModal');
        if (!modalEl || !global.bootstrap || !global.bootstrap.Modal) return;

        modalInitialized = true;
        const videoEl = document.getElementById('cccdQrVideo');
        const statusEl = document.getElementById('cccdQrStatus');
        const camMsgEl = document.getElementById('cccdQrCameraMsg');
        const toggleCamBtn = document.getElementById('cccdQrToggleCamBtn');
        const switchCamBtn = document.getElementById('cccdQrSwitchCamBtn');
        const imgInputEl = document.getElementById('cccdQrImageInput');
        const manualInputEl = document.getElementById('cccdQrManualInput');
        const applyManualBtn = document.getElementById('cccdQrApplyManualBtn');

        const bsModal = global.bootstrap.Modal.getOrCreateInstance(modalEl);
        const detector = ('BarcodeDetector' in global)
            ? new global.BarcodeDetector({ formats: ['qr_code'] })
            : null;
        const scanCanvas = document.createElement('canvas');
        const scanCtx = scanCanvas.getContext('2d', { willReadFrequently: true });
        const cropCanvas = document.createElement('canvas');
        const cropCtx = cropCanvas.getContext('2d', { willReadFrequently: true });
        let frameCounter = 0;

        function setStatus(msg, tone) {
            if (!statusEl) return;
            statusEl.className = 'alert py-2 px-3 small mb-2 alert-' + (tone || 'info');
            statusEl.textContent = msg;
        }

        function showCamMsg(msg) {
            if (!camMsgEl) return;
            camMsgEl.textContent = msg || '';
            camMsgEl.classList.toggle('d-none', !msg);
        }

        function stopCamera() {
            cameraRunning = false;
            if (scanTimer) {
                clearTimeout(scanTimer);
                scanTimer = null;
            }
            if (currentStream) {
                currentStream.getTracks().forEach(function (t) { t.stop(); });
                currentStream = null;
            }
            if (videoEl) {
                videoEl.srcObject = null;
            }
            if (toggleCamBtn) toggleCamBtn.textContent = 'Bật camera';
        }

        function finishWithParsed(parsed) {
            stopCamera();
            const cb = activeCallback;
            activeCallback = null;
            bsModal.hide();
            if (cb) cb(parsed);
            if (global.HotelToast) {
                global.HotelToast.show('Đã đọc QR CCCD: ' + parsed.hoTen + ' (' + parsed.soGiayTo + ')', 'success');
            }
        }

        async function scanFrameLoop() {
            if (!cameraRunning || !videoEl) return;
            try {
                if (videoEl.readyState >= 2 && videoEl.videoWidth > 0 && videoEl.videoHeight > 0) {
                    let raw = null;
                    if (detector) {
                        try {
                            const found = await detector.detect(videoEl);
                            if (found && found.length && found[0].rawValue) {
                                raw = found[0].rawValue;
                            }
                        } catch {
                            // ignore frame error
                        }
                    }

                    if (!raw && typeof global.jsQR === 'function' && scanCtx) {
                        const vw = videoEl.videoWidth;
                        const vh = videoEl.videoHeight;

                        // 1. Quét vùng ô vuông trung tâm ở độ phân giải gốc + tăng tương phản
                        const side = Math.max(120, Math.round(Math.min(vw, vh) * 0.68));
                        const cx = Math.max(0, Math.floor((vw - side) / 2));
                        const cy = Math.max(0, Math.floor((vh - side) / 2));
                        if (cropCtx) {
                            if (cropCanvas.width !== side || cropCanvas.height !== side) {
                                cropCanvas.width = side;
                                cropCanvas.height = side;
                            }
                            cropCtx.drawImage(videoEl, cx, cy, side, side, 0, 0, side, side);
                            let cropData = cropCtx.getImageData(0, 0, side, side);
                            let cropCode = global.jsQR(cropData.data, side, side, { inversionAttempts: 'dontInvert' });
                            if (!cropCode) {
                                cropData = boostCanvasContrast(cropCtx, side, side);
                                cropCode = global.jsQR(cropData.data, side, side, { inversionAttempts: 'attemptBoth' });
                            }
                            if (cropCode && cropCode.data) raw = cropCode.data;
                        }

                        // 2. Định kỳ quét toàn khung hình (phòng khi QR nằm lệch ô vuông)
                        frameCounter++;
                        if (!raw && frameCounter % 2 === 0) {
                            const scale = Math.min(1, 960 / Math.max(vw, vh));
                            const dw = Math.max(1, Math.round(vw * scale));
                            const dh = Math.max(1, Math.round(vh * scale));
                            if (scanCanvas.width !== dw || scanCanvas.height !== dh) {
                                scanCanvas.width = dw;
                                scanCanvas.height = dh;
                            }
                            scanCtx.drawImage(videoEl, 0, 0, dw, dh);
                            const imgData = scanCtx.getImageData(0, 0, dw, dh);
                            const code = global.jsQR(imgData.data, dw, dh, { inversionAttempts: 'dontInvert' });
                            if (code && code.data) raw = code.data;
                        }
                    }

                    if (raw) {
                        const parsed = parseCccdQr(raw);
                        if (parsed) {
                            finishWithParsed(parsed);
                            return;
                        }
                        setStatus('Đã đọc được QR nhưng không đúng chuẩn CCCD Việt Nam: ' + raw.slice(0, 40), 'warning');
                    }
                }
            } finally {
                if (cameraRunning) {
                    scanTimer = setTimeout(scanFrameLoop, 180);
                }
            }
        }

        async function startCamera(deviceId) {
            stopCamera();
            if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia) {
                showCamMsg('Trình duyệt không hỗ trợ mở camera trên kết nối này. Bạn vẫn có thể chọn ảnh CCCD hoặc dùng máy quét cầm tay bên dưới.');
                setStatus('Camera không khả dụng — hãy dùng "Chọn ảnh CCCD" hoặc ô "Máy quét cầm tay".', 'warning');
                return;
            }

            showCamMsg('');
            try {
                const constraints = {
                    video: deviceId
                        ? { deviceId: { exact: deviceId }, width: { ideal: 1920 }, height: { ideal: 1080 } }
                        : { facingMode: { ideal: 'environment' }, width: { ideal: 1920 }, height: { ideal: 1080 } },
                    audio: false
                };
                currentStream = await navigator.mediaDevices.getUserMedia(constraints);
                const videoTrack = currentStream.getVideoTracks && currentStream.getVideoTracks()[0];
                if (videoTrack && videoTrack.getCapabilities && videoTrack.applyConstraints) {
                    try {
                        const caps = videoTrack.getCapabilities();
                        if (caps && Array.isArray(caps.focusMode) && caps.focusMode.indexOf('continuous') !== -1) {
                            await videoTrack.applyConstraints({ advanced: [{ focusMode: 'continuous' }] });
                        }
                    } catch {
                        // ignore unsupported focusMode
                    }
                }
                if (videoEl) {
                    videoEl.srcObject = currentStream;
                    await videoEl.play().catch(function () { });
                }
                cameraRunning = true;
                if (toggleCamBtn) toggleCamBtn.textContent = 'Tạm dừng camera';
                setStatus('Hệ thống tự động quét liên tục — giữ thẻ cách camera 20–30 cm cho chữ & mã QR rõ nét.', 'info');

                if (navigator.mediaDevices.enumerateDevices) {
                    const devs = await navigator.mediaDevices.enumerateDevices().catch(function () { return []; });
                    cameraDevices = devs.filter(function (d) { return d.kind === 'videoinput'; });
                    if (switchCamBtn) {
                        switchCamBtn.classList.toggle('d-none', cameraDevices.length <= 1);
                    }
                }

                scanFrameLoop();
            } catch (err) {
                const msg = (err && err.name === 'NotAllowedError')
                    ? 'Bạn chưa cấp quyền Camera cho trình duyệt. Hãy bấm cho phép Camera hoặc chọn ảnh CCCD / máy quét cầm tay.'
                    : 'Không tìm thấy camera hoạt động. Bạn có thể chọn ảnh CCCD mặt trước hoặc quét bằng đầu đọc QR cầm tay bên dưới.';
                showCamMsg(msg);
                setStatus('Chưa mở được camera — có thể chọn ảnh hoặc quét bằng máy cầm tay bên dưới.', 'warning');
            }
        }

        if (toggleCamBtn) {
            toggleCamBtn.addEventListener('click', function () {
                if (cameraRunning) {
                    stopCamera();
                    showCamMsg('Đã tạm dừng camera. Bấm "Bật camera" để quét tiếp.');
                } else {
                    const dev = cameraDevices[currentDeviceIdx];
                    startCamera(dev ? dev.deviceId : null);
                }
            });
        }

        if (switchCamBtn) {
            switchCamBtn.addEventListener('click', function () {
                if (cameraDevices.length <= 1) return;
                currentDeviceIdx = (currentDeviceIdx + 1) % cameraDevices.length;
                startCamera(cameraDevices[currentDeviceIdx].deviceId);
            });
        }

        if (imgInputEl) {
            imgInputEl.addEventListener('change', async function () {
                const file = imgInputEl.files && imgInputEl.files[0];
                if (!file) return;
                setStatus('Đang phân tích mã QR từ ảnh...', 'info');
                const parsed = await decodeFromImageFile(file);
                imgInputEl.value = '';
                if (parsed) {
                    finishWithParsed(parsed);
                } else {
                    setStatus('Không đọc được mã QR CCCD trong ảnh này. Hãy chọn ảnh rõ nét phần mã QR ở góc trên bên phải.', 'danger');
                }
            });
        }

        function handleManualApply() {
            if (!manualInputEl) return;
            const parsed = parseCccdQr(manualInputEl.value);
            if (!parsed) {
                setStatus('Chuỗi QR chưa đúng định dạng CCCD (ví dụ: 079...|...|Họ tên|ddMMyyyy|Nam/Nữ|Địa chỉ|Ngày cấp).', 'danger');
                manualInputEl.focus();
                return;
            }
            manualInputEl.value = '';
            finishWithParsed(parsed);
        }

        if (applyManualBtn) {
            applyManualBtn.addEventListener('click', handleManualApply);
        }
        if (manualInputEl) {
            manualInputEl.addEventListener('keydown', function (e) {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    handleManualApply();
                }
            });
        }

        modalEl.addEventListener('shown.bs.modal', function () {
            const backdrops = document.querySelectorAll('.modal-backdrop');
            if (backdrops.length > 1) {
                backdrops[backdrops.length - 1].style.zIndex = '1070';
            }
            setStatus('Hệ thống tự động quét liên tục: giữ thẻ cách camera 20–30 cm cho chữ & mã QR rõ nét, tránh bóng đèn chói vào thẻ.', 'info');
            if (manualInputEl) manualInputEl.value = '';
            startCamera(null);
        });

        modalEl.addEventListener('hidden.bs.modal', function () {
            stopCamera();
            if (document.querySelectorAll('.modal.show').length > 0) {
                document.body.classList.add('modal-open');
            }
        });

        modalEl._openWithCallback = function (cb) {
            activeCallback = cb;
            bsModal.show();
        };
    }

    function openScanner(onDecoded) {
        initScannerModal();
        const modalEl = document.getElementById('cccdQrScanModal');
        if (modalEl && modalEl._openWithCallback) {
            modalEl._openWithCallback(onDecoded);
        }
    }

    function bindGuestForm(opts) {
        if (!opts) return;

        if (opts.scanBtnEl) {
            opts.scanBtnEl.addEventListener('click', function () {
                openScanner(function (parsed) {
                    applyToForm(opts, parsed);
                });
            });
        }

        if (opts.quickInputEl) {
            const tryQuickParse = function () {
                const parsed = parseCccdQr(opts.quickInputEl.value);
                if (!parsed) return false;
                applyToForm(opts, parsed);
                opts.quickInputEl.value = '';
                if (global.HotelToast) {
                    global.HotelToast.show('Đã điền thông tin từ mã QR CCCD: ' + parsed.hoTen, 'success');
                }
                return true;
            };

            opts.quickInputEl.addEventListener('keydown', function (e) {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    e.stopPropagation();
                    if (!tryQuickParse() && global.HotelToast) {
                        global.HotelToast.show('Chuỗi QR chưa đúng chuẩn CCCD.', 'warning');
                    }
                }
            });

            opts.quickInputEl.addEventListener('paste', function () {
                setTimeout(tryQuickParse, 20);
            });
        }

        if (opts.fileTruocEl) {
            opts.fileTruocEl.addEventListener('change', async function () {
                const file = opts.fileTruocEl.files && opts.fileTruocEl.files[0];
                if (!file) return;
                const parsed = await decodeFromImageFile(file);
                if (parsed) {
                    applyToForm(opts, parsed);
                    if (global.HotelToast) {
                        global.HotelToast.show('Đã tự động đọc mã QR từ ảnh CCCD mặt trước!', 'success');
                    }
                }
            });
        }
    }

    global.HotelCccdQr = {
        parse: parseCccdQr,
        decodeFile: decodeFromImageFile,
        openScanner: openScanner,
        applyToForm: applyToForm,
        bindGuestForm: bindGuestForm
    };
})(window);
