using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QFinance.Infrastructure.DBContext.WriteDB.Migrations
{
    /// <inheritdoc />
    public partial class NewColumnInVoucherDetailTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Customer",
                table: "VoucherDetails",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentNumber",
                table: "VoucherDetails",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "EmployerId",
                table: "VoucherDetails",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GRNNumber",
                table: "VoucherDetails",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LCNNumber",
                table: "VoucherDetails",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OptionalField",
                table: "VoucherDetails",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PONumber",
                table: "VoucherDetails",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Supplaier",
                table: "VoucherDetails",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Customer",
                table: "VoucherDetails");

            migrationBuilder.DropColumn(
                name: "DocumentNumber",
                table: "VoucherDetails");

            migrationBuilder.DropColumn(
                name: "EmployerId",
                table: "VoucherDetails");

            migrationBuilder.DropColumn(
                name: "GRNNumber",
                table: "VoucherDetails");

            migrationBuilder.DropColumn(
                name: "LCNNumber",
                table: "VoucherDetails");

            migrationBuilder.DropColumn(
                name: "OptionalField",
                table: "VoucherDetails");

            migrationBuilder.DropColumn(
                name: "PONumber",
                table: "VoucherDetails");

            migrationBuilder.DropColumn(
                name: "Supplaier",
                table: "VoucherDetails");
        }
    }
}
