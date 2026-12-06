import type { Recipe } from '../types/Recipe'
import type { Food } from '../types/Food'
import type { NutritionProfile } from '../types/NutritionProfile'


// Normalize names for case-insensitive comparisons

function normalize(value: string): string {

  return value.trim().toLowerCase()

}


// CHECK RECIPE COMPATIBILITY

export function getCompatibilityIssues(
  recipe: Recipe,
  foods: Food[],
  profile: NutritionProfile
): string[] {

  const issues = new Set<string>()

  const selectedAllergies =
    profile.allergies.map(normalize)

  const selectedPreferences =
    profile.dietaryPreferences.map(normalize)


  if (recipe.ingredients.length === 0) {

    issues.add("Recipe has no ingredients.")

  }


  for (const ingredient of recipe.ingredients) {

    const food = foods.find(
      item => item.id === ingredient.foodId
    )


    // Missing food information

    if (!food) {

      issues.add(
        `Missing information for food ${ingredient.foodId}.`
      )

      continue

    }


    // 1. CHECK AVOIDED FOODS

    if (profile.avoidedFoodIds.includes(food.id)) {

      issues.add(
        `Contains avoided ingredient: ${food.name}`
      )

    }


    // 2. CHECK ALLERGIES

    for (const allergen of food.allergens) {

      if (
        selectedAllergies.includes(
          normalize(allergen.name)
        )
      ) {

        issues.add(
          `${food.name}: ${allergen.status} ${allergen.name}`
        )

      }

    }


    // 3. CHECK DIETARY PREFERENCES

    const foodLabels =
      food.dietaryLabels.map(normalize)

    for (const preference of selectedPreferences) {

      if (!foodLabels.includes(preference)) {

        issues.add(
          `${food.name} does not match the ${preference} preference.`
        )

      }

    }

  }

  return [...issues]

}


// RETURN TRUE IF RECIPE HAS NO COMPATIBILITY ISSUES

export function isRecipeCompatible(
  recipe: Recipe,
  foods: Food[],
  profile: NutritionProfile
): boolean {

  return getCompatibilityIssues(
    recipe,
    foods,
    profile
  ).length === 0

}


// CHECK MEAL-TYPE TAGS

export function matchesMealType(
  recipe: Recipe,
  mealType: string
): boolean {

  const recognizedMealTags = [
    "breakfast",
    "lunch",
    "dinner",
    "snack"
  ]

  const recipeMealTags = recipe.tags
    .map(normalize)
    .filter(tag =>
      recognizedMealTags.includes(tag)
    )


  // A recipe without meal-type tags fits any meal

  if (recipeMealTags.length === 0) {

    return true

  }


  // Morning, afternoon and evening snacks
  // are all treated as snack meal types

  const normalizedMeal = normalize(mealType)

  const requiredTag =
    normalizedMeal.includes("snack")
      ? "snack"
      : normalizedMeal


  return recipeMealTags.includes(requiredTag)

}