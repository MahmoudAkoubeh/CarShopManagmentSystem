using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShopManagmentSystem.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddLogoPathToManufacturer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LogoPath",
                table: "Manufacturers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LogoPath",
                table: "Manufacturers");
        }
    }
}
