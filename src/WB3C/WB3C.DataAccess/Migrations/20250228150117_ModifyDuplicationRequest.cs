using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WB3C.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ModifyDuplicationRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DestinationNFTId",
                table: "DuplicationRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DestinationNFTUrl",
                table: "DuplicationRequests",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DestinationNFTId",
                table: "DuplicationRequests");

            migrationBuilder.DropColumn(
                name: "DestinationNFTUrl",
                table: "DuplicationRequests");
        }
    }
}
