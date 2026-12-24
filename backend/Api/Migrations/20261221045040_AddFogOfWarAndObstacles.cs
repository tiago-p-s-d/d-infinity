using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class AddFogOfWarAndObstacles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "fog_enabled",
                table: "campaigns",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<double>(
                name: "fog_vision_radius",
                table: "campaigns",
                type: "double",
                nullable: false,
                defaultValue: 6.0);

            migrationBuilder.CreateTable(
                name: "map_obstacles",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    map_id = table.Column<int>(type: "int", nullable: false),
                    kind = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    x1 = table.Column<double>(type: "double", nullable: false),
                    y1 = table.Column<double>(type: "double", nullable: false),
                    x2 = table.Column<double>(type: "double", nullable: false),
                    y2 = table.Column<double>(type: "double", nullable: false),
                    blocks_vision = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    created_by = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_map_obstacles", x => x.id);
                    table.ForeignKey(
                        name: "FK_map_obstacles_maps_map_id",
                        column: x => x.map_id,
                        principalTable: "maps",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_map_obstacles_map_id",
                table: "map_obstacles",
                column: "map_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "map_obstacles");

            migrationBuilder.DropColumn(
                name: "fog_enabled",
                table: "campaigns");

            migrationBuilder.DropColumn(
                name: "fog_vision_radius",
                table: "campaigns");
        }
    }
}
