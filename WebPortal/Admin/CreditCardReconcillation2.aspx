<%@ Page Title="Credit Card Reconciliation" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="CreditCardReconcillation2.aspx.cs" Inherits="WebPortal.Admin.CreditCardReconcillation2" %>

<asp:Content ID="ReconciliationHead" ContentPlaceHolderID="head" runat="server">
    <script src="<%= ResolveUrl("~/plugins/sweetalert2/sweetalert2.all.min.js") %>"></script>
</asp:Content>
<asp:Content ID="ReconciliationBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="ccr2" class="container-fluid py-3">
        <h1 class="h4 mb-3">Credit Card Reconciliation</h1>
        <section class="card mb-3">
            <div class="card-body">
                <h2 class="h6 mb-3">Invoice selection</h2>
                <div class="form-row">
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2Header">Header <span class="text-danger" aria-hidden="true">*</span></label>
                        <select id="ccr2Header" name="Header" class="form-control" required><option value="">Select</option></select>
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2Domain">Domain <span class="text-danger" aria-hidden="true">*</span></label>
                        <select id="ccr2Domain" name="Domain" class="form-control" required><option value="">Select</option></select>
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2HeaderID">Product <span class="text-danger" aria-hidden="true">*</span></label>
                        <select id="ccr2HeaderID" name="HeaderID" class="form-control" required><option value="">Select</option></select>
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2BillingDate">Billing Date <span class="text-danger" aria-hidden="true">*</span></label>
                        <input id="ccr2BillingDate" name="BillingDate" class="form-control" type="date" required />
                    </div>
                </div>
            </div>
        </section>
        <section class="card mb-3">
            <div class="card-body">
                <h2 class="h6 mb-3">Contract and previous month</h2>
                <div class="form-row">
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2PayTo">Pay To</label>
                        <input id="ccr2PayTo" name="PayTo" class="form-control" type="text" readonly />
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2Frequency">Payment Frequency</label>
                        <input id="ccr2Frequency" name="Frequency" class="form-control" type="text" readonly />
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2CostType">Cost Type</label>
                        <input id="ccr2CostType" name="CostType" class="form-control" type="text" readonly />
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2ContractQuantity">Contractual Quantity</label>
                        <input id="ccr2ContractQuantity" name="ContractQuantity" class="form-control" type="text" readonly />
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2UnitCost">Contractual Per Unit Cost</label>
                        <input id="ccr2UnitCost" name="UnitCost" class="form-control" type="text" readonly />
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2PreviousAmount">Prev. Month Charged Amount</label>
                        <input id="ccr2PreviousAmount" name="PreviousAmount" class="form-control" type="text" readonly />
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2PreviousQuantity">Prev. Month Quantity</label>
                        <input id="ccr2PreviousQuantity" name="PreviousQuantity" class="form-control" type="text" readonly />
                    </div>
                </div>
            </div>
        </section>
        <section class="card mb-3">
            <div class="card-body">
                <h2 class="h6 mb-3">Reconciliation details</h2>
                <div class="form-row">
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2Quantity">Current Quantity <span class="text-danger" aria-hidden="true">*</span></label>
                        <input id="ccr2Quantity" name="Quantity" class="form-control" type="number" min="0" max="2147483647" step="1" required />
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2Utilization">Contractual Usage <span class="text-danger" aria-hidden="true">*</span></label>
                        <input id="ccr2Utilization" name="Utilization" class="form-control" type="number" min="0" step="0.01" required />
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2EffectiveFrom">Effective From <span class="text-danger" aria-hidden="true">*</span></label>
                        <input id="ccr2EffectiveFrom" name="EffectiveFrom" class="form-control" type="date" required />
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2EffectiveTo">Effective To <span class="text-danger" aria-hidden="true">*</span></label>
                        <input id="ccr2EffectiveTo" name="EffectiveTo" class="form-control" type="date" required />
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2InvoiceAmount">Amount Charge + Tax <span class="text-danger" aria-hidden="true">*</span></label>
                        <input id="ccr2InvoiceAmount" name="InvoiceAmount" class="form-control" type="number" min="0" step="0.01" required />
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2Difference">Difference <span class="text-danger" aria-hidden="true">*</span></label>
                        <input id="ccr2Difference" name="Difference" class="form-control" type="number" step="0.01" required />
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2InvoiceNo">Invoice # <span class="text-danger" aria-hidden="true">*</span></label>
                        <input id="ccr2InvoiceNo" name="InvoiceNo" class="form-control" type="text" maxlength="100" required />
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2CreditCard">CC # <span class="text-danger" aria-hidden="true">*</span></label>
                        <select id="ccr2CreditCard" name="CreditCard" class="form-control" required><option value="">Select</option></select>
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2Remark">Remark</label>
                        <textarea id="ccr2Remark" name="Remark" class="form-control" rows="3" maxlength="5000"></textarea>
                    </div>
                    <div class="form-group col-sm-6 col-xl-3">
                        <label for="ccr2InvoiceFile">Invoice Upload <span class="text-danger" aria-hidden="true">*</span></label>
                        <input id="ccr2InvoiceFile" name="InvoiceFile" class="form-control" type="file" accept=".pdf,.png,.jpg,.jpeg,.doc,.docx,.xls,.xlsx" required />
                    </div>
                </div>
            </div>
        </section>
        <button id="ccr2Submit" type="button" class="btn btn-primary" disabled>Submit</button>
    </div>
    <script defer src="<%= ResolveUrl("~/Scripts/Functions/CreditCardReconcillation2.js") %>?v=1"></script>
</asp:Content>
