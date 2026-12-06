import type { Food } from '../types/Food'

export const mockFoods: Food[] = [

  // FRUIT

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
    id: 9,
    name: "Blueberries",
    category: "Fruit",
    calories: 57,
    protein: 0.7,
    carbohydrates: 14.5,
    fat: 0.3,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 10,
    name: "Orange",
    category: "Fruit",
    calories: 47,
    protein: 0.9,
    carbohydrates: 11.8,
    fat: 0.1,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 11,
    name: "Mango",
    category: "Fruit",
    calories: 60,
    protein: 0.8,
    carbohydrates: 15,
    fat: 0.4,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 12,
    name: "Avocado",
    category: "Fruit",
    calories: 160,
    protein: 2,
    carbohydrates: 8.5,
    fat: 14.7,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },


  // VEGETABLES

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
    id: 13,
    name: "Carrot",
    category: "Vegetables",
    calories: 41,
    protein: 0.9,
    carbohydrates: 9.6,
    fat: 0.2,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 14,
    name: "Tomato",
    category: "Vegetables",
    calories: 18,
    protein: 0.9,
    carbohydrates: 3.9,
    fat: 0.2,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 15,
    name: "Cucumber",
    category: "Vegetables",
    calories: 15,
    protein: 0.7,
    carbohydrates: 3.6,
    fat: 0.1,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 16,
    name: "Spinach",
    category: "Vegetables",
    calories: 23,
    protein: 2.9,
    carbohydrates: 3.6,
    fat: 0.4,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 17,
    name: "Bell pepper",
    category: "Vegetables",
    calories: 31,
    protein: 1,
    carbohydrates: 6,
    fat: 0.3,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 18,
    name: "Potato",
    category: "Vegetables",
    calories: 77,
    protein: 2,
    carbohydrates: 17.5,
    fat: 0.1,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 19,
    name: "Sweet potato",
    category: "Vegetables",
    calories: 86,
    protein: 1.6,
    carbohydrates: 20.1,
    fat: 0.1,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 20,
    name: "Onion",
    category: "Vegetables",
    calories: 40,
    protein: 1.1,
    carbohydrates: 9.3,
    fat: 0.1,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },


  // MEAT

  {
    id: 4,
    name: "Chicken breast (cooked)",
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
    id: 21,
    name: "Turkey breast (cooked)",
    category: "Meat",
    calories: 135,
    protein: 29,
    carbohydrates: 0,
    fat: 1.8,
    allergens: [],
    dietaryLabels: []
  },

  {
    id: 22,
    name: "Lean ground beef (cooked)",
    category: "Meat",
    calories: 217,
    protein: 26,
    carbohydrates: 0,
    fat: 12,
    allergens: [],
    dietaryLabels: []
  },


  // FISH

  {
    id: 23,
    name: "Salmon (cooked)",
    category: "Fish",
    calories: 206,
    protein: 22,
    carbohydrates: 0,
    fat: 12.4,
    allergens: [
      { name: "Fish", status: "contains" }
    ],
    dietaryLabels: []
  },

  {
    id: 24,
    name: "Canned tuna in water",
    category: "Fish",
    calories: 116,
    protein: 25.5,
    carbohydrates: 0,
    fat: 0.8,
    allergens: [
      { name: "Fish", status: "contains" }
    ],
    dietaryLabels: []
  },


  // GRAINS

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
      { name: "Wheat", status: "may contain" }
    ],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 25,
    name: "White rice (cooked)",
    category: "Grains",
    calories: 130,
    protein: 2.7,
    carbohydrates: 28.2,
    fat: 0.3,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 26,
    name: "Pasta (cooked)",
    category: "Grains",
    calories: 158,
    protein: 5.8,
    carbohydrates: 30.9,
    fat: 0.9,
    allergens: [
      { name: "Wheat", status: "contains" }
    ],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 27,
    name: "Whole wheat bread",
    category: "Grains",
    calories: 247,
    protein: 13,
    carbohydrates: 41,
    fat: 3.4,
    allergens: [
      { name: "Wheat", status: "contains" }
    ],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 28,
    name: "Quinoa (cooked)",
    category: "Grains",
    calories: 120,
    protein: 4.4,
    carbohydrates: 21.3,
    fat: 1.9,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },


  // DAIRY

  {
    id: 7,
    name: "Milk",
    category: "Dairy",
    calories: 61,
    protein: 3.2,
    carbohydrates: 4.8,
    fat: 3.3,
    allergens: [
      { name: "Milk", status: "contains" }
    ],
    dietaryLabels: ["Vegetarian"]
  },

  {
    id: 29,
    name: "Greek yogurt",
    category: "Dairy",
    calories: 73,
    protein: 10,
    carbohydrates: 3.9,
    fat: 2,
    allergens: [
      { name: "Milk", status: "contains" }
    ],
    dietaryLabels: ["Vegetarian"]
  },

  {
    id: 30,
    name: "Feta cheese (vegetarian)",
    category: "Dairy",
    calories: 265,
    protein: 14.2,
    carbohydrates: 3.9,
    fat: 21.5,
    allergens: [
      { name: "Milk", status: "contains" }
    ],
    dietaryLabels: ["Vegetarian"]
  },

  {
    id: 31,
    name: "Cottage cheese",
    category: "Dairy",
    calories: 98,
    protein: 11.1,
    carbohydrates: 3.4,
    fat: 4.3,
    allergens: [
      { name: "Milk", status: "contains" }
    ],
    dietaryLabels: ["Vegetarian"]
  },


  // EGGS

  {
    id: 8,
    name: "Egg",
    category: "Eggs",
    calories: 143,
    protein: 12.6,
    carbohydrates: 0.7,
    fat: 9.5,
    allergens: [
      { name: "Eggs", status: "contains" }
    ],
    dietaryLabels: ["Vegetarian"]
  },


  // LEGUMES

  {
    id: 32,
    name: "Chickpeas (cooked)",
    category: "Legumes",
    calories: 164,
    protein: 8.9,
    carbohydrates: 27.4,
    fat: 2.6,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 33,
    name: "Lentils (cooked)",
    category: "Legumes",
    calories: 116,
    protein: 9,
    carbohydrates: 20.1,
    fat: 0.4,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 34,
    name: "Tofu",
    category: "Legumes",
    calories: 144,
    protein: 17.3,
    carbohydrates: 2.8,
    fat: 8.7,
    allergens: [
      { name: "Soy", status: "contains" }
    ],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },


  // NUTS AND SEEDS

  {
    id: 35,
    name: "Almonds",
    category: "Nuts and seeds",
    calories: 579,
    protein: 21.2,
    carbohydrates: 21.6,
    fat: 49.9,
    allergens: [
      { name: "Tree nuts", status: "contains" }
    ],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 36,
    name: "Peanut butter",
    category: "Nuts and seeds",
    calories: 588,
    protein: 25,
    carbohydrates: 20,
    fat: 50,
    allergens: [
      { name: "Peanuts", status: "contains" }
    ],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 37,
    name: "Chia seeds",
    category: "Nuts and seeds",
    calories: 486,
    protein: 16.5,
    carbohydrates: 42.1,
    fat: 30.7,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },


  // FATS AND OILS

  {
    id: 38,
    name: "Olive oil",
    category: "Fats and oils",
    calories: 884,
    protein: 0,
    carbohydrates: 0,
    fat: 100,
    allergens: [],
    dietaryLabels: ["Vegetarian", "Vegan"]
  },

  {
    id: 39,
    name: "Butter",
    category: "Fats and oils",
    calories: 717,
    protein: 0.9,
    carbohydrates: 0.1,
    fat: 81.1,
    allergens: [
      { name: "Milk", status: "contains" }
    ],
    dietaryLabels: ["Vegetarian"]
  },


  // OTHER

  {
    id: 40,
    name: "Honey",
    category: "Other",
    calories: 304,
    protein: 0.3,
    carbohydrates: 82.4,
    fat: 0,
    allergens: [],
    dietaryLabels: ["Vegetarian"]
  }

]