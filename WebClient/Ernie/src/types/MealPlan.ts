export interface PlannedMeal {
  id: number
  mealType: string
  recipeId: number | null
  portions: number
}

export interface MealPlan {
  date: string
  meals: PlannedMeal[]
}