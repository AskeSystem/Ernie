using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Allergen> Allergens => Set<Allergen>();
    public DbSet<Diet> Diets => Set<Diet>();
    public DbSet<UserAllergen> UserAllergens => Set<UserAllergen>();
    public DbSet<UserDiet> UserDiets => Set<UserDiet>();
    public DbSet<Food> Foods => Set<Food>();
    public DbSet<FoodAllergen> FoodAllergens => Set<FoodAllergen>();
    public DbSet<FoodDiet> FoodDiets => Set<FoodDiet>();
    public DbSet<AvoidedFood> AvoidedFoods => Set<AvoidedFood>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<RecipeTag> RecipeTags => Set<RecipeTag>();
    public DbSet<Serving> Servings => Set<Serving>();
    public DbSet<NutritionProfile> NutritionProfiles => Set<NutritionProfile>();
    public DbSet<MealPlan> MealPlans => Set<MealPlan>();
    public DbSet<Meal> Meals => Set<Meal>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("category", "public");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(64);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users", "public");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();

            entity.Property(x => x.Login)
                .HasColumnName("login")
                .HasMaxLength(128)
                .IsRequired();
            
            entity.Property(x => x.Role)
                .HasColumnName("role")
                .HasMaxLength(128)
                .IsRequired();

            entity.Property(x => x.SupabaseUserId)
                .HasColumnName("supabase_user_id")
                .HasColumnType("uuid")
                .ValueGeneratedNever()
                .IsRequired();

            entity.HasIndex(x => x.SupabaseUserId)
                .IsUnique();
        });

        modelBuilder.Entity<NutritionProfile>(entity => 
            {
                entity.ToTable("nutrition_profile", "public");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
                entity.Property(x => x.OwnerId).HasColumnName("owner_id");
                entity.HasOne(profile => profile.Owner).WithOne(owner => owner.NutritionProfile)
                    .HasForeignKey<NutritionProfile>(profile => profile.OwnerId).IsRequired().OnDelete(DeleteBehavior.Cascade);
                entity.Property(x => x.DailyCaloriesTarget).HasColumnName("daily_calories_target").HasPrecision(10, 2);
                entity.Property(x => x.DailyProteinsTargetG).HasColumnName("daily_proteins_target_g").HasPrecision(10, 2);
                entity.Property(x => x.DailyFatsTargetG).HasColumnName("daily_fats_target_g").HasPrecision(10, 2);
                entity.Property(x => x.DailyCarbohydratesTargetG).HasColumnName("daily_carbohydrates_target_g").HasPrecision(10, 2);
                entity.Property(x => x.MealsPerDay).HasColumnName("meals_per_day");
            }
        );

        modelBuilder.Entity<Allergen>(entity =>
        {
            entity.ToTable("allergens", "public");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(64);
        });

        modelBuilder.Entity<Diet>(entity =>
        {
            entity.ToTable("diets", "public");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(64);
        });

        modelBuilder.Entity<UserAllergen>(entity =>
        {
            entity.ToTable("users_to_allergens", "public");
            entity.HasKey(x => new { x.UserId, x.AllergenId });
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.HasOne(x => x.User).WithMany()
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(x => x.AllergenId).HasColumnName("allergen_id");
            entity.HasOne(x => x.Allergen).WithMany()
                .HasForeignKey(x => x.AllergenId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.AllergenId).HasDatabaseName("users_to_allergens_allergen_idx");
        });

        modelBuilder.Entity<UserDiet>(entity =>
        {
            entity.ToTable("users_to_diets", "public");
            entity.HasKey(x => new { x.UserId, x.DietId });
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.HasOne(x => x.User).WithMany()
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(x => x.DietId).HasColumnName("diet_id");
            entity.HasOne(x => x.Diet).WithMany()
                .HasForeignKey(x => x.DietId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.DietId).HasDatabaseName("users_to_diets_diet_idx");
        });

        modelBuilder.Entity<Food>(entity =>
        {
            entity.ToTable("food", "public");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(128);
            entity.Property(x => x.ImageLink).HasColumnName("image_link");
            entity.Property(x => x.CategoryId).HasColumnName("category_id");
            entity.HasOne(x => x.Category).WithMany()
                .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(x => x.ProteinsGPer100g).HasColumnName("proteins_g_per_100g").HasPrecision(6, 3);
            entity.Property(x => x.FatsGPer100g).HasColumnName("fats_g_per_100g").HasPrecision(6, 3);
            entity.Property(x => x.CarbohydratesGPer100g).HasColumnName("carbohydrates_g_per_100g").HasPrecision(6, 3);
            entity.Property(x => x.CaloriesKcalPer100g).HasColumnName("calories_kcal_per_100g").HasPrecision(10, 2);
            entity.HasIndex(x => x.CategoryId).HasDatabaseName("food_category_idx");
        });

        modelBuilder.Entity<FoodAllergen>(entity =>
        {
            entity.ToTable("food_to_allergens", "public");
            entity.HasKey(x => new { x.FoodId, x.AllergenId });
            entity.Property(x => x.FoodId).HasColumnName("food_id");
            entity.HasOne(x => x.Food).WithMany()
                .HasForeignKey(x => x.FoodId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(x => x.AllergenId).HasColumnName("allergen_id");
            entity.HasOne(x => x.Allergen).WithMany()
                .HasForeignKey(x => x.AllergenId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(x => x.Presence).HasColumnName("presence").HasMaxLength(16).HasDefaultValue("contains");
            entity.HasIndex(x => x.AllergenId).HasDatabaseName("food_to_allergens_allergen_idx");
        });

        modelBuilder.Entity<FoodDiet>(entity =>
        {
            entity.ToTable("food_to_diets", "public");
            entity.HasKey(x => new { x.FoodId, x.DietId });
            entity.Property(x => x.FoodId).HasColumnName("food_id");
            entity.HasOne(x => x.Food).WithMany()
                .HasForeignKey(x => x.FoodId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(x => x.DietId).HasColumnName("diet_id");
            entity.HasOne(x => x.Diet).WithMany()
                .HasForeignKey(x => x.DietId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.DietId).HasDatabaseName("food_to_diets_diet_idx");
        });

        modelBuilder.Entity<AvoidedFood>(entity =>
        {
            entity.ToTable("avoided_food", "public");
            entity.HasKey(x => new { x.UserId, x.FoodId });
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.HasOne(x => x.User).WithMany()
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(x => x.FoodId).HasColumnName("food_id");
            entity.HasOne(x => x.Food).WithMany()
                .HasForeignKey(x => x.FoodId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(x => x.FoodId).HasDatabaseName("avoided_food_food_idx");
        });

        modelBuilder.Entity<Recipe>(entity =>
        {
            entity.ToTable("recipes", "public");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(128);
            entity.Property(x => x.ImageLink).HasColumnName("image_link");
            entity.Property(x => x.PreparationSteps).HasColumnName("preparation_steps");
            entity.Property(x => x.NumberPortions).HasColumnName("number_portions");
            entity.Property(x => x.OwnerId).HasColumnName("owner_id");
            entity.HasOne(x => x.Owner).WithMany()
                .HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.OwnerId).HasDatabaseName("recipes_owner_idx");
        });

        modelBuilder.Entity<Ingredient>(entity =>
        {
            entity.ToTable("ingredients", "public");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.Property(x => x.FoodId).HasColumnName("food_id");
            entity.HasOne(x => x.Food).WithMany()
                .HasForeignKey(x => x.FoodId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(x => x.RecipeId).HasColumnName("recipe_id");
            entity.HasOne(x => x.Recipe).WithMany(r => r.Ingredients)
                .HasForeignKey(x => x.RecipeId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(x => x.QuantityG).HasColumnName("quantity_g").HasPrecision(12, 3);
            entity.Property(x => x.IngredientOrder).HasColumnName("ingredient_order");
            entity.HasIndex(x => new { x.RecipeId, x.IngredientOrder }).IsUnique();
            entity.HasIndex(x => x.FoodId).HasDatabaseName("ingredients_food_idx");
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.ToTable("tags", "public");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(128);
        });

        modelBuilder.Entity<RecipeTag>(entity =>
        {
            entity.ToTable("recipes_to_tags", "public");
            entity.HasKey(x => new { x.RecipeId, x.TagId });
            entity.Property(x => x.RecipeId).HasColumnName("recipe_id");
            entity.HasOne(x => x.Recipe).WithMany()
                .HasForeignKey(x => x.RecipeId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(x => x.TagId).HasColumnName("tag_id");
            entity.HasOne(x => x.Tag).WithMany()
                .HasForeignKey(x => x.TagId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(x => x.TagId).HasDatabaseName("recipes_to_tags_tag_idx");
        });

        modelBuilder.Entity<MealPlan>(entity =>
        {
            entity.ToTable("meal_plans", "public");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(x => x.Date).HasColumnName("date");
            entity.HasIndex(x => new { x.UserId, x.Date }).IsUnique();
            entity.Property(x => x.Version).HasColumnName("version").IsConcurrencyToken();
            entity.Property(x => x.SavedAt).HasColumnName("saved_at");
            entity.ComplexProperty(x => x.Targets, targets =>
            {
                targets.Property(x => x.Calories).HasColumnName("target_calories").HasPrecision(10, 2);
                targets.Property(x => x.Protein).HasColumnName("target_protein").HasPrecision(10, 2);
                targets.Property(x => x.Carbohydrates).HasColumnName("target_carbohydrates").HasPrecision(10, 2);
                targets.Property(x => x.Fat).HasColumnName("target_fat").HasPrecision(10, 2);
            });
        });

        modelBuilder.Entity<Meal>(entity =>
        {
            entity.ToTable("meals", "public");
            entity.HasKey(x => new { x.MealPlanId, x.Id });
            entity.HasOne<MealPlan>().WithMany(p => p.Meals)
                .HasForeignKey(x => x.MealPlanId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(x => x.MealPlanId).HasColumnName("meal_plan_id");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Type).HasColumnName("type").HasMaxLength(32);
            entity.Property(x => x.Portions).HasColumnName("portions").HasPrecision(10, 3);
            entity.Property(x => x.RecipeId).HasColumnName("recipe_id").IsRequired();
            entity.Property(x => x.RecipeName).HasColumnName("recipe_name").HasMaxLength(128).IsRequired();
            entity.Property(x => x.Warnings).HasColumnName("warnings");
            entity.ComplexProperty(x => x.Nutrition, nutrition =>
            {
                nutrition.Property(x => x.Calories).HasColumnName("calories");
                nutrition.Property(x => x.Protein).HasColumnName("protein");
                nutrition.Property(x => x.Carbohydrates).HasColumnName("carbohydrates");
                nutrition.Property(x => x.Fat).HasColumnName("fat");
            });
        });

        modelBuilder.Entity<Serving>(entity =>
        {
            entity.ToTable("servings", "public");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.Property(x => x.ServingTime).HasColumnName("serving_time").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.ServingOrder).HasColumnName("serving_order").HasDefaultValue((short)1).HasSentinel((short)1);
            entity.Property(x => x.RecipeId).HasColumnName("recipe_id");
            entity.HasOne(x => x.Recipe).WithMany()
                .HasForeignKey(x => x.RecipeId).OnDelete(DeleteBehavior.SetNull);
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.HasOne(x => x.User).WithMany()
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(x => x.PortionsConsumed).HasColumnName("portions_consumed").HasPrecision(10, 3);
            entity.Property(x => x.ServingCaloriesKcal).HasColumnName("serving_calories_kcal").HasPrecision(12, 2);
            entity.Property(x => x.ServingProteinsG).HasColumnName("serving_proteins_g").HasPrecision(12, 3);
            entity.Property(x => x.ServingFatsG).HasColumnName("serving_fats_g").HasPrecision(12, 3);
            entity.Property(x => x.ServingCarbohydratesG).HasColumnName("serving_carbohydrates_g").HasPrecision(12, 3);
            entity.HasIndex(x => new { x.UserId, x.ServingTime }).HasDatabaseName("servings_user_time_idx");
            entity.HasIndex(x => x.RecipeId).HasDatabaseName("servings_recipe_idx");
        });
    }
    
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
}