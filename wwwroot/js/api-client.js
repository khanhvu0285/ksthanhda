// @ts-nocheck
(function () {
    function getCsrfToken() {
        const meta = document.querySelector('meta[name="csrf-token"]');
        if (meta && meta.content) return meta.content;

        const input = document.querySelector('input[name="__RequestVerificationToken"]');
        return input ? input.value : '';
    }

    function buildUrl(url, params) {
        if (!params || typeof params !== 'object') return url;

        const search = new URLSearchParams();
        Object.keys(params).forEach(function (key) {
            const val = params[key];
            if (val === undefined || val === null || val === '') return;
            search.append(key, String(val));
        });

        const qs = search.toString();
        if (!qs) return url;
        return url + (url.indexOf('?') >= 0 ? '&' : '?') + qs;
    }

    async function request(method, url, options) {
        const opts = options || {};
        const finalUrl = buildUrl(url, opts.params);
        const upperMethod = String(method || 'GET').toUpperCase();

        const headers = Object.assign(
            {
                'Accept': 'application/json',
                'X-Requested-With': 'XMLHttpRequest'
            },
            opts.headers || {}
        );

        let body = opts.body;
        if (body !== undefined && body !== null && !(body instanceof FormData)) {
            headers['Content-Type'] = headers['Content-Type'] || 'application/json';
            if (typeof body !== 'string') {
                body = JSON.stringify(body);
            }
        }

        if (upperMethod !== 'GET' && upperMethod !== 'HEAD' && upperMethod !== 'OPTIONS') {
            const token = getCsrfToken();
            if (token) {
                headers['X-CSRF-TOKEN'] = token;
            }
        }

        try {
            const response = await fetch(finalUrl, {
                method: upperMethod,
                headers: headers,
                body: upperMethod === 'GET' || upperMethod === 'HEAD' ? undefined : body,
                credentials: 'same-origin',
                signal: opts.signal
            });

            let payload = null;
            const contentType = response.headers.get('content-type') || '';
            if (contentType.indexOf('application/json') >= 0) {
                try {
                    payload = await response.json();
                } catch {
                    payload = null;
                }
            }

            if (response.status === 401) {
                const msg = (payload && payload.message)
                    || 'Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.';
                if (opts.redirectOnUnauthorized !== false) {
                    const returnUrl = encodeURIComponent(window.location.pathname + window.location.search);
                    window.location.href = '/Account/Login?ReturnUrl=' + returnUrl;
                }
                return {
                    success: false,
                    code: 401,
                    message: msg,
                    data: null,
                    errors: [msg]
                };
            }

            if (payload && typeof payload === 'object' && typeof payload.success === 'boolean') {
                return {
                    success: response.ok && payload.success,
                    code: payload.code || response.status,
                    message: payload.message || (response.ok ? 'Thành công' : 'Không thể xử lý yêu cầu.'),
                    data: payload.data !== undefined ? payload.data : null,
                    errors: Array.isArray(payload.errors) ? payload.errors : null
                };
            }

            if (!response.ok) {
                const fallbackMsg = response.status === 403
                    ? 'Bạn không có quyền thực hiện thao tác này.'
                    : response.status === 404
                        ? 'Không tìm thấy dữ liệu yêu cầu.'
                        : 'Không thể xử lý yêu cầu.';
                return {
                    success: false,
                    code: response.status,
                    message: fallbackMsg,
                    data: null,
                    errors: [fallbackMsg]
                };
            }

            return {
                success: true,
                code: response.status,
                message: 'Thành công',
                data: payload,
                errors: null
            };
        } catch (err) {
            if (err && err.name === 'AbortError') {
                return {
                    success: false,
                    code: 0,
                    aborted: true,
                    message: '',
                    data: null,
                    errors: null
                };
            }

            return {
                success: false,
                code: 0,
                message: 'Lỗi kết nối đến máy chủ.',
                data: null,
                errors: ['Lỗi kết nối đến máy chủ.']
            };
        }
    }

    function cleanupModals() {
        const bs = window.bootstrap;
        if (bs && bs.Modal) {
            document.querySelectorAll('.modal.show').forEach(function (modalEl) {
                const inst = bs.Modal.getInstance(modalEl);
                if (inst) inst.hide();
            });
        }
        document.querySelectorAll('.modal-backdrop').forEach(function (el) {
            el.remove();
        });
        document.body.classList.remove('modal-open');
        document.body.style.removeProperty('overflow');
        document.body.style.removeProperty('padding-right');
    }

    function disposeTooltipsIn(root) {
        const bs = window.bootstrap;
        if (!root || !bs || !bs.Tooltip) return;
        root.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(function (el) {
            const inst = bs.Tooltip.getInstance(el);
            if (inst) inst.dispose();
        });
        document.querySelectorAll('.tooltip.show').forEach(function (el) {
            el.remove();
        });
    }

    let activeSyncController = null;

    async function syncContent(url, options) {
        const opts = options || {};
        const targetUrl = url || (window.location.pathname + window.location.search);
        const selector = opts.selector || 'main.app-content > .container-fluid';
        const currentEl = document.querySelector(selector);

        if (!currentEl) {
            window.location.href = targetUrl;
            return false;
        }

        if (activeSyncController) {
            activeSyncController.abort();
        }
        activeSyncController = new AbortController();

        const prevScrollY = window.scrollY;
        const preserveScroll = opts.preserveScroll !== false;

        try {
            const response = await fetch(targetUrl, {
                method: 'GET',
                headers: {
                    'X-Requested-With': 'XMLHttpRequest',
                    'X-Partial-Refresh': '1'
                },
                credentials: 'same-origin',
                signal: activeSyncController.signal
            });

            if (response.status === 401) {
                window.location.href = '/Account/Login?ReturnUrl=' + encodeURIComponent(targetUrl);
                return false;
            }

            if (!response.ok) {
                return false;
            }

            const html = await response.text();
            const doc = new DOMParser().parseFromString(html, 'text/html');
            const nextEl = doc.querySelector(selector);
            if (!nextEl) {
                return false;
            }

            cleanupModals();
            disposeTooltipsIn(currentEl);

            currentEl.innerHTML = nextEl.innerHTML;

            if (opts.updateHistory !== false && window.history && typeof window.history.replaceState === 'function') {
                window.history.replaceState(null, '', targetUrl);
            }

            if (window.PmsTable) {
                currentEl.querySelectorAll('[data-pms-paginate="true"]').forEach(function (panel) {
                    window.PmsTable.refresh(panel, !!opts.resetPage);
                });
            }

            if (preserveScroll) {
                window.scrollTo(0, prevScrollY);
            }

            document.dispatchEvent(new CustomEvent('hotel:content-synced', {
                detail: { url: targetUrl, container: currentEl }
            }));

            return true;
        } catch (err) {
            if (err && err.name === 'AbortError') {
                return false;
            }
            return false;
        }
    }

    function formToObject(form, prefix) {
        const fd = new FormData(form);
        const obj = {};
        const pfx = prefix ? (prefix + '.') : '';

        fd.forEach(function (value, rawKey) {
            if (rawKey === '__RequestVerificationToken') return;
            const key = pfx && rawKey.indexOf(pfx) === 0 ? rawKey.slice(pfx.length) : rawKey;
            if (Object.prototype.hasOwnProperty.call(obj, key)) {
                if (!Array.isArray(obj[key])) {
                    obj[key] = [obj[key]];
                }
                obj[key].push(value);
            } else {
                obj[key] = value;
            }
        });

        return obj;
    }

    function buildFormData(form, prefix) {
        const raw = new FormData(form);
        const out = new FormData();
        const pfx = prefix ? (prefix + '.') : '';

        raw.forEach(function (value, rawKey) {
            if (rawKey === '__RequestVerificationToken') return;
            const key = pfx && rawKey.indexOf(pfx) === 0 ? rawKey.slice(pfx.length) : rawKey;
            out.append(key, value);
        });

        return out;
    }

    window.HotelApi = {
        request: request,
        get: function (url, params, options) {
            return request('GET', url, Object.assign({}, options, { params: params }));
        },
        post: function (url, body, options) {
            return request('POST', url, Object.assign({}, options, { body: body }));
        },
        put: function (url, body, options) {
            return request('PUT', url, Object.assign({}, options, { body: body }));
        },
        patch: function (url, body, options) {
            return request('PATCH', url, Object.assign({}, options, { body: body }));
        },
        delete: function (url, options) {
            return request('DELETE', url, options);
        },
        syncContent: syncContent,
        formToObject: formToObject,
        buildFormData: buildFormData,
        cleanupModals: cleanupModals
    };

    // Tự động chặn reload toàn trang cho các form lọc GET, status chips và phân trang server trong app-content
    document.addEventListener('submit', function (e) {
        if (e.defaultPrevented) return;
        const form = e.target;
        if (!form || form.tagName !== 'FORM') return;
        if (!form.closest('main.app-content')) return;
        const method = (form.getAttribute('method') || 'get').toLowerCase();
        if (method !== 'get' || form.dataset.noAjax === 'true') return;

        e.preventDefault();
        const action = form.getAttribute('action') || window.location.pathname;
        const fd = new FormData(form);
        const params = new URLSearchParams();
        fd.forEach(function (val, key) {
            if (val !== null && val !== undefined && String(val).trim() !== '') {
                params.append(key, String(val));
            }
        });
        const qs = params.toString();
        const url = action.split('?')[0] + (qs ? '?' + qs : '');
        syncContent(url, { resetPage: true });
    });

    document.addEventListener('click', function (e) {
        if (e.defaultPrevented || e.metaKey || e.ctrlKey || e.shiftKey || e.altKey || e.button !== 0) return;
        const link = e.target && e.target.closest
            ? e.target.closest('main.app-content a.pms-chip, main.app-content a[data-ajax-nav="true"], main.app-content .pms-filter-compact a.btn, main.app-content .pms-filter-row a.btn, main.app-content .ops-user-form a.btn, main.app-content .pagination a.page-link')
            : null;
        if (!link) return;
        if (link.target === '_blank' || link.hasAttribute('download') || link.dataset.noAjax === 'true') return;
        const href = link.getAttribute('href');
        if (!href || href.startsWith('#') || href.startsWith('javascript:')) return;
        if (link.origin && link.origin !== window.location.origin) return;

        // Chỉ dùng syncContent khi vẫn ở cùng đường dẫn trang hiện tại (lọc/chip/reset/phân trang)
        const nextPath = new URL(href, window.location.origin).pathname.toLowerCase();
        const curPath = window.location.pathname.toLowerCase();
        if (nextPath !== curPath) return;

        e.preventDefault();
        syncContent(href, { resetPage: true });
    });
})();
