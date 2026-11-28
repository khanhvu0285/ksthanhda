// @ts-nocheck
(function () {
    const printBtn = document.getElementById('btnPrintBaoCao');
    if (printBtn) {
        printBtn.addEventListener('click', function () {
            window.print();
        });
    }

    const activeTabInput = document.getElementById('bcActiveTabInput');
    document.querySelectorAll('#baoCaoTabs button[data-tabkey]').forEach(function (tabBtn) {
        tabBtn.addEventListener('shown.bs.tab', function () {
            if (activeTabInput) {
                activeTabInput.value = tabBtn.dataset.tabkey || 'spotcheck';
            }
        });
    });
})();
