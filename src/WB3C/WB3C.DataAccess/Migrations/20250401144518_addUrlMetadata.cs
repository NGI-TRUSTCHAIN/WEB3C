using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WB3C.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addUrlMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UrlMetadata",
                table: "DuplicationRequests",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UrlMetadata",
                table: "DuplicationRequests");
        }
    }
}
