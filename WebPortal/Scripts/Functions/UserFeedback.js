
var UserFeedback_html;
var UserFeedback_table;
var userFeedbackUserSubDomain = "";
var userFeedbackSearchKey = "WebPortal.UserFeedback.LastSearch";

function userFeedbackRestoreSearch() {
    var search;
    try {
        search = JSON.parse(window.sessionStorage.getItem(userFeedbackSearchKey));
    } catch (error) {
        return;
    }
    if (!search || !search.fromDate || !search.toDate) return;

    $("#infFeedback_FromDate").val(search.fromDate);
    $("#infFeedback_ToDate").val(search.toDate);
    if ($("#tddomainhead").is(":visible")) {
        $("#inffeedback_domain").val(search.subdomain);
    }
    var subdomain = $("#inffeedback_domain").val();
    if (subdomain === "Credit" || subdomain === "Servicing") {
        userFeedbackBindGrid(search.fromDate, search.toDate, subdomain);
    }
}

window.addEventListener("pageshow", function (event) {
    if (event.persisted) userFeedbackRestoreSearch();
});

var userFeedbackStatusField = "FindingStatus";

function userFeedbackHasResponse(row) {
    return String(row[userFeedbackStatusField] || "").trim() !== "" &&
        String(row.UserFeedbackStatusRemark || "").trim() !== "";
}

function userFeedbackShowReport() {

    var FromDate = document.getElementById("infFeedback_FromDate").value;
    var ToDate = document.getElementById("infFeedback_ToDate").value;

    var ddldomain = document.getElementById("inffeedback_domain");
    var subdomain = ddldomain.options[ddldomain.selectedIndex].value;

    if (FromDate == "") {
        alert("please enter From Date.");
        return false;
    }
    if (ToDate == "") {
        alert("please enter To Date.");
        return false;
    }

    if (subdomain !== "Credit" && subdomain !== "Servicing") {
        Swal.fire({ icon: "warning", title: "Select a domain", text: "Choose Credit or Servicing before clicking Show." });
        return false;
    }

    try {
        window.sessionStorage.setItem(userFeedbackSearchKey, JSON.stringify({
            fromDate: FromDate, toDate: ToDate, subdomain: subdomain
        }));
    } catch (error) {
        console.warn("The feedback search could not be saved in this tab.");
    }
    return userFeedbackBindGrid(FromDate, ToDate, subdomain);
}

