using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace kgs_api.Migrations
{
    /// <inheritdoc />
    public partial class OneLiveListingPerWholeProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Listings_OneLivePerSlot",
                table: "Listings");

            migrationBuilder.CreateIndex(
                name: "UX_Listings_OneLivePerSlot",
                table: "Listings",
                columns: new[] { "AssetId", "AssetUnitId" },
                unique: true,
                filter: "\"Status\" IN (1, 2)")
                .Annotation("Npgsql:NullsDistinct", false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Listings_OneLivePerSlot",
                table: "Listings");

            migrationBuilder.CreateIndex(
                name: "UX_Listings_OneLivePerSlot",
                table: "Listings",
                columns: new[] { "AssetId", "AssetUnitId" },
                unique: true,
                filter: "\"Status\" IN (1, 2)");
        }
    }
}
