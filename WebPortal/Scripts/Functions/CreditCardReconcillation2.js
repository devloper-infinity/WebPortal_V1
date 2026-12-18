(function ($) {
    "use strict";
    $(function () {
        var root = $("#ccr2");
        var fields = root.find("[required]");
        var header = $("#ccr2Header"), domain = $("#ccr2Domain"), product = $("#ccr2HeaderID");
        var billing = $("#ccr2BillingDate"), submit = $("#ccr2Submit");
        var rows = [], requestVersion = 0;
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
            submit.prop("disabled", true);
        }
        function bindDomains() {
            clearDetails();
            options(domain, named(rows.filter(function (row) { return row.Header === header.val(); })
                .map(function (row) { return row.Domain; })));
            options(product, []);
        }
        function bindProducts() {
            clearDetails();
            options(product, rows.filter(function (row) { return row.Header === header.val() && row.Domain === domain.val(); })
                .map(function (row) {
                    return { value: row.Id, label: row.Product + (row.SubHeader ? " — " + row.SubHeader : "") + " (#" + row.Id + ")" };
                }));
        }
        function load() {
            var version = ++requestVersion;
            var previous = { header: header.val(), domain: domain.val(), product: product.val(), card: $("#ccr2CreditCard").val() };
            rows = [];
            options(header, []);
            bindDomains();
            if (!billing.val()) return;
            $.ajax({
                url: "CreditCardReconcillation2.aspx/GetOptions", type: "POST", dataType: "json",
                contentType: "application/json; charset=utf-8", data: JSON.stringify({ billingDate: billing.val() })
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
                bindProducts();
                product.val(previous.product).trigger("change");
                $("#ccr2CreditCard").val(previous.card);
            }).fail(function () {
                if (version === requestVersion) Swal.fire("Unable to load invoices", "Please retry the request.", "error");
            });
        }
        header.on("change", bindDomains);
        domain.on("change", bindProducts);
        billing.on("change", load);
        product.on("change", function () {
            clearDetails();
            var row = rows.find(function (item) { return String(item.Id) === product.val(); });
            if (!row) return;
            displayFields.forEach(function (key) { $("#ccr2" + key).val(row[key]); });
            submit.prop("disabled", false);
        });

        submit.on("click", async function () {
            var invalid = fields.toArray().find(function (input) { return !input.checkValidity(); });
            var file = $("#ccr2InvoiceFile")[0].files[0];
            var message = invalid ? $("label[for='" + invalid.id + "']").text().replace("*", "").trim() + ": " + invalid.validationMessage : "";
            if (!message && $("#ccr2EffectiveFrom").val() > $("#ccr2EffectiveTo").val())
                message = "Effective To must be on or after Effective From.";
            if (!message && (!file || file.size === 0 || file.size > 10 * 1024 * 1024 || !/\.(pdf|png|jpe?g|docx?|xlsx?)$/i.test(file.name)))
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
                    title: "Save reconciliation?", text: "The invoice will be saved for the selected product and billing month.",
                    icon: "question", showCancelButton: true, confirmButtonText: "Submit"
                });
                if (!confirmation.isConfirmed) return;
                var payload = new FormData();
                root.find("[name]:not([readonly]):not([type=file])").each(function () { payload.append(this.name, this.value); });
                payload.append("InvoiceFile", file, file.name);
                controls.prop("disabled", true);
                Swal.fire({ title: "Saving reconciliation…", allowOutsideClick: false, allowEscapeKey: false,
                    didOpen: function (popup) { if (Swal.getPopup() === popup) Swal.showLoading(); } });
                var result = await $.ajax({
                    url: "CreditCardReconcillation2.aspx?action=save", type: "POST", data: payload,
                    contentType: false, processData: false, dataType: "json"
                });
                if (!result || !result.success) throw new Error(result && result.message || "The reconciliation could not be saved.");
                await Swal.fire(result.message, "", "success");
                root.find("input:not([readonly]):not(#ccr2BillingDate), textarea, select").val("");
                setBillingToday();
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
        }
        setBillingToday();
        load();
    });
})(jQuery);
