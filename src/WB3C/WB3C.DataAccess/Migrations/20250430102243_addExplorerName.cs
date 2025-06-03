using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WB3C.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addExplorerName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExplorerName",
                table: "Chains",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExplorerName",
                table: "Chains");
        }
    }
}
