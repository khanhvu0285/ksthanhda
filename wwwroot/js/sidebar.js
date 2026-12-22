// @ts-nocheck
(function () {
    const sidebar = document.getElementById('appSidebar');
    const nav = document.getElementById('appSidebarNav');
    const reorderBtn = document.getElementById('sbReorderToggleBtn');
    const settingsWrap = document.getElementById('sbSettingsWrap');
    const settingsToggleBtn = document.getElementById('sbSettingsMenuToggleBtn');
    const reorderMenuItemBtn = document.getElementById('sbReorderMenuItemBtn');
    const userSettingsMenuItemBtn = document.getElementById('sbUserSettingsBtn');
    if (!sidebar || !nav) return;

    function closeSettingsMenu() {
        if (!settingsWrap) return;
        settingsWrap.classList.remove('is-open');
        if (settingsToggleBtn) settingsToggleBtn.setAttribute('aria-expanded', 'false');
    }

    function toggleSettingsMenu() {
        if (!settingsWrap) return;
        const willOpen = !settingsWrap.classList.contains('is-open');
        settingsWrap.classList.toggle('is-open', willOpen);
        if (settingsToggleBtn) settingsToggleBtn.setAttribute('aria-expanded', willOpen ? 'true' : 'false');
    }

    if (settingsToggleBtn) {
        settingsToggleBtn.addEventListener('click', function (e) {
            e.stopPropagation();
            toggleSettingsMenu();
        });
    }

    if (reorderMenuItemBtn) {
        reorderMenuItemBtn.addEventListener('click', function () {
            closeSettingsMenu();
            if (!isReordering) {
                enterReorderMode();
            }
        });
    }

    if (userSettingsMenuItemBtn) {
        userSettingsMenuItemBtn.addEventListener('click', function () {
            closeSettingsMenu();
        });
    }

    document.addEventListener('click', function (e) {
        if (!settingsWrap || !settingsWrap.classList.contains('is-open')) return;
        if (!settingsWrap.contains(e.target)) {
            closeSettingsMenu();
        }
    });

    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape' && settingsWrap && settingsWrap.classList.contains('is-open')) {
            closeSettingsMenu();
            if (settingsToggleBtn) settingsToggleBtn.focus();
        }
    });

    const userKey = (sidebar.dataset.user || 'anon').trim().toLowerCase();
    const openStorageKey = 'hotel.sidebar.open.v1:' + userKey;
    const orderStorageKey = 'hotel.sidebar.order.v1:' + userKey;
    const canSaveGlobal = sidebar.dataset.canSaveGlobal === '1';
    const reorderUrl = sidebar.dataset.reorderUrl || '/api/menusetting/reordergroups';

    let isReordering = false;
    let isSaving = false;
    let initialOrder = [];
    let draggedEl = null;

    function getGroupElements() {
        return Array.from(nav.querySelectorAll(':scope > .sb-group'));
    }

    function getOrderedGroupIds() {
        return getGroupElements()
            .map(function (el) { return el.dataset.menuId || ''; })
            .filter(Boolean);
    }

    function arraysEqual(a, b) {
        if (a.length !== b.length) return false;
        for (let i = 0; i < a.length; i++) {
            if (a[i] !== b[i]) return false;
        }
        return true;
    }

    function saveOpenGroups() {
        try {
            const openIds = getGroupElements()
                .filter(function (el) { return el.classList.contains('is-open'); })
                .map(function (el) { return el.dataset.menuId || ''; })
                .filter(Boolean);
            window.localStorage.setItem(openStorageKey, JSON.stringify(openIds));
        } catch { }
    }

    function saveLocalOrder(ids) {
        try {
            window.localStorage.setItem(orderStorageKey, JSON.stringify(ids));
        } catch { }
    }

    function clearLocalOrder() {
        try {
            window.localStorage.removeItem(orderStorageKey);
        } catch { }
    }

    function setReorderLabel(text) {
        if (!reorderBtn) return;
        const label = reorderBtn.querySelector('.sb-reorder-label');
        if (label) label.textContent = text;
    }

    function enterReorderMode() {
        isReordering = true;
        initialOrder = getOrderedGroupIds();
        sidebar.classList.add('is-reordering');
        if (reorderBtn) {
            reorderBtn.setAttribute('aria-pressed', 'true');
            setReorderLabel('Hoàn tất');
        }
        getGroupElements().forEach(function (el) {
            el.setAttribute('draggable', 'true');
        });
    }

    function exitReorderMode() {
        isReordering = false;
        draggedEl = null;
        sidebar.classList.remove('is-reordering');
        if (reorderBtn) {
            reorderBtn.setAttribute('aria-pressed', 'false');
            reorderBtn.disabled = false;
            setReorderLabel('Chỉnh sửa thứ tự');
        }
        getGroupElements().forEach(function (el) {
            el.removeAttribute('draggable');
            el.classList.remove('is-dragging');
        });
    }

    async function persistOrderToServer(orderedIds) {
        const fd = new FormData();
        orderedIds.forEach(function (id) {
            fd.append('orderedMenuIds', id);
        });

        const payload = await window.HotelApi.post(reorderUrl || '/api/menusetting/reordergroups', fd);

        if (!payload || !payload.success) {
            const msg = (payload && payload.message)
                ? payload.message
                : 'Không thể lưu thứ tự menu.';
            throw new Error(msg);
        }

        return payload;
    }

    async function finishReorderMode() {
        if (isSaving) return;

        const currentOrder = getOrderedGroupIds();
        if (arraysEqual(initialOrder, currentOrder)) {
            exitReorderMode();
            return;
        }

        if (!canSaveGlobal) {
            saveLocalOrder(currentOrder);
            exitReorderMode();
            if (window.HotelToast) {
                window.HotelToast.show('Đã lưu thứ tự menu.', 'success');
            }
            return;
        }

        isSaving = true;
        if (reorderBtn) {
            reorderBtn.disabled = true;
            setReorderLabel('Đang lưu...');
        }

        try {
            await persistOrderToServer(currentOrder);
            clearLocalOrder();
            exitReorderMode();
            if (window.HotelToast) {
                window.HotelToast.show('Đã cập nhật thứ tự menu.', 'success');
            }
        } catch (err) {
            if (reorderBtn) {
                reorderBtn.disabled = false;
                setReorderLabel('Hoàn tất');
            }
            if (window.HotelToast) {
                window.HotelToast.show((err && err.message) || 'Không thể lưu thứ tự menu.', 'error');
            }
        } finally {
            isSaving = false;
        }
    }

    if (reorderBtn) {
        reorderBtn.addEventListener('click', function () {
            if (isReordering) {
                finishReorderMode();
            } else {
                enterReorderMode();
            }
        });
    }

    // Show / gom lại từng nhóm menu
    nav.addEventListener('click', function (e) {
        const link = e.target.closest('.sb-group-link, .sb-child-link');
        if (link) {
            if (isReordering) {
                e.preventDefault();
                return;
            }

            if (link.hasAttribute('target') && window.innerWidth < 992) {
                document.body.classList.remove('sidebar-mobile-open');
            }
            return;
        }

        const toggleBtn = e.target.closest('.sb-group-toggle');
        if (!toggleBtn) return;

        if (isReordering) {
            e.preventDefault();
            return;
        }

        const groupEl = toggleBtn.closest('.sb-group');
        if (!groupEl) return;

        const willOpen = !groupEl.classList.contains('is-open');
        groupEl.classList.toggle('is-open', willOpen);
        toggleBtn.setAttribute('aria-expanded', willOpen ? 'true' : 'false');
        saveOpenGroups();
    });

    // Helper tìm vị trí chèn theo tọa độ Y khi kéo thả
    function getInsertBeforeElement(y, activeEl) {
        const items = getGroupElements();
        for (let i = 0; i < items.length; i++) {
            const el = items[i];
            if (el === activeEl) continue;
            const rect = el.getBoundingClientRect();
            const midpoint = rect.top + rect.height / 2;
            if (y < midpoint) {
                return el;
            }
        }
        return null;
    }

    function moveDraggedElementToY(y, activeEl) {
        if (!activeEl) return;
        const afterEl = getInsertBeforeElement(y, activeEl);
        if (afterEl === null) {
            if (nav.lastElementChild !== activeEl) {
                nav.appendChild(activeEl);
            }
        } else if (activeEl.nextElementSibling !== afterEl) {
            nav.insertBefore(activeEl, afterEl);
        }
    }

    // HTML5 Drag & Drop (chuột trên desktop)
    nav.addEventListener('dragstart', function (e) {
        if (!isReordering) {
            e.preventDefault();
            return;
        }
        const groupEl = e.target.closest('.sb-group');
        if (!groupEl) return;

        draggedEl = groupEl;
        if (e.dataTransfer) {
            e.dataTransfer.effectAllowed = 'move';
            e.dataTransfer.setData('text/plain', groupEl.dataset.menuId || '');
        }
        window.requestAnimationFrame(function () {
            if (draggedEl) draggedEl.classList.add('is-dragging');
        });
    });

    nav.addEventListener('dragover', function (e) {
        if (!isReordering || !draggedEl) return;
        e.preventDefault();
        if (e.dataTransfer) {
            e.dataTransfer.dropEffect = 'move';
        }
        moveDraggedElementToY(e.clientY, draggedEl);
    });

    nav.addEventListener('drop', function (e) {
        if (!isReordering) return;
        e.preventDefault();
    });

    nav.addEventListener('dragend', function () {
        if (draggedEl) {
            draggedEl.classList.remove('is-dragging');
            draggedEl = null;
        }
    });

    // Touch drag (trên thiết bị cảm ứng)
    let touchActiveEl = null;
    nav.addEventListener('touchstart', function (e) {
        if (!isReordering || e.touches.length !== 1) return;
        const groupEl = e.target.closest('.sb-group');
        if (!groupEl) return;

        touchActiveEl = groupEl;
        groupEl.classList.add('is-dragging');
    }, { passive: true });

    nav.addEventListener('touchmove', function (e) {
        if (!isReordering || !touchActiveEl || e.touches.length !== 1) return;
        e.preventDefault();
        const touch = e.touches[0];
        moveDraggedElementToY(touch.clientY, touchActiveEl);
    }, { passive: false });

    function endTouchDrag() {
        if (touchActiveEl) {
            touchActiveEl.classList.remove('is-dragging');
            touchActiveEl = null;
        }
    }

    nav.addEventListener('touchend', endTouchDrag);
    nav.addEventListener('touchcancel', endTouchDrag);

    // Sắp xếp bằng bàn phím (ArrowUp / ArrowDown) khi đang chỉnh sửa
    nav.addEventListener('keydown', function (e) {
        if (!isReordering) return;
        if (e.key !== 'ArrowUp' && e.key !== 'ArrowDown') return;

        const groupEl = e.target.closest('.sb-group');
        if (!groupEl) return;

        e.preventDefault();
        const focusTarget = document.activeElement;

        if (e.key === 'ArrowUp' && groupEl.previousElementSibling) {
            nav.insertBefore(groupEl, groupEl.previousElementSibling);
        } else if (e.key === 'ArrowDown' && groupEl.nextElementSibling) {
            nav.insertBefore(groupEl.nextElementSibling, groupEl);
        }

        if (focusTarget && typeof focusTarget.focus === 'function') {
            focusTarget.focus();
        }
    });
})();
