IF COL_LENGTH(N'dbo.CCInvoiceMonthlyData', N'ReconciliationEffectiveFrom') IS NULL
    ALTER TABLE dbo.CCInvoiceMonthlyData ADD ReconciliationEffectiveFrom date NULL;
GO
IF COL_LENGTH(N'dbo.CCInvoiceMonthlyData', N'ReconciliationEffectiveTo') IS NULL
    ALTER TABLE dbo.CCInvoiceMonthlyData ADD ReconciliationEffectiveTo date NULL;
GO
