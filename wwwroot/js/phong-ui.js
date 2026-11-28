// @ts-nocheck
(function () {
    'use strict';

    const page = document.querySelector('.phong-page');
    if (!page) {
        return;
    }

    const reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    // Count-up numbers (fallback: the server-rendered value stays visible).
    const counters = page.querySelectorAll('.phong-count[data-count]');

    function animateCounters() {
        if (reduceMotion || counters.length === 0) {
            return;
        }

        const easeOutCubic = function (t) {
            return 1 - Math.pow(1 - t, 3);
        };

        counters.forEach(function (el) {
            const target = Number(el.dataset.count || 0);
            if (!Number.isFinite(target) || target <= 0) {
                return;
            }

            const suffix = el.dataset.suffix || '';
            const duration = 900 + Math.min(target, 60) * 8;
            const start = performance.now();

            function tick(now) {
                const progress = Math.min((now - start) / duration, 1);
                const value = Math.round(easeOutCubic(progress) * target);
                el.textContent = String(value) + suffix;

                if (progress < 1) {
                    window.requestAnimationFrame(tick);
                } else {
                    el.textContent = String(target) + suffix;
                }
            }

            window.requestAnimationFrame(tick);
        });
    }
    if (document.visibilityState === 'visible') {
        animateCounters();
    } else {
        document.addEventListener('visibilitychange', function onVisible() {
            if (document.visibilityState === 'visible') {
                document.removeEventListener('visibilitychange', onVisible);
                animateCounters();
            }
        });
    }

    // Soft spotlight following the pointer inside the hero.
    const hero = page.querySelector('.phong-hero');
    const finePointer = window.matchMedia('(hover: hover) and (pointer: fine)').matches;
    if (hero && !reduceMotion && finePointer) {
        hero.addEventListener('pointermove', function (event) {
            const rect = hero.getBoundingClientRect();
            if (rect.width === 0 || rect.height === 0) {
                return;
            }

            const x = ((event.clientX - rect.left) / rect.width) * 100;
            const y = ((event.clientY - rect.top) / rect.height) * 100;
            hero.style.setProperty('--mx', x.toFixed(1) + '%');
            hero.style.setProperty('--my', y.toFixed(1) + '%');
        }, { passive: true });

        hero.addEventListener('pointerleave', function () {
            hero.style.removeProperty('--mx');
            hero.style.removeProperty('--my');
        });
    }
})();
