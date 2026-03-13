using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updatedb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_OrderStatus_OrderStatusId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Vendors_StatusVendors_vendorStatusId",
                table: "Vendors");

            migrationBuilder.DropTable(
                name: "OrderStatus");

            migrationBuilder.DropTable(
                name: "StatusVendors");

            migrationBuilder.DropIndex(
                name: "IX_Vendors_vendorStatusId",
                table: "Vendors");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_OrderStatusId",
                table: "OrderItems");

            migrationBuilder.RenameColumn(
                name: "vendorStatusId",
                table: "Vendors",
                newName: "VendorStatusRole");

            migrationBuilder.RenameColumn(
                name: "OrderStatusId",
                table: "OrderItems",
                newName: "orderStatusRole");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VendorStatusRole",
                table: "Vendors",
                newName: "vendorStatusId");

            migrationBuilder.RenameColumn(
                name: "orderStatusRole",
                table: "OrderItems",
                newName: "OrderStatusId");

            migrationBuilder.CreateTable(
                name: "OrderStatus",
                columns: table => new
                {
                    OrderStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    orderStatusRole = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderStatus", x => x.OrderStatusId);
                });

            migrationBuilder.CreateTable(
                name: "StatusVendors",
                columns: table => new
                {
                    StatusVendorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusVendorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VendorStatusRole = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusVendors", x => x.StatusVendorId);
                });

            migrationBuilder.InsertData(
                table: "OrderStatus",
                columns: new[] { "OrderStatusId", "Name", "orderStatusRole" },
                values: new object[,]
                {
                    { 1, "Pending", 0 },
                    { 2, "Processing", 1 },
                    { 3, "Shipped", 2 },
                    { 4, "Delivered", 3 }
                });

            migrationBuilder.InsertData(
                table: "StatusVendors",
                columns: new[] { "StatusVendorId", "StatusVendorName", "VendorStatusRole" },
                values: new object[,]
                {
                    { 1, "Pending", 1 },
                    { 2, "Approved", 2 },
                    { 3, "Stopped", 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vendors_vendorStatusId",
                table: "Vendors",
                column: "vendorStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderStatusId",
                table: "OrderItems",
                column: "OrderStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_OrderStatus_OrderStatusId",
                table: "OrderItems",
                column: "OrderStatusId",
                principalTable: "OrderStatus",
                principalColumn: "OrderStatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Vendors_StatusVendors_vendorStatusId",
                table: "Vendors",
                column: "vendorStatusId",
                principalTable: "StatusVendors",
                principalColumn: "StatusVendorId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
