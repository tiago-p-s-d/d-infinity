using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class AddMapScale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "scale_per_cell",
                table: "maps",
                type: "double",
                nullable: false,
                defaultValue: 1.5);

            migrationBuilder.AddColumn<string>(
                name: "scale_unit",
                table: "maps",
                type: "varchar(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "m")
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "scale_per_cell",
                table: "maps");

            migrationBuilder.DropColumn(
                name: "scale_unit",
                table: "maps");
        }
    }
}
