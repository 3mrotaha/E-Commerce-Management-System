using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class shippingCostSeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_ShippingCost_ShippingCostId",
                schema: "Sales",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Payment_Invoices_InvoiceId",
                schema: "Inventory",
                table: "Payment");

            migrationBuilder.DropForeignKey(
                name: "FK_Reciepts_Payment_PaymentId",
                schema: "Sales",
                table: "Reciepts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ShippingCost",
                schema: "Inventory",
                table: "ShippingCost");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Payment",
                schema: "Inventory",
                table: "Payment");

            migrationBuilder.RenameTable(
                name: "ShippingCost",
                schema: "Inventory",
                newName: "ShippingCosts",
                newSchema: "Sales");

            migrationBuilder.RenameTable(
                name: "Payment",
                schema: "Inventory",
                newName: "Payments",
                newSchema: "Sales");

            migrationBuilder.RenameIndex(
                name: "IX_Payment_InvoiceId",
                schema: "Sales",
                table: "Payments",
                newName: "IX_Payments_InvoiceId");

            migrationBuilder.AlterColumn<string>(
                name: "State",
                schema: "Sales",
                table: "ShippingCosts",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Cost",
                schema: "Sales",
                table: "ShippingCosts",
                type: "MONEY",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "paymentValue",
                schema: "Sales",
                table: "Payments",
                type: "MONEY",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ShippingCosts_State",
                schema: "Sales",
                table: "ShippingCosts",
                column: "State");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ShippingCosts",
                schema: "Sales",
                table: "ShippingCosts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Payments",
                schema: "Sales",
                table: "Payments",
                column: "Id");

            migrationBuilder.InsertData(
                schema: "Sales",
                table: "ShippingCosts",
                columns: new[] { "Id", "Cost", "State" },
                values: new object[,]
                {
                    { 1, 20m, "Alexandria" },
                    { 2, 200m, "Aswan" },
                    { 3, 210m, "Asyut" },
                    { 4, 80m, "Beheira" },
                    { 5, 250m, "Beni Suef" },
                    { 6, 50m, "Cairo" },
                    { 7, 90m, "Dakahlia" },
                    { 8, 100m, "Damietta" },
                    { 9, 120m, "Faiyum" },
                    { 10, 100m, "Gharbia" },
                    { 11, 50m, "Giza" },
                    { 12, 100m, "Ismailia" },
                    { 13, 110m, "Kafr El Sheikh" },
                    { 14, 220m, "Luxor" },
                    { 15, 200m, "Matruh" },
                    { 16, 150m, "Minya" },
                    { 17, 110m, "Monufia" },
                    { 18, 180m, "New Valley" },
                    { 19, 300m, "North Sinai" },
                    { 20, 150m, "Port Said" },
                    { 21, 60m, "Qalyubia" },
                    { 22, 70m, "Qena" },
                    { 23, 200m, "Red Sea" },
                    { 24, 150m, "Sharqia" },
                    { 25, 180m, "Sohag" },
                    { 26, 300m, "South Sinai" },
                    { 27, 130m, "Suez" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_ShippingCosts_ShippingCostId",
                schema: "Sales",
                table: "Orders",
                column: "ShippingCostId",
                principalSchema: "Sales",
                principalTable: "ShippingCosts",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Invoices_InvoiceId",
                schema: "Sales",
                table: "Payments",
                column: "InvoiceId",
                principalSchema: "Sales",
                principalTable: "Invoices",
                principalColumn: "InvoiceId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reciepts_Payments_PaymentId",
                schema: "Sales",
                table: "Reciepts",
                column: "PaymentId",
                principalSchema: "Sales",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_ShippingCosts_ShippingCostId",
                schema: "Sales",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Invoices_InvoiceId",
                schema: "Sales",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Reciepts_Payments_PaymentId",
                schema: "Sales",
                table: "Reciepts");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ShippingCosts_State",
                schema: "Sales",
                table: "ShippingCosts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ShippingCosts",
                schema: "Sales",
                table: "ShippingCosts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Payments",
                schema: "Sales",
                table: "Payments");

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "ShippingCosts",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.RenameTable(
                name: "ShippingCosts",
                schema: "Sales",
                newName: "ShippingCost",
                newSchema: "Inventory");

            migrationBuilder.RenameTable(
                name: "Payments",
                schema: "Sales",
                newName: "Payment",
                newSchema: "Inventory");

            migrationBuilder.RenameIndex(
                name: "IX_Payments_InvoiceId",
                schema: "Inventory",
                table: "Payment",
                newName: "IX_Payment_InvoiceId");

            migrationBuilder.AlterColumn<string>(
                name: "State",
                schema: "Inventory",
                table: "ShippingCost",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Cost",
                schema: "Inventory",
                table: "ShippingCost",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "MONEY");

            migrationBuilder.AlterColumn<decimal>(
                name: "paymentValue",
                schema: "Inventory",
                table: "Payment",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "MONEY");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ShippingCost",
                schema: "Inventory",
                table: "ShippingCost",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Payment",
                schema: "Inventory",
                table: "Payment",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_ShippingCost_ShippingCostId",
                schema: "Sales",
                table: "Orders",
                column: "ShippingCostId",
                principalSchema: "Inventory",
                principalTable: "ShippingCost",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Payment_Invoices_InvoiceId",
                schema: "Inventory",
                table: "Payment",
                column: "InvoiceId",
                principalSchema: "Sales",
                principalTable: "Invoices",
                principalColumn: "InvoiceId",
                onDelete: ReferentialAction.Cascade);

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
    }
}
