using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class AddGlobalSystemsSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_character_sheet_models_users_created_by",
                table: "character_sheet_models");

            migrationBuilder.DropForeignKey(
                name: "FK_classes_users_created_by",
                table: "classes");

            migrationBuilder.DropForeignKey(
                name: "FK_currencies_users_created_by",
                table: "currencies");

            migrationBuilder.DropForeignKey(
                name: "FK_items_users_created_by",
                table: "items");

            migrationBuilder.DropForeignKey(
                name: "FK_races_users_created_by",
                table: "races");

            migrationBuilder.DropForeignKey(
                name: "FK_skills_users_created_by",
                table: "skills");

            migrationBuilder.DropForeignKey(
                name: "FK_spells_users_created_by",
                table: "spells");

            migrationBuilder.DropForeignKey(
                name: "FK_systems_users_created_by",
                table: "systems");

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "systems",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "systems",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "spells",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "spells",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "spell_groups",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "skills",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "skills",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "skill_groups",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "races",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "races",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "race_groups",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "map_groups",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "items",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "items",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "item_groups",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "currencies",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "currencies",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "classes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "classes",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "class_groups",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "character_sheet_models",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "is_global",
                table: "character_sheet_models",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_character_sheet_models_users_created_by",
                table: "character_sheet_models",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_classes_users_created_by",
                table: "classes",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_currencies_users_created_by",
                table: "currencies",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_items_users_created_by",
                table: "items",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_races_users_created_by",
                table: "races",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_skills_users_created_by",
                table: "skills",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_spells_users_created_by",
                table: "spells",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_systems_users_created_by",
                table: "systems",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_character_sheet_models_users_created_by",
                table: "character_sheet_models");

            migrationBuilder.DropForeignKey(
                name: "FK_classes_users_created_by",
                table: "classes");

            migrationBuilder.DropForeignKey(
                name: "FK_currencies_users_created_by",
                table: "currencies");

            migrationBuilder.DropForeignKey(
                name: "FK_items_users_created_by",
                table: "items");

            migrationBuilder.DropForeignKey(
                name: "FK_races_users_created_by",
                table: "races");

            migrationBuilder.DropForeignKey(
                name: "FK_skills_users_created_by",
                table: "skills");

            migrationBuilder.DropForeignKey(
                name: "FK_spells_users_created_by",
                table: "spells");

            migrationBuilder.DropForeignKey(
                name: "FK_systems_users_created_by",
                table: "systems");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "systems");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "spells");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "spell_groups");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "skills");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "skill_groups");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "races");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "race_groups");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "map_groups");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "items");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "item_groups");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "currencies");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "classes");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "class_groups");

            migrationBuilder.DropColumn(
                name: "is_global",
                table: "character_sheet_models");

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "systems",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "spells",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "skills",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "races",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "items",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "currencies",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "classes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "character_sheet_models",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_character_sheet_models_users_created_by",
                table: "character_sheet_models",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_classes_users_created_by",
                table: "classes",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_currencies_users_created_by",
                table: "currencies",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_items_users_created_by",
                table: "items",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_races_users_created_by",
                table: "races",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_skills_users_created_by",
                table: "skills",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_spells_users_created_by",
                table: "spells",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_systems_users_created_by",
                table: "systems",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
