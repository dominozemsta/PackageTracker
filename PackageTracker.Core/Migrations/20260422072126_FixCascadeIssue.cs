using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PackageTracker.Core.Migrations
{
    /// <inheritdoc />
    public partial class FixCascadeIssue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ServiceType",
                table: "Packages");

            migrationBuilder.CreateIndex(
                name: "IX_PackageStatusHistories_PackageId",
                table: "PackageStatusHistories",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageStatusHistories_StatusId",
                table: "PackageStatusHistories",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageStatusHistories_PackageStatuses_StatusId",
                table: "PackageStatusHistories",
                column: "StatusId",
                principalTable: "PackageStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PackageStatusHistories_Packages_PackageId",
                table: "PackageStatusHistories",
                column: "PackageId",
                principalTable: "Packages",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PackageStatusHistories_PackageStatuses_StatusId",
                table: "PackageStatusHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageStatusHistories_Packages_PackageId",
                table: "PackageStatusHistories");

            migrationBuilder.DropIndex(
                name: "IX_PackageStatusHistories_PackageId",
                table: "PackageStatusHistories");

            migrationBuilder.DropIndex(
                name: "IX_PackageStatusHistories_StatusId",
                table: "PackageStatusHistories");

            migrationBuilder.AddColumn<string>(
                name: "ServiceType",
                table: "Packages",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
