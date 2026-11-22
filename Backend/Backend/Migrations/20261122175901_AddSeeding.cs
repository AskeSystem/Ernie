using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    public partial class AddSeeding : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            DO $nutrition_seed$
            DECLARE
                v_owner integer;
            BEGIN
                PERFORM pg_advisory_xact_lock(583104, 1);
                IF EXISTS (SELECT 1 FROM public.users WHERE login = 'nutrition-demo') THEN
                    RETURN;
                END IF;

                -- Sample account with a discarded random password (Identity V3 hash).
                INSERT INTO public.users (login, password_hash)
                VALUES ('nutrition-demo', 'AQAAAAIAAYagAAAAEHfeaI6Jtx2M1NP9ggEKJFVdH8JjC52KGDRRwkGjyn2vMUAU4UlJCTjAvswe4d5d5w==')
                RETURNING id INTO v_owner;

                INSERT INTO public.category (name) VALUES ('Grains'), ('Fruit'), ('Nuts')
                    ON CONFLICT (name) DO NOTHING;
                INSERT INTO public.allergens (name) VALUES ('Almond')
                    ON CONFLICT (name) DO NOTHING;
                INSERT INTO public.diets (name) VALUES ('Vegan')
                    ON CONFLICT (name) DO NOTHING;
                INSERT INTO public.tags (name) VALUES ('Breakfast')
                    ON CONFLICT (name) DO NOTHING;

                INSERT INTO public.nutrition_profile
                    (owner_id, daily_calories_target, daily_proteins_target_g,
                     daily_fats_target_g, daily_carbohydrates_target_g)
                VALUES (v_owner, 2000, 90, 70, 250);

                INSERT INTO public.users_to_allergens (user_id, allergen_id)
                SELECT v_owner, id FROM public.allergens WHERE name = 'Almond';
                INSERT INTO public.users_to_diets (user_id, diet_id)
                SELECT v_owner, id FROM public.diets WHERE name = 'Vegan';

                WITH new_food AS (
                    INSERT INTO public.food
                        (name, category_id, proteins_g_per_100g, fats_g_per_100g,
                         carbohydrates_g_per_100g, calories_kcal_per_100g)
                    SELECT f.name, c.id, f.protein, f.fat, f.carbs, f.kcal
                    FROM (VALUES
                        ('Rolled oats', 'Grains', 13.2, 6.5, 67.7, 379),
                        ('Banana',      'Fruit',   1.1, 0.3, 22.8,  89),
                        ('Almonds',     'Nuts',   21.2,49.9, 21.6, 579)
                    ) AS f(name, category, protein, fat, carbs, kcal)
                    JOIN public.category c ON c.name = f.category
                    RETURNING id, name
                ), food_diets AS (
                    INSERT INTO public.food_to_diets (food_id, diet_id)
                    SELECT f.id, d.id FROM new_food f CROSS JOIN public.diets d
                    WHERE d.name = 'Vegan'
                ), food_allergens AS (
                    INSERT INTO public.food_to_allergens (food_id, allergen_id)
                    SELECT f.id, a.id FROM new_food f CROSS JOIN public.allergens a
                    WHERE f.name = 'Almonds' AND a.name = 'Almond'
                ), avoided AS (
                    INSERT INTO public.avoided_food (user_id, food_id)
                    SELECT v_owner, id FROM new_food WHERE name = 'Almonds'
                ), recipe AS (
                    INSERT INTO public.recipes (name, preparation_steps, number_portions, owner_id)
                    VALUES ('Banana oatmeal', 'Simmer oats in water, then stir in sliced banana.', 2, v_owner)
                    RETURNING id
                ), tagged AS (
                    INSERT INTO public.recipes_to_tags (recipe_id, tag_id)
                    SELECT r.id, t.id FROM recipe r CROSS JOIN public.tags t WHERE t.name = 'Breakfast'
                )
                INSERT INTO public.ingredients (recipe_id, food_id, quantity_g, ingredient_order)
                SELECT r.id, f.id, i.grams, i.position
                FROM (VALUES ('Rolled oats', 80, 1), ('Banana', 120, 2)) AS i(name, grams, position)
                JOIN new_food f ON f.name = i.name CROSS JOIN recipe r;

                INSERT INTO public.servings
                    (recipe_id, user_id, portions_consumed, serving_calories_kcal,
                     serving_proteins_g, serving_fats_g, serving_carbohydrates_g)
                SELECT r.id, v_owner, 1,
                       SUM(i.quantity_g * f.calories_kcal_per_100g) / (100 * r.number_portions),
                       SUM(i.quantity_g * f.proteins_g_per_100g) / (100 * r.number_portions),
                       SUM(i.quantity_g * f.fats_g_per_100g) / (100 * r.number_portions),
                       SUM(i.quantity_g * f.carbohydrates_g_per_100g) / (100 * r.number_portions)
                FROM public.recipes r
                JOIN public.ingredients i ON i.recipe_id = r.id
                JOIN public.food f ON f.id = i.food_id
                WHERE r.owner_id = v_owner
                GROUP BY r.id, r.number_portions;
            END;
            $nutrition_seed$;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Keep the sample data. Users may have edited it or referenced it since seeding.
        }
    }
}
