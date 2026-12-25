<%@ Page Title="Credit Card Reconciliation" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="CreditCardReconcillation2.aspx.cs" Inherits="WebPortal.Admin.CreditCardReconcillation2" %>

<asp:Content ID="ReconciliationHead" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/plugins/datatables-fixedheader/css/fixedHeader.bootstrap4.min.css") %>" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/plugins/datatables-fixedcolumns/css/fixedColumns.bootstrap4.min.css") %>" />
    <style>
        #ccr2ReconciliationPane .ccr-form-heading { margin: .4rem 0 .85rem; padding: .55rem .75rem; border-radius: 7px; background: #edf5f7; color: #214a58; font-size: .92rem; font-weight: 700; }
        :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-filters {
            margin: 0 0 1rem;
            padding: .9rem .65rem 0;
            border: 1px solid #e2ebf0;
            border-radius: 12px;
            background: #f5f9fb;
        }

        :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-toolbar,
        :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-footer {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: .75rem;
            padding: .75rem 0;
        }

            :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-toolbar .dataTables_filter,
            :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-toolbar .dataTables_filter label,
            :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-footer .dataTables_paginate {
                margin: 0;
            }

                :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-toolbar .dataTables_filter input {
                    margin-left: .55rem;
                    min-height: 36px;
                }

            :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-toolbar .dt-buttons {
                float: none;
                padding: 0;
                margin-left: auto;
            }

        :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-status {
            display: inline-flex;
            padding: 3px;
            gap: 2px;
            border-radius: 10px;
            background: #eaf1f5;
        }

            :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-status button,
            :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-export,
            :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-action,
            #ccr2DetailsPane #ccr2DetailsShow {
                border: 1px solid transparent;
                border-radius: 7px;
                padding: .42rem .75rem;
                background: #e7f4f1;
                color: #115f58;
                box-shadow: none;
                font-weight: 650;
            }

            :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-status button {
                background: transparent;
                color: #41596e;
            }

                :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-status button.active,
                #ccr2DetailsPane #ccr2DetailsShow {
                    background: #0c766c;
                    color: #fff;
                }

        #ccr2DetailsPane #ccr2DetailsShow {
            min-height: 43px;
        }

        :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-action:hover,
        :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-export:hover {
            background: #d4ebe6;
        }

        :is(#ccr2DetailsPane, #ccr2AllProductsPane) .dataTables_scroll {
            border: 1px solid #dce6ed;
            border-radius: 10px;
            overflow: hidden;
        }

        table.ccr-details-table thead th {
            background: #17374c !important;
            color: #fff !important;
            border-color: #29485c !important;
            padding: .75rem .8rem;
            white-space: nowrap;
            vertical-align: middle;
        }

        table.ccr-details-table tbody td {
            padding: .7rem .8rem;
            vertical-align: middle;
            border-color: #e5edf2;
            color: #243e52;
        }

        table.ccr-details-table tbody tr:nth-of-type(odd) {
            background: #f6fafb;
        }

        table.ccr-details-table tbody tr:hover {
            background: #eaf5f3;
        }

        table.ccr-details-table tbody td.dtfc-fixed-left {
            background: #fff;
        }

        table.ccr-details-table tbody tr:nth-of-type(odd) td.dtfc-fixed-left {
            background: #f6fafb;
        }

        table.ccr-details-table tbody tr:hover td.dtfc-fixed-left {
            background: #eaf5f3;
        }

        table.ccr-details-table tr > :nth-child(4).dtfc-fixed-left {
            box-shadow: 3px 0 5px rgba(23, 55, 76, .12);
        }

        table.ccr-details-table .ccr-details-product {
            min-width: 15rem;
            max-width: 24rem;
            overflow-wrap: anywhere;
        }

        table.ccr-details-table .ccr-details-remark {
            min-width: 22rem;
            max-width: 32rem;
            white-space: normal;
            overflow-wrap: anywhere;
        }

        table.ccr-details-table .ccr-details-inline {
            white-space: nowrap;
        }

        table.ccr-details-table .ccr-details-actions {
            text-align: center;
            min-width: 5.5rem;
        }

        :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-actions .ccr-details-action {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            width: 32px;
            height: 32px;
            padding: 0;
            border: 0;
            background: transparent;
            color: #2463eb;
            font-size: 1.05rem;
        }

            :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-actions .ccr-details-action:hover,
            :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-actions .ccr-details-action:focus-visible {
                background: #eaf1ff;
            }

        table.ccr-details-table .ccr-details-number {
            text-align: right;
            white-space: nowrap;
            font-variant-numeric: tabular-nums;
        }

        .ccr-rate-popup.swal2-popup {
            border-radius: 16px;
            color: #17324a;
        }

        .ccr-rate-popup .ccr-rate-product {
            margin: 0 0 .9rem;
            color: #526174;
            overflow-wrap: anywhere;
        }

        .ccr-rate-popup .ccr-rate-fields {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: .9rem;
            padding: 1rem;
            border: 1px solid #dce7ed;
            border-radius: 12px;
            background: #f3f8fa;
            text-align: left;
        }

        .ccr-rate-popup .ccr-rate-fields label {
            margin: 0;
            font-size: .875rem;
            font-weight: 600;
        }

        .ccr-rate-popup .ccr-rate-fields .form-control {
            min-height: 40px;
            margin-top: .35rem;
            border-radius: 8px;
        }

        @media (max-width: 420px) {
            .ccr-rate-popup .ccr-rate-fields {
                grid-template-columns: minmax(0, 1fr);
            }
        }

        @media (max-width: 575px) {
            :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-toolbar .dt-buttons {
                margin-left: 0;
            }

            :is(#ccr2DetailsPane, #ccr2AllProductsPane) .ccr-details-toolbar .dataTables_filter {
                width: 100%;
                text-align: left;
            }
        }
        @media (min-width: 992px) {
            #ccr2ReconciliationPane .ccr-amount-row > .form-group,
            #ccr2ReconciliationPane .ccr-invoice-row > .form-group { flex: 0 0 20%; max-width: 20%; }
        }
    </style>
    <script src="<%= ResolveUrl("~/plugins/sweetalert2/sweetalert2.all.min.js") %>"></script>
    <style>
        #ccr2 {
            --ink: #172b40;
            --muted: #526a7c;
            --line: #dce6ed;
            --accent: #0c766c;
            max-width: 1440px;
            padding-top: 4px;
            color: var(--ink);
        }

            #ccr2 .ccr-hero {
                padding: clamp(.65rem, 1.4vw, 1.15rem) clamp(1.35rem, 3vw, 2.35rem);
                margin-bottom: 1.35rem;
                border-radius: 18px;
                background: linear-gradient(115deg, #12263c, #164358 62%, #0b675e);
                color: white;
                box-shadow: 0 12px 28px rgba(24, 52, 70, .16);
            }

                #ccr2 .ccr-hero h1 {
                    margin: 0 0 .4rem;
                    color: inherit;
                    font-size: clamp(1.2rem, 2.2vw, 1.65rem);
                    font-weight: 750;
                }

                #ccr2 .ccr-hero p {
                    margin: 0;
                    color: #e1eff3;
                    font-size: .8rem;
                }

            #ccr2 .ccr-tabs {
                display: flex;
                flex-wrap: wrap;
                gap: .35rem;
                margin: 0 0 1rem;
            }

                #ccr2 .ccr-tabs .nav-link {
                    color: var(--ink);
                    background: #fff;
                    border: 1px solid var(--line);
                    border-radius: 9px;
                    font-weight: 650;
                }

                    #ccr2 .ccr-tabs .nav-link.active {
                        background: var(--accent);
                        border-color: var(--accent);
                        color: #fff;
                    }

            #ccr2 .ccr-panel {
                padding: clamp(1rem, 2.3vw, 1.6rem);
                margin-bottom: 1rem;
                border: 1px solid var(--line);
                border-radius: 16px;
                background: #fff;
                box-shadow: 0 6px 20px rgba(28, 50, 68, .05);
            }

            #ccr2 .ccr-panel-title {
                display: flex;
                align-items: center;
                gap: .85rem;
                border-bottom: 1px solid var(--line);
                padding-bottom: .9rem;
                margin: 0 0 1.15rem;
                font-size: 1.12rem;
                font-weight: 700;
            }

                #ccr2 .ccr-panel-title::before {
                    content: "";
                    width: .3rem;
                    height: 1.2rem;
                    border-radius: 6px;
                    background: var(--accent);
                }

            #ccr2 .form-row {
                margin-right: -.55rem;
                margin-left: -.55rem;
            }

            #ccr2 .form-group {
                min-width: 0;
                padding-right: .55rem;
                padding-left: .55rem;
                margin-bottom: 1rem;
            }

            #ccr2 label {
                display: block;
                color: var(--ink);
                font-size: .84rem;
                font-weight: 650;
                margin-bottom: .4rem;
            }

            #ccr2 .form-control {
                min-height: 43px;
                height: auto;
                padding: .58rem .75rem;
                border: 1px solid #cbd9e3;
                border-radius: 9px;
                background-color: #fff;
                color: var(--ink);
                font-size: .92rem;
            }

                #ccr2 .form-control:focus {
                    border-color: var(--accent);
                    box-shadow: 0 0 0 3px rgba(12, 118, 108, .14);
                }

                #ccr2 .form-control:disabled {
                    background: #edf2f5;
                    cursor: not-allowed;
                }

            #ccr2 .ccr-contract {
                background: #f8fbfc;
            }

                #ccr2 .ccr-contract label {
                    color: var(--muted);
                }

                #ccr2 .ccr-contract .form-control {
                    background: #edf4f7;
                    border-color: #e1ebf0;
                    font-weight: 650;
                }

                    #ccr2 .ccr-contract .form-control::placeholder {
                        color: #647b8e;
                    }

            #ccr2 textarea.form-control {
                min-height: 94px;
                resize: vertical;
            }

            #ccr2 #ccr2InvoiceFile {
                padding: .35rem;
            }

                #ccr2 #ccr2InvoiceFile::file-selector-button {
                    border: 0;
                    border-radius: 6px;
                    padding: .37rem .65rem;
                    margin-right: .65rem;
                    background: #e6f4f1;
                    color: #0a645c;
                    font-weight: 650;
                    cursor: pointer;
                }

            #ccr2 .ccr-hint {
                display: block;
                margin-top: .45rem;
                color: var(--muted);
                font-size: .8rem;
            }

            #ccr2 .ccr-actions {
                display: flex;
                justify-content: flex-end;
                padding-top: .85rem;
                border-top: 1px solid var(--line);
            }

        #ccr2Submit {
            min-height: 44px;
            padding: .55rem 1.4rem;
            border-radius: 9px;
            background: var(--accent);
            border-color: var(--accent);
            font-weight: 700;
        }

            #ccr2Submit:hover:not(:disabled) {
                background: #085d55;
                border-color: #085d55;
            }

        @media (max-width: 575px) {
            #ccr2Submit {
                width: 100%;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="ReconciliationBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="ccr2" runat="server" clientidmode="Static" class="container-fluid pb-3">
        <header class="ccr-hero">
            <h1>Credit Card Reconciliation</h1>
            <p>Add invoice products and reconcile card charges against their contracts.</p>
        </header>
        <nav aria-label="Credit card workflows">
            <div class="nav nav-pills ccr-tabs" role="tablist">
                <a id="ccr2ProductTab" class="nav-link active" data-toggle="tab" href="#ccr2ProductPane" role="tab" aria-controls="ccr2ProductPane" aria-selected="true">Add New Products</a>
                <a id="ccr2AllProductsTab" class="nav-link" data-toggle="tab" href="#ccr2AllProductsPane" role="tab" aria-controls="ccr2AllProductsPane" aria-selected="false">All Products</a>
                <a id="ccr2StatementTab" class="nav-link" data-toggle="tab" href="#ccr2StatementPane" role="tab" aria-controls="ccr2StatementPane" aria-selected="false">Credit Card Statement</a>
                <a id="ccr2ReconciliationTab" class="nav-link" data-toggle="tab" href="#ccr2ReconciliationPane" role="tab" aria-controls="ccr2ReconciliationPane" aria-selected="false">Credit Card Reconciliation</a>
                <a id="ccr2DetailsTab" class="nav-link" data-toggle="tab" href="#ccr2DetailsPane" role="tab" aria-controls="ccr2DetailsPane" aria-selected="false">Reconciliation Details</a>
            </div>
        </nav>
        <div class="tab-content">
            <div id="ccr2ProductPane" class="tab-pane fade show active" role="tabpanel" aria-labelledby="ccr2ProductTab">
                <section class="ccr-panel" aria-labelledby="ccr2NewProductTitle">
                    <h2 class="ccr-panel-title" id="ccr2NewProductTitle">Add New Product</h2>
                    <div class="form-row">
                        <div class="form-group col-sm-6 col-xl-3">
                            <label for="ccr2NewHeader">Service Provider <span class="text-danger" aria-hidden="true">*</span></label>
                            <select id="ccr2NewHeader" data-product-field="Header" class="form-control" required>
                                <option value="">-- Select Service Provider --</option>
                                <option value="__add_new__">ADD New</option>
                            </select>
                            <div id="ccr2NewHeaderField" class="mt-2" hidden>
                                <label for="ccr2CustomHeader">New Header <span class="text-danger" aria-hidden="true">*</span></label>
                                <input id="ccr2CustomHeader" data-product-field="NewHeader" class="form-control" type="text" maxlength="255" disabled />
                            </div>
                        </div>
                        <div class="form-group col-sm-6 col-xl-3">
                            <label for="ccr2NewDomain">Domain <span class="text-danger" aria-hidden="true">*</span></label>
                            <select id="ccr2NewDomain" data-product-field="Domain" class="form-control" required>
                                <option value="">Select</option>
                                <option value="__add_new__">Add New Domain</option>
                            </select>
                        </div>
                        <div class="form-group col-sm-6 col-xl-3" id="ccr2NewDomainField" hidden>
                            <label for="ccr2NewNewDomain">New Domain <span class="text-danger" aria-hidden="true">*</span></label>
                            <input id="ccr2NewNewDomain" data-product-field="NewDomain" class="form-control" type="text" maxlength="255" disabled />
                        </div>
                        <div class="form-group col-sm-6 col-xl-3">
                            <label for="ccr2NewSubHeader">Sub-Header</label>
                            <input id="ccr2NewSubHeader" data-product-field="SubHeader" class="form-control" type="text" maxlength="500" />
                        </div>
                        <div class="form-group col-sm-6 col-xl-3">
                            <label for="ccr2NewProduct">Product <span class="text-danger" aria-hidden="true">*</span></label>
                            <input id="ccr2NewProduct" data-product-field="Product" class="form-control" type="text" maxlength="500" required />
                        </div>
                        <div class="form-group col-sm-6 col-xl-3">
                            <label for="ccr2NewPayTo">Pay To <span class="text-danger" aria-hidden="true">*</span></label>
                            <input id="ccr2NewPayTo" data-product-field="PayTo" class="form-control" type="text" maxlength="500" required />
                        </div>
                        <div class="form-group col-sm-6 col-xl-3">
                            <label for="ccr2NewPaymentFreq">Payment Frequency <span class="text-danger" aria-hidden="true">*</span></label>
                            <select id="ccr2NewPaymentFreq" data-product-field="PaymentFreq" class="form-control" required>
                                <option value="">Select</option>
                                <option value="OneTime">One-Time</option>
                                <option value="Monthly">Monthly</option>
                                <option value="Yearly">Yearly</option>
                            </select>
                        </div>
                        <div class="form-group col-sm-6 col-xl-3">
                            <label for="ccr2NewCostType">Cost Type <span class="text-danger" aria-hidden="true">*</span></label>
                            <select id="ccr2NewCostType" data-product-field="CostType" class="form-control" required>
                                <option value="">Select</option>
                                <option value="Variable">Variable</option>
                                <option value="Fixed">Fixed</option>
                            </select>
                        </div>
                        <div class="form-group col-sm-6 col-xl-3">
                            <label for="ccr2NewEffectiveFrom">Effective From <span class="text-danger" aria-hidden="true">*</span></label>
                            <input id="ccr2NewEffectiveFrom" data-product-field="EffectiveFrom" class="form-control" type="date" min="1753-01-01" required />
                        </div>
                        <div class="form-group col-sm-6 col-xl-3">
                            <label for="ccr2NewEffectiveTo">Effective To</label>
                            <input id="ccr2NewEffectiveTo" data-product-field="EffectiveTo" class="form-control" type="date" min="1753-01-01" />
                        </div>
                        <div class="form-group col-sm-6 col-xl-3">
                            <label for="ccr2NewContQuantity">Contractual Quantity <span class="text-danger" aria-hidden="true">*</span></label>
                            <input id="ccr2NewContQuantity" data-product-field="ContQuantity" class="form-control" type="number" min="0" max="2147483647" step="1" required />
                        </div>
                        <div class="form-group col-sm-6 col-xl-3">
                            <label for="ccr2NewContPerUnitCost">Contractual Per Unit Cost <span class="text-danger" aria-hidden="true">*</span></label>
                            <input id="ccr2NewContPerUnitCost" data-product-field="ContPerUnitCost" class="form-control" type="number" min="0" step="0.01" required />
                        </div>
                        <div class="form-group col-sm-6 col-xl-3">
                            <label for="ccr2NewContractualUsage">Contractual Usage <span class="text-danger" aria-hidden="true">*</span></label>
                            <input id="ccr2NewContractualUsage" data-product-field="ContractualUsage" class="form-control" type="number" min="0" step="0.01" required />
                        </div>
                        <div class="form-group col-sm-6 col-xl-3">
                            <label for="ccr2NewChargeableAmt">Chargeable Amount <span class="text-danger" aria-hidden="true">*</span></label>
                            <input id="ccr2NewChargeableAmt" data-product-field="ChargeableAmt" class="form-control" type="number" min="0" step="0.01" required />
                        </div>
                    </div>
                    <div class="ccr-actions">
                        <button id="ccr2CreateProduct" class="btn btn-primary" type="button" disabled>Add Product</button>
                    </div>
                </section>
            </div>
            <div id="ccr2ReconciliationPane" class="tab-pane fade" role="tabpanel" aria-labelledby="ccr2ReconciliationTab">
                <section class="ccr-panel" aria-labelledby="ccrSelection">
                    <div>
                        <h2 class="ccr-panel-title" id="ccrSelection">Invoice selection</h2>
                        <div class="form-row">
                            <div class="form-group col-sm-6 col-lg-3">
                                <label for="ccr2Header">Service Provider <span class="text-danger" aria-hidden="true">*</span></label>
                                <select id="ccr2Header" name="Header" class="form-control" required>
                                    <option value="">Select</option>
                                </select>
                            </div>
                            <div class="form-group col-sm-6 col-lg-3">
                                <label for="ccr2Domain">Domain <span class="text-danger" aria-hidden="true">*</span></label>
                                <select id="ccr2Domain" name="Domain" class="form-control" required>
                                    <option value="">Select</option>
                                </select>
                            </div>
                            <div class="form-group col-sm-6 col-lg-2">
                                <label for="ccr2SubHeader">Sub-Header <span class="text-danger" aria-hidden="true">*</span></label>
                                <select id="ccr2SubHeader" name="SubHeader" class="form-control" required disabled>
                                    <option value="">Select</option>
                                </select>
                            </div>
                            <div class="form-group col-sm-6 col-lg-4">
                                <label for="ccr2HeaderID">Product <span class="text-danger" aria-hidden="true">*</span></label>
                                <select id="ccr2HeaderID" name="HeaderID" class="form-control" required>
                                    <option value="">Select</option>
                                </select>
                            </div>
                        </div>
                    </div>
                </section>
                <section class="ccr-panel ccr-contract" aria-labelledby="ccrContract">
                    <div>
                        <h2 class="ccr-panel-title" id="ccrContract">Contract and previous month</h2>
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
                <section class="ccr-panel" aria-labelledby="ccrDetails">
                    <div>
                        <h2 class="ccr-panel-title" id="ccrDetails">Reconciliation details</h2>
                        <h3 class="ccr-form-heading">Invoice details</h3>
                        <div class="form-row ccr-invoice-row">
                            <div class="form-group col-sm-6 col-xl-3">
                                <label for="ccr2BillingDate">Billing Date <span class="text-danger" aria-hidden="true">*</span></label>
                                <input id="ccr2BillingDate" name="BillingDate" class="form-control" type="date" required />
                            </div>
                            <div class="form-group col-sm-6 col-xl-3">
                                <label for="ccr2StatementMonth">Statement Month <span class="text-danger" aria-hidden="true">*</span></label>
                                <select id="ccr2StatementMonth" name="StatementMonth" class="form-control" required></select>
                            </div>
                            <div class="form-group col-sm-6 col-xl-3">
                                <label for="ccr2StatementYear">Statement Year <span class="text-danger" aria-hidden="true">*</span></label>
                                <select id="ccr2StatementYear" name="StatementYear" class="form-control" required></select>
                            </div>
                            <div class="form-group col-sm-6 col-xl-3">
                                <label for="ccr2InvoiceHeader">Invoice Header</label>
                                <input id="ccr2InvoiceHeader" name="InvoiceHeader" class="form-control" type="text" maxlength="500" />
                            </div>
                            <div class="form-group col-sm-6 col-xl-3">
                                <label for="ccr2InvoiceNo">Invoice No. <span class="text-danger" aria-hidden="true">*</span></label>
                                <input id="ccr2InvoiceNo" name="InvoiceNo" class="form-control" type="text" maxlength="100" required />
                            </div>
                        </div>
                        <h3 class="ccr-form-heading">Payment details</h3>
                        <div class="form-row">
                            <div class="form-group col-sm-6 col-xl-3">
                                <label for="ccr2CreditCard">Credit Card No. <span class="text-danger" aria-hidden="true">*</span></label>
                                <select id="ccr2CreditCard" name="CreditCard" class="form-control" required>
                                    <option value="">Select</option>
                                </select>
                            </div>
                            <div class="form-group col-sm-6">
                                <label for="ccr2InvoiceFile">Invoice Attachment <span class="text-danger" aria-hidden="true">*</span></label>
                                <input id="ccr2InvoiceFile" name="InvoiceFile" class="form-control" type="file" accept=".pdf,.png,.jpg,.jpeg,.doc,.docx,.xls,.xlsx" aria-describedby="ccrFileHint" required />
                                <small id="ccrFileHint" class="ccr-hint">PDF, image, Word, or Excel &middot; Up to 10 MB</small>
                                <small id="ccr2SavedAttachment" class="ccr-hint" hidden>An attachment is already saved. Choose a file only to replace it.</small>
                            </div>
                        </div>
                        <h3 class="ccr-form-heading">Amount &amp; tax</h3>
                        <div class="form-row ccr-amount-row">
                            <div class="form-group col-sm-6 col-xl-3">
                                <label for="ccr2ActualInvoiceAmount">Actual Invoice Amount <span class="text-danger" aria-hidden="true">*</span></label>
                                <input id="ccr2ActualInvoiceAmount" name="ActualInvoiceAmount" class="form-control" type="number" min="0" step="0.01" required />
                            </div>
                            <div class="form-group col-sm-6 col-xl-3">
                                <label for="ccr2TaxPercent">Tax %</label>
                                <input id="ccr2TaxPercent" name="TaxPercent" class="form-control" type="number" min="0" step="0.01" />
                            </div>
                            <div class="form-group col-sm-6 col-xl-3">
                                <label for="ccr2TaxAmount">Tax Amount</label>
                                <input id="ccr2TaxAmount" class="form-control" type="number" readonly />
                            </div>
                            <div class="form-group col-sm-6 col-xl-3">
                                <label for="ccr2InvoiceAmount">Total Invoice Amount</label>
                                <input id="ccr2InvoiceAmount" name="InvoiceAmount" class="form-control" type="number" readonly aria-describedby="ccr2TotalHint" />
                                <small id="ccr2TotalHint" class="ccr-hint">Actual amount plus tax</small>
                            </div>
                            <div class="form-group col-sm-6 col-xl-3">
                                <label for="ccr2CollectiveInvoiceAmount">Collective Invoice Amount</label>
                                <input id="ccr2CollectiveInvoiceAmount" name="CollectiveInvoiceAmount" class="form-control" type="number" min="0" step="0.01" />
                            </div>
                        </div>
                        <h3 class="ccr-form-heading">Reconciliation information</h3>
                        <div class="form-row">
                            <div class="form-group col-sm-6">
                                <label for="ccr2Quantity">Resources Engaged Count <span class="text-danger" aria-hidden="true">*</span></label>
                                <input id="ccr2Quantity" name="Quantity" class="form-control" type="number" min="0" max="2147483647" step="1" required />
                            </div>
                            <div class="form-group col-sm-6">
                                <label for="ccr2ContractRate">Contract Rate <span class="text-danger" aria-hidden="true">*</span></label>
                                <input id="ccr2ContractRate" name="ContractRate" class="form-control" type="number" min="0" step="0.01" required />
                            </div>
                            <div class="form-group col-sm-6">
                                <label for="ccr2Utilization">Users/Accounts <span class="text-danger" aria-hidden="true">*</span></label>
                                <textarea id="ccr2Utilization" name="Utilization" class="form-control" rows="3" maxlength="5000" required></textarea>
                            </div>
                            <div class="form-group col-sm-6">
                                <label for="ccr2Remark">Remark</label>
                                <textarea id="ccr2Remark" name="Remark" class="form-control" rows="3" maxlength="5000"></textarea>
                            </div>
                        </div>
                    </div>
                    <div class="ccr-actions">
                        <button id="ccr2Submit" type="button" class="btn btn-primary" disabled>Submit reconciliation</button>
                    </div>
                </section>
            </div>
            <div id="ccr2DetailsPane" runat="server" clientidmode="Static" class="tab-pane fade" role="tabpanel" aria-labelledby="ccr2DetailsTab">
                <section class="ccr-panel" aria-labelledby="ccr2DetailsHeading">
                    <h2 id="ccr2DetailsHeading" class="ccr-panel-title">Reconciliation Details</h2>
                    <div class="form-row align-items-end ccr-details-filters">
                        <div class="form-group col-sm-6 col-lg-3">
                            <label for="ccr2DetailsMonth">Month</label><select id="ccr2DetailsMonth" class="form-control"></select></div>
                        <div class="form-group col-sm-6 col-lg-3">
                            <label for="ccr2DetailsYear">Year</label><select id="ccr2DetailsYear" class="form-control"></select></div>
                        <div class="form-group col-auto">
                            <button id="ccr2DetailsShow" type="button" class="btn btn-primary">Show</button></div>
                    </div>
                    <table id="ccr2DetailsGrid" class="table table-hover ccr-details-table w-100" aria-label="Reconciliation Details"></table>
                </section>
            </div>
            <div id="ccr2StatementPane" class="tab-pane fade" role="tabpanel" aria-labelledby="ccr2StatementTab">
                <section class="ccr-panel" aria-labelledby="ccr2StatementHeading">
                    <h2 id="ccr2StatementHeading" class="ccr-panel-title">Credit Card Statement</h2>
                    <div class="form-row align-items-end">
                        <div class="form-group col-sm-5 col-lg-3">
                            <label for="ccr2ViewStatementMonth">Month</label>
                            <select id="ccr2ViewStatementMonth" class="form-control"><option value="">Select</option></select>
                        </div>
                        <div class="form-group col-sm-5 col-lg-3">
                            <label for="ccr2ViewStatementYear">Year</label>
                            <select id="ccr2ViewStatementYear" class="form-control"><option value="">Select</option></select>
                        </div>
                        <div class="form-group col-auto">
                            <button id="ccr2StatementShow" type="button" class="btn btn-primary">Show</button>
                        </div>
                    </div>
                    <table id="ccr2StatementGrid" class="table table-hover ccr-details-table w-100" aria-label="Credit Card Statement"></table>
                </section>
            </div>
            <div id="ccr2AllProductsPane" class="tab-pane fade" role="tabpanel" aria-labelledby="ccr2AllProductsTab">
                <section class="ccr-panel" aria-labelledby="ccr2AllProductsHeading">
                    <h2 id="ccr2AllProductsHeading" class="ccr-panel-title">All Products</h2>
                    <div class="ccr-details-status mb-2" role="group" aria-label="Product status">
                        <button type="button" class="btn btn-outline-primary active" data-ccr-status="active" aria-controls="ccr2ActiveProductsPanel" aria-pressed="true">Active</button>
                        <button type="button" class="btn btn-outline-primary" data-ccr-status="deactivated" aria-controls="ccr2DisabledProductsPanel" aria-pressed="false">Disabled</button>
                    </div>
                    <div id="ccr2ActiveProductsPanel">
                        <table id="ccr2AllProductsGrid" class="table table-hover ccr-details-table w-100" aria-label="Active Products"></table>
                    </div>
                    <div id="ccr2DisabledProductsPanel" hidden>
                        <table id="ccr2AllProductsDisabledGrid" class="table table-hover ccr-details-table w-100" aria-label="Disabled Products"></table>
                    </div>
                </section>
            </div>
        </div>
    </div>
    <script defer src="<%= ResolveUrl("~/Scripts/Functions/CreditCardReconcillation2.js") %>?v=18"></script>
    <script defer src="<%= ResolveUrl("~/plugins/datatables-fixedheader/js/dataTables.fixedHeader.min.js") %>"></script>
    <script defer src="<%= ResolveUrl("~/plugins/datatables-fixedcolumns/js/dataTables.fixedColumns.min.js") %>"></script>
    <script defer src="<%= ResolveUrl("~/Scripts/Functions/CreditCardReconciliationDetails.js") %>?v=18"></script>
    <script defer src="<%= ResolveUrl("~/Scripts/Functions/CreditCardReconciliationStatement.js") %>?v=2"></script>
</asp:Content>
