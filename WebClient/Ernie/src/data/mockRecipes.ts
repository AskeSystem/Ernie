import type { Recipe } from '../types/Recipe'

export const mockRecipes: Recipe[] = [
  {
    id: 1,
    name: "Banana and strawberry oatmeal",
    description: "A delicious and nutritious fruity breakfast.",
    ingredients: [
      { foodId: 5, grams: 60 },
      { foodId: 2, grams: 100 },
      { foodId: 6, grams: 80 }
    ],
    instructions: [
      "Cook the oats in water until soft.",
      "Slice the banana and strawberries.",
      "Add the fruit to the oatmeal.",
      "Mix and serve."
    ],
    servings: 1,
    preparationTime: 15,
    tags: ["Breakfast", "Vegetarian"],
    imageUrl: "/images/recipes/oatmeal.jpg"
  },
  {
    id: 2,
    name: "Chicken and broccoli bowl",
    description: "A simple meal packed with protein.",
    ingredients: [
      { foodId: 4, grams: 150 },
      { foodId: 3, grams: 200 }
    ],
    instructions: [
      "Cut the chicken into small pieces.",
      "Cook the chicken thoroughly in a pan.",
      "Steam the broccoli until tender.",
      "Combine the ingredients and serve."
    ],
    servings: 1,
    preparationTime: 25,
    tags: ["Lunch", "High protein"],
    imageUrl: "/images/recipes/chicken-bowl.jpg"
  },
  {
    id: 3,
    name: "Fresh fruit salad",
    description: "A refreshing combination of fresh fruits.",
    ingredients: [
      { foodId: 1, grams: 150 },
      { foodId: 2, grams: 100 },
      { foodId: 6, grams: 100 }
    ],
    instructions: [
      "Wash the apple and strawberries.",
      "Peel the banana.",
      "Cut all fruits into small pieces.",
      "Combine in a bowl and serve."
    ],
    servings: 2,
    preparationTime: 10,
    tags: ["Snack", "Vegan"],
    imageUrl: "/images/recipes/fruit-salad.jpg"
  }
]