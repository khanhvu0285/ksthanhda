// @ts-nocheck
(function () {
    'use strict';

    var page = document.getElementById('dashboardPage');
    if (!page) {
        window.__dashRevealReady = true;
        return;
    }

    var reduceMotion = window.matchMedia
        && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    var numberFormatter = new Intl.NumberFormat('vi-VN', {
        maximumFractionDigits: 0
    });

    function formatNumber(value) {
        return numberFormatter.format(Math.round(value));
    }

    function setFinalCount(el) {
        var target = Number(el.getAttribute('data-count'));
        if (!Number.isFinite(target)) return;
        var text = formatNumber(target);
        el.textContent = text;
        el.setAttribute('aria-label', text);
    }

    function animateCount(el, delay) {
        if (el.getAttribute('data-count-started') === '1') return;
        el.setAttribute('data-count-started', '1');

        var target = Number(el.getAttribute('data-count'));
        if (!Number.isFinite(target)) return;

        var finalText = formatNumber(target);
        el.setAttribute('aria-label', finalText);

        if (reduceMotion || target === 0) {
            el.textContent = finalText;
            return;
        }

        var duration = 1050;
        var startedAt = null;

        function frame(now) {
            if (startedAt === null) startedAt = now;
            var progress = Math.min((now - startedAt) / duration, 1);
            var eased = 1 - Math.pow(1 - progress, 3);
            el.textContent = formatNumber(target * eased);
            if (progress < 1) {
                window.requestAnimationFrame(frame);
            } else {
                el.textContent = finalText;
            }
        }

        window.setTimeout(function () {
            window.requestAnimationFrame(frame);
        }, delay || 0);
    }

    function startCounts(root) {
        var counters = root.querySelectorAll('[data-count]');
        counters.forEach(function (el, index) {
            var reveal = el.closest('.dash-reveal');
            var delay = 0;
            if (reveal) {
                var rawDelay = window.getComputedStyle(reveal).getPropertyValue('--d');
                delay = parseFloat(rawDelay) || 0;
            }
            animateCount(el, delay + index * 60);
        });
    }

    // Live clock in Vietnam time.
    var clockEl = page.querySelector('[data-dash-clock]');
    if (clockEl) {
        var clockFormatter;
        try {
            clockFormatter = new Intl.DateTimeFormat('vi-VN', {
                timeZone: 'Asia/Ho_Chi_Minh',
                hour: '2-digit',
                minute: '2-digit',
                second: '2-digit',
                hour12: false
            });
        } catch (error) {
            clockFormatter = null;
        }

        var tick = function () {
            var now = new Date();
            clockEl.textContent = clockFormatter
                ? clockFormatter.format(now)
                : now.toLocaleTimeString('vi-VN');
        };

        tick();
        window.setInterval(tick, 1000);
    }

    // Scroll reveal + count-up.
    var revealEls = Array.prototype.slice.call(page.querySelectorAll('.dash-reveal'));

    function revealAll() {
        revealEls.forEach(function (el) {
            el.classList.add('is-visible');
        });
        page.querySelectorAll('[data-count]').forEach(setFinalCount);
    }

    if (reduceMotion) {
        revealAll();
    } else if ('IntersectionObserver' in window) {
        var revealObserver = new IntersectionObserver(function (entries, observer) {
            entries.forEach(function (entry) {
                if (!entry.isIntersecting) return;
                entry.target.classList.add('is-visible');
                startCounts(entry.target);
                observer.unobserve(entry.target);
            });
        }, {
            threshold: 0.12,
            rootMargin: '0px 0px -36px 0px'
        });

        revealEls.forEach(function (el) {
            revealObserver.observe(el);
        });

        // Hero is above the fold: start its counters immediately.
        var hero = page.querySelector('.dash-hero');
        if (hero) {
            hero.classList.add('is-visible');
            startCounts(hero);
            revealObserver.unobserve(hero);
        }
    } else {
        revealAll();
    }

    // Soft spotlight following the pointer on KPI cards.
    if (!reduceMotion && window.matchMedia && window.matchMedia('(hover: hover) and (pointer: fine)').matches) {
        var spotlightCards = page.querySelectorAll('.dash-spotlight');
        var pendingCard = null;
        var pendingEvent = null;
        var spotlightFrame = null;

        function applySpotlight() {
            spotlightFrame = null;
            if (!pendingCard || !pendingEvent) return;
            var rect = pendingCard.getBoundingClientRect();
            pendingCard.style.setProperty('--mx', (pendingEvent.clientX - rect.left) + 'px');
            pendingCard.style.setProperty('--my', (pendingEvent.clientY - rect.top) + 'px');
        }

        spotlightCards.forEach(function (card) {
            card.addEventListener('pointermove', function (event) {
                if (event.pointerType !== 'mouse') return;
                pendingCard = card;
                pendingEvent = event;
                if (spotlightFrame === null) {
                    spotlightFrame = window.requestAnimationFrame(applySpotlight);
                }
            });

            card.addEventListener('pointerleave', function () {
                card.style.removeProperty('--mx');
                card.style.removeProperty('--my');
            });
        });
    }

    window.__dashRevealReady = true;
})();
