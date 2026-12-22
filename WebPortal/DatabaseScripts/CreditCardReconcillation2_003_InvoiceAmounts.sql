IF COL_LENGTH(N'dbo.CCInvoiceMonthlyData', N'ReconciliationContractRate') IS NULL
    ALTER TABLE dbo.CCInvoiceMonthlyData ADD ReconciliationContractRate decimal(18, 2) NULL;
GO
IF COL_LENGTH(N'dbo.CCInvoiceMonthlyData', N'ActualInvoiceAmount') IS NULL
    ALTER TABLE dbo.CCInvoiceMonthlyData ADD ActualInvoiceAmount decimal(18, 2) NULL;
GO
IF COL_LENGTH(N'dbo.CCInvoiceMonthlyData', N'TaxPercent') IS NULL
    ALTER TABLE dbo.CCInvoiceMonthlyData ADD TaxPercent decimal(18, 2) NULL;
GO
IF COL_LENGTH(N'dbo.CCInvoiceMonthlyData', N'TaxAmount') IS NULL
    ALTER TABLE dbo.CCInvoiceMonthlyData ADD TaxAmount decimal(18, 2) NULL;
GO
IF COL_LENGTH(N'dbo.CCInvoiceMonthlyData', N'CollectiveInvoiceAmount') IS NULL
    ALTER TABLE dbo.CCInvoiceMonthlyData ADD CollectiveInvoiceAmount decimal(18, 2) NULL;
GO
