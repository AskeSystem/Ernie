using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class FixBugs_10_123 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_servings_recipes_recipe_id",
                schema: "public",
                table: "servings");

            migrationBuilder.AddColumn<int>(
                name: "meals_per_day",
                schema: "public",
                table: "nutrition_profile",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_servings_recipes_recipe_id",
                schema: "public",
                table: "servings",
                column: "recipe_id",
                principalSchema: "public",
                principalTable: "recipes",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_servings_recipes_recipe_id",
                schema: "public",
                table: "servings");

            migrationBuilder.DropColumn(
                name: "meals_per_day",
                schema: "public",
                table: "nutrition_profile");

            migrationBuilder.AddForeignKey(
                name: "FK_servings_recipes_recipe_id",
                schema: "public",
                table: "servings",
                column: "recipe_id",
                principalSchema: "public",
                principalTable: "recipes",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
