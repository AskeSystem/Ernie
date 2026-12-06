export interface FoodAllergen {
  name: string
  status: "contains" | "may contain"
}

export interface Food {
  id: number
  name: string
  category: string

  calories: number
  protein: number
  carbohydrates: number
  fat: number

  imageUrl?: string

  allergens: FoodAllergen[]
  dietaryLabels: string[]
}