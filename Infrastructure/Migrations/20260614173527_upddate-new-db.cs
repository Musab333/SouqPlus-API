using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class upddatenewdb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vendors_CategoryCommissionRates_CommissionRateCategoryCommissionId",
                table: "Vendors");

            migrationBuilder.DropIndex(
                name: "IX_Vendors_CommissionRateCategoryCommissionId",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "CategoryCommissionId",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "CommissionRateCategoryCommissionId",
                table: "Vendors");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryCommissionId",
                table: "Vendors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CommissionRateCategoryCommissionId",
                table: "Vendors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Vendors_CommissionRateCategoryCommissionId",
                table: "Vendors",
                column: "CommissionRateCategoryCommissionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vendors_CategoryCommissionRates_CommissionRateCategoryCommissionId",
                table: "Vendors",
                column: "CommissionRateCategoryCommissionId",
                principalTable: "CategoryCommissionRates",
                principalColumn: "CategoryCommissionId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
