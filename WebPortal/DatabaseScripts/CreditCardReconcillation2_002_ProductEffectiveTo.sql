IF COL_LENGTH(N'dbo.CCInvoiceHeaders', N'EffectiveDateTo') IS NULL
    ALTER TABLE dbo.CCInvoiceHeaders ADD EffectiveDateTo date NULL;
GO
