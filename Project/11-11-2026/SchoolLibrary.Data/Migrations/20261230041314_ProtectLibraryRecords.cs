using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolLibrary.Data.Migrations
{
    /// <inheritdoc />
    public partial class ProtectLibraryRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Reader_Details",
                table: "Readers",
                sql: "LEN([FirstName]) > 0 AND LEN([LastName]) > 0 AND LEN([Grade]) > 0");

            migrationBuilder.CreateIndex(
                name: "IX_Loans_BookId_ReaderId",
                table: "Loans",
                columns: new[] { "BookId", "ReaderId" },
                unique: true,
                filter: "[ReturnDate] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Loans_DueDate",
                table: "Loans",
                column: "DueDate",
                filter: "[ReturnDate] IS NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Loan_ReturnDate",
                table: "Loans",
                sql: "[ReturnDate] IS NULL OR [ReturnDate] >= [LoanDate]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Genre_Name",
                table: "Genres",
                sql: "LEN([Name]) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Book_Details",
                table: "Books",
                sql: "LEN([Title]) > 0 AND LEN([Author]) > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Reader_Details",
                table: "Readers");

            migrationBuilder.DropIndex(
                name: "IX_Loans_BookId_ReaderId",
                table: "Loans");

            migrationBuilder.DropIndex(
                name: "IX_Loans_DueDate",
                table: "Loans");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Loan_ReturnDate",
                table: "Loans");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Genre_Name",
                table: "Genres");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Book_Details",
                table: "Books");
        }
    }
}
