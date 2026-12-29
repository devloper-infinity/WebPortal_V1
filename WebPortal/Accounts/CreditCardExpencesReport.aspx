<%@ Page Title="Credit Card Expenses Report" Language="C#" MasterPageFile="~/Accounts/Accounts.Master" AutoEventWireup="true" CodeBehind="CreditCardExpencesReport.aspx.cs" Inherits="WebPortal.Accounts.CreditCardExpencesReport" %>

<asp:Content ID="ReportHead" ContentPlaceHolderID="head" runat="server">
    <script src="<%= ResolveUrl("~/plugins/sweetalert2/sweetalert2.all.min.js") %>"></script>
    <style>
        #ccExpenseReport { padding-top: 4px; }
        #ccExpenseReport .cc-report-heading {
            display: flex;
            align-items: center;
            gap: clamp(.7rem, 1.5vw, 1rem);
            padding: .75rem clamp(.85rem, 2vw, 1.4rem);
            border: 1px solid rgba(255, 255, 255, .14);
            border-radius: 14px;
            background: radial-gradient(ellipse at 90% 0%, rgba(72, 189, 173, .24), transparent 55%),
                linear-gradient(108deg, #12283e, #16455a 64%, #0c655c);
            color: white;
            box-shadow: 0 6px 16px rgba(18, 40, 62, .15);
        }
        #ccExpenseReport .cc-report-heading-icon {
            display: grid;
            place-items: center;
            flex: 0 0 2.65rem;
            height: 2.65rem;
            border: 1px solid rgba(255, 255, 255, .24);
            border-radius: 10px;
            background: rgba(255, 255, 255, .12);
            color: #d1faf1;
            font-size: 1.1rem;
        }
        #ccExpenseReport .cc-report-heading h1 {
            color: inherit;
            font-size: clamp(1.15rem, 2vw, 1.55rem);
            font-weight: 700;
            line-height: 1.2;
        }
        #ccExpenseReport .cc-report-tabs { gap: .4rem; }
        #ccExpenseReport .cc-report-tabs .nav-link.active { background: #0f766e; }
        #ccExpenseReport .cc-report-panel {
            min-width: 0;
            border: 1px solid #d7e3ed;
            border-radius: 12px;
            background: white;
        }
        #ccExpenseReport .cc-report-toolbar {
            display: flex;
            flex-wrap: wrap;
            justify-content: space-between;
            align-items: center;
            gap: .65rem;
            margin-bottom: .75rem;
        }
        #ccExpenseReport .cc-report-toolbar .dataTables_filter,
        #ccExpenseReport .cc-report-toolbar .dataTables_filter label { margin: 0; }
        #ccExpenseReport .cc-report-scroll {
            overflow: auto;
            max-height: 65vh;
            border: 1px solid #d7e3ed;
            border-radius: 8px;
        }
        #ccExpenseReport .cc-report-scroll table { margin: 0 !important; }
        table.cc-expense-report-grid.dataTable th,
        table.cc-expense-report-grid.dataTable td {
            padding: .7rem .8rem;
            box-shadow: inset -1px -1px 0 #d7e3ed;
            vertical-align: middle;
            white-space: nowrap;
        }
        #ccExpenseReport table.cc-expense-report-grid.dataTable thead th {
            position: sticky;
            top: 0;
            z-index: 1;
            background: #eaf2f6 !important;
            color: #000 !important;
            font-weight: 700;
            text-align: left;
        }
        table.cc-expense-report-grid.dataTable tbody tr:nth-child(odd) > td {
            background: #f4f8fb;
        }
        table.cc-expense-report-grid.dataTable tbody tr:hover > td {
            background: #e8f4f4;
        }
        #ccExpenseReport table.cc-expense-report-grid.dataTable tfoot th {
            position: sticky;
            bottom: 0;
            z-index: 1;
            background: #e5f1ef;
            color: #15314b;
            font-weight: 700;
        }
        #ccExpenseReport table.cc-expense-report-grid.dataTable tfoot th.cc-report-serial {
            white-space: normal;
        }
        #ccExpenseReport table.cc-expense-report-grid.dataTable tbody td.cc-report-total {
            font-weight: 700;
        }
        #ccExpenseReport table.cc-expense-report-grid.dataTable tfoot th.cc-report-total {
            background: #0f766e;
            color: #fff;
        }
        #ccExpenseReport table.cc-expense-report-grid.dataTable th.cc-report-number,
        #ccExpenseReport table.cc-expense-report-grid.dataTable td.cc-report-number {
            text-align: right;
            font-variant-numeric: tabular-nums;
        }
        #ccExpenseReport table.cc-expense-report-grid.dataTable th.cc-report-serial,
        #ccExpenseReport table.cc-expense-report-grid.dataTable td.cc-report-serial {
            text-align: center;
        }
    </style>
