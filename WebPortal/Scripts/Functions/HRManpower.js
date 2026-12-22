

function Bind_ManpowerTabs() {
    var $tabs = $('#MA_manpowerTab .hrmr-sheet-tab');
    var $views = $('#MA_manpowerTab .hrmr-view');

    $tabs.off('click.MA').on('click.MA', function () {
        var viewName = $(this).attr('data-view');
        var $view = $('#MA_hrmr-view-' + viewName);
        if (!$view.length) return;

        $tabs.removeClass('active').attr('aria-selected', 'false');
        $(this).addClass('active').attr('aria-selected', 'true');
        $views.removeClass('active');
        $view.addClass('active');

        if (viewName === 'current' && $.fn.DataTable.isDataTable('#MA_table_hrmrCurrent')) {
            $('#MA_table_hrmrCurrent').DataTable().columns.adjust().draw(false);
        }
    });
}

function Bind_SummaryGrid() { //(Month, Year) {

    verifyBillingSummaryRequest = $.ajax({
        url: "ManpowerAnalysis.aspx/GetAllManpowerData",
        type: "POST",
        // data: JSON.stringify({ Month: Month, Year: Year }),
        dataType: "json",
        contentType: "application/json; charset=utf-8",

        success: function (data) {

            var dataArray = JSON.parse(data.d);


            if ($.fn.DataTable.isDataTable('#MA_table_hrmrCurrent')) {
                $('#MA_table_hrmrCurrent').DataTable().clear().destroy();
            }

            $('#MA_table_hrmrCurrent').DataTable({
                dom: 't',
                data: dataArray,
                scrollX: true,
                paging: true,
                autoWidth: true,
                processing: true,
                ordering: false,
                serverSide: false,

                columns: [
                    { data: "SrNo" },
                    { data: "Code" },
                    { data: "FullName" },
                    { data: "PsuedoName" },
                    { data: "Gender" },
                    { data: "BranchName" },
                    { data: "DomainName" },
                    { data: "SubDomain" },
                    { data: "DepartmentName" },
                    { data: "DesignationName" },
                    { data: "ReportingManager" },
                    { data: "JoiningDate" },
                    { data: "DateOfBirth" },
                    { data: "LatestLoginDate" },
                    { data: "DomainHeadName" },
                    { data: "LocationHeadName" },
                    { data: "EmpStatus" },
                    { data: "JobType" },
                    { data: "ResignationDate" },
                    { data: "LastWorkingDate" },
                    { data: "AttendancePerc" },
                    { data: "TotalLeaves" },
                    { data: "ExitRemark" }
                ],
                columnDefs: [
                    {
                        targets: "_all",
                        className: "col-border text-center"
                    }
                ],
                initComplete: function () {

                    $('#load1').hide();
                }
            });
        },

        error: function (error) {
            $('#load1').hide();

            if (error.statusText === 'abort') {
                return;
            }

            $('#MA_table_hrmrCurrent tbody').html('<tr><td colspan="23" class="summary-empty">Unable to load current manpower data. Please refresh or contact support.</td></tr>');
            alert('Error: ' + error.responseText);
        },

        complete: function () {

        }
    });
    return false;
}
