(function ($) {
    "use strict";

    $(function () {
        var month = $("#ccr2ViewStatementMonth");
        var year = $("#ccr2ViewStatementYear");
        var show = $("#ccr2StatementShow");
        var grid;
        var matchedRemark = "Statement amount matched with charged amount";
        var text = $.fn.dataTable.render.text();
        var columns = [
            ["EmailFlag1", "Email Status"], ["SystemRemark", "System Remark"], ["Header", "Header"],
            ["Product", "Product"], ["StatementHeader", "Statement Header"], ["InvoiceNo", "Invoice #"],
            ["ContractualCost", "Contractual Cost"], ["StatementAmount", "Statement Amount"],
            ["InvoiceAmount", "Invoice Amount"], ["Difference", "Difference"], ["AccountsRemark", "Accounts Remark"]
        ];

        month.append(new Option("All", "All"));
        var monthFormat = new Intl.DateTimeFormat("en", { month: "long" });
        for (var index = 0; index < 12; index++) {
            var name = monthFormat.format(new Date(2000, index, 1));
            month.append(new Option(name, name));
        }
        var currentYear = new Date().getFullYear();
        for (var value = currentYear; value > currentYear - 5; value--)
            year.append(new Option(value, value));

        function openTab() {
            if (grid) {
                grid.columns.adjust();
                return;
            }
            grid = $("#ccr2StatementGrid").DataTable({
                scrollX: true, paging: false, ordering: false, dom: '<"mb-2 d-flex justify-content-end"f>ti',
                language: { emptyTable: "No credit card statement records to display.", zeroRecords: "No matching statement records." },
                columns: columns.map(function (column, index) {
                    return {
                        data: column[0], title: column[1], defaultContent: "", render: text,
                        className: index >= 6 && index <= 9 ? "ccr-details-number" : ""
                    };
                }),
                rowCallback: function (node, row) {
                    var sent = row.EmailFlag1 === "Email Sent";
                    var matched = row.SystemRemark === matchedRemark;
                    $(node.cells[0]).toggleClass("text-success", sent);
                    if (matched && !sent) node.cells[0].textContent = "";
                    $(node.cells[1]).toggleClass("text-success", matched)
                        .toggleClass("text-danger", row.SystemRemark === "Invoice over charged" ||
                            row.SystemRemark === "Record not matching with system");
                }
            });
        }

        show.on("click", async function () {
            if (!month.val() || !year.val()) {
                Swal.fire("Select a period", "Choose both a month and a year.", "warning");
                return;
            }
            var period = { month: month.val(), year: year.val() };
            show.add(month).add(year).prop("disabled", true);
            Swal.fire({
                title: "Loading credit card statement…", allowOutsideClick: false, allowEscapeKey: false,
                didOpen: function (popup) { if (Swal.getPopup() === popup) Swal.showLoading(); }
            });
            try {
                var response = await $.ajax({
                    type: "POST", url: "CreditCardReconcillation2.aspx/GetCreditCardStatement",
                    dataType: "json", contentType: "application/json; charset=utf-8", data: JSON.stringify(period)
                });
                if (!response.d || !response.d.success)
                    throw new Error(response.d && response.d.message || "The statement could not be loaded.");
                grid.search("").clear().rows.add(response.d.rows).draw();
                grid.columns.adjust();
                Swal.close();
            } catch (error) {
                grid.clear().draw();
                Swal.fire("Unable to load statement", error.message || "Please retry the request.", "error");
            } finally {
                show.add(month).add(year).prop("disabled", false);
            }
        });

        $("#ccr2StatementTab").on("shown.bs.tab", openTab);
        if ($("#ccr2StatementPane").hasClass("active")) openTab();
    });
})(jQuery);
