using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddMealPlans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "meal_plans",
                schema: "public",
                columns: table => new
                {
                    owner_id = table.Column<int>(type: "integer", nullable: false),
                    plan_date = table.Column<DateOnly>(type: "date", nullable: false),
                    version = table.Column<Guid>(type: "uuid", nullable: false),
                    calories_target = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    proteins_target_g = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    fats_target_g = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    carbohydrates_target_g = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_meal_plans", x => new { x.owner_id, x.plan_date });
                    table.ForeignKey(
                        name: "FK_meal_plans_users_owner_id",
                        column: x => x.owner_id,
                        principalSchema: "public",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "meal_plan_items",
                schema: "public",
                columns: table => new
                {
                    owner_id = table.Column<int>(type: "integer", nullable: false),
                    plan_date = table.Column<DateOnly>(type: "date", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    meal_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    recipe_id = table.Column<long>(type: "bigint", nullable: false),
                    recipe_name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    portions = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    calories_kcal = table.Column<decimal>(type: "numeric", nullable: false),
                    proteins_g = table.Column<decimal>(type: "numeric", nullable: false),
                    fats_g = table.Column<decimal>(type: "numeric", nullable: false),
                    carbohydrates_g = table.Column<decimal>(type: "numeric", nullable: false),
                    warnings = table.Column<string[]>(type: "text[]", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_meal_plan_items", x => new { x.owner_id, x.plan_date, x.position });
                    table.ForeignKey(
                        name: "FK_meal_plan_items_meal_plans_owner_id_plan_date",
                        columns: x => new { x.owner_id, x.plan_date },
                        principalSchema: "public",
                        principalTable: "meal_plans",
                        principalColumns: new[] { "owner_id", "plan_date" },
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "meal_plan_items",
                schema: "public");

            migrationBuilder.DropTable(
                name: "meal_plans",
                schema: "public");
        }
    }
}
