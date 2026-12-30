using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolLibrary.Data.Migrations
{
    /// <inheritdoc />
    public partial class RefreshDemoLoanDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Match the exact seeded rows so a loan edited or returned since setup is left alone.
            migrationBuilder.Sql(
                """
                DECLARE @today date = CONVERT(date, GETDATE());

                UPDATE [Loans]
                SET [LoanDate] = DATEADD(day, -11, @today), [DueDate] = DATEADD(day, 3, @today)
                WHERE [Id] = 1 AND [BookId] = 10 AND [ReaderId] = 1
                    AND [LoanDate] = '20261125' AND [DueDate] = '20261215' AND [ReturnDate] IS NULL;

                UPDATE [Loans]
                SET [LoanDate] = DATEADD(day, -21, @today), [DueDate] = DATEADD(day, -7, @today)
                WHERE [Id] = 2 AND [BookId] = 1 AND [ReaderId] = 2
                    AND [LoanDate] = '20261010' AND [DueDate] = '20261110' AND [ReturnDate] IS NULL;

                UPDATE [Loans]
                SET [LoanDate] = DATEADD(day, -28, @today), [DueDate] = DATEADD(day, -14, @today),
                    [ReturnDate] = DATEADD(day, -16, @today)
                WHERE [Id] = 3 AND [BookId] = 4 AND [ReaderId] = 3
                    AND [LoanDate] = '20261001' AND [DueDate] = '20261020' AND [ReturnDate] = '20261018';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Leave current dates intact because these rows can now be part of live loan history.
        }
    }
}
