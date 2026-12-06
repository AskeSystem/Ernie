import type { MealPlan, SavedMeal, SavedMealPlan } from '../types/MealPlan'
import type { Recipe } from '../types/Recipe'
import type { Food } from '../types/Food'
import type { NutritionProfile } from '../types/NutritionProfile'

import {
  calculateMealNutrition,
  hasValidRecipeNutrition,
  emptyNutrition,
  addNutrition
} from './mealPlanner'


// CREATE A SAVED PLAN

export function createSavedMealPlan(
  plan: MealPlan,
  recipes: Recipe[],
  foods: Food[],
  profile: NutritionProfile
): SavedMealPlan {

  if (!plan.date) {
    throw new Error("Please select a date.")
  }

  if (plan.meals.length !== profile.mealsPerDay) {
    throw new Error(
      "Regenerate the plan to match your current meal count."
    )
  }

  const savedMeals: SavedMeal[] = []


  // CREATE A SNAPSHOT OF EACH MEAL

  for (const meal of plan.meals) {

    const recipe = recipes.find(
      item => item.id === meal.recipeId
    )

    if (!recipe) {
      throw new Error(
        `Please select a recipe for ${meal.mealType}.`
      )
    }

    if (!hasValidRecipeNutrition(recipe, foods)) {
      throw new Error(
        `Invalid nutrition information for ${recipe.name}.`
      )
    }

    if (
      !Number.isFinite(meal.portions) ||
      meal.portions <= 0
    ) {
      throw new Error(
        `Invalid portion size for ${meal.mealType}.`
      )
    }


    const nutrition = calculateMealNutrition(
      meal,
      recipes,
      foods
    )


    if (
      Object.values(nutrition).some(
        value => !Number.isFinite(value) || value < 0
      )
    ) {
      throw new Error(
        `Invalid calculated nutrition for ${recipe.name}.`
      )
    }


    savedMeals.push({

      id: meal.id,

      mealType: meal.mealType,

      recipeId: recipe.id,

      recipeName: recipe.name,

      portions: meal.portions,

      nutrition: { ...nutrition }

    })

  }


  // CALCULATE THE SAVED DAILY TOTAL

  const totalNutrition = savedMeals.reduce(

    (total, meal) =>
      addNutrition(total, meal.nutrition),

    emptyNutrition()

  )


  return {

    date: plan.date,

    meals: savedMeals,

    totalNutrition,

    targets: { ...profile.targets },

    savedAt: new Date().toISOString()

  }

}