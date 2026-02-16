using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class payment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reciepts_Invoices_InvoiceId",
                schema: "Sales",
                table: "Reciepts");

            migrationBuilder.DropIndex(
                name: "IX_Reciepts_InvoiceId",
                schema: "Sales",
                table: "Reciepts");

            migrationBuilder.DropColumn(
                name: "PaidValue",
                schema: "Sales",
                table: "Reciepts");

            migrationBuilder.RenameColumn(
                name: "InvoiceId",
                schema: "Sales",
                table: "Reciepts",
                newName: "PaymentId");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                schema: "Inventory",
                table: "Products",
                type: "MONEY",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateTable(
                name: "Payment",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvoiceId = table.Column<int>(type: "int", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    paymentValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payment_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalSchema: "Sales",
                        principalTable: "Invoices",
                        principalColumn: "InvoiceId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reciepts_PaymentId",
                schema: "Sales",
                table: "Reciepts",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_InvoiceId",
                schema: "Inventory",
                table: "Payment",
                column: "InvoiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reciepts_Payment_PaymentId",
                schema: "Sales",
                table: "Reciepts",
                column: "PaymentId",
                principalSchema: "Inventory",
                principalTable: "Payment",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reciepts_Payment_PaymentId",
                schema: "Sales",
                table: "Reciepts");

            migrationBuilder.DropTable(
                name: "Payment",
                schema: "Inventory");

            migrationBuilder.DropIndex(
                name: "IX_Reciepts_PaymentId",
                schema: "Sales",
                table: "Reciepts");

            migrationBuilder.RenameColumn(
                name: "PaymentId",
                schema: "Sales",
                table: "Reciepts",
                newName: "InvoiceId");

            migrationBuilder.AddColumn<decimal>(
                name: "PaidValue",
                schema: "Sales",
                table: "Reciepts",
                type: "Decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                schema: "Inventory",
                table: "Products",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "MONEY");

            migrationBuilder.CreateIndex(
                name: "IX_Reciepts_InvoiceId",
                schema: "Sales",
                table: "Reciepts",
                column: "InvoiceId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Reciepts_Invoices_InvoiceId",
                schema: "Sales",
                table: "Reciepts",
                column: "InvoiceId",
                principalSchema: "Sales",
                principalTable: "Invoices",
                principalColumn: "InvoiceId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
