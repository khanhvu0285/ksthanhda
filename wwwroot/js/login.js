(function () {
    'use strict';

    var root = document.querySelector('.login-page');
    if (!root) return;

    // Hiện / ẩn mật khẩu
    root.querySelectorAll('[data-password-toggle]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var field = btn.closest('.login-password');
            var input = field ? field.querySelector('input') : null;
            if (!input) return;

            var show = input.type === 'password';
            input.type = show ? 'text' : 'password';
            btn.classList.toggle('is-revealed', show);
            btn.setAttribute('aria-pressed', show ? 'true' : 'false');
            btn.setAttribute('aria-label', show ? 'Ẩn mật khẩu' : 'Hiện mật khẩu');
            input.focus({ preventScroll: true });
        });
    });

    // Trạng thái đang gửi form
    var form = root.querySelector('.login-form');
    var submit = form ? form.querySelector('.login-submit') : null;

    if (form && submit) {
        form.addEventListener('submit', function () {
            if (window.jQuery) {
                var validator = window.jQuery(form).data('validator');
                if (validator && !window.jQuery(form).valid()) return;
            }

            if (typeof form.checkValidity === 'function' && !form.checkValidity()) return;

            submit.classList.add('is-loading');
            submit.setAttribute('aria-busy', 'true');
            submit.disabled = true;
        });

        window.addEventListener('pageshow', function () {
            submit.classList.remove('is-loading');
            submit.removeAttribute('aria-busy');
            submit.disabled = false;
        });
    }
})();
