(function ($) {
    "use strict";

    $(function () {
        var root = $("#ccExpenseReport");
        var currentYear = Number(root.attr("data-current-year"));
        var text = $.fn.dataTable.render.text();

        function bindReport(table, report, reportType) {
            if ($.fn.dataTable.isDataTable(table[0])) table.DataTable().destroy();
            table.empty();
            if (!report.Columns.length) return;

            var columns = [{ data: null, title: "Sr. No.", searchable: false, defaultContent: "", className: "cc-report-serial" }];
            report.Columns.forEach(function (heading, index) {
                var firstValue = report.Rows.find(function (row) { return row[index] != null; });
                columns.push({
                    data: index, title: text.display(heading), defaultContent: "",
                    className: firstValue && typeof firstValue[index] === "number" ? "cc-report-number" : "",
                    render: function (value, type) {
                        if (value == null) return "";
                        return type === "display" || type === "filter" ? text.display(value) : value;
                    }
                });
            });
            var rows = report.Rows;
            var totalFormat = new Intl.NumberFormat(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
            if (reportType === "card") {
                var numericIndexes = columns.slice(1).reduce(function (indexes, column, index) {
                    if (column.className === "cc-report-number") indexes.push(index);
                    return indexes;
                }, []);
                rows = rows.map(function (row) {
                    var total = numericIndexes.reduce(function (sum, index) {
                        return sum + (typeof row[index] === "number" ? row[index] : 0);
                    }, 0);
                    return row.concat(Number(total.toFixed(2)));
                });
                columns.push({
                    data: report.Columns.length, title: "Total", className: "cc-report-number cc-report-total",
                    render: function (value, type) { return type === "display" ? totalFormat.format(value) : value; }
                });
            }
            var footer = $("<tr>").appendTo($("<tfoot>").appendTo(table));
            var footerSpan = Math.min(reportType === "details" ? 8 : 2, columns.length);
            $("<th>").attr("colspan", footerSpan)
                .addClass(reportType === "details" ? "text-right" : "cc-report-serial")
                .text("Total (Amount in USD)").appendTo(footer);
            columns.slice(footerSpan).forEach(function (column) {
                $("<th>").addClass(column.className || "").appendTo(footer);
            });
            table.DataTable({
                data: rows, columns: columns,
                ordering: false, pageLength: 35, dom: '<"cc-report-toolbar"Bf>r<"cc-report-scroll"t>ip',
                buttons: [{
                    extend: "excelHtml5", text: "Export Excel", footer: true,
                    exportOptions: {
                        orthogonal: "export", stripHtml: false, decodeEntities: false,
                        format: {
                            header: function (_, index) {
                                if (index === 0) return "Sr. No.";
                                return index <= report.Columns.length ? report.Columns[index - 1] : "Total";
                            },
                            footer: function (value, index, cell) {
                                if (index > 0 && index < footerSpan) return "";
                                return cell && cell.dataset.total !== undefined ? cell.dataset.total : value;
                            },
                            body: function (value, index, column, cell) {
                                return column === 0 && cell ? cell.textContent : value;
                            }
                        }
                    }
                }],
                language: { emptyTable: "No expenses found for the selected year." },
                footerCallback: function () {
                    var api = this.api();
                    var totals = columns.map(function () { return 0; });
                    api.rows({ search: "applied" }).data().each(function (row) {
                        row.forEach(function (value, index) {
                            if (typeof value === "number")
                                totals[index + 1] += value;
                        });
                    });
                    columns.forEach(function (column, index) {
                        if (index < footerSpan) return;
                        if (!column.className || !column.className.split(" ").includes("cc-report-number")) return;
                        var cell = api.column(index).footer();
                        cell.dataset.total = totals[index].toFixed(2);
                        cell.textContent = totalFormat.format(totals[index]);
                    });
                },
                rowCallback: function (row, data, pageIndex, displayIndex) {
                    row.cells[0].textContent = displayIndex + 1;
                }
            });
        }

        var year = $("#ccReportYear");
        var show = $("#ccReportShow");
        for (var value = currentYear + 1; value >= 2024; value--) year.append(new Option(value, value));
        year.val(currentYear);

        show.on("click", async function () {
            var panel = root.find(".tab-pane.active");
            var table = panel.find("table");
            var message = panel.find(".cc-report-message");
            var selectedYear = Number(year.val());
            if (!Number.isInteger(selectedYear) || selectedYear < 2000 || selectedYear > currentYear + 1) {
                Swal.fire("Select a year", "Choose a valid year before clicking Show.", "warning");
                return;
            }

            show.add(year).prop("disabled", true);
            Swal.fire({
                title: "Loading report…", allowOutsideClick: false, allowEscapeKey: false,
                didOpen: function (popup) { if (Swal.getPopup() === popup) Swal.showLoading(); }
            });
            try {
                var response = await $.ajax({
                    url: root.attr("data-report-url"), type: "POST", dataType: "json",
                    contentType: "application/json; charset=utf-8",
                    data: JSON.stringify({ report: panel.attr("data-report"), year: selectedYear })
                });
                var result = response.d;
                if (!result || !result.Success) {
                    Swal.fire(result && result.Pending ? "Report pending" : "Unable to load report",
                        result && result.Message || "Please try again.", result && result.Pending ? "info" : "error");
                    return;
                }
                bindReport(table, result, panel.attr("data-report"));
                message.text(result.Columns.length ? "Reporting year " + selectedYear : "No report columns were returned.").show();
                Swal.fire({
                    icon: "success", title: "Report loaded", timer: 1200,
                    toast: true, position: "top-end", showConfirmButton: false
                });
            } catch (error) {
                Swal.fire("Unable to load report", "Please try again.", "error");
            } finally {
                show.add(year).prop("disabled", false);
            }
        });

        root.find('[data-toggle="tab"]').on("shown.bs.tab", function () {
            var table = $(this.hash).find("table")[0];
            if (table && $.fn.dataTable.isDataTable(table)) {
                $(table).DataTable().columns.adjust();
            }
        });
    });
})(jQuery);
