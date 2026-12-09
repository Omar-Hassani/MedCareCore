// MedCare — UI behaviours
(function () {
    "use strict";

    // 1) Show TempData toasts
    document.querySelectorAll(".toast").forEach(function (el) {
        bootstrap.Toast.getOrCreateInstance(el).show();
    });

    // 2) Tooltips
    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(function (el) {
        new bootstrap.Tooltip(el);
    });

    // 3) Client-side table search + status filter
    //    <input data-table-search="#tableId">   <select data-table-filter="#tableId">
    //    rows: <tr data-status="Pending">
    function applyFilters(tableSel) {
        var table = document.querySelector(tableSel);
        if (!table) return;
        var search = document.querySelector('[data-table-search="' + tableSel + '"]');
        var filter = document.querySelector('[data-table-filter="' + tableSel + '"]');
        var q = search ? search.value.trim().toLowerCase() : "";
        var status = filter ? filter.value : "";
        var visible = 0;
        table.querySelectorAll("tbody tr[data-row]").forEach(function (tr) {
            var okText = !q || tr.textContent.toLowerCase().indexOf(q) !== -1;
            var okStatus = !status || tr.getAttribute("data-status") === status;
            var show = okText && okStatus;
            tr.classList.toggle("d-none", !show);
            if (show) visible++;
        });
        var empty = table.querySelector("tr[data-no-results]");
        if (empty) empty.classList.toggle("d-none", visible !== 0);
        var counter = document.querySelector('[data-table-count="' + tableSel + '"]');
        if (counter) counter.textContent = visible;
    }
    document.querySelectorAll("[data-table-search],[data-table-filter]").forEach(function (el) {
        var sel = el.getAttribute("data-table-search") || el.getAttribute("data-table-filter");
        el.addEventListener("input", function () { applyFilters(sel); });
        el.addEventListener("change", function () { applyFilters(sel); });
    });

    // 4) Password show/hide
    document.querySelectorAll("[data-password-toggle]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            var input = document.querySelector(btn.getAttribute("data-password-toggle"));
            if (!input) return;
            var show = input.type === "password";
            input.type = show ? "text" : "password";
            btn.querySelector("i").className = show ? "bi bi-eye-slash" : "bi bi-eye";
        });
    });

    // 5) File drop zones: show the chosen file name
    document.querySelectorAll(".file-drop").forEach(function (zone) {
        var input = zone.querySelector('input[type="file"]');
        var label = zone.querySelector(".file-name");
        if (!input) return;
        ["dragenter", "dragover"].forEach(function (e) { zone.addEventListener(e, function () { zone.classList.add("dragover"); }); });
        ["dragleave", "drop"].forEach(function (e) { zone.addEventListener(e, function () { zone.classList.remove("dragover"); }); });
        input.addEventListener("change", function () {
            if (label) label.textContent = input.files.length ? "📎 " + input.files[0].name : "";
        });
    });

    // 6) Prevent double submit
    document.querySelectorAll("form").forEach(function (form) {
        form.addEventListener("submit", function () {
            if (window.jQuery && jQuery(form).data("validator") && !jQuery(form).valid()) return;
            var btn = form.querySelector('button[type="submit"][data-loading]');
            if (btn) {
                btn.disabled = true;
                btn.innerHTML = '<span class="spinner-border spinner-border-sm"></span> ' + btn.getAttribute("data-loading");
            }
        });
    });
})();
