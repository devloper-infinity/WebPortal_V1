<%@ Page Title="" Language="C#" MasterPageFile="~/Accounts/Accounts.Master" AutoEventWireup="true" CodeBehind="SalarySlipMaster.aspx.cs" Inherits="WebPortal.Accounts.SalarySlipMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .salary-slip-status-page .salary-slip-card {
            background: #fff;
            border: 1px solid #d8e3ef;
            border-radius: 12px;
            padding: 20px;
            margin-bottom: 18px;
            box-shadow: 0 5px 18px rgba(21,55,87,.05);
        }

            .salary-slip-status-page .salary-slip-card h2 {
                font-size: 20px;
                color: #123c63;
                margin: 0 0 16px;
            }

        .salary-slip-status-page .salary-slip-filters {
            display: flex;
            gap: 12px;
            align-items: end;
            flex-wrap: wrap;
        }

            .salary-slip-status-page .salary-slip-filters .form-group {
                min-width: 180px;
                margin: 0;
            }

            .salary-slip-status-page .salary-slip-filters label {
                font-size: 12px;
                text-transform: uppercase;
                color: #52677b;
                display: block;
                margin-bottom: 5px;
            }

            .salary-slip-status-page .salary-slip-filters select,
            .salary-slip-status-page .salary-slip-filters button {
                height: 40px;
                border-radius: 7px;
            }

        .salary-slip-status-page .salary-slip-count {
            font-size: 13px;
            color: #52677b;
            margin: 8px 0 10px;
        }

        .salary-slip-status-page .salary-slip-tables {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 18px;
            align-items: start;
        }

        .salary-slip-status-page .salary-slip-table-card {
            min-width: 0;
            margin-bottom: 0;
        }

        .salary-slip-status-page .salary-slip-table-wrap {
            min-width: 0;
            overflow: hidden;
        }

        .salary-slip-status-page .dataTables_wrapper {
            width: 100%;
            min-width: 0;
        }

        .salary-slip-status-page .dataTables_filter input {
            max-width: 145px;
        }

        .salary-slip-status-page .salary-slip-table {
            width: 100% !important;
            min-width: 760px;
        }

            .salary-slip-status-page .salary-slip-table thead th {
                position: sticky;
                top: 0;
                background: #0d3559;
                color: #fff;
                z-index: 1;
                white-space: nowrap;
                text-align: left !important;
            }

            .salary-slip-status-page .salary-slip-table td {
                vertical-align: middle;
            }

        #salarySlipPendingTable th:nth-child(4), #salarySlipPendingTable td:nth-child(4),
        #salarySlipSentTable th:nth-child(3), #salarySlipSentTable td:nth-child(3) {
            max-width: 150px;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
        }

        .salary-slip-status-page .salary-slip-warning {
            color: #a04d00;
            font-weight: 600;
        }

        .salary-slip-status-page .dt-buttons {
            margin-bottom: 8px;
        }

        .salary-slip-status-page .dt-button {
            border: 0 !important;
            border-radius: 7px !important;
            background: linear-gradient(110deg,#ffb47b,#ff6689) !important;
            color: #173954 !important;
            font-weight: 700 !important;
            padding: 8px 16px !important;
        }

        @media(max-width: 600px) {
            .salary-slip-status-page .salary-slip-tables {
                grid-template-columns: minmax(0, 1fr);
            }

            .salary-slip-status-page .salary-slip-card {
                padding: 14px;
            }

            .salary-slip-status-page .salary-slip-filters .form-group,
            .salary-slip-status-page .salary-slip-filters button {
                width: 100%;
            }
        }

        .salary-slip-tabs {
            margin-bottom: 16px;
        }

            .salary-slip-tabs .nav-link {
                font-weight: 600;
            }

        .salary-slip-header-wrap {
            margin-bottom: 18px;
        }

        .salary-slip-page-header {
            position: relative;
            isolation: isolate;
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 28px;
            min-height: 100px;
            padding: 10px 15px;
            overflow: hidden;
            border: 1px solid rgba(255, 255, 255, .2);
            border-radius: 18px;
            color: #fff;
            background: linear-gradient(112deg, #102d43 0%, #155b78 45%, #244bd1 100%);
            box-shadow: 0 16px 38px rgba(18, 48, 83, .22);
        }

            .salary-slip-page-header:before,
            .salary-slip-page-header:after {
                position: absolute;
                z-index: -1;
                content: "";
                pointer-events: none;
            }

            .salary-slip-page-header:before {
                top: -190px;
                right: 8%;
                width: 390px;
                height: 390px;
                border: 1px solid rgba(255, 255, 255, .13);
                border-radius: 50%;
                box-shadow: 0 0 0 34px rgba(255,255,255,.025), 0 0 0 70px rgba(255,255,255,.02);
            }

            .salary-slip-page-header:after {
                top: -70px;
                right: 25%;
                width: 240px;
                height: 240px;
                border-radius: 50%;
                background: radial-gradient(circle, rgba(80, 185, 220, .2), rgba(80, 185, 220, 0) 70%);
            }

        .salary-slip-header-main {
            display: flex;
            align-items: center;
            gap: 20px;
            min-width: 0;
        }

        .salary-slip-header-copy {
            min-width: 0;
        }

        .salary-slip-header-eyebrow {
            display: flex;
            align-items: center;
            gap: 8px;
            margin-bottom: 5px;
            color: rgba(228, 243, 255, .82);
            font-size: 10px;
            font-weight: 700;
            letter-spacing: 1.7px;
            text-transform: uppercase;
        }

            .salary-slip-header-eyebrow:before {
                width: 17px;
                height: 2px;
                border-radius: 2px;
                background: #6ee7d2;
                content: "";
            }

        .salary-slip-page-header-icon {
            display: grid;
            place-items: center;
            flex: 0 0 60px;
            width: 60px;
            height: 60px;
            border: 1px solid rgba(255, 255, 255, .28);
            border-radius: 19px;
            background: linear-gradient(145deg, rgba(255,255,255,.2), rgba(255,255,255,.07));
            box-shadow: inset 0 1px 0 rgba(255,255,255,.18), 0 8px 20px rgba(4,20,45,.16);
            color: #fff;
            font-size: 23px;
        }

        .salary-slip-page-header h1 {
            margin: 0;
            color: #fff;
            font-size: 25px;
            font-weight: 700;
            line-height: 1.12;
            letter-spacing: -.35px;
        }

        .salary-slip-header-subtitle {
            margin: 7px 0 0;
            color: rgba(239, 247, 255, .82);
            font-size: 13px;
            line-height: 1.4;
        }

        .salary-slip-header-summary {
            position: relative;
            z-index: 1;
            flex: 0 0 auto;
            min-width: 235px;
            padding: 13px 16px;
            border: 1px solid rgba(255,255,255,.2);
            border-radius: 13px;
            background: rgba(8, 28, 61, .2);
            box-shadow: inset 0 1px 0 rgba(255,255,255,.08);
            backdrop-filter: blur(8px);
        }

        .salary-slip-header-summary-label {
            margin-bottom: 8px;
            color: rgba(221, 239, 255, .72);
            font-size: 9px;
            font-weight: 700;
            letter-spacing: 1.3px;
            text-transform: uppercase;
        }

        .salary-slip-header-summary-items {
            display: flex;
            flex-wrap: wrap;
            gap: 7px;
        }

            .salary-slip-header-summary-items span {
                display: inline-flex;
                align-items: center;
                gap: 6px;
                padding: 6px 8px;
                border: 1px solid rgba(255,255,255,.13);
                border-radius: 7px;
                background: rgba(255,255,255,.09);
                color: #fff;
                font-size: 10px;
                font-weight: 600;
                white-space: nowrap;
            }

            .salary-slip-header-summary-items i {
                color: #85eadb;
                font-size: 10px;
            }

        @media(max-width: 760px) {
            .salary-slip-page-header {
                align-items: flex-start;
                flex-direction: column;
                gap: 16px;
                padding: 21px;
            }

            .salary-slip-header-summary {
                min-width: 0;
                width: 100%;
            }

            .salary-slip-page-header:before {
                right: -220px;
            }
        }

        @media(max-width: 600px) {
            .salary-slip-header-wrap {
                padding: 12px 10px 14px;
            }

            .salary-slip-page-header {
                min-height: 0;
                gap: 16px;
                padding: 18px;
                border-radius: 15px;
            }

            .salary-slip-header-main {
                gap: 14px;
            }

            .salary-slip-page-header-icon {
                flex-basis: 48px;
                width: 48px;
                height: 48px;
                border-radius: 15px;
            }

            .salary-slip-page-header h1 {
                font-size: 23px;
            }

            .salary-slip-header-subtitle {
                font-size: 12px;
            }
        }

        .dashboard-card {
            color: white;
            border-radius: 10px;
        }

            .dashboard-card h6 {
                font-size: 14px;
                opacity: .9;
            }

            .dashboard-card h3 {
                font-weight: 700;
            }

        .card {
            border-radius: 10px;
        }

        #table_SalaryMaster tbody tr:hover {
            background: #f4f7ff;
        }

        table.dataTable thead th {
            white-space: nowrap;
        }
    </style>

    <link rel="stylesheet" href="../plugins/sweetalert2/sweetalert2.min.css" />
    <script src="../plugins/sweetalert2/sweetalert2.all.min.js"></script>
    <script src="../Scripts/Functions/SendSalarySlip.js?v=2"></script>

    <style>
        @media print {

            #tblslip {
                border: 4px double #000 !important;
            }

                #tblslip td {
                    border: 1px solid black;
                }
        }

        #tblslip {
            border: double 4px #000;
            padding: 12px;
            font-size: 12px;
            margin: auto;
        }

        #popUpSalarySlip .modal-dialog {
            margin: 10px auto;
            max-width: 1120px;
            width: calc(100vw - 24px);
        }

        #popUpSalarySlip .modal-content {
            background: #f3f6f8;
            border: 0;
            border-radius: 8px;
            box-shadow: 0 24px 60px rgba(15, 23, 42, 0.28);
            overflow: hidden;
        }

        #popUpSalarySlip .modal-header {
            align-items: center;
            background: linear-gradient(135deg, #164e63 0%, #1d4ed8 100%);
            border-bottom: 0;
            color: #fff;
            padding: 12px 18px;
        }

        #popUpSalarySlip .modal-title {
            align-items: center;
            color: #fff;
            display: flex;
            font-size: 20px;
            font-weight: 700;
            gap: 12px;
            line-height: 1.2;
            margin: 0;
        }

            #popUpSalarySlip .modal-title:before {
                background: radial-gradient(circle at 25px 15px, #fff 0 3.5px, transparent 4px), radial-gradient(circle at 14px 33px, #fff 0 3.5px, transparent 4px), radial-gradient(circle at 25px 33px, #fff 0 3.5px, transparent 4px), radial-gradient(circle at 36px 33px, #fff 0 3.5px, transparent 4px), linear-gradient(#fff, #fff) 24px 18px / 2px 10px no-repeat, linear-gradient(#fff, #fff) 11px 27px / 28px 2px no-repeat, linear-gradient(#fff, #fff) 13px 27px / 2px 7px no-repeat, linear-gradient(#fff, #fff) 24px 27px / 2px 7px no-repeat, linear-gradient(#fff, #fff) 35px 27px / 2px 7px no-repeat, rgba(255, 255, 255, 0.16);
                border: 1px solid rgba(255, 255, 255, 0.22);
                border-radius: 18px;
                content: "";
                display: inline-block;
                flex-shrink: 0;
                height: 44px;
                width: 44px;
            }

        #popUpSalarySlip .salary-slip-close {
            background: rgba(255, 255, 255, 0.96) !important;
            border: 1px solid rgba(255, 255, 255, 0.96) !important;
            color: #17324d !important;
            gap: 8px;
            min-height: 36px;
            padding: 7px 13px;
        }

        #popUpSalarySlip .salary-slip-modal-body {
            background: #eef3f7;
            margin: 0 !important;
            overflow: hidden;
            padding: 10px 14px;
            width: auto !important;
        }

        #popUpSalarySlip .salary-slip-preview-frame {
            background: #fff;
            border: 1px solid #dce5ec;
            border-radius: 8px;
            box-shadow: 0 14px 34px rgba(31, 51, 71, 0.12);
            margin: 0 auto;
            max-width: 100%;
            overflow: hidden;
            padding: 10px;
            width: max-content;
        }

        #popUpSalarySlip #divsal {
            margin: 0 auto;
            min-width: 700px;
            transform-origin: top center;
            width: max-content;
        }

        #popUpSalarySlip #tblslip {
            background: #fff;
            border: 4px double #1f2937 !important;
            box-shadow: none;
            margin: 0 auto;
        }

        #popUpSalarySlip #imglogo {
            max-height: 70px;
            max-width: 260px;
        }

        #popUpSalarySlip .modal-footer {
            background: #fff;
            border-top: 1px solid #e7edf2;
            gap: 10px;
            justify-content: flex-end;
            padding: 10px 16px;
        }

        #popUpSalarySlip .salary-slip-print-btn {
            background: #0f766e !important;
            border: 1px solid #0f766e !important;
            color: #fff !important;
            min-width: 110px;
        }

            #popUpSalarySlip .salary-slip-print-btn:hover,
            #popUpSalarySlip .salary-slip-print-btn:focus {
                background: #0b5f59 !important;
                border-color: #0b5f59 !important;
                color: #fff !important;
            }

        @media (max-width: 767px) {
            #popUpSalarySlip .modal-dialog {
                margin: 8px;
                width: calc(100vw - 16px);
            }

            #popUpSalarySlip .modal-header {
                align-items: flex-start;
                gap: 10px;
                padding: 12px;
            }

            #popUpSalarySlip .modal-title {
                font-size: 18px;
            }

            #popUpSalarySlip .salary-slip-print-btn {
                width: 100%;
            }

            #popUpSalarySlip .salary-slip-modal-body {
                padding: 8px;
            }

            #popUpSalarySlip .salary-slip-preview-frame {
                padding: 8px;
            }
        }
    </style>

    <style>
        .salary-slip {
            width: 68px;
            margin: auto;
            font-family: Calibri, Arial;
            font-size: 13px;
            border: 1px solid #333;
            padding: 10px;
            background: #fff;
        }

        .salary-header {
            text-align: center;
        }

            .salary-header img {
                height: 60px;
                margin-bottom: 5px;
            }

        .company-name {
            font-size: 22px;
            font-weight: bold;
        }

        .salary-title {
            font-size: 18px;
            font-weight: bold;
            margin-top: 5px;
        }

        .salary-month {
            font-weight: bold;
        }

        .salary-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 8px;
        }

            .salary-table td {
                padding: 4px 6px;
            }

        .salary-border td {
            border: 1px solid #ccc;
        }

        .salary-table .label {
            font-weight: 600;
        }

        .salary-table .value {
            text-align: right;
        }

        .salary-highlight {
            font-weight: bold;
            background: #f3f3f3;
        }

        .net-salary {
            font-weight: bold;
            font-size: 14px;
            background: #eaf5ff;
        }

        .watermark img {
            opacity: 0.08;
            width: 120px;
        }

        hr {
            margin: 3px 0;
        }
    </style>

    <script>

        $(document).ready(function () {

            salmaster_bindGrid();
        });

        $('#table_SalaryMaster').DataTable({

            responsive: true,
            scrollX: true,
            pageLength: 10,

            dom: 'Bfrtip',

            buttons: [
                {
                    extend: 'excel',
                    text: 'Excel',
                    className: 'btn btn-success btn-sm'
                },
                {
                    extend: 'pdf',
                    text: 'PDF',
                    className: 'btn btn-danger btn-sm'
                },
                {
                    extend: 'print',
                    text: 'Print',
                    className: 'btn btn-primary btn-sm'
                }
            ]

        });

        function fitSalarySlipPopup() {
            var modal = document.getElementById('popUpSalarySlip');
            if (!modal) return;

            var body = modal.querySelector('.salary-slip-modal-body');
            var frame = modal.querySelector('.salary-slip-preview-frame');
            var slip = modal.querySelector('#divsal');
            var table = modal.querySelector('#tblslip');
            var dialog = modal.querySelector('.modal-dialog');
            var header = modal.querySelector('.modal-header');
            var footer = modal.querySelector('.modal-footer');

            if (!body || !frame || !slip || !table || !dialog) return;

            slip.style.zoom = '1';
            slip.style.transform = 'none';
            slip.style.height = '';
            slip.style.width = 'max-content';
            body.style.height = '';

            var bodyStyles = window.getComputedStyle(body);
            var frameStyles = window.getComputedStyle(frame);
            var bodyPaddingY = parseFloat(bodyStyles.paddingTop) + parseFloat(bodyStyles.paddingBottom);
            var bodyPaddingX = parseFloat(bodyStyles.paddingLeft) + parseFloat(bodyStyles.paddingRight);
            var framePaddingY = parseFloat(frameStyles.paddingTop) + parseFloat(frameStyles.paddingBottom);
            var framePaddingX = parseFloat(frameStyles.paddingLeft) + parseFloat(frameStyles.paddingRight);
            var chromeHeight = (header ? header.offsetHeight : 0) + (footer ? footer.offsetHeight : 0);
            var availableHeight = window.innerHeight - chromeHeight - bodyPaddingY - framePaddingY - 34;
            var availableWidth = dialog.clientWidth - bodyPaddingX - framePaddingX - 18;
            var naturalWidth = table.offsetWidth;
            var naturalHeight = table.offsetHeight;

            if (!naturalWidth || !naturalHeight) return;

            var scale = Math.min(1, availableWidth / naturalWidth, availableHeight / naturalHeight);
            scale = Math.max(0.55, Math.min(1, scale));

            slip.style.zoom = scale.toString();
            frame.style.width = Math.ceil(naturalWidth * scale) + 'px';
            body.style.height = Math.ceil(naturalHeight * scale + framePaddingY) + 'px';
        }

        $(document).on('shown.bs.modal', '#popUpSalarySlip', function () {
            setTimeout(fitSalarySlipPopup, 60);
        });

        $(window).on('resize', function () {
            if ($('#popUpSalarySlip').hasClass('show')) {
                fitSalarySlipPopup();
            }
        });

    </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="loading" id="load1">
        <img src="../images/Load_1.gif" />
        <div style="font-size: 12px; font-weight: bold;">One moment, please . . . .</div>
    </div>

    <div class="salary-slip-header-wrap">
        <header class="salary-slip-page-header">
            <div class="salary-slip-header-main">
                <span class="salary-slip-page-header-icon" aria-hidden="true"><i class="fas fa-file-invoice-dollar"></i></span>
                <div class="salary-slip-header-copy">
                    <div class="salary-slip-header-eyebrow">Payroll Management</div>
                    <h1>Salary Slip Master</h1>
                    <p class="salary-slip-header-subtitle">Manage salary records and monitor employee slip delivery.</p>
                </div>
            </div>
            <div class="salary-slip-header-summary" aria-label="Salary slip tools">
                <div class="salary-slip-header-summary-label">Payroll workspace</div>
                <div class="salary-slip-header-summary-items">
                    <span><i class="fas fa-users"></i>Employee records</span>
                    <span><i class="fas fa-paper-plane"></i>Slip tracking</span>
                </div>
            </div>
        </header>
    </div>

    <div class="col-lg-12">
        <ul class="nav nav-tabs salary-slip-tabs" role="tablist">
            <li class="nav-item"><a class="nav-link active" id="salary-slip-status-tab" data-toggle="tab" href="#salary-slip-status-panel" role="tab" aria-controls="salary-slip-status-panel" aria-selected="true">Salary Slip Dispatch &amp; Status</a></li>
            <li class="nav-item"><a class="nav-link" id="salary-slip-master-tab" data-toggle="tab" href="#salary-slip-master-panel" role="tab" aria-controls="salary-slip-master-panel" aria-selected="false">Recent Payroll Records</a></li>
        </ul>
        <div class="tab-content">
            <div class="tab-pane fade" id="salary-slip-master-panel" role="tabpanel" aria-labelledby="salary-slip-master-tab">
                <div class="card">
                    <div class="card-body">
                        <table class="table table-hover table-striped align-middle" id="table_SalaryMaster" style="width: 100%">
                            <thead>
                                <tr>
                                    <th class="sort border-top ps-3" style="text-wrap: nowrap;">Sr. #</th>
                                    <th class="sort border-top ps-3" style="text-wrap: nowrap;">Branch</th>
                                    <th class="sort border-top ps-3" style="text-wrap: nowrap;">Code</th>
                                    <th class="sort border-top ps-3" style="text-wrap: nowrap;">Name</th>
                                    <th class="sort border-top ps-3" style="text-wrap: nowrap;">Status</th>
                                    <th class="sort border-top ps-3" style="text-wrap: nowrap;">Joining Date</th>
                                    <%-- <th class="sort border-top ps-3" style="text-wrap: nowrap;">Last Working Date</th>--%>
                                    <th class="sort border-top ps-3" style="text-wrap: nowrap;">Email</th>
                                    <th class="sort border-top ps-3" style="text-wrap: nowrap;">Month-1</th>
                                    <th class="sort border-top ps-3" style="text-wrap: nowrap;">Month-2</th>
                                    <th class="sort border-top ps-3" style="text-wrap: nowrap;">Month-3</th>
                                    <th class="sort border-top ps-3" style="text-wrap: nowrap;">Month-4</th>
                                </tr>
                            </thead>
                            <tbody></tbody>
                        </table>
                    </div>
                </div>
            </div>
            <div class="tab-pane fade show active" id="salary-slip-status-panel" role="tabpanel" aria-labelledby="salary-slip-status-tab">
                <main class="salary-slip-status-page" id="salarySlipStatus" data-endpoint="SalarySlipMaster.aspx/">
                    <section class="salary-slip-card">
                        <h2>Salary Slip Dispatch &amp; Status</h2>
                        <div class="salary-slip-filters">
                            <div class="form-group">
                                <label for="salarySlipMonth">Month</label><select id="salarySlipMonth" class="form-control"><option value="">Select month</option>
                                </select>
                            </div>
                            <div class="form-group">
                                <label for="salarySlipYear">Year</label><select id="salarySlipYear" class="form-control"><option value="">Select year</option>
                                </select>
                            </div>
                            <button type="button" id="salarySlipShow" class="btn btn-primary">Show</button>
                            <button type="button" id="salarySlipSend" class="btn btn-success" disabled="disabled">Send Salary Slip</button>
                        </div>
                    </section>
                    <div class="salary-slip-tables">
                        <section class="salary-slip-card salary-slip-table-card">
                            <h2>Employees Pending Salary Slip</h2>
                            <div class="salary-slip-count" id="salarySlipPendingCount">Total records: 0 | Selected: 0</div>
                            <div class="salary-slip-table-wrap">
                                <table id="salarySlipPendingTable" class="table table-striped table-bordered salary-slip-table">
                                    <thead>
                                        <tr>
                                            <th>
                                                <input type="checkbox" id="salarySlipSelectAll" aria-label="Select all pending employees" /></th>
                                            <th>#</th>
                                            <th>Code</th>
                                            <th>Employee</th>
                                            <th>Email</th>
                                        </tr>
                                    </thead>
                                    <tbody></tbody>
                                </table>
                            </div>
                        </section>
                        <section class="salary-slip-card salary-slip-table-card">
                            <h2>Salary Slips Sent</h2>
                            <div class="salary-slip-count" id="salarySlipSentCount">Total records: 0</div>
                            <div class="salary-slip-table-wrap">
                                <table id="salarySlipSentTable" class="table table-striped table-bordered salary-slip-table">
                                    <thead>
                                        <tr>
                                            <th>#</th>
                                            <th>Code</th>
                                            <th>Employee</th>
                                            <th>Sent Date ( IST )</th>
                                        </tr>
                                    </thead>
                                    <tbody></tbody>
                                </table>
                            </div>
                        </section>
                    </div>
                </main>
            </div>
        </div>
    </div>


    <div class="modal fade salary-slip-popup" id="popUpSalarySlip" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-xl modal-dialog-centered salary-slip-dialog">
            <div class="modal-content salary-slip-content">
                <div class="modal-header salary-slip-modal-header">
                    <h4 class="modal-title">Salary Slip</h4>
                    <button type="button" class="btn btn-secondary salary-slip-close" data-dismiss="modal"><i class="fas fa-times"></i><span>Close</span></button>
                </div>

                <div class="modal-body salary-slip-modal-body">
                    <div class="salary-slip-preview-frame">
                        <div id="divsal">
                            <table style="border: double; font-size: 12px; padding: 15px;" id="tblslip">
                                <tr>
                                    <td>
                                        <table class="table1" style="width: 700px;" id="tblsal">
                                            <tr>
                                                <td colspan="5" style="text-align: center;">
                                                    <img id="imglogo" src="../images/logo.png" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="7" style="text-align: center;">
                                                    <span id="lblCompanyAddress"></span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="6">
                                                    <div align="center">
                                                        <span id="lblCityPincode"></span>
                                                        <span id="lblState"></span>
                                                        <span id="lblCountry"></span>
                                                        <span id="lblPhoneNo"></span>
                                                        <span id="lblFax"></span>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <hr style="margin-top: 2px; border: none; border-top: 1px solid #999;">
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <div align="center" style="margin-top: -7px;">
                                                        <span style="font-size: 18px; font-weight: bold;">Salary Slip</span>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <hr style="margin-top: 2px; border: none; border-top: 1px solid #999;">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div align="center" style="margin-top: -5px;">
                                                        <span id="lblSalarymonth">Salary for the month</span>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <hr style="margin-top: 2px; border: none; border-top: 1px solid #999;">
                                                </td>
                                            </tr>
                                        </table>

                                        <table class="table1" style="width: 700px;">
                                            <tr>
                                                <td>Code :</td>
                                                <td style="width: 140px;"><span id="lblCode"></span></td>
                                                <td rowspan="19" style="text-align: center;">
                                                    <img id="imgWatermark" src="../images/InfinityWatermark.JPG" style="opacity: 0.06; width: 160px;" />
                                                </td>
                                                <td></td>
                                                <td>Head Office :</td>
                                                <td><span id="lblBranch"></span></td>
                                            </tr>
                                            <tr>
                                                <td>Name :</td>
                                                <td colspan="2"><span id="lblName"></span></td>
                                                <td></td>
                                                <td>Department :</td>
                                                <td><span id="lbldepartment"></span></td>
                                            </tr>

                                            <tr>
                                                <td>ESIC No.:</td>
                                                <td><span id="lblESICNo"></span></td>
                                                <td></td>

                                                <td>Designation:</td>
                                                <td><span id="lblDesignation"></span></td>
                                            </tr>

                                            <tr>
                                                <td>PF No.:</td>
                                                <td><span id="lblPfNo"></span></td>
                                                <td></td>

                                                <td>Total Days:</td>
                                                <td><span id="lblTotalDays"></span></td>
                                            </tr>
                                            <tr>
                                                <td>UAN:</td>
                                                <td><span id="lblUAN"></span></td>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td colspan="6">
                                                    <hr style="margin-top: 2px; border: none; border-top: 1px solid #999;">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Basic+DA:</td>
                                                <td style="text-align: right"><span id="lblbasicDA"></span></td>
                                                <td></td>


                                                <td>Basic+DA:</td>
                                                <td style="text-align: right"><span id="lblBasicDA1"></span></td>
                                            </tr>

                                            <tr>
                                                <td>H.R.A.:</td>
                                                <td style="text-align: right"><span id="lblHRA"></span></td>
                                                <td></td>

                                                <td>H.R.A.:</td>
                                                <td style="text-align: right"><span id="lblHRA1"></span></td>
                                            </tr>

                                            <tr>
                                                <td>Other Allowance:</td>
                                                <td style="text-align: right"><span id="lblOtherAllwnce"></span></td>
                                                <td></td>

                                                <td>Other Allowance:</td>
                                                <td style="text-align: right"><span id="lblOtherAllwnce1"></span></td>
                                            </tr>

                                            <tr id="mr" style="display: none;">
                                                <td>Medical Reimbursement:</td>
                                                <td style="text-align: right"><span id="lblMedicle"></span></td>
                                                <td></td>

                                                <td>Medical Reimbursement:</td>
                                                <td style="text-align: right"><span id="lblMedicle1"></span></td>
                                            </tr>

                                            <tr id="tr" style="display: none;">
                                                <td>Transport Allowance:</td>
                                                <td style="text-align: right"><span id="lblTransportAllowance"></span></td>
                                                <td></td>

                                                <td>Transport Allowance:</td>
                                                <td style="text-align: right"><span id="lblTransportAllowance1"></span></td>
                                            </tr>

                                            <tr id="ea" style="display: none;">
                                                <td>Education Allowance:</td>
                                                <td style="text-align: right"><span id="lblEducationAllowance"></span></td>
                                                <td></td>

                                                <td>Education Allowance:</td>
                                                <td style="text-align: right"><span id="lblEducationAllowance1"></span></td>
                                            </tr>

                                            <tr id="ha" style="display: none;">
                                                <td>Hostel Allowance:</td>
                                                <td style="text-align: right"><span id="lblHostelAllowance"></span></td>
                                                <td></td>

                                                <td>Hostel Allowance:</td>
                                                <td style="text-align: right"><span id="lblHostelAllowance1"></span></td>
                                            </tr>

                                            <tr>
                                                <td>Attendance Bonus:</td>
                                                <td style="text-align: right"><span id="lblAttendanceBonus"></span></td>
                                                <td></td>

                                                <td>Attendance Bonus:</td>
                                                <td style="text-align: right"><span id="lblAttendanceBonus1"></span></td>
                                            </tr>

                                            <tr>
                                                <td>Quality Bonus:</td>
                                                <td style="text-align: right"><span id="lblQualityBonus"></span></td>
                                                <td></td>

                                                <td>Quality Bonus:</td>
                                                <td style="text-align: right"><span id="lblQualityBonus1"></span></td>
                                            </tr>

                                            <tr>
                                                <td style="font-weight: bold">
                                                    <hr style="margin-top: 2px;">
                                                    Salary:<hr style="margin-top: 2px;">
                                                </td>

                                                <td style="text-align: right">
                                                    <hr style="margin-top: 2px;">
                                                    <span id="lblSalary"></span>
                                                    <hr style="margin-top: 2px;">
                                                </td>
                                                <td></td>

                                                <td style="font-weight: bold; width: 130px;">
                                                    <hr style="margin-top: 2px;">
                                                    Total Due Salary:<hr style="margin-top: 2px;">
                                                </td>

                                                <td style="text-align: right">
                                                    <hr style="margin-top: 2px;">
                                                    <span id="lblTotalDueSalary"></span>
                                                    <hr style="margin-top: 2px;">
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>Advances:</td>
                                                <td style="text-align: right"><span id="lblAdvances"></span></td>
                                                <td></td>

                                                <td>Bonus:</td>
                                                <td style="text-align: right"><span id="lblBonus"></span></td>
                                            </tr>

                                            <tr>
                                                <td>E.S.I.:</td>
                                                <td style="text-align: right"><span id="lblESI"></span></td>
                                                <td></td>

                                                <td>Spl.Incentive:</td>
                                                <td style="text-align: right"><span id="lblIncentive"></span></td>
                                            </tr>

                                            <tr>
                                                <td>P.F.:</td>
                                                <td style="text-align: right"><span id="lblPF"></span></td>
                                                <td></td>

                                                <td>Allowences:</td>
                                                <td style="text-align: right"><span id="lblAllowences"></span></td>
                                            </tr>

                                            <tr>
                                                <td>MLWF:</td>
                                                <td style="text-align: right"><span id="lblMLWF"></span></td>
                                                <td></td>

                                                <td>Salary Arrears:</td>
                                                <td style="text-align: right"><span id="lblSalaryArrears"></span></td>
                                            </tr>

                                            <tr>
                                                <td>Prof. Tax:</td>
                                                <td style="text-align: right"><span id="lblProfTax"></span></td>
                                                <td></td>

                                                <td>Deduction:</td>
                                                <td style="text-align: right"><span id="lblDeduction"></span></td>
                                            </tr>

                                            <tr>
                                                <td>Other:</td>
                                                <td style="text-align: right"><span id="lblOther"></span></td>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>

                                            <tr>
                                                <td>T.D.S.:</td>
                                                <td style="text-align: right"><span id="lblTDS"></span></td>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>

                                            <tr>
                                                <td style="font-weight: bold">
                                                    <hr style="margin-top: 2px;">
                                                    Total Deduction:<hr style="margin-top: 2px;">
                                                </td>
                                                <td style="text-align: right">
                                                    <hr style="margin-top: 2px;">
                                                    <span id="lblTotalDeduction"></span>
                                                    <hr style="margin-top: 2px;">
                                                </td>
                                                <td></td>
                                                <td style="font-weight: bold">
                                                    <hr style="margin-top: 2px;">
                                                    Net Salary:<hr style="margin-top: 2px;">
                                                </td>
                                                <td style="text-align: right">
                                                    <hr style="margin-top: 2px;">
                                                    <span id="lblNetSalary"></span>
                                                    <hr style="margin-top: 2px;">
                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-success salary-slip-print-btn" onclick="printSlip()"><i class="fas fa-print"></i><span>Print</span></button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

