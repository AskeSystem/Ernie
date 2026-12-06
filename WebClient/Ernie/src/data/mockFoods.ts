import type { Food } from '../types/Food'

export const mockFoods: Food[] = [

  {
    id: 1,
    name: "Apple",
    category: "Fruit",
    calories: 52,
    protein: 0.3,
    carbohydrates: 13.8,
    fat: 0.2,
    imageUrl: "/images/foods/apple.jpg",
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 2,
    name: "Banana",
    category: "Fruit",
    calories: 89,
    protein: 1.1,
    carbohydrates: 22.8,
    fat: 0.3,
    imageUrl: "/images/foods/banana.jpg",
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 3,
    name: "Broccoli",
    category: "Vegetables",
    calories: 34,
    protein: 2.8,
    carbohydrates: 6.6,
    fat: 0.4,
    imageUrl: "/images/foods/broccoli.jpg",
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 4,
    name: "Chicken breast",
    category: "Meat",
    calories: 165,
    protein: 31,
    carbohydrates: 0,
    fat: 3.6,
    imageUrl: "/images/foods/chicken.jpg",
    allergens: [],
    dietaryLabels: []
  },

  {
    id: 5,
    name: "Oats",
    category: "Grains",
    calories: 389,
    protein: 16.9,
    carbohydrates: 66.3,
    fat: 6.9,
    imageUrl: "/images/foods/oats.jpg",
    allergens: [
      {
        name: "Wheat",
        status: "may contain"
      }
    ],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 6,
    name: "Strawberries",
    category: "Fruit",
    calories: 32,
    protein: 0.7,
    carbohydrates: 7.7,
    fat: 0.3,
    imageUrl: "/images/foods/strawberries.jpg",
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 7,
    name: "Milk",
    category: "Dairy",
    calories: 61,
    protein: 3.2,
    carbohydrates: 4.8,
    fat: 3.3,
    allergens: [
      {
        name: "Milk",
        status: "contains"
      }
    ],
    dietaryLabels: ["Vegetarian"]
  },

  {
    id: 8,
    name: "Egg",
    category: "Eggs",
    calories: 143,
    protein: 12.6,
    carbohydrates: 0.7,
    fat: 9.5,
    allergens: [
      {
        name: "Eggs",
        status: "contains"
      }
    ],
    dietaryLabels: ["Vegetarian"]
  }

]