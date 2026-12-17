-- Apply to InfinityERP before deploying CreditCardExpences.aspx.
ALTER PROCEDURE dbo.usp_GetCCExpence_MonthWise
    @Month nvarchar(50),
    @Year int,
    @AddedBy bigint
AS
BEGIN
    SET NOCOUNT ON;
    SELECT expense.*,
           COALESCE(added.Code + N' : ' + LTRIM(RTRIM(CONCAT(added.FirstName, N' ', added.LastName))), CONVERT(nvarchar(20), expense.AddedBy)) AS AddedByName,
           COALESCE(approver.Code + N' : ' + LTRIM(RTRIM(CONCAT(approver.FirstName, N' ', approver.LastName))), CONVERT(nvarchar(20), expense.ApprovedBy)) AS ApprovedByName
    FROM dbo.PersonalCCExpence AS expense
    LEFT JOIN dbo.EmployeeInfo AS added ON added.EmployeeID = expense.AddedBy
    LEFT JOIN dbo.EmployeeInfo AS approver ON approver.EmployeeID = expense.ApprovedBy
    WHERE expense.[Month] = @Month AND expense.[Year] = @Year AND expense.AddedBy = @AddedBy
    ORDER BY expense.ExpenceID;
END;
GO

ALTER PROCEDURE dbo.usp_UpdatePersonalCCExpenceApproval
    @ExpenceID bigint,
    @IsApproved bit,
    @ApprovedBy bigint,
    @ApprovalRemark nvarchar(max)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE dbo.PersonalCCExpence
        SET IsApproved = @IsApproved, ApprovedBy = @ApprovedBy, ApprovedDate = GETDATE(), ApprovalRemark = @ApprovalRemark
        WHERE ExpenceID = @ExpenceID AND IsApproved IS NULL;

        IF @@ROWCOUNT = 1
            SELECT 1 AS Status, CASE WHEN @IsApproved = 1 THEN N'Expense approved successfully.' ELSE N'Expense rejected successfully.' END AS Message;
        ELSE
            SELECT 0 AS Status, N'Expense record was not found or is already finalized.' AS Message;
    END TRY
    BEGIN CATCH
        SELECT 0 AS Status, ERROR_MESSAGE() AS Message;
    END CATCH;
END;
GO
