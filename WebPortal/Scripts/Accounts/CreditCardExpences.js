(function ($) {
    "use strict";
    $(function () {
        var root = $("#ccExpenses");
        var busy = false;
        var months = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
        var now = new Date();
        var month = $("#ccMonth");
        var year = $("#ccYear");
        months.forEach(function (name, index) { month.append(new Option(name, index + 1)); });
        for (var y = now.getFullYear() + 1; y >= 2000; y--) year.append(new Option(y, y));
        month.val(now.getMonth() + 1);
        year.val(now.getFullYear());

        var safeText = $.fn.dataTable.render.text();
        function column(field, title) {
            return { data: field, title: title, defaultContent: "", render: safeText };
        }
        var grid = $("#ccGrid").DataTable({
            scrollX: true, fixedHeader: true, ordering: false, pageLength: 35, dom: "Bfrtip",
            buttons: ["excelHtml5"],
            language: { emptyTable: "No expenses for the selected month and year." },
            columns: [
                { data: null, title: "Sr. No.", searchable: false, defaultContent: "" },
                column("Header", "Header"), column("SubHeader", "SubHeader"),
                column("TransactionDate", "Transaction Date"), column("Description", "Description"),
                column("CurrencyType", "Currency Type"), column("Amount", "Amount"),
                column("CardNo", "Card No."), column("Remark", "Remark"),
                column("AddedBy", "Added By"), column("AddedDate", "Added Date"),
                { data: "ApprovalStatus", title: "Approval Status", render: function (status, type) {
                    if (type !== "display") return status;
                    var color = status === "Approved" ? "success" : status === "Rejected" ? "danger" : "warning";
                    return '<span class="badge badge-' + color + '">' + safeText.display(status) + '</span>';
                } },
                column("ApprovedBy", "Approved By"), column("ApprovedDate", "Approved Date"), column("ApprovalRemark", "Approval Remark")
            ],
            rowCallback: function (node, row, displayIndex, filteredIndex) {
                $("td", node).eq(0).text(filteredIndex + 1);
            }
        });

        function currentPeriod() { return { month: Number(month.val()), year: Number(year.val()) }; }
        function periodName(period) { return months[period.month - 1] + " " + period.year; }
        function setBusy(value) {
            busy = value;
            root.find("#ccImport, #ccFile, #ccMonth, #ccYear").prop("disabled", value);
        }
        function request(method, data) {
            return $.ajax({
                url: "CreditCardExpences.aspx/" + method, type: "POST",
                contentType: "application/json; charset=utf-8", dataType: "json", data: JSON.stringify(data)
            }).then(function (response) {
                if (!response.d || !response.d.Success)
                    throw new Error(response.d && response.d.Message || "The request could not be completed.");
                return response.d;
            });
        }
        function loading(title) {
            Swal.fire({ title: title, allowOutsideClick: false, allowEscapeKey: false, didOpen: function (popup) {
                if (Swal.getPopup() === popup) Swal.showLoading();
            } });
        }
        function confirm(title, text) {
            return Swal.fire({ title: title, text: text, icon: "question", showCancelButton: true,
                confirmButtonText: "Confirm" }).then(function (result) {
                return result.isConfirmed;
            });
        }
        function refresh(period) {
            return request("ListExpenses", period).then(function (result) {
                grid.clear().rows.add(result.Rows).draw();
            });
        }
        function run(title, work) {
            if (busy) return;
            setBusy(true);
            if (title) loading(title);
            Promise.resolve().then(work).then(function (message) {
                Swal.close();
                if (message) Swal.fire(message);
            }).catch(function (error) {
                Swal.fire({ icon: "error", title: "Credit Card Expenses", text: error.message || "The request failed. Check your session and try again." });
            }).finally(function () { setBusy(false); });
        }
        function loadSelectedPeriod() {
            var period = currentPeriod();
            run("Loading expenses…", function () {
                grid.clear().draw();
                return refresh(period);
            });
        }

        month.add(year).on("change", loadSelectedPeriod);
        $("#ccImport").on("click", function () {
            var file = $("#ccFile")[0].files[0];
            if (!file || !/\.xlsx$/i.test(file.name) || file.size > 2 * 1024 * 1024) {
                Swal.fire({ icon: "warning", title: "Select an .xlsx file up to 2 MB." });
                return;
            }
            var period = currentPeriod();
            run("Validating workbook…", async function () {
                var encoded = await new Promise(function (resolve, reject) {
                    var reader = new FileReader();
                    reader.onload = function () { resolve(reader.result.split(",")[1]); };
                    reader.onerror = function () { reject(new Error("The selected file could not be read.")); };
                    reader.readAsDataURL(file);
                });
                var payload = Object.assign({}, period, { fileName: file.name, workbook: encoded, confirmed: false });
                var preview = await request("ImportExpenses", payload);
                if (!await confirm("Import and approve expenses?", periodName(period) + " · " + preview.Count + " records")) return;
                payload.confirmed = true;
                loading("Importing and approving expenses…");
                var result = await request("ImportExpenses", payload);
                $("#ccFile").val("");
                try { await refresh(period); }
                catch (_) { return { icon: "warning", title: result.Count + " records imported and approved", text: "The grid could not be refreshed. Reselect the period to reload it." }; }
                return { icon: "success", title: result.Count + " records imported and approved" };
            });
        });
        loadSelectedPeriod();
    });
})(jQuery);
