using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masar.Data.Migrations
{
    /// <inheritdoc />
    public partial class addspecs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "specs",
                table: "Car",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "specs",
                table: "Car");
        }
    }
}