</asp:Content>
<asp:Content ID="ReportBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="ccExpenseReport" class="container-fluid pb-3"
         data-current-year="<%= DateTime.Today.Year %>"
         data-report-url="<%= ResolveUrl("~/Accounts/CreditCardExpencesReport.aspx/GetReport") %>">
        <header class="cc-report-heading mb-3">
            <span class="cc-report-heading-icon" aria-hidden="true"><i class="fas fa-credit-card"></i></span>
            <h1 class="h4 mb-0">Credit Card Expenses Report</h1>
        </header>
        <div class="nav nav-pills cc-report-tabs mb-3" role="tablist" aria-label="Expense reports">
            <a id="ccReportCardTab" class="nav-link active" href="#ccReportCard" data-toggle="tab" role="tab" aria-controls="ccReportCard" aria-selected="true">Card-Wise</a>
            <a id="ccReportMonthTab" class="nav-link" href="#ccReportMonth" data-toggle="tab" role="tab" aria-controls="ccReportMonth" aria-selected="false">Month-Wise</a>
            <a id="ccReportDetailsTab" class="nav-link" href="#ccReportDetails" data-toggle="tab" role="tab" aria-controls="ccReportDetails" aria-selected="false">Details</a>
        </div>
        <div class="cc-report-panel p-3 mb-3">
            <div class="form-row align-items-end">
                <div class="col col-sm-4 col-lg-3">
                    <label for="ccReportYear">Year</label>
                    <select id="ccReportYear" class="form-control"></select>
                </div>
                <div class="col-auto"><button id="ccReportShow" type="button" class="btn btn-primary">Show</button></div>
            </div>
        </div>
        <div class="tab-content">
            <section id="ccReportCard" class="tab-pane fade show active cc-report-panel p-3" role="tabpanel" aria-labelledby="ccReportCardTab" data-report="card">
                <p class="cc-report-message text-muted mb-0" role="status">Select a year and click Show.</p>
                <table id="ccReportCardGrid" class="table table-striped cc-expense-report-grid" style="width: 100%;" aria-label="Card-Wise report"></table>
            </section>
            <section id="ccReportMonth" class="tab-pane fade cc-report-panel p-3" role="tabpanel" aria-labelledby="ccReportMonthTab" data-report="month">
                <p class="cc-report-message text-muted mb-0" role="status">Select a year and click Show.</p>
                <table id="ccReportMonthGrid" class="table table-striped cc-expense-report-grid" style="width: 100%;" aria-label="Month-Wise report"></table>
            </section>
            <section id="ccReportDetails" class="tab-pane fade cc-report-panel p-3" role="tabpanel" aria-labelledby="ccReportDetailsTab" data-report="details">
                <p class="cc-report-message text-muted mb-0" role="status">Select a year and click Show.</p>
                <table id="ccReportDetailsGrid" class="table table-striped cc-expense-report-grid" style="width: 100%;" aria-label="Details report"></table>
            </section>
        </div>
    </div>
    <script defer src="<%= ResolveUrl("~/Scripts/Accounts/CreditCardExpencesReport.js") %>?v=10"></script>
</asp:Content>
