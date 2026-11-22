using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "allergens",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_allergens", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "category",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_category", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "diets",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diets", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tags",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tags", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    login = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "food",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    image_link = table.Column<string>(type: "text", nullable: true),
                    category_id = table.Column<short>(type: "smallint", nullable: false),
                    proteins_g_per_100g = table.Column<decimal>(type: "numeric(6,3)", precision: 6, scale: 3, nullable: false),
                    fats_g_per_100g = table.Column<decimal>(type: "numeric(6,3)", precision: 6, scale: 3, nullable: false),
                    carbohydrates_g_per_100g = table.Column<decimal>(type: "numeric(6,3)", precision: 6, scale: 3, nullable: false),
                    calories_kcal_per_100g = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_food", x => x.id);
                    table.ForeignKey(
                        name: "FK_food_category_category_id",
                        column: x => x.category_id,
                        principalSchema: "public",
                        principalTable: "category",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "nutrition_profile",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    owner_id = table.Column<int>(type: "integer", nullable: false),
                    daily_calories_target = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    daily_proteins_target_g = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    daily_fats_target_g = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    daily_carbohydrates_target_g = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nutrition_profile", x => x.id);
                    table.ForeignKey(
                        name: "FK_nutrition_profile_users_owner_id",
                        column: x => x.owner_id,
                        principalSchema: "public",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "recipes",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    image_link = table.Column<string>(type: "text", nullable: true),
                    preparation_steps = table.Column<string>(type: "text", nullable: false),
                    number_portions = table.Column<int>(type: "integer", nullable: false),
                    owner_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recipes", x => x.id);
                    table.ForeignKey(
                        name: "FK_recipes_users_owner_id",
                        column: x => x.owner_id,
                        principalSchema: "public",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "users_to_allergens",
                schema: "public",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    allergen_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users_to_allergens", x => new { x.user_id, x.allergen_id });
                    table.ForeignKey(
                        name: "FK_users_to_allergens_allergens_allergen_id",
                        column: x => x.allergen_id,
                        principalSchema: "public",
                        principalTable: "allergens",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_users_to_allergens_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "public",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "users_to_diets",
                schema: "public",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    diet_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users_to_diets", x => new { x.user_id, x.diet_id });
                    table.ForeignKey(
                        name: "FK_users_to_diets_diets_diet_id",
                        column: x => x.diet_id,
                        principalSchema: "public",
                        principalTable: "diets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_users_to_diets_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "public",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "avoided_food",
                schema: "public",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    food_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_avoided_food", x => new { x.user_id, x.food_id });
                    table.ForeignKey(
                        name: "FK_avoided_food_food_food_id",
                        column: x => x.food_id,
                        principalSchema: "public",
                        principalTable: "food",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_avoided_food_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "public",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "food_to_allergens",
                schema: "public",
                columns: table => new
                {
                    food_id = table.Column<long>(type: "bigint", nullable: false),
                    allergen_id = table.Column<int>(type: "integer", nullable: false),
                    presence = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false, defaultValue: "contains")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_food_to_allergens", x => new { x.food_id, x.allergen_id });
                    table.ForeignKey(
                        name: "FK_food_to_allergens_allergens_allergen_id",
                        column: x => x.allergen_id,
                        principalSchema: "public",
                        principalTable: "allergens",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_food_to_allergens_food_food_id",
                        column: x => x.food_id,
                        principalSchema: "public",
                        principalTable: "food",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "food_to_diets",
                schema: "public",
                columns: table => new
                {
                    food_id = table.Column<long>(type: "bigint", nullable: false),
                    diet_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_food_to_diets", x => new { x.food_id, x.diet_id });
                    table.ForeignKey(
                        name: "FK_food_to_diets_diets_diet_id",
                        column: x => x.diet_id,
                        principalSchema: "public",
                        principalTable: "diets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_food_to_diets_food_food_id",
                        column: x => x.food_id,
                        principalSchema: "public",
                        principalTable: "food",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ingredients",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    food_id = table.Column<long>(type: "bigint", nullable: false),
                    recipe_id = table.Column<long>(type: "bigint", nullable: false),
                    quantity_g = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    ingredient_order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ingredients", x => x.id);
                    table.ForeignKey(
                        name: "FK_ingredients_food_food_id",
                        column: x => x.food_id,
                        principalSchema: "public",
                        principalTable: "food",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ingredients_recipes_recipe_id",
                        column: x => x.recipe_id,
                        principalSchema: "public",
                        principalTable: "recipes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "recipes_to_tags",
                schema: "public",
                columns: table => new
                {
                    recipe_id = table.Column<long>(type: "bigint", nullable: false),
                    tag_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recipes_to_tags", x => new { x.recipe_id, x.tag_id });
                    table.ForeignKey(
                        name: "FK_recipes_to_tags_recipes_recipe_id",
                        column: x => x.recipe_id,
                        principalSchema: "public",
                        principalTable: "recipes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_recipes_to_tags_tags_tag_id",
                        column: x => x.tag_id,
                        principalSchema: "public",
                        principalTable: "tags",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "servings",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    serving_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    serving_order = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    recipe_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    portions_consumed = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    serving_calories_kcal = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    serving_proteins_g = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    serving_fats_g = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    serving_carbohydrates_g = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_servings", x => x.id);
                    table.ForeignKey(
                        name: "FK_servings_recipes_recipe_id",
                        column: x => x.recipe_id,
                        principalSchema: "public",
                        principalTable: "recipes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_servings_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "public",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_allergens_name",
                schema: "public",
                table: "allergens",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "avoided_food_food_idx",
                schema: "public",
                table: "avoided_food",
                column: "food_id");

            migrationBuilder.CreateIndex(
                name: "IX_category_name",
                schema: "public",
                table: "category",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_diets_name",
                schema: "public",
                table: "diets",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "food_category_idx",
                schema: "public",
                table: "food",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "food_to_allergens_allergen_idx",
                schema: "public",
                table: "food_to_allergens",
                column: "allergen_id");

            migrationBuilder.CreateIndex(
                name: "food_to_diets_diet_idx",
                schema: "public",
                table: "food_to_diets",
                column: "diet_id");

            migrationBuilder.CreateIndex(
                name: "ingredients_food_idx",
                schema: "public",
                table: "ingredients",
                column: "food_id");

            migrationBuilder.CreateIndex(
                name: "IX_ingredients_recipe_id_ingredient_order",
                schema: "public",
                table: "ingredients",
                columns: new[] { "recipe_id", "ingredient_order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_nutrition_profile_owner_id",
                schema: "public",
                table: "nutrition_profile",
                column: "owner_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "recipes_owner_idx",
                schema: "public",
                table: "recipes",
                column: "owner_id");

            migrationBuilder.CreateIndex(
                name: "recipes_to_tags_tag_idx",
                schema: "public",
                table: "recipes_to_tags",
                column: "tag_id");

            migrationBuilder.CreateIndex(
                name: "servings_recipe_idx",
                schema: "public",
                table: "servings",
                column: "recipe_id");

            migrationBuilder.CreateIndex(
                name: "servings_user_time_idx",
                schema: "public",
                table: "servings",
                columns: new[] { "user_id", "serving_time" });

            migrationBuilder.CreateIndex(
                name: "IX_tags_name",
                schema: "public",
                table: "tags",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "users_to_allergens_allergen_idx",
                schema: "public",
                table: "users_to_allergens",
                column: "allergen_id");

            migrationBuilder.CreateIndex(
                name: "users_to_diets_diet_idx",
                schema: "public",
                table: "users_to_diets",
                column: "diet_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "avoided_food",
                schema: "public");

            migrationBuilder.DropTable(
                name: "food_to_allergens",
                schema: "public");

            migrationBuilder.DropTable(
                name: "food_to_diets",
                schema: "public");

            migrationBuilder.DropTable(
                name: "ingredients",
                schema: "public");

            migrationBuilder.DropTable(
                name: "nutrition_profile",
                schema: "public");

            migrationBuilder.DropTable(
                name: "recipes_to_tags",
                schema: "public");

            migrationBuilder.DropTable(
                name: "servings",
                schema: "public");

            migrationBuilder.DropTable(
                name: "users_to_allergens",
                schema: "public");

            migrationBuilder.DropTable(
                name: "users_to_diets",
                schema: "public");

            migrationBuilder.DropTable(
                name: "food",
                schema: "public");

            migrationBuilder.DropTable(
                name: "tags",
                schema: "public");

            migrationBuilder.DropTable(
                name: "recipes",
                schema: "public");

            migrationBuilder.DropTable(
                name: "allergens",
                schema: "public");

            migrationBuilder.DropTable(
                name: "diets",
                schema: "public");

            migrationBuilder.DropTable(
                name: "category",
                schema: "public");

            migrationBuilder.DropTable(
                name: "users",
                schema: "public");
        }
    }
}
