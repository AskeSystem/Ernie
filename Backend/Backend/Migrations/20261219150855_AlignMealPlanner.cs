using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

public partial class AlignMealPlanner : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Keep existing plans and snapshots. Older plans have no recorded save time.
        migrationBuilder.Sql("""
            ALTER TABLE public.meal_plans ADD COLUMN id integer GENERATED ALWAYS AS IDENTITY;
            ALTER TABLE public.meal_plans ADD COLUMN saved_at timestamptz;
            ALTER TABLE public.meal_plan_items ADD COLUMN meal_plan_id integer;

            UPDATE public.meal_plan_items m
            SET meal_plan_id = p.id
            FROM public.meal_plans p
            WHERE p.owner_id = m.owner_id AND p.plan_date = m.plan_date;

            ALTER TABLE public.meal_plan_items ALTER COLUMN meal_plan_id SET NOT NULL;
            ALTER TABLE public.meal_plan_items DROP CONSTRAINT "FK_meal_plan_items_meal_plans_owner_id_plan_date";
            ALTER TABLE public.meal_plan_items DROP CONSTRAINT "PK_meal_plan_items";
            ALTER TABLE public.meal_plans DROP CONSTRAINT "PK_meal_plans";
            ALTER TABLE public.meal_plans ADD CONSTRAINT "PK_meal_plans" PRIMARY KEY (id);
            ALTER TABLE public.meal_plans RENAME COLUMN owner_id TO user_id;
            ALTER TABLE public.meal_plans RENAME COLUMN plan_date TO date;
            ALTER TABLE public.meal_plans RENAME COLUMN calories_target TO target_calories;
            ALTER TABLE public.meal_plans RENAME COLUMN proteins_target_g TO target_protein;
            ALTER TABLE public.meal_plans RENAME COLUMN carbohydrates_target_g TO target_carbohydrates;
            ALTER TABLE public.meal_plans RENAME COLUMN fats_target_g TO target_fat;
            ALTER TABLE public.meal_plans RENAME CONSTRAINT "FK_meal_plans_users_owner_id" TO "FK_meal_plans_users_user_id";
            CREATE UNIQUE INDEX "IX_meal_plans_user_id_date" ON public.meal_plans (user_id, date);

            ALTER TABLE public.meal_plan_items RENAME TO meals;
            ALTER TABLE public.meals DROP COLUMN owner_id, DROP COLUMN plan_date;
            ALTER TABLE public.meals RENAME COLUMN position TO id;
            ALTER TABLE public.meals RENAME COLUMN meal_type TO type;
            ALTER TABLE public.meals RENAME COLUMN calories_kcal TO calories;
            ALTER TABLE public.meals RENAME COLUMN proteins_g TO protein;
            ALTER TABLE public.meals RENAME COLUMN carbohydrates_g TO carbohydrates;
            ALTER TABLE public.meals RENAME COLUMN fats_g TO fat;
            ALTER TABLE public.meals ADD CONSTRAINT "PK_meals" PRIMARY KEY (meal_plan_id, id);
            ALTER TABLE public.meals ADD CONSTRAINT "FK_meals_meal_plans_meal_plan_id"
                FOREIGN KEY (meal_plan_id) REFERENCES public.meal_plans (id) ON DELETE CASCADE;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE public.meals ADD COLUMN owner_id integer, ADD COLUMN plan_date date;
            UPDATE public.meals m
            SET owner_id = p.user_id, plan_date = p.date
            FROM public.meal_plans p
            WHERE p.id = m.meal_plan_id;

            ALTER TABLE public.meals DROP CONSTRAINT "FK_meals_meal_plans_meal_plan_id";
            ALTER TABLE public.meals DROP CONSTRAINT "PK_meals";
            ALTER TABLE public.meals DROP COLUMN meal_plan_id;
            ALTER TABLE public.meals RENAME COLUMN id TO position;
            ALTER TABLE public.meals RENAME COLUMN type TO meal_type;
            ALTER TABLE public.meals RENAME COLUMN calories TO calories_kcal;
            ALTER TABLE public.meals RENAME COLUMN protein TO proteins_g;
            ALTER TABLE public.meals RENAME COLUMN carbohydrates TO carbohydrates_g;
            ALTER TABLE public.meals RENAME COLUMN fat TO fats_g;
            ALTER TABLE public.meals RENAME TO meal_plan_items;

            DROP INDEX public."IX_meal_plans_user_id_date";
            ALTER TABLE public.meal_plans DROP CONSTRAINT "PK_meal_plans";
            ALTER TABLE public.meal_plans DROP COLUMN id, DROP COLUMN saved_at;
            ALTER TABLE public.meal_plans RENAME COLUMN user_id TO owner_id;
            ALTER TABLE public.meal_plans RENAME COLUMN date TO plan_date;
            ALTER TABLE public.meal_plans RENAME COLUMN target_calories TO calories_target;
            ALTER TABLE public.meal_plans RENAME COLUMN target_protein TO proteins_target_g;
            ALTER TABLE public.meal_plans RENAME COLUMN target_carbohydrates TO carbohydrates_target_g;
            ALTER TABLE public.meal_plans RENAME COLUMN target_fat TO fats_target_g;
            ALTER TABLE public.meal_plans RENAME CONSTRAINT "FK_meal_plans_users_user_id" TO "FK_meal_plans_users_owner_id";
            ALTER TABLE public.meal_plans ADD CONSTRAINT "PK_meal_plans" PRIMARY KEY (owner_id, plan_date);
            ALTER TABLE public.meal_plan_items ADD CONSTRAINT "PK_meal_plan_items" PRIMARY KEY (owner_id, plan_date, position);
            ALTER TABLE public.meal_plan_items ADD CONSTRAINT "FK_meal_plan_items_meal_plans_owner_id_plan_date"
                FOREIGN KEY (owner_id, plan_date) REFERENCES public.meal_plans (owner_id, plan_date) ON DELETE CASCADE;
            """);
    }
}
