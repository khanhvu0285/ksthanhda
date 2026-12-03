// @ts-nocheck
(function (global) {
    'use strict';

    function formatDdMmYyyy(raw) {
        const clean = String(raw || '').replace(/\D/g, '');
        if (clean.length !== 8) return '';
        return clean.slice(0, 2) + '/' + clean.slice(2, 4) + '/' + clean.slice(4, 8);
    }

    function formatIsoDate(raw) {
        const clean = String(raw || '').replace(/\D/g, '');
        if (clean.length !== 8) return '';
        const dd = Number(clean.slice(0, 2));
        const mm = Number(clean.slice(2, 4));
        const yyyy = Number(clean.slice(4, 8));
        if (yyyy < 1900 || yyyy > 2100 || mm < 1 || mm > 12 || dd < 1 || dd > 31) return '';
        return clean.slice(4, 8) + '-' + clean.slice(2, 4) + '-' + clean.slice(0, 2);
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
        const cleaned = String(rawText || '').replace(/[\r\n\u0000-\u001f\u200B-\u200D\uFEFF]+/g, '').trim();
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
        const ngaySinhIso = formatIsoDate(ngaySinhRaw);
        const ngayCap = formatDdMmYyyy(ngayCapRaw);
        const gioiTinh = mapGioiTinh(gioiTinhRaw);

        const noteParts = [];
        if (ngaySinh) noteParts.push('NS: ' + ngaySinh);
        if (diaChi) noteParts.push('ĐC: ' + diaChi);
        if (soCmndCu) noteParts.push('CMND cũ: ' + soCmndCu);

        const notePartsNoDob = [];
        if (diaChi) notePartsNoDob.push('ĐC: ' + diaChi);
        if (soCmndCu) notePartsNoDob.push('CMND cũ: ' + soCmndCu);

        return {
            raw: cleaned,
            soGiayTo: soCccd,
            soCmndCu: soCmndCu,
            hoTen: hoTen,
            ngaySinh: ngaySinh,
            ngaySinhIso: ngaySinhIso,
            gioiTinh: gioiTinh,
            gioiTinhText: gioiTinhRaw,
            diaChi: diaChi,
            ngayCap: ngayCap,
            quocTich: 'Việt Nam',
            ghiChu: noteParts.join(' • '),
            ghiChuKhongNgaySinh: notePartsNoDob.join(' • ')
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

    function adaptiveBinarize(ctx, w, h) {
        const imgData = ctx.getImageData(0, 0, w, h);
        const d = imgData.data;
        const gray = new Uint8Array(w * h);
        for (let i = 0, p = 0; i < d.length; i += 4, p++) {
            gray[p] = (d[i] * 77 + d[i + 1] * 150 + d[i + 2] * 29) >> 8;
        }

        // Integral image for fast local adaptive mean thresholding
        const integral = new Int32Array((w + 1) * (h + 1));
        for (let y = 1; y <= h; y++) {
            let rowSum = 0;
            const gOff = (y - 1) * w;
            const iOff = y * (w + 1);
            const pOff = (y - 1) * (w + 1);
            for (let x = 1; x <= w; x++) {
                rowSum += gray[gOff + x - 1];
                integral[iOff + x] = integral[pOff + x] + rowSum;
            }
        }

        const r = Math.max(8, Math.round(Math.min(w, h) / 24));
        const t = 10;
        for (let y = 0; y < h; y++) {
            const y1 = Math.max(0, y - r);
            const y2 = Math.min(h - 1, y + r);
            for (let x = 0; x < w; x++) {
                const x1 = Math.max(0, x - r);
                const x2 = Math.min(w - 1, x + r);
                const count = (x2 - x1 + 1) * (y2 - y1 + 1);
                const sum = integral[(y2 + 1) * (w + 1) + (x2 + 1)]
                    - integral[y1 * (w + 1) + (x2 + 1)]
                    - integral[(y2 + 1) * (w + 1) + x1]
                    + integral[y1 * (w + 1) + x1];
                const v = gray[y * w + x] * count < sum * (100 - t) / 100 ? 0 : 255;
                const idx = (y * w + x) * 4;
                d[idx] = v;
                d[idx + 1] = v;
                d[idx + 2] = v;
                d[idx + 3] = 255;
            }
        }
        ctx.putImageData(imgData, 0, 0);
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
                    const copyData = new Uint8ClampedArray(imgData.data);
                    imgData = boostCanvasContrast(ctx, canvas.width, canvas.height);
                    code = global.jsQR(imgData.data, canvas.width, canvas.height, {
                        inversionAttempts: 'attemptBoth'
                    });
                    if (code && code.data) return code.data;

                    // Restore original pixels and try local adaptive binarization for glossy/uneven light
                    imgData.data.set(copyData);
                    ctx.putImageData(imgData, 0, 0);
                    imgData = adaptiveBinarize(ctx, canvas.width, canvas.height);
                    code = global.jsQR(imgData.data, canvas.width, canvas.height, {
                        inversionAttempts: 'attemptBoth'
                    });
                    if (code && code.data) return code.data;
                }
            }
        }
        return null;
    }

    async function decodeFromImageFileDetailed(file) {
        if (!file) return { parsed: null, rawFound: null, width: 0, height: 0 };
        let loaded = null;
        let firstRaw = null;
        try {
            loaded = await loadBitmapOrImage(file);
            const w = loaded.width;
            const h = loaded.height;
            if (!w || !h) return { parsed: null, rawFound: null, width: 0, height: 0 };

            const detector = ('BarcodeDetector' in global)
                ? new global.BarcodeDetector({ formats: ['qr_code'] })
                : null;

            const attempts = [
                { sx: 0, sy: 0, sw: w, sh: h, maxDim: 1800, rot: 0, deep: false },
                { sx: Math.floor(w * 0.42), sy: 0, sw: Math.ceil(w * 0.58), sh: Math.ceil(h * 0.62), maxDim: 1600, rot: 0, deep: true },
                { sx: 0, sy: 0, sw: Math.ceil(w * 0.62), sh: Math.ceil(h * 0.62), maxDim: 1600, rot: 0, deep: true },
                { sx: Math.floor(w * 0.38), sy: Math.floor(h * 0.38), sw: Math.ceil(w * 0.62), sh: Math.ceil(h * 0.62), maxDim: 1600, rot: 0, deep: true },
                { sx: 0, sy: Math.floor(h * 0.38), sw: Math.ceil(w * 0.62), sh: Math.ceil(h * 0.62), maxDim: 1600, rot: 0, deep: true },
                { sx: Math.floor(w * 0.18), sy: Math.floor(h * 0.18), sw: Math.ceil(w * 0.64), sh: Math.ceil(h * 0.64), maxDim: 1600, rot: 0, deep: true },
                { sx: 0, sy: 0, sw: w, sh: h, maxDim: 1400, rot: 90, deep: false },
                { sx: 0, sy: 0, sw: w, sh: h, maxDim: 1400, rot: 270, deep: false },
                { sx: 0, sy: 0, sw: w, sh: h, maxDim: 1800, rot: 0, deep: true }
            ];

            for (let i = 0; i < attempts.length; i++) {
                const a = attempts[i];
                const canvas = createCanvasFromSource(loaded.source, a.sx, a.sy, a.sw, a.sh, a.maxDim, a.rot);
                const raw = await detectOnCanvas(canvas, detector, a.deep);
                if (raw) {
                    if (!firstRaw) firstRaw = raw;
                    const parsed = parseCccdQr(raw);
                    if (parsed) return { parsed: parsed, rawFound: raw, width: w, height: h };
                }
            }
            return { parsed: null, rawFound: firstRaw, width: w, height: h };
        } catch {
            return { parsed: null, rawFound: firstRaw, width: 0, height: 0 };
        } finally {
            if (loaded && loaded.cleanup) loaded.cleanup();
        }
    }

    async function decodeFromImageFile(file) {
        const res = await decodeFromImageFileDetailed(file);
        return res.parsed;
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
        if (opts.ngaySinhEl && parsed.ngaySinhIso) {
            setField(opts.ngaySinhEl, parsed.ngaySinhIso);
        }
        if (opts.namSinhEl && parsed.ngaySinhIso) {
            setField(opts.namSinhEl, parsed.ngaySinhIso.slice(0, 4));
        }
        if (opts.gioiTinhEl && parsed.gioiTinh) {
            setField(opts.gioiTinhEl, parsed.gioiTinh);
        }
        if (opts.quocTichEl && parsed.quocTich && !opts.quocTichEl.value.trim()) {
            setField(opts.quocTichEl, parsed.quocTich);
        } else if (opts.quocTichEl && parsed.quocTich) {
            setField(opts.quocTichEl, parsed.quocTich);
        }
        if (opts.diaChiEl && parsed.diaChi) {
            setField(opts.diaChiEl, parsed.diaChi);
        }

        const noteParts = [];
        if (!opts.ngaySinhEl && !opts.namSinhEl && parsed.ngaySinh) {
            noteParts.push('NS: ' + parsed.ngaySinh);
        }
        if (!opts.diaChiEl && parsed.diaChi) {
            noteParts.push('ĐC: ' + parsed.diaChi);
        }
        if (parsed.soCmndCu) {
            noteParts.push('CMND cũ: ' + parsed.soCmndCu);
        }
        const noteText = noteParts.join(' • ');
        if (opts.ghiChuEl && noteText) {
            const cur = (opts.ghiChuEl.value || '').trim();
            if (!cur) {
                setField(opts.ghiChuEl, noteText);
            } else if (cur.indexOf(noteText) === -1) {
                setField(opts.ghiChuEl, cur + '\n' + noteText);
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
        const videoWrapEl = document.getElementById('cccdQrVideoWrap');
        const videoEl = document.getElementById('cccdQrVideo');
        const imgPreviewEl = document.getElementById('cccdQrImgPreview');
        const reticleEl = document.getElementById('cccdQrReticle');
        const statusEl = document.getElementById('cccdQrStatus');
        const camMsgEl = document.getElementById('cccdQrCameraMsg');
        const snapBtn = document.getElementById('cccdQrSnapBtn');
        const imgInputEl = document.getElementById('cccdQrImageInput');
        const mobileCamInputEl = document.getElementById('cccdQrMobileCamInput');
        const manualInputEl = document.getElementById('cccdQrManualInput');
        const applyManualBtn = document.getElementById('cccdQrApplyManualBtn');
        let previewObjUrl = null;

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

        function clearImgPreview() {
            if (previewObjUrl) {
                URL.revokeObjectURL(previewObjUrl);
                previewObjUrl = null;
            }
            if (imgPreviewEl) {
                imgPreviewEl.removeAttribute('src');
                imgPreviewEl.classList.add('d-none');
            }
            if (videoEl) videoEl.classList.remove('d-none');
            if (reticleEl) reticleEl.classList.remove('d-none');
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
            if (snapBtn) {
                snapBtn.disabled = false;
                snapBtn.textContent = 'Chụp ảnh (Camera)';
            }
        }

        function resetStage() {
            clearImgPreview();
            stopCamera();
            showCamMsg('');
            if (videoWrapEl) videoWrapEl.classList.add('d-none');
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

                        // 1. Quét vùng ô vuông trung tâm (phóng nhẹ nếu webcam độ phân giải thấp + adaptive threshold)
                        const side = Math.max(120, Math.round(Math.min(vw, vh) * 0.68));
                        const targetSide = Math.min(960, Math.max(side, 640));
                        const cx = Math.max(0, Math.floor((vw - side) / 2));
                        const cy = Math.max(0, Math.floor((vh - side) / 2));
                        if (cropCtx) {
                            if (cropCanvas.width !== targetSide || cropCanvas.height !== targetSide) {
                                cropCanvas.width = targetSide;
                                cropCanvas.height = targetSide;
                            }
                            cropCtx.drawImage(videoEl, cx, cy, side, side, 0, 0, targetSide, targetSide);
                            let cropData = cropCtx.getImageData(0, 0, targetSide, targetSide);
                            let cropCode = global.jsQR(cropData.data, targetSide, targetSide, { inversionAttempts: 'dontInvert' });
                            if (!cropCode) {
                                const origCopy = new Uint8ClampedArray(cropData.data);
                                cropData = boostCanvasContrast(cropCtx, targetSide, targetSide);
                                cropCode = global.jsQR(cropData.data, targetSide, targetSide, { inversionAttempts: 'attemptBoth' });
                                if (!cropCode && frameCounter % 2 === 0) {
                                    cropData.data.set(origCopy);
                                    cropCtx.putImageData(cropData, 0, 0);
                                    cropData = adaptiveBinarize(cropCtx, targetSide, targetSide);
                                    cropCode = global.jsQR(cropData.data, targetSide, targetSide, { inversionAttempts: 'attemptBoth' });
                                }
                            }
                            if (cropCode && cropCode.data) raw = cropCode.data;
                        }

                        // 2. Định kỳ quét toàn khung hình (phòng khi QR nằm lệch ô vuông)
                        frameCounter++;
                        if (!raw && frameCounter % 2 === 0) {
                            const scale = Math.min(1, 1280 / Math.max(vw, vh));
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
            clearImgPreview();
            stopCamera();
            if (videoWrapEl) videoWrapEl.classList.remove('d-none');
            if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia) {
                showCamMsg('Trình duyệt không hỗ trợ mở camera trên kết nối này. Hãy dùng "Chọn ảnh CCCD" hoặc máy quét cầm tay.');
                setStatus('Camera không khả dụng — hãy dùng "Chọn ảnh CCCD" hoặc ô quét bên dưới.', 'warning');
                return;
            }

            showCamMsg('');
            if (snapBtn) {
                snapBtn.disabled = true;
                snapBtn.textContent = 'Đang mở camera...';
            }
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
                if (snapBtn) {
                    snapBtn.disabled = false;
                    snapBtn.textContent = 'Chụp & quét ngay';
                }
                setStatus('Đưa mã QR vào ô vuông (cách 20–30 cm) để tự quét hoặc bấm "Chụp & quét ngay".', 'info');

                scanFrameLoop();
            } catch (err) {
                const msg = (err && err.name === 'NotAllowedError')
                    ? 'Bạn chưa cấp quyền Camera cho trình duyệt. Hãy bấm cho phép Camera hoặc chọn ảnh CCCD.'
                    : 'Không tìm thấy camera hoạt động. Hãy dùng "Chọn ảnh CCCD" hoặc đầu đọc QR bên dưới.';
                showCamMsg(msg);
                setStatus('Chưa mở được camera — hãy dùng "Chọn ảnh CCCD" hoặc ô quét bên dưới.', 'warning');
                if (snapBtn) {
                    snapBtn.disabled = false;
                    snapBtn.textContent = 'Chụp ảnh (Camera)';
                }
            }
        }

        async function processPickedImageFile(file) {
            if (!file) return;

            stopCamera();
            showCamMsg('');
            clearImgPreview();
            if (videoWrapEl) videoWrapEl.classList.remove('d-none');
            if (imgPreviewEl && videoEl) {
                previewObjUrl = URL.createObjectURL(file);
                imgPreviewEl.src = previewObjUrl;
                imgPreviewEl.classList.remove('d-none');
                videoEl.classList.add('d-none');
                if (reticleEl) reticleEl.classList.add('d-none');
            }

            setStatus('Đang phân tích mã QR từ ảnh...', 'info');
            try {
                const res = await decodeFromImageFileDetailed(file);
                if (res.parsed) {
                    clearImgPreview();
                    finishWithParsed(res.parsed);
                    return;
                }
                if (res.rawFound) {
                    if (manualInputEl) manualInputEl.value = res.rawFound;
                    setStatus('Đã đọc được QR trong ảnh nhưng không đúng chuẩn CCCD Việt Nam: ' + res.rawFound.slice(0, 80), 'warning');
                    return;
                }
                const dimNote = res.width ? (' (kích thước ' + res.width + '×' + res.height + ')') : '';
                setStatus('Không tìm thấy mã QR đọc được trong ảnh vừa chụp/chọn' + dimNote + '. Hãy giữ thẻ cách camera 20–30 cm sao cho rõ nét ô QR rồi thử lại.', 'danger');
            } catch {
                setStatus('Không thể đọc file ảnh này (nếu là ảnh iPhone .HEIC, hãy chọn JPG/PNG).', 'danger');
            }
        }

        if (snapBtn) {
            snapBtn.addEventListener('click', async function () {
                if (!cameraRunning) {
                    await startCamera(null);
                    return;
                }
                if (!videoEl || videoEl.readyState < 2) return;
                snapBtn.disabled = true;
                try {
                    let capturedBlob = null;
                    const track = currentStream && currentStream.getVideoTracks && currentStream.getVideoTracks()[0];
                    if (track && typeof global.ImageCapture === 'function') {
                        try {
                            const ic = new global.ImageCapture(track);
                            capturedBlob = await ic.takePhoto();
                        } catch {
                            capturedBlob = null;
                        }
                    }

                    if (!capturedBlob) {
                        const vw = videoEl.videoWidth || 1280;
                        const vh = videoEl.videoHeight || 720;
                        const snapCanvas = document.createElement('canvas');
                        snapCanvas.width = vw;
                        snapCanvas.height = vh;
                        const sCtx = snapCanvas.getContext('2d');
                        if (sCtx) {
                            sCtx.drawImage(videoEl, 0, 0, vw, vh);
                            capturedBlob = await new Promise(function (resolve) {
                                snapCanvas.toBlob(resolve, 'image/jpeg', 0.95);
                            });
                        }
                    }

                    if (capturedBlob) {
                        await processPickedImageFile(capturedBlob);
                    }
                } finally {
                    if (snapBtn) snapBtn.disabled = false;
                }
            });
        }

        if (imgInputEl) {
            imgInputEl.addEventListener('change', async function () {
                const file = imgInputEl.files && imgInputEl.files[0];
                if (!file) return;
                try {
                    await processPickedImageFile(file);
                } finally {
                    imgInputEl.value = '';
                }
            });
        }

        if (mobileCamInputEl) {
            mobileCamInputEl.addEventListener('change', async function () {
                const file = mobileCamInputEl.files && mobileCamInputEl.files[0];
                if (!file) return;
                try {
                    await processPickedImageFile(file);
                } finally {
                    mobileCamInputEl.value = '';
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
            resetStage();
            setStatus('Chọn ảnh CCCD có mã QR, bấm "Chụp ảnh" để mở camera, hoặc quét bằng đầu đọc QR bên dưới.', 'info');
            if (manualInputEl) manualInputEl.value = '';
        });

        modalEl.addEventListener('hidden.bs.modal', function () {
            resetStage();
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

        if (opts.namSinhEl && opts.ngaySinhEl) {
            opts.namSinhEl.addEventListener('input', function () {
                const year = String(opts.namSinhEl.value || '').trim();
                const curIso = String(opts.ngaySinhEl.value || '');
                if (!year || (curIso && curIso.slice(0, 4) !== year)) {
                    opts.ngaySinhEl.value = '';
                }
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
