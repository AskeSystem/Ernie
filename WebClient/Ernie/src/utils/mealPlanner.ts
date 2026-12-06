import type { Food } from '../types/Food'
import type { Recipe } from '../types/Recipe'
import type { Nutrition } from '../types/Nutrition'
import type { NutritionProfile } from '../types/NutritionProfile'
import type { MealPlan, PlannedMeal } from '../types/MealPlan'

import {
  calculateRecipeNutrition,
  calculateNutritionPerServing
} from './nutrition'

import {
  isRecipeCompatible,
  matchesMealType
} from './recipeCompatibility'

import { getMealTypes } from './mealTypes'


// NUTRIENT PROPERTY NAMES

const nutrientKeys = [
  "calories",
  "protein",
  "carbohydrates",
  "fat"
] as const


// CREATE EMPTY NUTRITION OBJECT

export function emptyNutrition(): Nutrition {

  return {
    calories: 0,
    protein: 0,
    carbohydrates: 0,
    fat: 0
  }

}


// ADD TWO NUTRITION OBJECTS

export function addNutrition(
  first: Nutrition,
  second: Nutrition
): Nutrition {

  return {
    calories: first.calories + second.calories,
    protein: first.protein + second.protein,
    carbohydrates:
      first.carbohydrates + second.carbohydrates,
    fat: first.fat + second.fat
  }

}


// MULTIPLY NUTRITION BY PORTIONS

export function multiplyNutrition(
  nutrition: Nutrition,
  portions: number
): Nutrition {

  return {
    calories: nutrition.calories * portions,
    protein: nutrition.protein * portions,
    carbohydrates: nutrition.carbohydrates * portions,
    fat: nutrition.fat * portions
  }

}


// CHECK WHETHER A RECIPE CAN BE CALCULATED

export function hasValidRecipeNutrition(
  recipe: Recipe,
  foods: Food[]
): boolean {

  if (
    !Number.isInteger(recipe.servings) ||
    recipe.servings < 1 ||
    recipe.ingredients.length === 0
  ) {

    return false

  }

  return recipe.ingredients.every(ingredient => {

    const food = foods.find(
      item => item.id === ingredient.foodId
    )

    return (
      food !== undefined &&
      Number.isFinite(ingredient.grams) &&
      ingredient.grams > 0 &&
      nutrientKeys.every(key =>
        Number.isFinite(food[key]) &&
        food[key] >= 0
      )
    )

  })

}


// GET NUTRITION FOR ONE RECIPE PORTION

export function getRecipePerPortion(
  recipe: Recipe,
  foods: Food[]
): Nutrition {

  const total = calculateRecipeNutrition(
    recipe,
    foods
  )

  return calculateNutritionPerServing(
    total,
    recipe.servings
  )

}


// CALCULATE NUTRITION FOR A PLANNED MEAL

export function calculateMealNutrition(
  meal: PlannedMeal,
  recipes: Recipe[],
  foods: Food[]
): Nutrition {

  const recipe = recipes.find(
    item => item.id === meal.recipeId
  )

  if (
    !recipe ||
    !hasValidRecipeNutrition(recipe, foods) ||
    !Number.isFinite(meal.portions) ||
    meal.portions <= 0
  ) {

    return emptyNutrition()

  }

  return multiplyNutrition(
    getRecipePerPortion(recipe, foods),
    meal.portions
  )

}


// CALCULATE NUTRITION FOR THE WHOLE DAY

export function calculateDailyNutrition(
  meals: PlannedMeal[],
  recipes: Recipe[],
  foods: Food[]
): Nutrition {

  return meals.reduce(

    (total, meal) => addNutrition(
      total,
      calculateMealNutrition(
        meal,
        recipes,
        foods
      )
    ),

    emptyNutrition()

  )

}


// GET COMPATIBLE RECIPES FOR A MEAL

export function getSuitableRecipes(
  mealType: string,
  recipes: Recipe[],
  foods: Food[],
  profile: NutritionProfile
): Recipe[] {

  return recipes.filter(recipe =>

    hasValidRecipeNutrition(recipe, foods) &&

    isRecipeCompatible(
      recipe,
      foods,
      profile
    ) &&

    matchesMealType(recipe, mealType)

  )

}


// CALCULATE DISTANCE FROM NUTRITIONAL TARGETS

function calculateScore(
  nutrition: Nutrition,
  desired: Nutrition,
  dailyTargets: Nutrition
): number {

  let score = 0

  for (const key of nutrientKeys) {

    // Prevent division by zero

    const scale = Math.max(
      dailyTargets[key],
      1
    )

    const difference =
      (nutrition[key] - desired[key]) / scale

    score += difference * difference

  }

  return score

}


// GENERATE A DAILY MEAL PLAN

export function generateMealPlan(
  date: string,
  profile: NutritionProfile,
  recipes: Recipe[],
  foods: Food[]
): MealPlan {

  const mealTypes = getMealTypes(
    profile.mealsPerDay
  )

  const meals: PlannedMeal[] = []

  let currentTotal = emptyNutrition()


  // Try portions from 0.5 to 3
  // in increments of 0.25

  const portionOptions = [
    0.5,
    0.75,
    1,
    1.25,
    1.5,
    1.75,
    2,
    2.25,
    2.5,
    2.75,
    3
  ]


  for (let i = 0; i < mealTypes.length; i++) {

    const mealType = mealTypes[i]

    const remainingMeals =
      mealTypes.length - i


    // Calculate desired nutrition for this meal

    const desired: Nutrition = {

      calories: Math.max(
        0,
        profile.targets.calories -
        currentTotal.calories
      ) / remainingMeals,

      protein: Math.max(
        0,
        profile.targets.protein -
        currentTotal.protein
      ) / remainingMeals,

      carbohydrates: Math.max(
        0,
        profile.targets.carbohydrates -
        currentTotal.carbohydrates
      ) / remainingMeals,

      fat: Math.max(
        0,
        profile.targets.fat -
        currentTotal.fat
      ) / remainingMeals

    }


    const suitableRecipes = getSuitableRecipes(
      mealType,
      recipes,
      foods,
      profile
    )


    let bestRecipe: Recipe | null = null

    let bestPortions = 1

    let bestScore = Infinity


    // Evaluate each compatible recipe

    for (const recipe of suitableRecipes) {

      const perPortion = getRecipePerPortion(
        recipe,
        foods
      )


      // Evaluate different portion sizes

      for (const portions of portionOptions) {

        const mealNutrition = multiplyNutrition(
          perPortion,
          portions
        )

        const score = calculateScore(
          mealNutrition,
          desired,
          profile.targets
        )


        if (score < bestScore) {

          bestScore = score

          bestRecipe = recipe

          bestPortions = portions

        }

      }

    }


    // Create the selected meal

    const meal: PlannedMeal = {

      id: i + 1,

      mealType,

      recipeId: bestRecipe?.id ?? null,

      portions: bestPortions

    }

    meals.push(meal)


    // Update the running daily total

    currentTotal = addNutrition(

      currentTotal,

      calculateMealNutrition(
        meal,
        recipes,
        foods
      )

    )

  }


  return {
    date,
    meals
  }

}


// COMPARE ACTUAL NUTRITION WITH TARGET

export function getGoalStatus(
  actual: number,
  target: number
): "met" | "under" | "over" {

  const lowerLimit = target * 0.95

  const upperLimit = target * 1.05

  if (actual < lowerLimit) {

    return "under"

  }

  if (actual > upperLimit) {

    return "over"

  }

  return "met"

}