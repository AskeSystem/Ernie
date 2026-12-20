using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AllowDeletedServingRecipe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "recipe_id",
                schema: "public",
                table: "servings",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Let PostgreSQL reject rollback if a historical serving no longer has a recipe.
            // Replacing a missing reference with 0 would corrupt the history.
            migrationBuilder.Sql("ALTER TABLE public.servings ALTER COLUMN recipe_id SET NOT NULL;");
        }
    }
}
