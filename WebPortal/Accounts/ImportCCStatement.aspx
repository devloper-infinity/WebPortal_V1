<%@ Page Title="" Language="C#" MasterPageFile="~/Accounts/Accounts.Master" AutoEventWireup="true" CodeBehind="ImportCCStatement.aspx.cs" Inherits="WebPortal.Accounts.ImportCCStatement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .cc-statement {
            --statement-ink: #15314b;
            --statement-accent: #0f766e;
            --statement-border: #d7e3ed;
            max-width: 1600px;
            margin: 0 auto;
            padding: clamp(12px, 2vw, 28px);
            padding-top: 6px;
            color: var(--statement-ink);
        }
        .cc-statement-hero {
            display: flex;
            align-items: center;
            gap: 16px;
            margin-bottom: 18px;
            padding: clamp(16px, 2.2vw, 28px);
            border-radius: 16px;
            background: linear-gradient(110deg, #112940, #125063 70%, #0f766e);
            color: #fff;
        }
        .cc-statement-hero i {
            display: grid;
            place-items: center;
            width: 44px;
            height: 44px;
            flex: 0 0 44px;
            border: 1px solid rgba(255, 255, 255, .3);
            border-radius: 12px;
            background: rgba(255, 255, 255, .12);
        }
        .cc-statement-hero h1 {
            margin: 0;
            color: inherit;
            font-size: clamp(1.2rem, 2vw, 1.65rem);
            font-weight: 700;
        }
        .cc-statement-panel {
            min-width: 0;
            margin-bottom: 18px;
            padding: clamp(14px, 2vw, 24px);
            border: 1px solid var(--statement-border);
            border-radius: 16px;
            background: #fff;
            box-shadow: 0 6px 20px rgba(21, 49, 75, .06);
        }
        .cc-statement-panel h2 {
            margin: 0 0 16px;
            color: inherit;
            font-size: 1rem;
            font-weight: 700;
        }
        .cc-statement-fields {
            display: grid;
            grid-template-columns: minmax(0, 1fr) minmax(0, 1fr) minmax(0, 2fr);
            gap: 14px;
        }
        .cc-statement-fields label, .cc-statement-remark label {
            display: block;
            margin-bottom: 6px;
            font-weight: 600;
        }
        .cc-statement .form-control, .cc-statement-remark .form-control {
            min-height: 42px;
            border-color: #c5d6e6;
            border-radius: 9px;
        }
        .cc-statement .form-control:focus, .cc-statement-remark .form-control:focus {
            border-color: #168980;
            box-shadow: 0 0 0 3px rgba(15, 118, 110, .15);
        }
        .cc-statement input[type=file] {
            max-width: 100%;
            padding: 4px 7px;
            background: #f8fbfd;
        }
        .cc-statement input[type=file]::file-selector-button {
            margin-right: 9px;
            padding: 6px 10px;
            border: 0;
            border-radius: 6px;
            background: #e1f2ef;
            color: #095d55;
            font-weight: 600;
            cursor: pointer;
        }
        .cc-statement #filesdivimport {
            min-width: 0;
            overflow-wrap: anywhere;
        }
        .cc-statement-actions {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
            margin-top: 16px;
        }
        .cc-statement-actions .btn {
            min-height: 40px;
            border-radius: 8px;
            font-weight: 600;
        }
        .cc-statement .cc-statement-primary {
            border-color: #0f766e;
            background: #0f766e;
            color: #fff;
        }
        .cc-statement .cc-statement-secondary {
            border: 1px solid #b8cbdc;
            background: #f9fbfd;
            color: #15314b;
        }
        .cc-statement .cc-statement-secondary:hover {
            background: #eaf2fa;
        }
        .cc-statement-grid {
            overflow-x: auto;
        }
        .cc-statement-grid .dataTables_filter {
            display: flex;
            justify-content: flex-end;
            float: none;
            margin-bottom: 10px;
        }
        .cc-statement-grid .dataTables_filter label {
            display: flex;
            align-items: center;
            gap: 8px;
            max-width: 100%;
            margin: 0;
        }
        .cc-statement-grid .dataTables_filter input {
            min-width: 0;
            margin: 0;
        }
        .cc-statement-grid table {
            margin-bottom: 0;
        }
        .cc-statement-grid table thead th {
            padding: .65rem .75rem;
            background: #163850 !important;
            color: #fff !important;
            vertical-align: middle;
        }
        .cc-statement-grid table tbody td {
            padding: .65rem .75rem;
            border-color: #e3ecf3;
            vertical-align: middle;
        }
        .cc-statement-grid input[type=checkbox] {
            accent-color: #0f766e;
        }
        .cc-statement #tblsendemail {
            display: flex;
            flex-wrap: wrap;
            align-items: end;
            gap: 10px;
            margin-bottom: 16px;
            padding: 12px;
            border: 1px solid #d7e3ed;
            border-radius: 10px;
            background: #f5f9fc;
        }
        .cc-statement #tblsendemail > div {
            flex: 1 1 180px;
        }
        .cc-statement-remark .modal-content {
            border-radius: 16px;
        }
        .cc-statement-remark .cc-statement-fields {
            grid-template-columns: repeat(2, minmax(0, 1fr));
        }
        .cc-statement-remark .cc-remark-value {
            height: auto;
            margin-bottom: 0;
            overflow-wrap: anywhere;
            background: #f5f9fc;
        }
        .cc-statement .loading {
            display: none;
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            padding: 16px;
            border-radius: 14px;
            background: #fff;
            box-shadow: 0 10px 35px rgba(21, 49, 75, .2);
            text-align: center;
            z-index: 99999;
        }
        @media (max-width: 767px) {
            .cc-statement-fields {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }
            .cc-statement-attachment {
                grid-column: 1 / -1;
            }
        }
        @media (max-width: 479px) {
            .cc-statement-fields, .cc-statement-remark .cc-statement-fields {
                grid-template-columns: minmax(0, 1fr);
            }
            .cc-statement-actions .btn {
                flex: 1 1 100%;
            }
        }
    </style>
    <script>
        window.onload = function () {
            document.getElementById('import_attach').addEventListener('change', getFileName);
        }
        const getFileName = (event) => {
            const files = event.target.files;
            var file = files[0];
            document.getElementById("filep_import").value = files[0].name;

            const fd = new FormData();

            // add all selected files
            fd.append(event.target.name, file, file.name);
            // create the request
            const xhr = new XMLHttpRequest();

            xhr.onload = () => {
                if (xhr.status >= 200 && xhr.status < 300) {
                    // we done!
                }
            };
            var url = window.location.href;
            // path to server would be where you'd normally post the form to
            xhr.open('POST', url, true);
            xhr.send(fd);
            document.getElementById("dropzone").classList.add("dz-max-files-reached");
            document.getElementById("conentdiv").style.display = '';
            document.getElementById("filesdivimport").innerHTML = file.name;
        }


        $(document).ready(function () {
            BindYear_Import();

        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="cc-statement">
        <input id="filep_import" style="display: none;" />
        <div class="loading" id="load1">
            <img src="../images/Load_1.gif" alt="" />
            <div>One moment, please . . . .</div>
        </div>
        <header class="cc-statement-hero">
            <i class="fas fa-credit-card" aria-hidden="true"></i>
            <h1>Import Credit Card Statement</h1>
        </header>

        <section class="cc-statement-panel" aria-labelledby="statementUploadTitle">
            <h2 id="statementUploadTitle">Statement upload</h2>
            <div class="cc-statement-fields">
                <div>
                    <label for="import_month">Month</label>
                    <select id="import_month" name="import_month" class="form-control">
                                <option value="">Select</option>
                                <option value="All">All</option>
                                <option value="January">January</option>
                                <option value="February">February</option>
                                <option value="March">March</option>
                                <option value="April">April</option>
                                <option value="May">May</option>
                                <option value="June">June</option>
                                <option value="July">July</option>
                                <option value="August">August</option>
                                <option value="September">September</option>
                                <option value="October">October</option>
                                <option value="November">November</option>
                                <option value="December">December</option>
                            </select>
                </div>
                <div>
                    <label for="import_year">Year</label>
                    <select id="import_year" name="import_year" class="form-control" onchange="return getExistingData();">
                                <option value="">Select</option>
                            </select>
                </div>
                <div class="cc-statement-attachment">
                    <label for="import_attach">Attachment</label>
                    <input type="file" id="import_attach" name="import_attach" class="form-control" />
                    <div class="dropzone dropzone-multiple p-0 dz-clickable dz-file-processing dz-file-complete" id="dropzone">
                                <div class="dz-preview dz-preview-multiple m-0 d-flex flex-column" id="conentdiv" style="display: none!important;">
                                    <div class="flex-1 d-flex flex-between-center">
                                        <div id="filesdivimport" style="margin-top: 10px; margin-bottom: 10px;"></div>
                                        <div class="dropdown font-sans-serif">
                                            <button class="btn btn-link text-600 btn-sm dropdown-toggle btn-reveal dropdown-caret-none" type="button" data-bs-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
                                                <svg class="svg-inline--fa fa-ellipsis" style="display: none!important" aria-hidden="true" focusable="false" data-prefix="fas" data-icon="ellipsis" role="img" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 448 512" data-fa-i2svg="">
                                                    <path fill="currentColor" d="M120 256C120 286.9 94.93 312 64 312C33.07 312 8 286.9 8 256C8 225.1 33.07 200 64 200C94.93 200 120 225.1 120 256zM280 256C280 286.9 254.9 312 224 312C193.1 312 168 286.9 168 256C168 225.1 193.1 200 224 200C254.9 200 280 225.1 280 256zM328 256C328 225.1 353.1 200 384 200C414.9 200 440 225.1 440 256C440 286.9 414.9 312 384 312C353.1 312 328 286.9 328 256z"></path></svg><!-- <span class="fas fa-ellipsis-h"></span> Font Awesome fontawesome.com --></button>
                                            <div class="dropdown-menu dropdown-menu-end border py-2"><a class="dropdown-item" href="#!" data-dz-remove="data-dz-remove">Remove File</a></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                </div>
            </div>
            <div class="cc-statement-actions">
                <button id="btnShow" class="btn cc-statement-primary" onclick="return ImportCCStatement();">Import</button>
                <button id="btnccverify" class="btn cc-statement-secondary" onclick="return VerifyCCStatement();">Verify and Submit</button>
                <a class="btn cc-statement-secondary" href="../Templates/StatementFormat.xlsx" target="_blank">
                    <i class="fas fa-download" aria-hidden="true"></i> Download Format
                </a>
            </div>
        </section>

        <section class="cc-statement-panel" aria-labelledby="statementReviewTitle">
            <h2 id="statementReviewTitle">Statement records</h2>
            <div id="tblsendemail" style="display: none;">
                <div>
                    <label for="import_raise_employee">Employee</label>
                    <select id="import_raise_employee" name="import_raise_employee" class="form-control">
                                <option value="">Select</option>
                                <option value="209">MDK : Mahesh Khollam</option>
                                <option value="9852">LCO : Rahul Yadav</option>
                            </select>
                </div>
                <div hidden><label id="import_raise_header" class="form-control"></label></div>
                <div>
                    <label for="AV_remark1">Remark</label>
                    <textarea type="date" id="AV_remark1" name="AV_remark1" class="form-control"></textarea>
                </div>
                <button class="btn btn-primary" type="button" id="import_raise_btnsubmit" onclick="return import_raise_submit();">Send Email</button>
            </div>
            <div class="cc-statement-grid">
                <table class="table" id="invVerification" style="width: 100%;">
                    <thead>
                        <tr>
                            <th class="sort border-top" style="text-wrap: nowrap; display: none;">VerID</th>
                            <th class="sort border-top" style="text-wrap: nowrap; display: none;">HeaderID</th>
                            <%--<th class="sort border-top" style="text-wrap: nowrap;">Header</th>--%>
                            <th class="sort border-top" style="text-wrap: nowrap;">Select</th>
                            <th class="sort border-top" style="text-wrap: nowrap;">Add Remark</th>

                            <th class="sort border-top" style="text-wrap: wrap;">Email Status</th>
                            <th class="sort border-top" style="text-wrap: wrap;">System Remark</th>
                            <th class="sort border-top" style="text-wrap: nowrap;">Header</th>
                            <th class="sort border-top" style="text-wrap: nowrap;">Product</th>
                            <th class="sort border-top" style="text-wrap: nowrap;">Statement Header</th>
                            <th class="sort border-top" style="text-wrap: nowrap;">Invoice #</th>
                            <th class="sort border-top" style="text-wrap: wrap; text-align: center;">Contractual Cost</th>
                            <th class="sort border-top" style="text-wrap: wrap; text-align: center;">Statement Amount</th>
                            <th class="sort border-top" style="text-wrap: wrap; text-align: center;">Invoice Amount</th>
                            <th class="sort border-top" style="text-wrap: wrap;">Difference</th>
                            <th class="sort border-top" style="text-wrap: wrap;">Accounts Remark</th>

                            <%--<th class="sort border-top" style="text-wrap: nowrap;">Pay To</th>
                            <th class="sort border-top" style="text-wrap: nowrap;">Payment Frequency</th>
                            <th class="sort border-top" style="text-wrap: nowrap;">Cost Type</th>
                            <th class="sort border-top" style="text-wrap: nowrap;">Remark</th>
                            <th class="sort border-top" style="text-wrap: nowrap;">Invoice Attachment</th>
                            <th class="sort border-top" style="text-wrap: nowrap;">Utilization</th>
                            <th class="sort border-top" style="text-wrap: nowrap; display: none;">Provider</th>
                            <th class="sort border-top" style="text-wrap: nowrap; display: none;">Product</th>
                            <th class="sort border-top" style="text-wrap: nowrap;">Update</th>
                            <th class="sort border-top" style="text-wrap: nowrap;">CC #</th>--%>
                        </tr>
                    </thead>
                    <tbody></tbody>
                </table>
            </div>
        </section>
    </div>
    <div class="modal fade cc-statement-remark" id="import_raise_popup">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Add Remark</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="cc-statement-fields">
                        <div>
                            <label>Statement Header</label>
                            <div id="import_remark_header" class="form-control cc-remark-value"></div>
                        </div>
                        <div>
                            <label>Amount</label>
                            <div id="import_remark_amount" class="form-control cc-remark-value"></div>
                        </div>
                        <div class="cc-statement-attachment">
                            <label>System Remark</label>
                            <div id="import_remark_systemremark" class="form-control cc-remark-value"></div>
                        </div>
                        <div>
                            <label for="import_remark_UpPaidDate">Update Paid Date</label>
                            <input type="date" id="import_remark_UpPaidDate" name="import_remark_UpPaidDate" class="form-control" />
                        </div>
                        <div>
                            <label for="import_remark_remark">Remark</label>
                            <textarea id="import_remark_remark" name="import_remark_remark" class="form-control"></textarea>
                        </div>
                    </div>
                </div>
                <div class="modal-footer justify-content-between">
                    <button type="button" class="btn btn-primary" onclick="return import_remark_AddRemark();">Add Remark</button>
                    <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>
</asp:Content>
