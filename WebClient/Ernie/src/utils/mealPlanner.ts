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


  // Remember recipes already selected today

  const usedRecipeIds = new Set<number>()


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


    // Find recipes compatible with the user's profile
    // and the current meal type

    const suitableRecipes = getSuitableRecipes(
      mealType,
      recipes,
      foods,
      profile
    )


    // Store the best portion size and score
    // for every compatible recipe

    const candidates: {
      recipe: Recipe
      portions: number
      score: number
    }[] = []


    // Evaluate each compatible recipe

    for (const recipe of suitableRecipes) {

      const perPortion = getRecipePerPortion(
        recipe,
        foods
      )

      let bestPortions = 1

      let bestScore = Infinity


      // Evaluate different portion sizes

      for (const portions of portionOptions) {

        const mealNutrition = multiplyNutrition(
          perPortion,
          portions
        )


        // Calculate how closely this portion
        // matches the desired nutrition

        const score = calculateScore(
          mealNutrition,
          desired,
          profile.targets
        )


        if (score < bestScore) {

          bestScore = score

          bestPortions = portions

        }

      }


      // Store the best result for this recipe

      if (Number.isFinite(bestScore)) {

        candidates.push({

          recipe: recipe,

          portions: bestPortions,

          score: bestScore

        })

      }

    }


    // Prefer recipes that have not already
    // been selected for another meal today

    const unusedCandidates = candidates.filter(
      candidate =>
        !usedRecipeIds.has(candidate.recipe.id)
    )


    // If all compatible recipes have already
    // been used, allow repetition

    const availableCandidates =
      unusedCandidates.length > 0
        ? unusedCandidates
        : candidates


    // Sort recipes from best to worst
    // nutritional match

    availableCandidates.sort(
      (a, b) => a.score - b.score
    )


    // Select the three best matching recipes

    // SELECT RECIPES USING WEIGHTED RANDOM SELECTION

let selectedCandidate: {
  recipe: Recipe
  portions: number
  score: number
} | null = null


if (availableCandidates.length > 0) {

  // Find the best nutritional score

  const bestScore =
    availableCandidates[0].score


  // Allow recipes reasonably close to the best score

  const scoreLimit =
    bestScore + Math.max(bestScore * 0.5, 0.01)


  const qualifiedCandidates =
    availableCandidates.filter(
      candidate => candidate.score <= scoreLimit
    )


  // Give better nutritional matches higher weights

  const weightedCandidates =
    qualifiedCandidates.map(candidate => ({

      candidate,

      weight: Math.exp(
        -3 * (candidate.score - bestScore) /
        (scoreLimit - bestScore)
      )

    }))


  // Calculate the sum of all weights

  const totalWeight = weightedCandidates.reduce(

    (total, item) => total + item.weight,

    0

  )


  // Generate a random value within the total weight

  let randomValue =
    Math.random() * totalWeight


  // Fallback to the best candidate

  selectedCandidate =
    availableCandidates[0]


  // Select a recipe according to its weight

  for (const item of weightedCandidates) {

    randomValue -= item.weight

    if (randomValue <= 0) {

      selectedCandidate = item.candidate

      break

    }

  }

}

    // Create the selected meal

    const meal: PlannedMeal = {

      id: i + 1,

      mealType,

      recipeId: selectedCandidate
        ? selectedCandidate.recipe.id
        : null,

      portions: selectedCandidate
        ? selectedCandidate.portions
        : 1

    }


    meals.push(meal)


    // Remember the selected recipe
    // to avoid unnecessary repetition

    if (selectedCandidate) {

      usedRecipeIds.add(
        selectedCandidate.recipe.id
      )

    }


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