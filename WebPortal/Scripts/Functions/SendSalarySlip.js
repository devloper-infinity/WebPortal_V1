(function ($) {
    'use strict';

    var monthNames = ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];
    var selected = Object.create(null);
    var pendingTable = null;
    var sentTable = null;
    var loadedPeriod = null;
    var processing = false;

    function apiUrl(method) {
        var endpoint = $('#salarySlipStatus').attr('data-endpoint') || 'SendSalarySlip.aspx/';
        return endpoint + method;
    }

    function escapeHtml(value) {
        return String(value == null ? '' : value).replace(/[&<>"']/g, function (ch) {
            return ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[ch];
        });
    }

    function responseData(response) {
        return response && Object.prototype.hasOwnProperty.call(response, 'd') ? response.d : response;
    }

    function ajax(method, data) {
        return $.ajax({
            type: 'POST',
            url: apiUrl(method),
            data: JSON.stringify(data),
            contentType: 'application/json; charset=utf-8',
            dataType: 'json'
        }).then(responseData);
    }

    function showError(message) {
        Swal.fire({ icon: 'error', title: 'Unable to continue', text: message || 'Please try again or contact support.' });
    }

    function updateSelectionUi() {
        var count = Object.keys(selected).length;
        $('#salarySlipPendingCount').text('Total records: ' + (pendingTable ? pendingTable.rows().count() : 0) + ' | Selected: ' + count);
        $('#salarySlipSend').prop('disabled', count === 0 || processing);
        if (pendingTable) {
            var pageRows = pendingTable.rows().data().toArray();
            $('#salarySlipSelectAll').prop('checked', pageRows.length > 0 && pageRows.every(function (row) { return !!selected[row.code]; }));
        }
    }

    function initTables(data) {

        selected = Object.create(null);
        if (pendingTable) { pendingTable.destroy(); $('#salarySlipPendingTable tbody').empty(); }
        if (sentTable) { sentTable.destroy(); $('#salarySlipSentTable tbody').empty(); }

        pendingTable = $('#salarySlipPendingTable').DataTable({
            data: data.pending || [],
            ordering: false,
            scrollX: true,
            scrollY: '55vh',
            scrollCollapse: true,
            pageLength: 35,
            autoWidth: false,
            fixedHeader: true,
            dom: 'Bfrtip',
            buttons: [{ extend: 'excelHtml5', text: 'Export Excel', title: 'Pending Salary Slips', exportOptions: { columns: [1, 2, 3, 4] } }],
            columns: [
                { data: null, orderable: false, searchable: false, render: function (_v, _t, row) {
                    return '<input type="checkbox" class="salary-slip-row-select" data-code="' + escapeHtml(row.code) + '" ' + (selected[row.code] ? 'checked' : '') + ' aria-label="Select employee" />';
                } },
                { data: 'serial' }, { data: 'code' },
                { data: 'name', width: '170px', createdCell: function (cell, value) { $(cell).attr('title', value || ''); } },
                { data: 'email' }
            ],
            drawCallback: function () {
                $('#salarySlipPendingTable .salary-slip-row-select').each(function () {
                    var code = $(this).attr('data-code');
                    $(this).prop('checked', !!selected[code]);
                });
                updateSelectionUi();
            },
            language: { emptyTable: 'No pending employees for the selected period.' }
        });

        sentTable = $('#salarySlipSentTable').DataTable({
            data: data.sent || [],
            ordering: false,
            scrollX: true,
            scrollY: '55vh',
            scrollCollapse: true,
            pageLength: 35,
            autoWidth: false,
            fixedHeader: true,
            dom: 'Bfrtip',
            buttons: [{ extend: 'excelHtml5', text: 'Export Excel', title: 'Salary Slips Sent', exportOptions: { columns: [0, 1, 2, 3, 4] } }],
            columns: [
                { data: 'serial' }, { data: 'code' },
                { data: 'name', width: '180px', createdCell: function (cell, value) { $(cell).attr('title', value || ''); } },
                { data: 'emailID', width: '220px', createdCell: function (cell, value) { $(cell).attr('title', value || ''); } },
                { data: 'sentDate' }
            ],
            language: { emptyTable: 'No salary slips recorded as sent for the selected period.' }
        });
        $('#salarySlipSentCount').text('Total records: ' + sentTable.rows().count());
        updateSelectionUi();
    }

    function loadRecords() {
        var month = $('#salarySlipMonth').val();
        var year = parseInt($('#salarySlipYear').val(), 10);
        if (!month || !year) { showError('Select both a month and year.'); return; }
        loadedPeriod = { month: month, year: year };
        selected = Object.create(null);
        $('#salarySlipShow').prop('disabled', true);
        Swal.fire({ title: 'Loading salary slip records', allowOutsideClick: false, allowEscapeKey: false, didOpen: function () { Swal.showLoading(); } });
        ajax('LoadRecords', loadedPeriod).done(function (data) {
            Swal.close();
            initTables(data || {});
        }).fail(function () {
            Swal.close();
            showError('Salary slip records could not be loaded.');
        }).always(function () { $('#salarySlipShow').prop('disabled', false); });
    }

    function processSelected() {
        var codes = Object.keys(selected);
        if (!loadedPeriod || !codes.length || processing) return;
        Swal.fire({
            icon: 'question', title: 'Send salary slips?',
            text: 'Send ' + codes.length + ' salary slip(s) for ' + loadedPeriod.month + ' ' + loadedPeriod.year + '?',
            showCancelButton: true, confirmButtonText: 'Send', cancelButtonText: 'Cancel'
        }).then(function (answer) { if (answer.isConfirmed) beginProcessing(codes); });
    }

    function beginProcessing(codes) {
        processing = true;
        updateSelectionUi();
        var totals = { sent: 0, emailFailed: 0, insertFailed: 0, other: 0 };
        var index = 0;
        Swal.fire({
            title: 'Sending salary slips', html: '<div id="swal-progress"></div>', allowOutsideClick: false, allowEscapeKey: false,
            didOpen: function () { Swal.showLoading(); updateProgress(); }
        });

        function updateProgress() {
            var processed = totals.sent + totals.emailFailed + totals.insertFailed + totals.other;
            $('#swal-progress').html('<div style="text-align:left">Total selected: ' + codes.length + '<br>Processed: ' + processed + '<br>Successfully sent: ' + totals.sent + '<br>Email failures: ' + totals.emailFailed + '<br>Database insertion failures: ' + totals.insertFailed + '<br>Remaining: ' + (codes.length - processed) + '</div>');
        }

        function next() {
            if (index >= codes.length) { finish(); return; }
            var code = codes[index++];
            ajax('ProcessEmployee', { code: code, month: loadedPeriod.month, year: loadedPeriod.year }).done(function (result) {
                if (result.status === 'sent') totals.sent++;
                else if (result.status === 'emailFailed') totals.emailFailed++;
                else if (result.status === 'emailSentInsertFailed') totals.insertFailed++;
                else totals.other++;
            }).fail(function () { totals.other++; }).always(function () { updateProgress(); window.setTimeout(next, 0); });
        }

        function finish() {
            processing = false;
            selected = Object.create(null);
            Swal.close();
            loadRecordsAfterProcessing(totals);
        }

        next();
    }

    function loadRecordsAfterProcessing(totals) {
        ajax('LoadRecords', loadedPeriod).done(function (data) { initTables(data || {}); }).always(function () {
            Swal.fire({
                icon: totals.insertFailed || totals.emailFailed || totals.other ? 'warning' : 'success',
                title: 'Salary slip processing complete',
                html: 'Selected: ' + (totals.sent + totals.emailFailed + totals.insertFailed + totals.other) +
                    '<br>Successfully sent: ' + totals.sent + '<br>Email failures: ' + totals.emailFailed +
                    '<br>Database insertion failures: ' + totals.insertFailed + '<br>Other results: ' + totals.other
            });
            updateSelectionUi();
        });
    }

    $(function () {
        monthNames.forEach(function (month) { $('#salarySlipMonth').append($('<option/>', { value: month, text: month })); });
        var now = new Date().getFullYear();
        for (var year = now; year >= now - 2; year--) $('#salarySlipYear').append($('<option/>', { value: year, text: year }));

        $('#salarySlipShow').on('click', loadRecords);
        $('#salarySlipSend').on('click', processSelected);
        $('#salarySlipPendingTable').on('change', '.salary-slip-row-select', function () {
            var code = $(this).attr('data-code');
            if (this.checked) selected[code] = true; else delete selected[code];
            updateSelectionUi();
        });
        $('#salarySlipSelectAll').on('change', function () {
            if (!pendingTable) return;
            pendingTable.rows().data().each(function (row) {
                if ($('#salarySlipSelectAll').prop('checked')) selected[row.code] = true; else delete selected[row.code];
            });
            pendingTable.draw(false);
        });

        $(document).on('shown.bs.tab', '.salary-slip-tabs a[data-toggle="tab"]', function () {
            $.fn.dataTable.tables({ visible: true, api: true }).columns.adjust();
            if (pendingTable) pendingTable.columns.adjust();
            if (sentTable) sentTable.columns.adjust();
        });
    });
}(jQuery));
