using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QFinance.Infrastructure.DBContext.WriteDB.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBankAccountRelationChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BankAccounts_BankBranches_BranchId",
                table: "BankAccounts");

            migrationBuilder.DropIndex(
                name: "IX_BankAccounts_BranchId",
                table: "BankAccounts");

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_BankBranchId",
                table: "BankAccounts",
                column: "BankBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_BankAccounts_BankBranches_BankBranchId",
                table: "BankAccounts",
                column: "BankBranchId",
                principalTable: "BankBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BankAccounts_BankBranches_BankBranchId",
                table: "BankAccounts");

            migrationBuilder.DropIndex(
                name: "IX_BankAccounts_BankBranchId",
                table: "BankAccounts");

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_BranchId",
                table: "BankAccounts",
                column: "BranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_BankAccounts_BankBranches_BranchId",
                table: "BankAccounts",
                column: "BranchId",
                principalTable: "BankBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
