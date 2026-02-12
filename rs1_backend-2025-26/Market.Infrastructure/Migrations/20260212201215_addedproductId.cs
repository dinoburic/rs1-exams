using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addedproductId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "FakturaItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_FakturaItems_ProductId",
                table: "FakturaItems",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_FakturaItems_Products_ProductId",
                table: "FakturaItems",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FakturaItems_Products_ProductId",
                table: "FakturaItems");

            migrationBuilder.DropIndex(
                name: "IX_FakturaItems_ProductId",
                table: "FakturaItems");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "FakturaItems");
        }
    }
}
