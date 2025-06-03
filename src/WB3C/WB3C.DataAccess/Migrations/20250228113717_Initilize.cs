using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WB3C.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Initilize : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Chains",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UrlExplorer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContractAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdminAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RPCUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Logo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KeyVaultSecretRPCApiKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KeyVaultSecretAdminAddressPrivateKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KeyVaultSecretIPFSApiKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KeyVaultSecretIPFSApiSecret = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    User = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chains", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DuplicationRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PaymentState = table.Column<int>(type: "int", nullable: true),
                    DestinationChainId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UserNameCompany = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DestinationNFTName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DestinationNFTTransaction = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DestinationNFTState = table.Column<int>(type: "int", nullable: true),
                    DestinationNFTError = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceNFTName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceNFTAssetId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceNFTUnitName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceNFTSender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceNFTReceiver = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceNFTTransaction = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceNFTTransactionUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    User = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuplicationRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DuplicationRequests_Chains_DestinationChainId",
                        column: x => x.DestinationChainId,
                        principalTable: "Chains",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DuplicationRequests_DestinationChainId",
                table: "DuplicationRequests",
                column: "DestinationChainId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DuplicationRequests");

            migrationBuilder.DropTable(
                name: "Chains");
        }
    }
}
