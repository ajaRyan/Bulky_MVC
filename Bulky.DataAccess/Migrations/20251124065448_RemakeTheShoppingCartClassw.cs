using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BulkyBook.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RemakeTheShoppingCartClassw : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShopingCarts_AspNetUsers_ApplicationUserId",
                table: "ShopingCarts");

            migrationBuilder.RenameColumn(
                name: "ApplicationUserId",
                table: "ShopingCarts",
                newName: "ApplicationUserID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ShopingCarts",
                newName: "ID");

            migrationBuilder.RenameIndex(
                name: "IX_ShopingCarts_ApplicationUserId",
                table: "ShopingCarts",
                newName: "IX_ShopingCarts_ApplicationUserID");

            migrationBuilder.AddForeignKey(
                name: "FK_ShopingCarts_AspNetUsers_ApplicationUserID",
                table: "ShopingCarts",
                column: "ApplicationUserID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShopingCarts_AspNetUsers_ApplicationUserID",
                table: "ShopingCarts");

            migrationBuilder.RenameColumn(
                name: "ApplicationUserID",
                table: "ShopingCarts",
                newName: "ApplicationUserId");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "ShopingCarts",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_ShopingCarts_ApplicationUserID",
                table: "ShopingCarts",
                newName: "IX_ShopingCarts_ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ShopingCarts_AspNetUsers_ApplicationUserId",
                table: "ShopingCarts",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
