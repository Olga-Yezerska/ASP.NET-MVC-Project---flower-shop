using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class help : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Users_ClientUserId",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "ClientUserId",
                table: "Orders",
                newName: "ClientUserId1");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_ClientUserId",
                table: "Orders",
                newName: "IX_Orders_ClientUserId1");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Users_ClientUserId1",
                table: "Orders",
                column: "ClientUserId1",
                principalTable: "Users",
                principalColumn: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Users_ClientUserId1",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "ClientUserId1",
                table: "Orders",
                newName: "ClientUserId");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_ClientUserId1",
                table: "Orders",
                newName: "IX_Orders_ClientUserId");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Users_ClientUserId",
                table: "Orders",
                column: "ClientUserId",
                principalTable: "Users",
                principalColumn: "UserId");
        }
    }
}
