using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class shippingCost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ShippingCostId",
                schema: "Sales",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ShippingCost",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cost = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShippingCost", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ShippingCostId",
                schema: "Sales",
                table: "Orders",
                column: "ShippingCostId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_ShippingCost_ShippingCostId",
                schema: "Sales",
                table: "Orders",
                column: "ShippingCostId",
                principalSchema: "Inventory",
                principalTable: "ShippingCost",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_ShippingCost_ShippingCostId",
                schema: "Sales",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "ShippingCost",
                schema: "Inventory");

            migrationBuilder.DropIndex(
                name: "IX_Orders_ShippingCostId",
                schema: "Sales",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ShippingCostId",
                schema: "Sales",
                table: "Orders");
        }
    }
}
