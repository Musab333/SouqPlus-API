using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updatedatadb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VendorId",
                table: "CategoryCommissionRates",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoryCommissionRates_VendorId",
                table: "CategoryCommissionRates",
                column: "VendorId");

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryCommissionRates_Vendors_VendorId",
                table: "CategoryCommissionRates",
                column: "VendorId",
                principalTable: "Vendors",
                principalColumn: "VendorId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategoryCommissionRates_Vendors_VendorId",
                table: "CategoryCommissionRates");

            migrationBuilder.DropIndex(
                name: "IX_CategoryCommissionRates_VendorId",
                table: "CategoryCommissionRates");

            migrationBuilder.DropColumn(
                name: "VendorId",
                table: "CategoryCommissionRates");
        }
    }
}
