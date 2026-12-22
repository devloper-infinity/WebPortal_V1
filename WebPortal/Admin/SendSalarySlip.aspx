<%@ Page Title="Send Salary Slips" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="SendSalarySlip.aspx.cs" Inherits="WebPortal.Admin.SendSalarySlip" %>

<asp:Content ID="SalarySlipHead" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="../plugins/sweetalert2/sweetalert2.min.css" />
    <script src="../plugins/sweetalert2/sweetalert2.all.min.js"></script>
    <style>
        .salary-slip-page {
            padding: 18px 0 30px
        }

        .salary-slip-card {
            background: #fff;
            border: 1px solid #d8e3ef;
            border-radius: 12px;
            padding: 20px;
            margin-bottom: 18px;
            box-shadow: 0 5px 18px rgba(21,55,87,.05)
        }

            .salary-slip-card h2 {
                font-size: 20px;
                color: #123c63;
                margin: 0 0 16px
            }

        .salary-slip-filters {
            display: flex;
            gap: 12px;
            align-items: end;
            flex-wrap: wrap
        }

            .salary-slip-filters .form-group {
                min-width: 180px;
                margin: 0
            }

            .salary-slip-filters label {
                font-size: 12px;
                text-transform: uppercase;
                color: #52677b;
                display: block;
                margin-bottom: 5px
            }

            .salary-slip-filters select, .salary-slip-filters button {
                height: 40px;
                border-radius: 7px
            }

        .salary-slip-count {
            font-size: 13px;
            color: #52677b;
            margin: 8px 0 10px
        }

        .salary-slip-tables {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 18px;
            align-items: start
        }

        .salary-slip-table-card {
            min-width: 0;
            margin-bottom: 0
        }

        .salary-slip-table-wrap {
            min-width: 0;
            overflow: hidden
        }

        .salary-slip-table-card .dataTables_wrapper { width: 100%; min-width: 0 }
        .salary-slip-table-card .dataTables_filter input { max-width: 145px }

        .salary-slip-table {
            width: 100% !important;
            min-width: 760px
        }

            .salary-slip-table thead th {
                position: sticky;
                top: 0;
                background: #0d3559;
                color: #fff;
                z-index: 1;
                white-space: nowrap
            }

            .salary-slip-table td {
                vertical-align: middle
            }

        #salarySlipPendingTable th:nth-child(4), #salarySlipPendingTable td:nth-child(4),
        #salarySlipSentTable th:nth-child(3), #salarySlipSentTable td:nth-child(3) {
            max-width: 150px;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap
        }

        .salary-slip-warning {
            color: #a04d00;
            font-weight: 600
        }

        .salary-slip-page .dt-buttons {
            margin-bottom: 8px
        }

        .salary-slip-page .dt-button {
            border: 0 !important;
            border-radius: 7px !important;
            background: linear-gradient(110deg,#ffb47b,#ff6689) !important;
            color: #173954 !important;
            font-weight: 700 !important;
            padding: 8px 16px !important
        }

        @media(max-width:600px) {
            .salary-slip-tables { grid-template-columns: minmax(0, 1fr); }

            .salary-slip-card {
                padding: 14px
            }

            .salary-slip-filters .form-group {
                width: 100%
            }

            .salary-slip-filters button {
                width: 100%
            }
        }
    </style>
    <script src="../Scripts/Functions/SendSalarySlip.js?v=1"></script>
</asp:Content>
<asp:Content ID="SalarySlipBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main class="salary-slip-page">
        <section class="salary-slip-card">
            <h2>Send Salary Slips</h2>
            <div class="salary-slip-filters">
                <div class="form-group">
                    <label for="salarySlipMonth">Month</label><select id="salarySlipMonth" class="form-control"><option value="">Select month</option>
                    </select></div>
                <div class="form-group">
                    <label for="salarySlipYear">Year</label><select id="salarySlipYear" class="form-control"><option value="">Select year</option>
                    </select></div>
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
                                <th><input type="checkbox" id="salarySlipSelectAll" aria-label="Select all pending employees" /></th>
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
                                <th>Email ID</th>
                             <%--   <th>Sent By</th>--%>
                                <th>Sent Date ( IST )</th>
                            </tr>
                        </thead>
                        <tbody></tbody>
                    </table>
                </div>
            </section>
        </div>
    </main>
</asp:Content>
