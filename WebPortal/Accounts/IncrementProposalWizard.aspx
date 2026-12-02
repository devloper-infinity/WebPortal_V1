<%@ Page Title="Increment Proposal Wizard" Language="C#" MasterPageFile="~/Accounts/Accounts.Master" AutoEventWireup="true" CodeBehind="IncrementProposalWizard.aspx.cs" Inherits="WebPortal.Accounts.IncrementProposalWizard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"><link rel="stylesheet" href="../Content/IncrementProposalWizard.css" /></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div id="ipwLoader"><div><img src="../images/Load_1.gif" alt="Loading" />Loading increment proposal...</div></div>
<main class="ipw-page">
 <header class="ipw-header"><i class="fas fa-chart-line"></i><div><h1>Increment Proposal</h1><p>Review eligible employees, prepare proposals, and complete final processing.</p></div></header>
 <section class="ipw-card">
  <nav class="ipw-tabs" aria-label="Increment proposal steps"><button type="button" data-step="1" class="active">Step 1: Due For Increment</button><button type="button" data-step="2">Step 2: Selected For Increment</button><button type="button" data-step="3">Step 3: Final Report</button></nav>
  <div class="ipw-toolbar"><div><strong id="ipwTitle">Eligible Employees</strong><small id="ipwDomain"></small></div><div class="ipw-actions"><button id="ipwProductive" class="btn btn-outline-primary report" type="button">Productive Detailed Report</button><button id="ipwTask" class="btn btn-outline-primary report" type="button">Task Detailed Report</button><button id="ipwPrimary" class="btn btn-primary" type="button"><i class="fas fa-arrow-right"></i> Proceed to Step 2</button></div></div>
  <div id="ipwMessage" class="alert" role="alert"></div><div class="table-responsive"><table id="ipwTable" class="table table-bordered table-striped table-sm w-100"></table></div>
 </section>
</main>
<div class="modal fade" id="ipwReportModal" tabindex="-1"><div class="modal-dialog modal-xl"><div class="modal-content"><div class="modal-header"><h5 class="modal-title">Detailed Report</h5><button type="button" class="close" data-dismiss="modal">&times;</button></div><div class="modal-body"><ul class="nav nav-tabs" id="ipwReportTabs"></ul><div id="ipwReportSheets"></div></div></div></div></div>
<script src="../plugins/datatables/jquery.dataTables.min.js"></script><script src="../plugins/datatables-bs4/js/dataTables.bootstrap4.min.js"></script><script src="../plugins/datatables-buttons/js/dataTables.buttons.min.js"></script><script src="../plugins/datatables-buttons/js/buttons.html5.min.js"></script><script src="../Scripts/Accounts/IncrementProposalWizard.js"></script>
</asp:Content>
