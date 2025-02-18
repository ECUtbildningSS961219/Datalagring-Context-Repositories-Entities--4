using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataStorage.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectEntity_Customers_CustomerId",
                table: "ProjectEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_ProjectEntity_Products_ProductId",
                table: "ProjectEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_ProjectEntity_StatusTypes_StatusId",
                table: "ProjectEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_ProjectEntity_Users_UserId",
                table: "ProjectEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProjectEntity",
                table: "ProjectEntity");

            migrationBuilder.RenameTable(
                name: "ProjectEntity",
                newName: "Projects");

            migrationBuilder.RenameIndex(
                name: "IX_ProjectEntity_UserId",
                table: "Projects",
                newName: "IX_Projects_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ProjectEntity_StatusId",
                table: "Projects",
                newName: "IX_Projects_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_ProjectEntity_ProductId",
                table: "Projects",
                newName: "IX_Projects_ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_ProjectEntity_CustomerId",
                table: "Projects",
                newName: "IX_Projects_CustomerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Projects",
                table: "Projects",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_Customers_CustomerId",
                table: "Projects",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_Products_ProductId",
                table: "Projects",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_StatusTypes_StatusId",
                table: "Projects",
                column: "StatusId",
                principalTable: "StatusTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_Users_UserId",
                table: "Projects",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projects_Customers_CustomerId",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_Products_ProductId",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_StatusTypes_StatusId",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_Users_UserId",
                table: "Projects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Projects",
                table: "Projects");

            migrationBuilder.RenameTable(
                name: "Projects",
                newName: "ProjectEntity");

            migrationBuilder.RenameIndex(
                name: "IX_Projects_UserId",
                table: "ProjectEntity",
                newName: "IX_ProjectEntity_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Projects_StatusId",
                table: "ProjectEntity",
                newName: "IX_ProjectEntity_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Projects_ProductId",
                table: "ProjectEntity",
                newName: "IX_ProjectEntity_ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_Projects_CustomerId",
                table: "ProjectEntity",
                newName: "IX_ProjectEntity_CustomerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProjectEntity",
                table: "ProjectEntity",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectEntity_Customers_CustomerId",
                table: "ProjectEntity",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectEntity_Products_ProductId",
                table: "ProjectEntity",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectEntity_StatusTypes_StatusId",
                table: "ProjectEntity",
                column: "StatusId",
                principalTable: "StatusTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectEntity_Users_UserId",
                table: "ProjectEntity",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
