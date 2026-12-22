(function ($) {
    "use strict";

    function initializeGrid(prefix, productsOnly) {
        var pane = $("#" + prefix + "Pane");
        var month = $("#" + prefix + "Month"), year = $("#" + prefix + "Year");
        var show = $("#" + prefix + "Show");
        var tab = $("#" + prefix + "Tab");
        var grid, disabledGrid, rows = [], filters, loaded = false, canSetStatus = false, deactivated = false, busy = false;
        var textRenderer = $.fn.dataTable.render.text();
        var menu = $('<div class="dropdown-menu shadow-sm" aria-label="Invoice actions"></div>').css({
            position: "fixed", zIndex: 1080
        });
        var actionButton;
        var columns = [
            ["SubHeader", "Header"], ["DomainName", "Domain"], ["Product", "Product"], ["PayTo", "Pay To"],
            ["Subscription", "Payment Frequency"], ["CostType", "Cost Type"], ["ContractualQuantity", "Contractual Quantity"],
            ["PerUnit", "Contractual Per Unit Cost"], ["ContractualCost", "Chargeable Amount"],
            ["PrevMonthContCost", "Prev. Month Charged Amount"], ["PrevMonthQuantity", "Prev. Month Quantity"],
            ["CurrentQuantity", "Current Quantity"], ["ContractualUsage", "Contractual Usage"],
            ["EffectiveFrom", "Effective From"], ["EffectiveTo", "Effective To"], ["ContractualCost1", "Amount Charge + Tax"],
            ["Diff", "Difference"], ["Remark", "Remark"], ["InvoiceNo", "Invoice #"], ["BillingDate", "Billing Date"],
            ["Utilization", "Utilization"], ["CreditCard", "CC #"]
        ];
        if (productsOnly) {
            columns = columns.slice(0, columns.findIndex(function (column) { return column[0] === "ContractualCost1"; }))
                .filter(function (column) { return column[0] !== "PrevMonthContCost" && column[0] !== "PrevMonthQuantity"; });
            columns.push(["ProductStatus", "Product Status"]);
            columns.splice(columns.findIndex(function (column) { return column[0] === "Product"; }), 0,
                ["SubHeader1", "Sub Header"]);
        }

        function request(method, payload) {
            return $.ajax({
                type: "POST", url: "CreditCardReconcillation2.aspx/" + method, dataType: "json",
                contentType: "application/json; charset=utf-8", data: JSON.stringify(payload)
            }).then(function (response) {
                var result = response.d;
                if (!result || !(result.success || result.Success))
                    throw new Error(result && (result.message || result.Message) || "The request could not be completed.");
                return result;
            });
        }

        function loading(title) {
            Swal.fire({ title: title, allowOutsideClick: false, allowEscapeKey: false,
                didOpen: function (popup) { if (Swal.getPopup() === popup) Swal.showLoading(); } });
        }

        async function work(title, callback) {
            if (busy) return;
            busy = true;
            show.prop("disabled", true);
            loading(title);
            try {
                var result = await callback();
                Swal.close();
                if (result) await Swal.fire(result, "", "success");
            } catch (error) {
                await Swal.fire("Reconciliation Details", error.message || "The request failed. Please retry.", "error");
            } finally {
                busy = false;
                show.prop("disabled", !filters);
            }
        }

        function options(select, values, placeholder) {
            select.empty().append(new Option(placeholder, ""));
            values.forEach(function (value) { select.append(new Option(value, value)); });
        }

        function isDeactivated(row) {
            if (productsOnly) return row.ProductStatus === "Disabled";
            return /^(1|true|yes|disable|disabled|deactivated|inactive)$/i.test(String(row.HeaderStatus || "").trim());
        }

        function closeActionMenu(restoreFocus) {
            if (!actionButton) return;
            $(actionButton).attr("aria-expanded", "false");
            if (restoreFocus) actionButton.focus();
            actionButton = null;
            menu.detach().empty();
        }

        function actionMenu(button, row) {
            var wasOpen = actionButton === button;
            closeActionMenu(false);
            if (wasOpen) return;
            var invoiceQuery = $.param({ HeaderID: row.HeaderID, Month: row.Month, Year: row.Year });
            var actions = productsOnly ? [
                ["View Details", "file-alt", "primary", function () { window.location.href = "../IT/UserMapping.aspx?" + invoiceQuery; }],
                ["Legacy Details Popup", "window", "secondary", function () { return legacyDetails(row); }],
                ["Rate Revision", "chart-line", "success", function () { return reviseRate(row); }]
            ] : [];
            if (productsOnly && canSetStatus)
                actions.push([isDeactivated(row) ? "Enable" : "Disable", "toggle-off", "danger", function () { return changeStatus(row); }]);
            if (!productsOnly) actions.push(["Download Attachment", "cloud-download", "primary", function () {
                return work("Downloading attachment…", async function () {
                    var response = await fetch("../IT/DownloadFiles.aspx?" + invoiceQuery);
                    var disposition = response.headers.get("Content-Disposition");
                    if (!response.ok || !disposition || !/^attachment\b/i.test(disposition))
                        throw new Error("No invoice attachment could be downloaded.");
                    var filename = /filename="?([^";]+)"?/i.exec(disposition);
                    var url = URL.createObjectURL(await response.blob());
                    var link = $("<a>").attr({ href: url, download: filename ? filename[1].trim() : "invoice" }).appendTo(document.body);
                    link[0].click();
                    link.remove();
                    setTimeout(function () { URL.revokeObjectURL(url); }, 1000);
                });
            }]);
            actions.forEach(function (action) {
                $("<button type='button' class='dropdown-item'></button>")
                    .append($("<i aria-hidden='true'></i>").addClass("uil uil-" + action[1] + " text-" + action[2] + " me-2"),
                        document.createTextNode(action[0]))
                    .on("click", function () { closeActionMenu(true); action[3](); })
                    .appendTo(menu);
            });
            actionButton = button;
            var bounds = button.getBoundingClientRect();
            menu.addClass("show").appendTo(document.body);
            var top = bounds.bottom + 4;
            if (top + menu.outerHeight() > window.innerHeight)
                top = Math.max(4, bounds.top - menu.outerHeight() - 4);
            menu.css({ top: top, left: Math.max(4, Math.min(bounds.left, window.innerWidth - menu.outerWidth() - 4)) });
            $(button).attr("aria-expanded", "true");
            menu.find("button").first().trigger("focus");
        }

        function createGrid(tableId) {
            var table = $("#" + tableId).DataTable({
                scrollX: true,
                fixedHeader: true,
                fixedColumns: { left: 4 },
                ordering: false,
                pageLength: 10,
                dom: '<"ccr-details-toolbar"Bf>t<"ccr-details-footer"ip>',
                buttons: [{
                    extend: "excelHtml5", text: "Export Excel",
                    className: "ccr-details-export",
                    exportOptions: { columns: ":not(.ccr-details-actions)" }
                }],
                language: {
                    search: "Search", searchPlaceholder: "Search records",
                    emptyTable: productsOnly ? "No products found." : "No reconciliation records found.",
                    zeroRecords: "No matching records."
                },
                columns: [
                    { title: "Sr. No.", data: null, defaultContent: "", searchable: false },
                    { title: "Action", className: "ccr-details-actions", data: null, searchable: false,
                        render: function (_, type) {
                            return type === "display" ? '<button type="button" class="btn btn-sm ccr-details-action" data-ccr-actions aria-expanded="false" aria-label="Open invoice actions" title="Open invoice actions"><i class="uil uil-cog" aria-hidden="true"></i></button>' : "";
                        } }
                ].concat(columns.map(function (column) {
                    var numeric = /^(ContractualQuantity|PerUnit|ContractualCost|PrevMonthContCost|PrevMonthQuantity|CurrentQuantity|ContractualUsage|ContractualCost1|Diff|Utilization)$/.test(column[0]);
                    return { data: column[0], title: column[1], defaultContent: "", render: textRenderer,
                        className: productsOnly && (numeric || /^Effective/.test(column[0])) ? "text-center" :
                            numeric ? "ccr-details-number" : column[0] === "Product" ? "ccr-details-product" :
                            column[0] === "Remark" ? "ccr-details-remark" : column[0] === "CreditCard" ? "ccr-details-inline" : "" };
                })),
                rowCallback: function (node, row, index, displayIndex) {
                    node.cells[0].textContent = displayIndex + 1;
                }
            });
            $(table.table().node()).on("preDraw.dt", function () { closeActionMenu(false); });
            return table;
        }

        function adjustGrid(table) {
            table.columns.adjust();
            if (table.fixedHeader) table.fixedHeader.adjust();
        }

        function draw() {
            if (productsOnly) {
                grid.clear().rows.add(rows.filter(function (row) { return row.ProductStatus === "Active"; })).draw(false);
                disabledGrid.clear().rows.add(rows.filter(isDeactivated)).draw(false);
                adjustGrid(deactivated ? disabledGrid : grid);
            } else {
                grid.clear().rows.add(rows).draw();
                adjustGrid(grid);
            }
        }

        async function refresh(query) {
            var result = await request(productsOnly ? "GetAllProductDetails" : "GetReconciliationDetails", productsOnly ? {} : query);
            canSetStatus = result.canSetStatus;
            rows = result.rows.map(function (row) {
                row.CreditCard = row.CreditCard || row.CreditCardNumber || "";
                return row;
            });
            draw();
        }

        var appliedQuery;
        show.on("click", function () {
            if (!month.val() || !year.val()) {
                Swal.fire("Select a period", "Choose a month and year before clicking Show.", "warning");
                return;
            }
            var query = { month: month.val(), year: year.val() };
            work("Loading reconciliation details…", async function () {
                await refresh(query);
                appliedQuery = query;
            });
        });

        pane.on("click", "[data-ccr-status]", function () {
            deactivated = this.dataset.ccrStatus === "deactivated";
            pane.find("[data-ccr-status]").removeClass("active").attr("aria-pressed", "false");
            $(this).addClass("active").attr("aria-pressed", "true");
            $("#ccr2ActiveProductsPanel").prop("hidden", deactivated);
            $("#ccr2DisabledProductsPanel").prop("hidden", !deactivated);
            if (grid) {
                adjustGrid(grid);
                adjustGrid(disabledGrid);
            }
        });

        async function saveAction(method, payload) {
            await work("Saving changes…", async function () {
                var result = await request(method, payload);
                try { if (productsOnly || appliedQuery) await refresh(appliedQuery); }
                catch (_) {
                    return (result.message || result.Message) +
                        (productsOnly ? " Reopen All Products to refresh the grid." : " Click Show to refresh the grid.");
                }
                return result.message || result.Message;
            });
        }

        async function reviseRate(row) {
            var dialog = await Swal.fire({
                title: "Rate Revision", showCancelButton: true, confirmButtonText: "Save rate", focusConfirm: false,
                customClass: { popup: "ccr-rate-popup" },
                confirmButtonColor: "#0f766e", cancelButtonColor: "#526174",
                html: '<p class="ccr-rate-product"></p>' +
                    '<div class="ccr-rate-fields">' +
                    '<label>Previous rate<input class="form-control ccr-previous" readonly></label>' +
                    '<label>Revised rate<input type="number" min="0" step="0.01" class="form-control ccr-rate" required></label>' +
                    '<label>Effective month<select class="form-control ccr-rate-month" required></select></label>' +
                    '<label>Effective year<select class="form-control ccr-rate-year" required></select></label></div>',
                didOpen: function (popup) {
                    var form = $(popup);
                    form.find(".ccr-rate-product").text(row.Product).toggle(!!row.Product);
                    form.find(".ccr-previous").val(row.PerUnit);
                    var monthFormat = new Intl.DateTimeFormat("en-US", { month: "long" });
                    var months = Array.from({ length: 12 }, function (_, index) {
                        return monthFormat.format(new Date(2000, index, 1));
                    });
                    options(form.find(".ccr-rate-month"), months, "Select month");
                    var current = new Date().getFullYear(), years = [];
                    for (var y = current - 5; y <= current + 5; y++) years.push(y);
                    options(form.find(".ccr-rate-year"), years, "Select year");
                    form.find(".ccr-rate-month").val(row.Month);
                    form.find(".ccr-rate-year").val(row.Year);
                    form.find(".ccr-rate").trigger("focus");
                },
                preConfirm: function () {
                    var form = $(Swal.getPopup()), rate = form.find(".ccr-rate")[0];
                    var effectiveMonth = form.find(".ccr-rate-month").val(), effectiveYear = form.find(".ccr-rate-year").val();
                    if (!rate.checkValidity() || !effectiveMonth || !effectiveYear) {
                        Swal.showValidationMessage("Enter a valid revised rate, month, and year.");
                        return false;
                    }
                    return { headerId: String(row.HeaderID), previousRate: String(row.PerUnit == null ? "" : row.PerUnit),
                        revisedRate: rate.value, month: effectiveMonth, year: effectiveYear };
                }
            });
            if (dialog.isConfirmed) await saveAction("ReviseDetailsRate", dialog.value);
        }

        async function changeStatus(row) {
            var disable = !isDeactivated(row);
            var dialog = await Swal.fire({
                title: disable ? "Disable invoice?" : "Enable invoice?", text: row.Product,
                input: "textarea", inputLabel: "Remark", showCancelButton: true,
                confirmButtonText: disable ? "Disable" : "Enable",
                inputValidator: function (value) { return !value.trim() || value.trim().length > 5000 ? "Enter a remark up to 5,000 characters." : undefined; }
            });
            if (dialog.isConfirmed) await saveAction("SetDetailsStatus", { headerId: row.HeaderID, disable: disable, remark: dialog.value });
        }

        async function assignmentDate(row, employees, assignmentId) {
            var adding = assignmentId == null;
            var result = await Swal.fire({
                title: adding ? "Add employee" : "Remove employee",
                html: (adding ? '<label>Employee<select class="form-control ccr-employee"></select></label> ' +
                    '<label class="ccr-other-field" hidden>Other<input class="form-control ccr-other" maxlength="255"></label> ' : '') +
                    '<label>Effective Date<input class="form-control ccr-assignment-date" type="date" min="1753-01-01" required></label>',
                showCancelButton: true, confirmButtonText: adding ? "Add" : "Remove",
                didOpen: function (popup) {
                    if (!adding) return;
                    var form = $(popup), employee = form.find(".ccr-employee");
                    employee.append(new Option("Select", ""));
                    employees.forEach(function (item) { employee.append(new Option(item.Name || item.Code, item.Code)); });
                    employee.append(new Option("Other", "Other"));
                    employee.on("change", function () { form.find(".ccr-other-field").prop("hidden", this.value !== "Other"); });
                },
                preConfirm: function () {
                    var form = $(Swal.getPopup()), date = form.find(".ccr-assignment-date")[0];
                    var code = form.find(".ccr-employee").val(), other = form.find(".ccr-other").val() || "";
                    if (!date.checkValidity() || (adding && (!code || (code === "Other" && !other.trim())))) {
                        Swal.showValidationMessage("Enter the required employee and effective date details.");
                        return false;
                    }
                    return adding ? { headerId: row.HeaderID, code: code, other: other, effectiveDate: date.value }
                        : { headerId: row.HeaderID, assignmentId: assignmentId, month: row.Month, year: row.Year, effectiveDate: date.value };
                }
            });
            if (!result.isConfirmed) return;
            await saveAction(adding ? "AddLegacyAssignment" : "RemoveLegacyAssignment", result.value);
        }

        async function legacyDetails(row) {
            var details;
            await work("Loading legacy details…", async function () {
                details = await request("GetLegacyAssignments", { headerId: row.HeaderID, month: row.Month, year: row.Year });
            });
            if (!details) return;
            var showNumber = row.HeaderID !== 2 && row.HeaderID !== 4;
            var showCost = [27, 46, 48].indexOf(row.HeaderID) !== -1;
            var keys = (showNumber ? ["Number"] : []).concat(showCost ? ["Cost"] : [],
                ["Code", "Name", "PsuedoName", "Branch", "Domain", "Project", "CurrentStatus"]);
            var headings = (showNumber ? [showCost ? "Calling Number" : "Email Address"] : []).concat(showCost ? ["Cost"] : [],
                ["Code", "Name", "Pseudo Name", "Branch", "Domain", "Project", "Current Status"]);
            var container = $("<div>").addClass("text-left");
            var table = $("<table>").addClass("table table-sm table-striped");
            var head = $("<tr>");
            headings.concat(["Action"]).forEach(function (title) { head.append($("<th>").text(title)); });
            table.append($("<thead>").append(head));
            var body = $("<tbody>");
            var operation;
            details.assignments.forEach(function (item) {
                var tr = $("<tr>");
                keys.forEach(function (key) { tr.append($("<td>").text(item[key] == null ? "" : item[key])); });
                tr.append($("<td>").append($("<button>", { type: "button", class: "btn btn-outline-danger btn-sm", text: "Remove" })
                    .on("click", function () { operation = { id: Number(item.InvID) }; Swal.close(); })));
                body.append(tr);
            });
            if (!details.assignments.length) body.append($("<tr>").append($("<td>", { colspan: headings.length + 1, text: "No assigned employees." })));
            container.append($("<div>").addClass("table-responsive").append(table.append(body)));
            await Swal.fire({
                title: "Legacy Details", html: container[0], width: "min(95vw, 1100px)",
                confirmButtonText: "Add employee", showCancelButton: true, cancelButtonText: "Close",
                preConfirm: function () { operation = { id: null }; }
            });
            if (operation) {
                await assignmentDate(row, details.employees, operation.id);
                await legacyDetails(row);
            }
        }

        pane.on("click", "[data-ccr-actions]", function () {
            if (busy) return;
            var table = productsOnly && deactivated ? disabledGrid : grid;
            var row = table.row($(this).closest("tr")).data();
            if (!row) return;
            actionMenu(this, row);
        });
        $(document).on("click", function (event) {
            if (!$(event.target).closest(menu).length && !$(event.target).closest(actionButton).length)
                closeActionMenu(false);
        }).on("keydown", function (event) {
            if (event.key === "Escape") closeActionMenu(true);
        });
        document.addEventListener("scroll", function () { closeActionMenu(false); }, true);
        $(window).on("resize", function () { closeActionMenu(false); });
        tab.on("hide.bs.tab", function () { closeActionMenu(false); });

        function openTab() {
            if (productsOnly) {
                if (!grid) {
                    grid = createGrid(prefix + "Grid");
                    disabledGrid = createGrid(prefix + "DisabledGrid");
                }
                work("Loading products…", function () { return refresh(); });
                return;
            }
            if (loaded) {
                if (grid) { grid.columns.adjust(); if (grid.fixedHeader) grid.fixedHeader.adjust(); }
                return;
            }
            work("Loading filters…", async function () {
                filters = await request("GetDetailsFilters", {});
                options(month, ["All"].concat(filters.months), "Select");
                options(year, filters.years, "Select");
                grid = createGrid(prefix + "Grid");
                loaded = true;
            });
        }
        tab.on("shown.bs.tab", openTab);
        if (pane.hasClass("active")) openTab();
    }

    $(function () {
        initializeGrid("ccr2Details", false);
        initializeGrid("ccr2AllProducts", true);
    });
})(jQuery);
