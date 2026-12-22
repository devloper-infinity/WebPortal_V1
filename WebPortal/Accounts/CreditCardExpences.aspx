<%@ Page Title="Credit Card Expenses" Language="C#" MasterPageFile="~/Accounts/Accounts.Master" AutoEventWireup="true" CodeBehind="CreditCardExpences.aspx.cs" Inherits="WebPortal.Accounts.CreditCardExpences" %>

<asp:Content ID="ExpenseHead" ContentPlaceHolderID="head" runat="server">
    <style>
        #ccExpenses .cc-file-picker {
            width: 100%;
            min-width: 0;
            height: calc(1.5em + .75rem + 2px);
            padding: 0 .65rem 0 0;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            cursor: pointer;
        }
        #ccExpenses .cc-file-picker::file-selector-button {
            height: 100%;
            margin-right: .65rem;
            padding: 0 .75rem;
            border: 0;
            border-right: 1px solid #b7d8d4;
            background: #e4f3f1;
            color: #105e58;
            font: inherit;
            font-weight: 600;
            cursor: pointer;
        }
        #ccExpenses .cc-file-picker:hover:not(:disabled)::file-selector-button {
            background: #cfe9e6;
        }
        #ccExpenses .cc-file-picker:disabled,
        #ccExpenses .cc-file-picker:disabled::file-selector-button {
            cursor: not-allowed;
        }
    </style>
    <link rel="stylesheet" href="<%= ResolveUrl("~/plugins/datatables-fixedheader/css/fixedHeader.bootstrap4.min.css") %>" />
    <script src="<%= ResolveUrl("~/plugins/sweetalert2/sweetalert2.all.min.js") %>"></script>
</asp:Content>
<asp:Content ID="ExpenseBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="ccExpenses" class="container-fluid py-3">
        <h1 class="h4 mb-3">Credit Card Expenses</h1>
        <div class="card"><div class="card-body">
            <div class="form-row align-items-end">
                <div class="form-group col-sm-3 col-lg-2">
                    <label for="ccMonth">Month</label><select class="form-control" id="ccMonth"></select>
                </div>
                <div class="form-group col-sm-3 col-lg-2">
                    <label for="ccYear">Year</label><select class="form-control" id="ccYear"></select>
                </div>
                <div class="form-group col-sm-6 col-lg-3">
                    <label for="ccFile">Excel file</label>
                    <input class="form-control cc-file-picker" type="file" id="ccFile" accept=".xlsx" />
                </div>
                <div class="form-group col-auto"><button type="button" class="btn btn-success" id="ccImport">Import and Approve</button></div>
                <div class="form-group col-auto"><a class="btn btn-outline-primary" download href="<%= ResolveUrl("~/Accounts/CCExpences.xlsx") %>">Download Standard Excel Format</a></div>
            </div>
        </div></div>
        <div class="card mt-3"><div class="card-body">
            <table id="ccGrid" class="table table-bordered table-striped table-sm w-100"></table>
        </div></div>
    </div>
    <script defer src="<%= ResolveUrl("~/plugins/datatables-fixedheader/js/dataTables.fixedHeader.min.js") %>"></script>
    <script defer src="<%= ResolveUrl("~/Scripts/Accounts/CreditCardExpences.js") %>?v=4"></script>
</asp:Content>
