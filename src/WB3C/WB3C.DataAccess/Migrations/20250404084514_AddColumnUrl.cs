using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WB3C.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DestinationNFTUrl2",
                table: "DuplicationRequests",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DestinationNFTUrl2",
                table: "DuplicationRequests");
        }
    }
}
