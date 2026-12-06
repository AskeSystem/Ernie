import type { Recipe } from '../types/Recipe'
import type { Nutrition } from '../types/Nutrition'
import type { Food } from '../types/Food'

export function calculateRecipeNutrition(
  recipe: Recipe,
  foods: Food[]
): Nutrition {

  const total: Nutrition = {
    calories: 0,
    protein: 0,
    carbohydrates: 0,
    fat: 0
  }

  recipe.ingredients.forEach(ingredient => {

    const food = foods.find(
      food => food.id === ingredient.foodId
    )

    if (!food) {
      throw new Error(
        `Food with ID ${ingredient.foodId} was not found`
      )
    }

    const multiplier = ingredient.grams / 100

    total.calories += food.calories * multiplier
    total.protein += food.protein * multiplier
    total.carbohydrates += food.carbohydrates * multiplier
    total.fat += food.fat * multiplier
  })

  return total
}


export function calculateNutritionPerServing(
  nutrition: Nutrition,
  servings: number
): Nutrition {

  if (!Number.isFinite(servings) || servings <= 0) {
    throw new Error("Servings must be greater than zero")
  }

  return {
    calories: nutrition.calories / servings,
    protein: nutrition.protein / servings,
    carbohydrates: nutrition.carbohydrates / servings,
    fat: nutrition.fat / servings
  }
}