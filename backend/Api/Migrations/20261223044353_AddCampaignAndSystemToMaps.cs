using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCampaignAndSystemToMaps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "campaign_id",
                table: "maps",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "system_id",
                table: "maps",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "campaign_id",
                table: "maps");

            migrationBuilder.DropColumn(
                name: "system_id",
                table: "maps");
        }
    }
}
