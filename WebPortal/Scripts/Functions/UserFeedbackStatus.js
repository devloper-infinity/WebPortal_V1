(function ($) {
    'use strict';
    var submitting = false;

    function field(id) { var el = document.getElementById(id); return el ? (el.value || '').trim() : ''; }
    function set(id, value) { var el = document.getElementById(id); if (el) el.value = value == null ? '' : String(value); }
    function text(value) { return value == null ? '' : String(value); }
    function displayDate(value) {
        var raw = text(value);
        var ticks = /\/Date\((\d+)\)\//.exec(raw);
        var date = ticks ? new Date(parseInt(ticks[1], 10)) : new Date(raw);
        if (!raw || isNaN(date.getTime())) return raw;
        return ('0' + (date.getMonth() + 1)).slice(-2) + '/' + ('0' + date.getDate()).slice(-2) + '/' + date.getFullYear();
    }
    function showError(message) { return Swal.fire({ icon: 'warning', title: 'Validation', text: message }); }

    function bindRecord() {
        var raw = field('hfFeedbackRecord');
        var rows;
        try { rows = JSON.parse(raw || '[]'); }
        catch (e) { Swal.fire({ icon: 'error', title: 'Unable to load feedback', text: 'The feedback details could not be read. Return to the list and retry.' }); return; }
        if (!rows || rows.length !== 1) { Swal.fire({ icon: 'error', title: 'Feedback unavailable', text: 'The requested feedback record was not found.' }); return; }
        var row = rows[0];
        set('infFeedback_LoanNo', row.LoanNumber);
        set('infFeedback_Client', row.Client);
        set('infFeedback_UWName', text(row.UWName).toUpperCase());
        set('infFeedback_QCName', text(row.QCName).toUpperCase());
        set('infFeedback_DateReviewed', row.DateReviewed);
        set('infFeedback_QcDate', row.QCDate);
        set('infFeedback_Category', row.Category);
        set('infFeedback_SubCategory', row.Subcategory);
        set('infFeedback_ErrorField', row.ErrorField);
        set('infFeedback_Screen', row.Screen);
        set('infFeedback_ErrorType', row.ErrorType);
        set('infFeedback_FeedbackType', row.FeedbackType);
        set('infFeedback_Severity', row.Severity);
        set('infFeedback_FeedbackStatus', row.FeedbackStatus);
        set('infFeedback_Source', row.Source);
        set('infFeedback_Finding', row.Finding);
        set('infFeedback_RCA', row.UserFeedbackStatusRemark == null ? row.Remark : row.UserFeedbackStatusRemark);
        set('infFeedback_onshore_Response', row.RebuttalStatus);
        set('infFeedback_OnshoreRebutalComments', row.RebuttalRemark);
        set('infFeedback_finalStatus', row.FinalStatus);
        set('infFeedback_FinalComments', row.FinalRemark || row.FinalComments);
        set('infFeedback_FeedbackRecDate', displayDate(row.FDate || row.FeedbackReceivedDate));
        var isOnshoreReviewer = field('hfIsOnshoreReviewer') === '1';
        var onshoreResponse = text(row.RebuttalStatus);
        if (isOnshoreReviewer && (onshoreResponse === 'Agree' || onshoreResponse === 'Rebuttal')) {
            $('#onshoreConclusionSection').show();
        } else {
            $('#onshoreConclusionSection').hide();
        }
        toggleSeverityDependentFields();
    }

    function toggleSeverityDependentFields() {
        var severity = field('infFeedback_Severity');
        var isNoError = severity.toLowerCase() === 'no error';
        $('.inf-severity-dependent').toggle(!isNoError);
        $('.inf-feedback-status-field').prop('hidden', false);
    }

    function serializeHistory(raw) {
        try { return typeof raw === 'string' ? JSON.parse(raw || '[]') : (raw || []); }
        catch (e) { return []; }
    }

    function bindHistory() {
        var id = parseInt(field('hfFeedbackID'), 10);
        var subdomain = field('hfSubdomain');
        $.ajax({
            url: 'UserFeedbackStatus.aspx/GetFeedbackHistory', type: 'POST',
            data: JSON.stringify({ feedbackId: id, subdomain: subdomain }),
            contentType: 'application/json; charset=utf-8', dataType: 'json'
        }).done(function (response) {
            var rows = serializeHistory(response.d);
            if ($.fn.DataTable.isDataTable('#table_feedbackHistory')) $('#table_feedbackHistory').DataTable().destroy();
            $('#table_feedbackHistory').DataTable({
                data: rows, dom: 't', paging: false, searching: false, info: false, ordering: false,
                autoWidth: false, columns: [
                    { data: null, title: 'Sr. No.', className: 'text-center', render: function (d, t, r, m) { return m.row + 1; } },
                    { data: 'UW Name', title: 'UW Name', defaultContent: '' },
                    { data: 'QC Name', title: 'QC Name', defaultContent: '' },
                    { data: 'Date Reviewed', title: 'Date Reviewed', defaultContent: '' },
                    { data: 'QC Date', title: 'QC Date', defaultContent: '' },
                    { data: 'Category', title: 'Category', defaultContent: '' },
                    { data: 'Sub category', title: 'Sub Category', defaultContent: '' },
                    { data: 'Error Field', title: 'Error Field', defaultContent: '' },
                    { data: 'Screen', title: 'Screen', defaultContent: '' },
                    { data: 'Error Type', title: 'Error Type', defaultContent: '' },
                    { data: 'Finding', title: 'Finding', defaultContent: '' },
                    { data: 'Feedback Type', title: 'Feedback Type', defaultContent: '' },
                    { data: 'Severity', title: 'Severity', defaultContent: '' },
                    { data: 'RCA', title: 'Remark', defaultContent: '' },
                    { data: 'Finding Status', title: 'Feedback Status', defaultContent: '' },
                    { data: 'UpdatedByName', title: 'Updated By', defaultContent: '' },
                    { data: 'UpdatedDate', title: 'Updated Date', defaultContent: '' }
                ], language: { emptyTable: 'No feedback records found.' }
            });
        }).fail(function () {
            Swal.fire({ icon: 'error', title: 'History unavailable', text: 'Feedback was loaded, but history could not be retrieved.' });
        });
    }

    function ufs_submit() {
        if (submitting) return false;
        var feedbackStatus = field('infFeedback_FeedbackStatus');
        var severity = field('infFeedback_Severity');
        if (feedbackStatus !== 'Agree' && feedbackStatus !== 'Disagree') { showError('Select Agree or Disagree for Feedback Status.').then(function () { $('#infFeedback_FeedbackStatus').trigger('focus'); }); return false; }
        if (severity.toLowerCase() !== 'no error' && !field('infFeedback_RCA')) {
            showError('Enter Remark.').then(function () { $('#infFeedback_RCA').trigger('focus'); });
            return false;
        }

        var payload = {
            feedbackId: parseInt(field('hfFeedbackID'), 10),
            subdomain: field('hfSubdomain'),
            feedbackStatus: feedbackStatus,
            remark: field('infFeedback_RCA')
        };
        if (!payload.feedbackId || (payload.subdomain !== 'C' && payload.subdomain !== 'S')) { showError('The feedback reference is invalid. Reload the page and retry.'); return false; }
        if (payload.subdomain !== 'C') {
            showError('Saving feedback status is currently available only for Credit records.');
            return false;
        }

        submitting = true;
        $('#btnSubmitFeedback').prop('disabled', true);
        Swal.fire({ title: 'Saving feedback…', text: 'Please wait while the feedback record is saved.', allowOutsideClick: false, allowEscapeKey: false, didOpen: function () { Swal.showLoading(); } });
        $.ajax({ url: 'UserFeedbackStatus.aspx/SubmitFeedback', type: 'POST', data: JSON.stringify(payload), contentType: 'application/json; charset=utf-8', dataType: 'json' })
            .done(function (response) {
                var result = response && response.d;
                Swal.close();
                if (result && result.Success) {
                    Swal.fire({ icon: 'success', title: 'Saved', text: result.Message, confirmButtonText: 'OK', allowOutsideClick: false }).then(function () { window.location.href = 'UserFeedback.aspx'; });
                } else {
                    submitting = false;
                    $('#btnSubmitFeedback').prop('disabled', false);
                    Swal.fire({ icon: 'error', title: 'Save failed', text: result && result.Message ? result.Message : 'Unable to save feedback. Your entries are still available.' });
                }
            }).fail(function () {
                submitting = false;
                $('#btnSubmitFeedback').prop('disabled', false);
                Swal.close();
                Swal.fire({ icon: 'error', title: 'Save failed', text: 'Unable to save feedback. Your entries are still available; please retry.' });
            });
        return false;
    }

    window.ufs_submit = ufs_submit;
    $(function () {
        bindRecord();
        bindHistory();
        $('#infFeedback_Severity').on('change.ufs', toggleSeverityDependentFields);
    });
})(jQuery);