function userFeedbackBindGrid(FromDate, ToDate, subdomain) {

    $('#load1').show();

    $.ajax({
        type: "POST",
        url: "UserFeedback.aspx/GetAllFeedbackByDateRange_ByUser",
        data: JSON.stringify({
            FromDate: FromDate,
            ToDate: ToDate,
            SubDomain: subdomain
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",

        success: function (response) {

            let result = response.d || {};
            let dataArray = [];

            /*
             * Depending on the .NET configuration, response.d might occasionally
             * be returned as a JSON string.
             */
            if (typeof result === "string") {
                try {
                    result = JSON.parse(result);
                }
                catch (error) {
                    console.error("Invalid JSON response:", error);

                    Swal.fire({
                        icon: "error",
                        title: "Invalid Response",
                        text: "The server returned an invalid response."
                    });

                    return;
                }
            }

            if (!result.Success) {
                console.error("Feedback data request failed:", result.Error || result.Message);
                Swal.fire({
                    icon: "error",
                    title: "Unable to Load Data",
                    text: result.Message ||
                        "An error occurred while loading feedback records."
                });

                return;
            }

            dataArray = Array.isArray(result.GridData)
                ? result.GridData
                : [];

            // Destroy existing DataTable
            if ($.fn.DataTable.isDataTable('#table_InfinityFeedback')) {
                $('#table_InfinityFeedback')
                    .DataTable()
                    .clear()
                    .destroy();
            }

            var columns = userFeedbackBuildColumns(subdomain);

            UserFeedback_table =
                $('#table_InfinityFeedback').DataTable({

                    data: dataArray,

                    dom: 'ftip',
                    destroy: true,
                    processing: true,
                    paging: true,
                    searching: true,
                    ordering: false,
                    autoWidth: false,
                    scrollX: true,
                    scrollCollapse: true,

                    select: {
                        style: 'single'
                    },

                    columns: columns,
                    /*
                    columns: [
                        {
                            data: null,
                            title: "Actions",
                            orderable: false,
                            searchable: false,
                            className: "text-center",
                            width: "60px",

                            render: function (data, type, row) {

                                if (!row.FeedbackID) {
                                    return "";
                                }

                                const feedbackID =
                                    encodeURIComponent(row.FeedbackID);

                                const subDomainCode =
                                    encodeURIComponent(
                                        (subdomain || "").substring(0, 1)
                                    );

                                return `
                            <a class="dropdown-item"
                               target="_blank"
                               href="UserFeedbackStatus.aspx?FID=${feedbackID}&s=${subDomainCode}"
                               title="Edit Feedback">
                                <span style="color:dodgerblue;">
                                    <i class="uil uil-pen"
                                       style="font-size:16px;"></i>
                                </span>
                            </a>`;
                            }
                        },
                        {
                            data: "FeedbackID",
                            title: "FeedbackID",
                            visible: true,
                            defaultContent: ""
                        },
                        {
                            data: "LoanNumber",
                            title: "Loan Number",
                            defaultContent: ""
                        },
                        {
                            data: "Client",
                            title: "Client",
                            defaultContent: ""
                        },
                        {
                            data: "UWName",
                            title: "UW Name",
                            defaultContent: ""
                        },
                        {
                            data: "QCName",
                            title: "QC Name",
                            defaultContent: ""
                        },
                        {
                            data: "DateReviewed",
                            title: "Date Reviewed",
                            defaultContent: ""
                        },
                        {
                            data: "QCDate",
                            title: "QC Date",
                            defaultContent: ""
                        },
                        {
                            data: "Category",
                            title: "Category",
                            defaultContent: ""
                        },
                        {
                            data: "Subcategory",
                            title: "Sub Category",
                            defaultContent: ""
                        },
                        {
                            data: "ErrorField",
                            title: "Error Field",
                            defaultContent: ""
                        },
                        {
                            data: "Screen",
                            title: "Screen",
                            defaultContent: ""
                        },
                        {
                            data: "ErrorType",
                            title: "Error Type",
                            defaultContent: ""
                        },
                        { data: "ErrorType1Name", title: "Error Type 1", defaultContent: "" },
                        { data: "ErrorType2Name", title: "Error Type 2", defaultContent: "" },
                        { data: "ErrorType3Name", title: "Error Type 3", defaultContent: "" },
                        { data: "ErrorType4Name", title: "Error Type 4", defaultContent: "" },
                        { data: "ErrorType5Name", title: "Error Type 5", defaultContent: "" },
                        { data: "ErrorType6Name", title: "Error Type 6", defaultContent: "" },
                        { data: "ErrorType7Name", title: "Error Type 7", defaultContent: "" },
                        { data: "ErrorType8Name", title: "Error Type 8", defaultContent: "" },
                        { data: "ErrorType9Name", title: "Error Type 9", defaultContent: "" },
                        {
                            data: "ErrorType1Name",
                            title: "Error Type 1",
                            defaultContent: ""
                        },
                        {
                            data: "ErrorType2Name",
                            title: "Error Type 2",
                            defaultContent: ""
                        },
                        {
                            data: "ErrorType3Name",
                            title: "Error Type 3",
                            defaultContent: ""
                        },
                        {
                            data: "ErrorType4Name",
                            title: "Error Type 4",
                            defaultContent: ""
                        },
                        {
                            data: "ErrorType5Name",
                            title: "Error Type 5",
                            defaultContent: ""
                        },
                        {
                            data: "ErrorType6Name",
                            title: "Error Type 6",
                            defaultContent: ""
                        },
                        {
                            data: "ErrorType7Name",
                            title: "Error Type 7",
                            defaultContent: ""
                        },
                        {
                            data: "ErrorType8Name",
                            title: "Error Type 8",
                            defaultContent: ""
                        },
                        {
                            data: "ErrorType9Name",
                            title: "Error Type 9",
                            defaultContent: ""
                        },
                        {
                            data: "Finding",
                            title: "Finding",
                            defaultContent: ""
                        },
                        {
                            data: "FeedbackType",
                            title: "Feedback Type",
                            defaultContent: ""
                        },
                        {
                            data: "Severity",
                            title: "Severity",
                            defaultContent: ""
                        },
                        {
                            data: "FeedbackStatus",
                            title: "Feedback Status",
                            defaultContent: ""
                        },
                        {
                            data: "RCA",
                            title: "RCA/Rebuttal Comments",
                            defaultContent: ""
                        },
                        {
                            data: "RebuttalStatus",
                            title: "Onshore Rebuttal Response",
                            defaultContent: "",
                            createdCell: function (cell, value) {
                                var status = (value || "").toString().trim().toLowerCase();
                                if (status === "rebuttal") {
                                    $(cell).addClass("rebuttal-status");
                                }
                                else if (status === "agree") {
                                    $(cell).addClass("agree-status");
                                }
                            }
                        },
                        {
                            data: "RebuttalRemark",
                            title: "Onshore Rebuttal Comments",
                            defaultContent: ""
                        },
                        {
                            data: "FinalStatus",
                            title: "Manager Final Status",
                            defaultContent: ""
                        },
                        {
                            data: "FinalComments",
                            title: "Manager Final Comments",
                            defaultContent: ""
                        },
                        {
                            data: "Source",
                            title: "Source",
                            defaultContent: ""
                        },
                        {
                            data: "FeedbackReceivedDate",
                            title: "Feedback Received Date",
                            defaultContent: ""
                        }
                    ],*/

                    columnDefs: [
                        {
                            targets: '_all',
                            className: 'text-nowrap'
                        }
                    ],

                    createdRow: function (row, data) {
                        if (userFeedbackHasResponse(data)) {
                            $(row).addClass("user-feedback-faded");
                        }

                        const rebuttalStatus =
                            (data.RebuttalStatus || "")
                                .toString()
                                .trim()
                                .toLowerCase();

                        if (rebuttalStatus === "rebuttal") {
                            $(row).addClass("row-rebuttal");
                        }
                        else if (rebuttalStatus === "agree") {
                            $(row).addClass("row-rebuttal");
                        }
                    },

                    buttons: [
                        {
                            extend: 'excelHtml5',
                            title: 'Feedback Details',
                            filename: 'Feedback_Details',
                            autoFilter: true,
                            exportOptions: {
                                columns: ':visible:not(:first-child)'
                            }
                        }
                    ],

                    language: {
                        emptyTable: result.HasExportData
                            ? "No records are available for grid display. Use the Excel export option to view all records."
                            : "No feedback records found.",
                        processing: "Loading feedback records..."
                    },

                    initComplete: function () {
                        $('#load1').hide();
                    }
                });

            /*
             * Case 1:
             * dt_Export contains data, but dt1/grid data is empty.
             */
            if (result.HasExportData && !result.HasGridData) {

                Swal.fire({
                    icon: "info",
                    title: "No Records for Grid Display",
                    html:
                        `<p>${result.Message}</p>` +
                        `<p><strong>Excel records available:</strong> ` +
                        `${result.ExportRecordCount}</p>`,
                    confirmButtonText: "OK"
                });
            }

            /*
             * Case 2:
             * No data is available in either the grid or Excel export.
             */
            else if (!result.HasExportData) {

                Swal.fire({
                    icon: "info",
                    title: "No Data Available",
                    text: result.Message ||
                        "No feedback records are available for the selected criteria.",
                    confirmButtonText: "OK"
                });
            }

            $('#load1').hide();
        },

        error: function (xhr, status, error) {
            console.error("UserFeedback request failed:", xhr.status, status, error);

            var message = "An error occurred while loading feedback records.";
            if (xhr.status === 401)
                message = "Your session has expired. Sign in again and retry.";
            else if (xhr.status === 403)
                message = "The application denied this request before loading feedback. Check your access and any pending mandatory feedback.";
            else if (xhr.status === 404)
                message = "The feedback endpoint was not found. Check that Visual Studio is running the current WebPortal build.";
            else if (xhr.status)
                message += " HTTP status: " + xhr.status + (status === "parsererror" ? " (expected JSON)." : ".");

            Swal.fire({
                icon: "error",
                title: "Unable to Load Data",
                text: message
            });
        },

        complete: function () {
            $('#load1').hide();
        }
    });

    return false;
}

function userFeedbackBuildColumns(subdomain) {
    var isCredit = subdomain === "Credit";
    var columns = [
        {
            data: null, title: "Actions", orderable: false, searchable: false,
            className: "text-center", width: "60px",
            render: function (data, type, row) {
                if (!row.FeedbackID) return "";
                if (userFeedbackHasResponse(row)) {
                    return '<button type="button" class="btn btn-sm btn-light" disabled aria-label="Feedback already submitted"><i class="uil uil-lock" aria-hidden="true"></i> Locked</button>';
                }
                var feedbackID = encodeURIComponent(row.FeedbackID);
                var subDomainCode = encodeURIComponent((subdomain || "").substring(0, 1));
                return '<a class="dropdown-item" href="UserFeedbackStatus.aspx?FID=' +
                    feedbackID + '&s=' + subDomainCode + '" title="Edit Feedback">' +
                    '<span style="color:dodgerblue;"><i class="uil uil-pen" style="font-size:16px;"></i></span></a>';
            }
        },
        { data: "FeedbackID", title: "FeedbackID", visible: true, defaultContent: "" },
        { data: "LoanNumber", title: "Loan Number", defaultContent: "" },
        { data: "Client", title: "Client", defaultContent: "" },    
        { data: userFeedbackStatusField, title: "Feedback Status", defaultContent: "", render: $.fn.dataTable.render.text() },
        { data: "UserFeedbackStatusRemark", title: "Remark", defaultContent: "", render: $.fn.dataTable.render.text() },
        {
            data: "UserFSDate", title: "Date", defaultContent: "",
            render: function (value, type) {
                if (value == null) return "";
                var match = /^\/Date\((-?\d+)(?:[+-]\d{4})?\)\/$/.exec(String(value));
                var date = match ? new Date(Number(match[1])) : new Date(value);
                if (isNaN(date.getTime())) return "";
                return type === "sort" || type === "type" ? date.getTime() : date.toLocaleDateString("en-GB");
            }
        }
    ];

    columns.push(
        { data: "UWName", title: "UW Name", defaultContent: "" },
        { data: "QCName", title: "QC Name", defaultContent: "" },
        { data: "DateReviewed", title: "Date Reviewed", defaultContent: "" },
        { data: "QCDate", title: "QC Date", defaultContent: "" },
        { data: "Category", title: "Category", defaultContent: "" },
        { data: "Subcategory", title: "Sub Category", defaultContent: "" },
        { data: "ErrorField", title: "Error Field", defaultContent: "" },
        { data: "Screen", title: "Screen", defaultContent: "" },
        { data: "ErrorType", title: "Error Type", defaultContent: "" }
    );

    if (isCredit) {
        for (var errorType = 1; errorType <= 9; errorType++) {
            columns.push({ data: "ErrorType" + errorType + "Name", title: "Error Type " + errorType, defaultContent: "" });
        }
    }

    columns.push(
        { data: "Finding", title: "Finding", defaultContent: "" },
        { data: "FeedbackType", title: "Feedback Type", defaultContent: "" },
        { data: "Severity", title: "Severity", defaultContent: "" },
        { data: "RCA", title: "RCA/Rebuttal Comments", defaultContent: "" },
        {
            data: "RebuttalStatus", title: "Onshore Rebuttal Response", defaultContent: "",
            createdCell: function (cell, value) {
                var status = (value || "").toString().trim().toLowerCase();
                if (status === "rebuttal") $(cell).addClass("rebuttal-status");
                else if (status === "agree") $(cell).addClass("agree-status");
            }
        },
        { data: "RebuttalRemark", title: "Onshore Rebuttal Comments", defaultContent: "" },
        { data: "FinalComments", title: "Manager Final Comments", defaultContent: "" },
        { data: "Source", title: "Source", defaultContent: "" },
        { data: "FeedbackReceivedDate", title: "Feedback Received Date", defaultContent: "" }
    );
    return columns;
}

function userFeedbackBindSubdomain() {
    $("#inffeedback_domain").off("change.userFeedback").on("change.userFeedback", userFeedbackClearGrid);
    $.ajax({
        url: "UserFeedback.aspx/GetUserInfo",
        type: "POST",
        dataType: "json",
        contentType: "application/json; charset=utf-8",

        success: function (data) {
            dataArray = JSON.parse(data.d);

            $.each(dataArray, function (data, value) {
                userFeedbackUserSubDomain = blankForNull(value.SubDomain);

                if (userFeedbackUserSubDomain == "Credit" || userFeedbackUserSubDomain == "Servicing") {
                    $("#inffeedback_domain").val(userFeedbackUserSubDomain);
                    document.getElementById("tddomainhead").style.display = "none";
                    // document.getElementById("tddomainrow").style.display = "none";
                }
                else {
                    $("#inffeedback_domain").val("");
                    document.getElementById("tddomainhead").style.display = "";
                    // document.getElementById("tddomainrow").style.display = "";
                }
                userFeedbackClearGrid();
            })
        },
        complete: userFeedbackRestoreSearch
    });
}

function userFeedbackClearGrid() {
    if ($.fn.DataTable.isDataTable('#table_InfinityFeedback')) {
        $('#table_InfinityFeedback').DataTable().clear().destroy();
        $('#table_InfinityFeedback').empty();
    }
}



