import type { Nutrition } from './Nutrition'


// EDITABLE MEAL

export interface PlannedMeal {
  id: number
  mealType: string
  recipeId: number | null
  portions: number
}


// EDITABLE DAILY PLAN

export interface MealPlan {
  date: string
  meals: PlannedMeal[]
}


// SAVED MEAL SNAPSHOT

export interface SavedMeal {
  id: number
  mealType: string
  recipeId: number
  recipeName: string
  portions: number
  nutrition: Nutrition
}


// SAVED DAILY PLAN

export interface SavedMealPlan {
  date: string
  meals: SavedMeal[]
  totalNutrition: Nutrition
  targets: Nutrition
  savedAt: string
}