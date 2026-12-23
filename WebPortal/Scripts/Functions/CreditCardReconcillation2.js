(function ($) {
    "use strict";
    $(function () {
        var root = $("#ccr2ReconciliationPane");
        var fields = root.find("[required]");
        var header = $("#ccr2Header"), domain = $("#ccr2Domain"), product = $("#ccr2HeaderID");
        var subHeader = $("#ccr2SubHeader");
        var billing = $("#ccr2BillingDate"), submit = $("#ccr2Submit");
        var rows = [], requestVersion = 0, resourceCountVersion = 0;
        var statement = $("#ccr2StatementMonth"), statementYear = $("#ccr2StatementYear");
        var actual = $("#ccr2ActualInvoiceAmount"), tax = $("#ccr2TaxAmount"), total = $("#ccr2InvoiceAmount");
        var taxPercent = $("#ccr2TaxPercent");
        var attachment = $("#ccr2InvoiceFile");
        var editingFields = ["InvoiceNo", "ActualInvoiceAmount", "TaxPercent", "CollectiveInvoiceAmount",
            "Quantity", "Utilization", "Remark"];
        var displayFields = ["PayTo", "Frequency", "CostType", "ContractQuantity", "UnitCost", "PreviousAmount", "PreviousQuantity"];

        function options(control, values) {
            control.empty().append(new Option("Select", ""));
            values.forEach(function (item) { control.append(new Option(item.label, item.value)); });
        }

        function named(values) {
            return Array.from(new Set(values)).sort().map(function (value) { return { label: value, value: value }; });
        }

        function clearDetails() {
            displayFields.forEach(function (key) { $("#ccr2" + key).val(""); });
            $("#ccr2InvoiceHeader, #ccr2ContractRate").val("");
            submit.prop("disabled", true);
        }

        function bindDomains() {
            clearDetails();
            options(domain, named(rows.filter(function (row) { return row.Header === header.val(); })
                .map(function (row) { return row.Domain; })));
            options(subHeader, []);
            subHeader.prop("disabled", true);
            options(product, []);
        }

        function bindSubHeaders(previous) {
            var matches = rows.filter(function (row) { return row.Header === header.val() && row.Domain === domain.val(); });
            var choices = named(matches.map(function (row) { return row.ProductSubHeader || ""; }));
            options(subHeader, choices.map(function (item) {
                return { label: item.label || "No Sub-Header", value: "s:" + item.value };
            }));
            subHeader.prop("disabled", !choices.length);
            if (choices.some(function (item) { return "s:" + item.value === previous; })) subHeader.val(previous);
            else if (choices.length === 1) subHeader.val("s:" + choices[0].value);
            bindProducts();
        }

        function bindProducts() {
            clearDetails();
            options(product, rows.filter(function (row) {
                return row.Header === header.val() && row.Domain === domain.val() &&
                    "s:" + (row.ProductSubHeader || "") === subHeader.val();
            })
                .map(function (row) {
                    return { value: row.Id, label: row.Product + (row.SubHeader ? " — " + row.SubHeader : "") + " (#" + row.Id + ")" };
                }));
        }

        function load() {
            var version = ++requestVersion;
            var previous = { header: header.val(), domain: domain.val(), subHeader: subHeader.val(),
                product: product.val(), card: $("#ccr2CreditCard").val() };
            rows = [];
            options(header, []);
            bindDomains();
            if (!statement.val() || !/^\d{4}$/.test(statementYear.val() || "")) return;
            $.ajax({
                url: "CreditCardReconcillation2.aspx/GetOptions", type: "POST", dataType: "json",
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify({ billingDate: statementYear.val() + "-" + statement.val() + "-01" })
            }).done(function (response) {
                if (version !== requestVersion) return;
                if (!response.d || !response.d.success) {
                    Swal.fire("Unable to load invoices", response.d && response.d.message, "error");
                    return;
                }
                rows = response.d.rows;
                options(header, named(rows.map(function (row) { return row.Header; })));
                options($("#ccr2CreditCard"), named(response.d.cards));
                header.val(previous.header);
                bindDomains();
                domain.val(previous.domain);
                bindSubHeaders(previous.subHeader);
                $("#ccr2CreditCard").val(previous.card);
                product.val(previous.product).trigger("change");
            }).fail(function () {
                if (version === requestVersion) Swal.fire("Unable to load invoices", "Please retry the request.", "error");
            });
        }

        header.on("change", bindDomains);

        domain.on("change", function () { bindSubHeaders(); });

        subHeader.on("change", bindProducts);

        statement.on("change", load);

        var previousYear;
        statementYear.on("change", async function () {
            if (this.value === "other") {
                var result = await Swal.fire({
                    title: "Statement Year", input: "number", inputAttributes: { min: "1753", max: "9999", step: "1" },
                    showCancelButton: true, confirmButtonText: "Use year",
                    inputValidator: function (value) {
                        return /^\d{4}$/.test(value) && Number(value) >= 1753 ? undefined : "Enter a four-digit year from 1753 to 9999.";
                    }
                });
                if (!result.isConfirmed) {
                    statementYear.val(previousYear);
                    return;
                }
                addStatementYear(result.value);
                statementYear.val(result.value);
            }
            previousYear = statementYear.val();
            load();
        });

        billing.on("change", function () {
            if (!billing.val()) return;
            if (!statement.val()) statement.val(billing.val().slice(5, 7));
            if (!statementYear.val() && billing.val().slice(0, 4) >= "1753") {
                previousYear = billing.val().slice(0, 4);
                addStatementYear(previousYear);
                statementYear.val(previousYear);
            }
            if (!product.val()) load();
        });

        function updateTotal() {
            tax.add(total).val("");
            if (actual.val() === "" || !actual[0].checkValidity() || !taxPercent[0].checkValidity()) return;
            var actualCents = Math.round(Number(actual.val()) * 100);
            var taxBasisPoints = Math.round(Number(taxPercent.val()) * 100);
            if (!Number.isSafeInteger(actualCents * taxBasisPoints)) return;
            var taxCents = Math.round(actualCents * taxBasisPoints / 10000);
            var totalCents = actualCents + taxCents;
            if (!Number.isSafeInteger(totalCents)) return;
            tax.val((taxCents / 100).toFixed(2));
            total.val((totalCents / 100).toFixed(2));
        }

        actual.add(taxPercent).on("input change", updateTotal);

        function loadResourceCount(headerId, version) {
            var quantity = $("#ccr2Quantity");
            function isCurrent() {
                return version === resourceCountVersion && product.val() === String(headerId) && quantity.val() === "";
            }
            function showError() {
                if (isCurrent()) Swal.fire("Unable to load mapped users", "Enter the Resources Engaged Count manually or reselect the product.", "warning");
            }
            $.ajax({
                url: "CreditCardReconcillation2.aspx/GetResourcesEngagedCount", type: "POST", dataType: "json",
                contentType: "application/json; charset=utf-8", data: JSON.stringify({ headerId: headerId })
            }).done(function (response) {
                if (!isCurrent()) return;
                if (response.d && response.d.success) quantity.val(response.d.count);
                else showError();
            }).fail(showError);
        }

        product.on("change", function () {
            var version = ++resourceCountVersion;
            clearDetails();
            var row = rows.find(function (item) { return String(item.Id) === product.val(); });
            var saved = row && row.SavedInvoice;
            editingFields.forEach(function (key) { $("#ccr2" + key).val(saved ? saved[key] : ""); });
            attachment.val("").prop("required", !(saved && saved.HasAttachment));
            $("#ccr2SavedAttachment").prop("hidden", !(saved && saved.HasAttachment));
            updateTotal();
            if (!row) return;
            if (!saved || saved.Quantity == null || saved.Quantity === "") loadResourceCount(row.Id, version);
            displayFields.forEach(function (key) { $("#ccr2" + key).val(row[key]); });
            $("#ccr2InvoiceHeader").val(saved ? saved.InvoiceHeader || "" : "");
            $("#ccr2ContractRate").val(saved && saved.ContractRate || row.UnitCost);
            if (saved) {
                if (saved.BillingDate) billing.val(saved.BillingDate);
                $("#ccr2CreditCard").val(saved.CreditCard);
                if (saved.TotalInvoiceAmount != null) {
                    tax.val(Number(saved.TaxAmount).toFixed(2));
                    total.val(Number(saved.TotalInvoiceAmount).toFixed(2));
                }
            }
            submit.prop("disabled", false);
        });

        submit.on("click", async function () {
            var invalid = fields.toArray().find(function (input) { return !input.checkValidity(); });
            var file = attachment[0].files[0];
            var message = invalid ? $("label[for='" + invalid.id + "']").text().replace("*", "").trim() + ": " + invalid.validationMessage : "";
            if (!message && !total.val()) message = "Enter a valid Actual Invoice Amount and Tax %.";
            if (!message && (file ? file.size === 0 || file.size > 10 * 1024 * 1024 ||
                !/\.(pdf|png|jpe?g|docx?|xlsx?)$/i.test(file.name) : attachment.prop("required")))
                message = "Choose a non-empty PDF, image, Word, or Excel file up to 10 MB.";
            if (message) {
                await Swal.fire("Check the invoice details", message, "warning");
                if (invalid) invalid.focus();
                return;
            }

            submit.prop("disabled", true);
            var controls = root.find(":input").not(submit);
            try {
                var confirmation = await Swal.fire({
                    title: "Save reconciliation?", text: "The invoice will be saved for the selected product and statement month.",
                    icon: "question", showCancelButton: true, confirmButtonText: "Submit"
                });
                if (!confirmation.isConfirmed) return;
                var payload = new FormData();
                root.find("[name]:not([readonly]):not([type=file])").each(function () { payload.append(this.name, this.value); });
                if (file) payload.append("InvoiceFile", file, file.name);
                controls.prop("disabled", true);
                Swal.fire({ title: "Saving reconciliation…", allowOutsideClick: false, allowEscapeKey: false,
                    didOpen: function (popup) { if (Swal.getPopup() === popup) Swal.showLoading(); } });
                var result = await $.ajax({
                    url: "CreditCardReconcillation2.aspx?action=save", type: "POST", data: payload,
                    contentType: false, processData: false, dataType: "json"
                });
                if (!result || !result.success) throw new Error(result && result.message || "The reconciliation could not be saved.");
                await Swal.fire(result.message, "", "success");
                root.find("input:not([readonly]):not(#ccr2BillingDate), textarea, select:not(#ccr2StatementMonth, #ccr2StatementYear)").val("");
                updateTotal();
                load();
            } catch (error) {
                await Swal.fire("Unable to save", error.message || "Please retry the request.", "error");
            } finally {
                controls.prop("disabled", false);
                submit.prop("disabled", !product.val());
            }
        });

        function setBillingToday() {
            var today = new Date();
            billing.val([today.getFullYear(), String(today.getMonth() + 1).padStart(2, "0"),
                String(today.getDate()).padStart(2, "0")].join("-"));
            statement.val(String(today.getMonth() + 1).padStart(2, "0"));
            statementYear.val(String(Math.max(2026, today.getFullYear())));
        }

        var currentYear = new Date().getFullYear(), months = [], years = [];
        for (var m = 1; m <= 12; m++) {
            months.push({ value: String(m).padStart(2, "0"),
                label: new Date(2026, m - 1, 1).toLocaleDateString("en-GB", { month: "long" }) });
        }
        for (var y = 2026; y <= Math.max(2026, currentYear + 1); y++) {
            years.push({ value: y, label: y });
        }

        options(statement, months);
        options(statementYear, years);
        statementYear.append(new Option("Other year…", "other"));

        function addStatementYear(value) {
            if (!statementYear.find("option").toArray().some(function (option) { return option.value === value; }))
                $(new Option(value, value)).insertBefore(statementYear.find('option[value="other"]'));
        }

        setBillingToday();
        previousYear = statementYear.val();

        var defaultBillingDate = billing.val();

        var productRoot = $("#ccr2ProductPane");
        var newHeader = $("#ccr2NewHeader");
        var customHeader = $("#ccr2CustomHeader");
        var newDomain = $("#ccr2NewDomain");
        var customDomain = $("#ccr2NewNewDomain");
        var addProduct = $("#ccr2CreateProduct");
        var productFields = productRoot.find("[data-product-field]");
        var reconciliationNeedsLoad = true;
        var tabKey = "CreditCardReconcillation2.activeTab";
        var tabs = $("#ccr2ProductTab, #ccr2ReconciliationTab, #ccr2DetailsTab, #ccr2StatementTab, #ccr2AllProductsTab");

        function productRequest(method, payload) {
            return $.ajax({
                url: "CreditCardReconcillation2.aspx/" + method, type: "POST", dataType: "json",
                contentType: "application/json; charset=utf-8", data: JSON.stringify(payload)
            }).then(function (response) {
                if (!response.d || !response.d.success)
                    throw new Error(response.d && response.d.message || "The product request could not be completed.");
                return response.d;
            });
        }

        function toggleNewDomain() {
            var show = newDomain.val() === "__add_new__";
            $("#ccr2NewDomainField").prop("hidden", !show);
            customDomain.prop("disabled", !show).prop("required", show);
        }

        function toggleNewHeader() {
            var show = newHeader.val() === "__add_new__";
            $("#ccr2NewHeaderField").prop("hidden", !show);
            customHeader.prop("disabled", !show).prop("required", show);
            if (!show) customHeader.val("");
        }

        var productOptionsDate;
        function loadProductOptions() {
            var periodDate = billing.val() || defaultBillingDate;
            var priorHeader = newHeader.val(), priorDomain = newDomain.val();
            addProduct.prop("disabled", true);
            return productRequest("GetProductOptions", { billingDate: periodDate }).then(function (result) {
                newHeader.empty().append(new Option("-- Select Header --", ""), new Option("ADD New", "__add_new__"));
                named(result.headers).forEach(function (item) { newHeader.append(new Option(item.label, item.value)); });
                options(newDomain, named(result.domains));
                newDomain.append(new Option("Add New Domain", "__add_new__"));
                newHeader.val(priorHeader || "");
                newDomain.val(priorDomain || "");
                productOptionsDate = periodDate;
                toggleNewHeader();
                toggleNewDomain();
                addProduct.prop("disabled", false);
            }).catch(function (error) {
                return Swal.fire("Unable to load headers and domains", error.message || "Reload the page to retry.", "error");
            });
        }

        newHeader.on("change", toggleNewHeader);

        newDomain.on("change", toggleNewDomain);

        addProduct.on("click", async function () {
            var invalid = productFields.toArray().find(function (input) { return !input.checkValidity(); });
            if (invalid) {
                await Swal.fire("Check the product details", $("label[for='" + invalid.id + "']").text().trim() +
                    " " + invalid.validationMessage, "warning");
                invalid.focus();
                return;
            }
            var data = {};
            productFields.each(function () { data[this.dataset.productField] = this.value.trim(); });
            if (data.EffectiveTo && data.EffectiveTo < data.EffectiveFrom) {
                await Swal.fire("Check the product dates", "Effective To must be on or after Effective From.", "warning");
                $("#ccr2NewEffectiveTo").focus();
                return;
            }
            var selectedDomain = data.Domain === "__add_new__" ? data.NewDomain : data.Domain;
            var createHeader = data.Header === "__add_new__";
            var selectedHeader = createHeader ? data.NewHeader : data.Header;
            if (createHeader && (!selectedHeader || Array.from(newHeader[0].options).slice(2).some(function (option) {
                return option.value.toLowerCase() === selectedHeader.toLowerCase();
            }))) {
                await Swal.fire("Check the new header", "Enter a new Header name or select an existing Header.", "warning");
                customHeader.trigger("focus");
                return;
            }
            addProduct.prop("disabled", true);
            productFields.prop("disabled", true);
            try {
                var confirmation = await Swal.fire({
                    title: "Add this product?", text: data.Product, icon: "question",
                    showCancelButton: true, confirmButtonText: "Add product"
                });
                if (!confirmation.isConfirmed) return;
                Swal.fire({
                    title: "Adding product…", allowOutsideClick: false, allowEscapeKey: false,
                    didOpen: function (popup) { if (Swal.getPopup() === popup) Swal.showLoading(); }
                });
                var result = await productRequest("AddProduct", {
                    header: selectedHeader, createHeader: createHeader, domain: selectedDomain, subHeader: data.SubHeader,
                    product: data.Product, payTo: data.PayTo,
                    paymentFreq: data.PaymentFreq, costType: data.CostType, effectiveFrom: data.EffectiveFrom, effectiveTo: data.EffectiveTo,
                    quantity: data.ContQuantity, unitCost: data.ContPerUnitCost,
                    chargeableAmount: data.ChargeableAmt, usage: data.ContractualUsage
                });
                reconciliationNeedsLoad = true;
                productFields.val("");
                await Swal.fire(result.message, "", "success");
                await loadProductOptions();
            } catch (error) {
                await Swal.fire("Unable to add product", error.message || "Please retry the request.", "error");
            } finally {
                productFields.prop("disabled", false);
                toggleNewHeader();
                toggleNewDomain();
                addProduct.prop("disabled", false);
            }
        });

        tabs.on("shown.bs.tab", function () {
            try { window.sessionStorage.setItem(tabKey, this.id); } catch (error) { /* Tabs still work without storage. */ }
            if (this.id === "ccr2ReconciliationTab" && reconciliationNeedsLoad) {
                reconciliationNeedsLoad = false;
                load();
            }
            if (this.id === "ccr2ProductTab" && productOptionsDate !== (billing.val() || defaultBillingDate))
                loadProductOptions();
        });
        try {
            var activeTab = window.sessionStorage.getItem(tabKey);
            tabs.filter(function () { return this.id === activeTab; }).tab("show");
        } catch (error) { /* Keep the default tab if storage is unavailable. */ }
        loadProductOptions();
    });
})(jQuery);
