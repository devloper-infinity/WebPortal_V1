<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ManpowerAnalysis.aspx.cs" Inherits="WebPortal.Admin.ManpowerAnalysis" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .hrmr {
            color: #0f172a;
            font-family: Bahnschrift,Arial,sans-serif;
        }

        .hrmr-shell {
            max-width: 1480px;
            margin: 0 auto;
        }

        .hrmr-head, .hrmr-panel, .hrmr-kpi {
            background: #fff;
            border: 1px solid #dbe4f0;
            border-radius: 12px;
            box-shadow: 0 8px 24px rgba(31,47,75,.07);
        }

        .hrmr-head {
            padding: 20px 28px;
            margin-bottom: 14px;
            color: #fff;
            background: linear-gradient(110deg,#0f172a 0%,#1e3a8a 58%,#0369a1 100%);
            border-color: #1e3a8a;
            border-radius: 16px;
        }

        .hrmr-title {
            margin: 0;
            font-size: 24px;
            font-weight: 700;
            color: #fff;
        }

        .hrmr-subtitle {
            margin: 4px 0 0;
            color: rgba(255,255,255,.88);
        }

        .hrmr-tabs {
            display: flex;
            gap: 4px;
            border-bottom: 1px solid #dfe5ee;
            margin-bottom: 14px;
            overflow-x: auto;
        }

        .hrmr-tab {
            border: 0;
            background: transparent;
            padding: 12px 16px;
            font-weight: 700;
            color: #667085;
            white-space: nowrap;
        }

            .hrmr-tab.active {
                color: #1d4ed8;
                border-bottom: 3px solid #1d4ed8;
            }

            .hrmr-tab.future {
                opacity: .65;
                cursor: not-allowed;
            }

        .hrmr-sheet-tabs {
            display: flex;
            gap: 4px;
            margin: 0 0 14px;
            overflow-x: auto;
        }

        .hrmr-sheet-tab {
            border: 1px solid #d8dee8;
            background: #fff;
            padding: 9px 13px;
            border-radius: 6px;
            font-weight: 700;
            color: #475467;
            white-space: nowrap;
        }

            .hrmr-sheet-tab.active {
                background: #1e3a8a;
                border-color: #1e3a8a;
                color: #fff;
            }

        .hrmr-view {
            display: none;
        }

            .hrmr-view.active {
                display: block;
            }

        .hrmr-filter {
            padding: 14px;
            margin-bottom: 14px;
        }

        .hrmr-filter-grid {
            display: grid;
            grid-template-columns: repeat(4,minmax(150px,1fr)) auto auto;
            gap: 10px;
            align-items: end;
        }

        .hrmr-filter label {
            display: block;
            color: #475467;
            font-size: 12px;
            font-weight: 700;
            margin-bottom: 4px;
        }

        .hrmr-filter .form-control, .hrmr-btn {
            height: 38px;
            border-radius: 6px;
            font-size: 13px;
        }

        .hrmr-btn {
            padding: 0 14px;
            font-weight: 700;
        }

        .hrmr-kpis {
            display: grid;
            grid-template-columns: repeat(7,1fr);
            gap: 0;
            margin-bottom: 14px;
            overflow: hidden;
        }

        .hrmr-kpi {
            border: 0;
            border-right: 1px solid #edf0f4;
            border-radius: 0;
            padding: 14px 16px;
            box-shadow: none;
        }

            .hrmr-kpi:last-child {
                border-right: 0;
            }

            .hrmr-kpi span {
                display: block;
                color: #667085;
                font-size: 12px;
            }

            .hrmr-kpi strong {
                display: block;
                margin-top: 4px;
                color: #182334;
                font-size: 25px;
            }

        .hrmr-toolbar {
            display: flex;
            justify-content: space-between;
            gap: 10px;
            padding: 13px 15px;
            border-bottom: 1px solid #eef1f6;
            align-items: center;
            flex-wrap: wrap;
        }

        .hrmr-export-progress {
            position: fixed;
            inset: 0;
            z-index: 99999;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
            background: rgba(15,23,42,.48);
        }

            .hrmr-export-progress[hidden] {
                display: none;
            }

        .hrmr-export-progress-card {
            width: min(440px,100%);
            padding: 22px 24px;
            border: 1px solid #dbe4f0;
            border-radius: 12px;
            background: #fff;
            box-shadow: 0 18px 50px rgba(15,23,42,.25);
        }

        .hrmr-export-progress-title {
            margin: 0 0 14px;
            color: #0f172a;
            font-size: 17px;
            font-weight: 700;
        }

        .hrmr-export-progress-label {
            display: block;
            min-height: 18px;
            margin-bottom: 8px;
            color: #344054;
            font-size: 13px;
            font-weight: 700;
        }

        .hrmr-export-progress-track {
            height: 10px;
            overflow: hidden;
            border-radius: 999px;
            background: #e8eef8;
        }

        .hrmr-export-progress-fill {
            width: 0;
            height: 100%;
            border-radius: inherit;
            background: #1e3a8a;
            transition: width .2s ease;
        }

        .hrmr-toolbar h2 {
            margin: 0;
            font-size: 17px;
            font-weight: 700;
        }

        .hrmr-table {
            margin: 0;
            font-size: 13px;
        }

        .hrmr .hrmr-table thead th {
            background: #e8eef8 !important;
            background-image: none !important;
            color: #0f172a !important;
            border: 1px solid #cbd5e1 !important;
            white-space: nowrap;
            font-family: Bahnschrift,Arial,sans-serif !important;
            font-weight: 700 !important;
            opacity: 1 !important;
        }

        .hrmr-table td {
            vertical-align: middle;
        }

        .hrmr .hrmr-table thead th.part-location {
            background: #0f172a !important;
            color: #fff !important;
            text-align: center !important;
        }

        .hrmr .hrmr-table thead th.part-total {
            background: #1e3a8a !important;
            color: #fff !important;
            text-align: center !important;
        }

        .hrmr .hrmr-table thead th.part-mode {
            background: #0369a1 !important;
            color: #fff !important;
            text-align: center !important;
        }

        .hrmr .hrmr-table thead th.part-active {
            background: #1d4ed8 !important;
            color: #fff !important;
            text-align: center !important;
        }

        .hrmr .hrmr-table thead th.part-exit {
            background: #334155 !important;
            color: #fff !important;
            text-align: center !important;
        }

        .hrmr .hrmr-table thead th.part-trend {
            background: #475569 !important;
            color: #fff !important;
            text-align: center !important;
        }

        .hrmr .hrmr-table thead tr.column-head > th {
            background: #e8eef8 !important;
            background-image: none !important;
            color: #0f172a !important;
            border-color: #cbd5e1 !important;
            text-align: center !important;
            vertical-align: middle !important;
            opacity: 1 !important;
        }

        .hrmr-total {
            font-weight: 800;
            background: #eff6ff;
        }

        .hrmr-muted {
            color: #667085;
        }

        .hrmr-empty {
            padding: 40px;
            text-align: center;
            color: #667085;
        }

        .hrmr-badge {
            padding: 3px 8px;
            border-radius: 999px;
            background: #eef9f8;
            color: #0f766e;
            font-weight: 700;
        }

        @media(max-width:1000px) {
            .hrmr-filter-grid {
                grid-template-columns: repeat(2,1fr)
            }

            .hrmr-kpis {
                grid-template-columns: repeat(2,1fr)
            }
        }
    </style>

    <script src="../Scripts/Functions/HRManpower.js"></script>

    <script>

        $(document).ready(function () {
            Bind_ManpowerTabs();
            Bind_SummaryGrid();
        });

    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="hrmr">
        <div class="hrmr-shell">
            <header class="hrmr-head">
                <h1 class="hrmr-title">HR Reports</h1>
                <p class="hrmr-subtitle">A modular workspace for manpower and future HR reporting areas.</p>
            </header>

            <nav class="hrmr-tabs" aria-label="HR report sections">
                <button type="button" class="hrmr-tab active" data-tab="manpower">Manpower</button>
                <button type="button" class="hrmr-tab future" title="Reserved for a future report">Skip Level <small>(Coming soon)</small></button>
                <button type="button" class="hrmr-tab future" title="Reserved for a future report">Other Activities <small>(Coming soon)</small></button>
                <button type="button" class="hrmr-tab future" title="Reserved for a future report">Social Media <small>(Coming soon)</small></button>
            </nav>

            <section id="MA_manpowerTab">
                <div class="hrmr-panel hrmr-filter">
                    <div class="hrmr-filter-grid">
                        <div>
                            <label for="MA_hrmrLocation">Location</label><select id="MA_hrmrLocation" class="form-control"><option value="">All Locations</option>
                            </select>
                        </div>
                        <div>
                            <label for="MA_hrmrDomain">Domain</label><select id="MA_hrmrDomain" class="form-control"><option value="">All Domains</option>
                            </select>
                        </div>
                        <div>
                            <label for="MA_hrmrMonth">Month / Year</label><input id="MA_hrmrMonth" type="month" class="form-control" />
                        </div>
                        <div>
                            <label for="MA_hrmrSearch">Search</label><input id="MA_hrmrSearch" class="form-control" placeholder="Location or domain" />
                        </div>
                        <button id="MA_hrmrApply" type="button" class="btn btn-primary hrmr-btn">Apply</button>
                        <button id="MA_hrmrReset" type="button" class="btn btn-outline-secondary hrmr-btn">Reset</button>
                    </div>
                </div>

                <div class="hrmr-kpis">
                    <div class="hrmr-kpi"><span>Total Employees</span><strong id="MA_hrmrTotal">0</strong></div>
                    <div class="hrmr-kpi"><span>On Floor</span><strong id="MA_hrmrOnFloor">0</strong></div>
                    <div class="hrmr-kpi"><span>Resigned</span><strong id="MA_hrmrResigned">0</strong></div>
                    <div class="hrmr-kpi"><span>Absconding</span><strong id="MA_hrmrAbsconding">0</strong></div>
                    <div class="hrmr-kpi"><span>Work From Home</span><strong id="MA_hrmrWfh">0</strong></div>
                    <div class="hrmr-kpi"><span>Work From Office</span><strong id="MA_hrmrWfo">0</strong></div>
                    <div class="hrmr-kpi"><span>Attrition</span><strong id="MA_hrmrAttrition">0%</strong></div>
                </div>

                <div class="hrmr-sheet-tabs" role="tablist">
                    <button type="button" class="hrmr-sheet-tab active" data-view="location">Location Wise</button>
                    <button type="button" class="hrmr-sheet-tab" data-view="domain">Domain Wise</button>
                    <button type="button" class="hrmr-sheet-tab" data-view="tenure">Employee Tenure</button>
                    <button type="button" class="hrmr-sheet-tab" data-view="domain-tenure">Domain Wise Employee Tenure</button>
                    <button type="button" class="hrmr-sheet-tab" data-view="month">Month Wise Manpower</button>
                    <button type="button" class="hrmr-sheet-tab" data-view="current">Current Manpower</button>
                </div>

                <div id="MA_hrmr-view-location" class="hrmr-panel hrmr-view active">
                    <div class="hrmr-toolbar">
                        <div>
                            <h2>Location Wise Employee Dashboard</h2>
                            <span id="MA_hrmrResultText" class="hrmr-muted">Loading manpower data...</span>
                        </div>
                        <button id="MA_hrmrExport" type="button" class="btn btn-outline-primary btn-sm">Export all tabs</button>
                    </div>
                    <div id="MA_hrmrExportProgress" class="hrmr-export-progress" role="dialog" aria-modal="true" aria-labelledby="MA_hrmrExportProgressTitle" aria-live="polite" hidden>
                        <div class="hrmr-export-progress-card">
                            <h3 id="MA_hrmrExportProgressTitle" class="hrmr-export-progress-title">Creating Excel workbook</h3>
                            <span id="MA_hrmrExportProgressLabel" class="hrmr-export-progress-label">Preparing workbook...</span>
                            <div class="hrmr-export-progress-track" role="progressbar" aria-label="Workbook export progress" aria-valuemin="0" aria-valuemax="100" aria-valuenow="0">
                                <div id="MA_hrmrExportProgressFill" class="hrmr-export-progress-fill"></div>
                            </div>
                        </div>
                    </div>
                    <div class="table-responsive">
                        <table class="table table-bordered table-hover hrmr-table">
                            <thead>
                                <tr>
                                    <th colspan="2" class="part-location">LOCATION / PART</th>
                                    <th colspan="5" class="part-total">PART 1-A: TOTAL MANPOWER</th>
                                    <th colspan="2" class="part-mode">PART 1-B: WORK MODE</th>
                                    <th colspan="3" class="part-exit">PART 2: EXIT AND DROP OUT</th>
                                    <th colspan="5" class="part-trend">PART 3: ATTRITION AND COMPARATIVE TRENDS</th>
                                </tr>
                                <tr class="column-head">
                                    <th>Month/Year</th>
                                    <th>Location</th>
                                    <th>Total<br />
                                        Employees</th>
                                    <th>Productive<br />
                                        Employees</th>
                                    <th>Non-Productive<br />
                                        Employees</th>
                                    <th>On Leave</th>
                                    <th>Notice<br />
                                        Period</th>
                                    <th>WFO</th>
                                    <th>WFH</th>
                                    <th>Absconded</th>
                                    <th>Left / Exit<br />
                                        Recorded</th>
                                    <th>Total<br />
                                        Drop Out</th>
                                    <th>Attrition<br />
                                        Rate</th>
                                    <th>Prev. Month<br />
                                        Drop Out</th>
                                    <th>Prev. Month<br />
                                        Attrition</th>
                                    <th>Attrition<br />
                                        Trend</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody id="MA_hrmrBody">
                                <tr>
                                    <td colspan="17" class="hrmr-empty">Loading manpower data</td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>

                <div id="MA_hrmr-view-domain" class="hrmr-panel hrmr-view">
                    <div class="hrmr-toolbar">
                        <h2>Domain Wise Manpower Summary</h2>
                    </div>
                    <div id="MA_hrmrDomainTable" class="table-responsive"></div>
                </div>
                <div id="MA_hrmr-view-tenure" class="hrmr-panel hrmr-view">
                    <div class="hrmr-toolbar">
                        <h2>Employee Tenure Wise Dashboard</h2>
                    </div>
                    <div class="table-responsive">
                        <table class="table table-bordered hrmr-table">
                            <thead>
                                <tr>
                                    <th colspan="2" class="part-location">LOCATION / PART</th>
                                    <th colspan="3" class="part-total">TOTAL EMPLOYEE BREAKDOWN</th>
                                    <th colspan="4" class="part-active">ACTIVE EMPLOYEES BY TENURE</th>
                                    <th colspan="5" class="part-exit">DROP OUT / EXIT BY TENURE</th>
                                </tr>
                                <tr class="column-head">
                                    <th>Month/Year</th>
                                    <th>Location</th>
                                    <th>Total Employees</th>
                                    <th>WFO</th>
                                    <th>WFH</th>
                                    <th>Less Than 6 Months</th>
                                    <th>6M - 1 Year</th>
                                    <th>1 Year - 2 Years</th>
                                    <th>Above 2 Years</th>
                                    <th>Less Than 6 Months</th>
                                    <th>6M - 1 Year</th>
                                    <th>1 Year - 2 Years</th>
                                    <th>Above 2 Years</th>
                                    <th>Total Drop Out</th>
                                </tr>
                            </thead>
                            <tbody id="MA_hrmrTenureBody"></tbody>
                        </table>
                    </div>
                </div>
                <div id="MA_hrmr-view-domain-tenure" class="hrmr-panel hrmr-view">
                    <div class="hrmr-toolbar">
                        <h2>Domain Wise Employee Tenure</h2>
                    </div>
                    <div id="MA_hrmrDomainTenureTable" class="table-responsive"></div>
                </div>
                <div id="MA_hrmr-view-month" class="hrmr-panel hrmr-view">
                    <div class="hrmr-toolbar">
                        <h2>Month Wise Summary</h2>
                    </div>
                    <div id="MA_hrmrMonthTable" class="table-responsive"></div>
                </div>
                <div id="MA_hrmr-view-current" class="hrmr-panel hrmr-view">
                    <div class="hrmr-toolbar">
                        <h2>Current Manpower</h2>
                    </div>
                    <div class="table-responsive">
                        <table class="table table-bordered hrmr-table" id="MA_table_hrmrCurrent">
                            <thead>
                                <tr class="column-head">
                                    <th>Sr #</th>
                                    <th>Code</th>
                                    <th>Name</th>
                                    <th>Pseudo Name</th>
                                    <th>Gender</th>
                                    <th>Branch</th>
                                    <th>Domain</th>
                                    <th>Sub Domain</th>
                                    <th>Department</th>
                                    <th>Designation</th>
                                    <th>Reporting Manager</th>
                                    <th>Joining Date</th>
                                    <th>Birth Date</th>
                                    <th>Latest Login Date</th>
                                    <th>Domain Head</th>
                                    <th>Location Head</th>
                                    <th>Employee Status</th>
                                    <th>Work Mode</th>
                                    <th>Resignation Date</th>
                                    <th>Last Working Date</th>
                                    <th>Attendance Percent</th>
                                    <th>Total Leave</th>
                                    <th>Remark</th>
                                </tr>
                            </thead>
                            <tbody id="MA_hrmrCurrentBody"></tbody>
                        </table>
                    </div>
                </div>
            </section>
        </div>
    </div>


</asp:Content>
