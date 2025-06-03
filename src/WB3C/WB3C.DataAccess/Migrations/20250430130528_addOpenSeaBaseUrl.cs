using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WB3C.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addOpenSeaBaseUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OpenSeaBaseUrl",
                table: "Chains",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OpenSeaBaseUrl",
                table: "Chains");
        }
    }
}
