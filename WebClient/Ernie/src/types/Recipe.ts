export interface RecipeIngredient {
  foodId: number
  grams: number
}

export interface Recipe {
  id: number
  name: string
  description: string
  ingredients: RecipeIngredient[]
  instructions: string[]
  servings: number
  preparationTime: number
  tags: string[]
  imageUrl?: string
}