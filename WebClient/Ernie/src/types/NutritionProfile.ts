import type { Nutrition } from './Nutrition'

export interface NutritionProfile {
  targets: Nutrition
  dietaryPreferences: string[]
  allergies: string[]
  avoidedFoodIds: number[]
  mealsPerDay: number
}