import type { Recipe } from '../types/Recipe'

export const mockRecipes: Recipe[] = [

  // ==========================================
  // BREAKFAST
  // ==========================================

  {
    id: 1,
    name: "Banana and strawberry oatmeal",
    description:
      "Warm oatmeal topped with fresh banana and strawberries.",

    ingredients: [
      { foodId: 5, grams: 60 },
      { foodId: 2, grams: 100 },
      { foodId: 6, grams: 80 }
    ],

    instructions: [
      "Cook the oats with water until soft.",
      "Slice the banana and strawberries.",
      "Add the fruit to the oatmeal.",
      "Mix and serve."
    ],

    servings: 1,
    preparationTime: 15,
    tags: ["Breakfast", "Vegetarian", "Vegan"],
    imageUrl: "/images/recipes/oatmeal.jpg"
  },

  {
    id: 4,
    name: "Berry yogurt bowl",
    description:
      "Greek yogurt with fresh berries, chia seeds and honey.",

    ingredients: [
      { foodId: 29, grams: 200 },
      { foodId: 9, grams: 80 },
      { foodId: 6, grams: 80 },
      { foodId: 37, grams: 10 },
      { foodId: 40, grams: 15 }
    ],

    instructions: [
      "Place the yogurt in a bowl.",
      "Wash and prepare the berries.",
      "Add berries and chia seeds.",
      "Drizzle with honey and serve."
    ],

    servings: 1,
    preparationTime: 5,
    tags: ["Breakfast", "Snack", "Vegetarian"]
  },

  {
    id: 5,
    name: "Avocado toast",
    description:
      "Toasted whole wheat bread with creamy avocado and tomato.",

    ingredients: [
      { foodId: 27, grams: 80 },
      { foodId: 12, grams: 100 },
      { foodId: 14, grams: 80 },
      { foodId: 38, grams: 5 }
    ],

    instructions: [
      "Toast the bread.",
      "Mash the avocado.",
      "Spread the avocado over the toast.",
      "Top with sliced tomato and olive oil."
    ],

    servings: 1,
    preparationTime: 10,
    tags: ["Breakfast", "Snack", "Vegan"]
  },

  {
    id: 6,
    name: "Spinach omelette",
    description:
      "A warm omelette with spinach, tomato and feta cheese.",

    ingredients: [
      { foodId: 8, grams: 150 },
      { foodId: 16, grams: 50 },
      { foodId: 14, grams: 80 },
      { foodId: 30, grams: 40 },
      { foodId: 38, grams: 5 }
    ],

    instructions: [
      "Beat the eggs in a bowl.",
      "Heat olive oil in a frying pan.",
      "Add the spinach and chopped tomato.",
      "Pour in the eggs and add feta cheese.",
      "Cook until the eggs are fully set."
    ],

    servings: 1,
    preparationTime: 15,
    tags: ["Breakfast", "Lunch", "Vegetarian"]
  },

  {
    id: 7,
    name: "Peanut butter oatmeal",
    description:
      "Creamy oats with banana, milk and peanut butter.",

    ingredients: [
      { foodId: 5, grams: 60 },
      { foodId: 7, grams: 200 },
      { foodId: 2, grams: 100 },
      { foodId: 36, grams: 20 }
    ],

    instructions: [
      "Combine oats and milk in a saucepan.",
      "Cook until the oats become soft.",
      "Slice the banana.",
      "Top the oatmeal with banana and peanut butter."
    ],

    servings: 1,
    preparationTime: 10,
    tags: ["Breakfast", "Vegetarian"]
  },

  {
    id: 8,
    name: "Mango banana smoothie",
    description:
      "A creamy fruit smoothie with Greek yogurt.",

    ingredients: [
      { foodId: 11, grams: 150 },
      { foodId: 2, grams: 100 },
      { foodId: 29, grams: 150 },
      { foodId: 7, grams: 150 }
    ],

    instructions: [
      "Peel and chop the fruit.",
      "Place all ingredients in a blender.",
      "Blend until smooth.",
      "Pour into a glass and serve."
    ],

    servings: 1,
    preparationTime: 5,
    tags: ["Breakfast", "Snack", "Vegetarian"]
  },


  // ==========================================
  // LUNCH
  // ==========================================

  {
    id: 2,
    name: "Chicken and broccoli bowl",
    description:
      "A simple bowl with chicken breast and steamed broccoli.",

    ingredients: [
      { foodId: 4, grams: 150 },
      { foodId: 3, grams: 200 }
    ],

    instructions: [
      "Slice the cooked chicken breast.",
      "Steam the broccoli until tender.",
      "Reheat the chicken thoroughly.",
      "Combine the ingredients and serve."
    ],

    servings: 1,
    preparationTime: 15,
    tags: ["Lunch", "Dinner", "High protein"],
    imageUrl: "/images/recipes/chicken-bowl.jpg"
  },

  {
    id: 9,
    name: "Greek salad",
    description:
      "A Mediterranean salad with vegetables, feta and olive oil.",

    ingredients: [
      { foodId: 14, grams: 200 },
      { foodId: 15, grams: 150 },
      { foodId: 20, grams: 40 },
      { foodId: 30, grams: 80 },
      { foodId: 38, grams: 15 }
    ],

    instructions: [
      "Chop the tomato and cucumber.",
      "Thinly slice the onion.",
      "Combine the vegetables in a bowl.",
      "Add feta cheese and olive oil."
    ],

    servings: 2,
    preparationTime: 10,
    tags: ["Lunch", "Dinner", "Vegetarian", "Mediterranean"]
  },

  {
    id: 10,
    name: "Tuna avocado sandwich",
    description:
      "A whole wheat sandwich with tuna, avocado and cucumber.",

    ingredients: [
      { foodId: 27, grams: 100 },
      { foodId: 24, grams: 120 },
      { foodId: 12, grams: 70 },
      { foodId: 15, grams: 60 }
    ],

    instructions: [
      "Drain the canned tuna.",
      "Mash the avocado and mix with tuna.",
      "Slice the cucumber.",
      "Assemble the sandwich."
    ],

    servings: 1,
    preparationTime: 10,
    tags: ["Lunch", "High protein"]
  },

  {
    id: 11,
    name: "Chickpea quinoa bowl",
    description:
      "A colorful plant-based bowl with chickpeas and quinoa.",

    ingredients: [
      { foodId: 32, grams: 150 },
      { foodId: 28, grams: 150 },
      { foodId: 14, grams: 100 },
      { foodId: 15, grams: 100 },
      { foodId: 38, grams: 10 }
    ],

    instructions: [
      "Prepare the cooked quinoa and chickpeas.",
      "Chop the tomato and cucumber.",
      "Combine all ingredients in a bowl.",
      "Add olive oil and mix."
    ],

    servings: 1,
    preparationTime: 15,
    tags: ["Lunch", "Dinner", "Vegan"]
  },

  {
    id: 12,
    name: "Turkey rice bowl",
    description:
      "Turkey breast served with rice and colorful vegetables.",

    ingredients: [
      { foodId: 21, grams: 150 },
      { foodId: 25, grams: 180 },
      { foodId: 17, grams: 100 },
      { foodId: 13, grams: 80 },
      { foodId: 38, grams: 10 }
    ],

    instructions: [
      "Chop the vegetables.",
      "Cook the vegetables in olive oil.",
      "Add cooked turkey and rice.",
      "Heat thoroughly and serve."
    ],

    servings: 1,
    preparationTime: 20,
    tags: ["Lunch", "Dinner", "High protein"]
  },

  {
    id: 13,
    name: "Lentil and spinach salad",
    description:
      "A plant-based lentil salad with spinach and vegetables.",

    ingredients: [
      { foodId: 33, grams: 200 },
      { foodId: 16, grams: 60 },
      { foodId: 14, grams: 100 },
      { foodId: 13, grams: 80 },
      { foodId: 38, grams: 10 }
    ],

    instructions: [
      "Prepare the cooked lentils.",
      "Wash and chop the vegetables.",
      "Combine all ingredients.",
      "Dress with olive oil."
    ],

    servings: 1,
    preparationTime: 15,
    tags: ["Lunch", "Dinner", "Vegan"]
  },


  // ==========================================
  // DINNER
  // ==========================================

  {
    id: 14,
    name: "Salmon with potatoes and broccoli",
    description:
      "Salmon served with tender potatoes and steamed broccoli.",

    ingredients: [
      { foodId: 23, grams: 150 },
      { foodId: 18, grams: 250 },
      { foodId: 3, grams: 150 },
      { foodId: 38, grams: 10 }
    ],

    instructions: [
      "Chop and boil the potatoes until tender.",
      "Steam the broccoli.",
      "Reheat the cooked salmon thoroughly.",
      "Serve together with olive oil."
    ],

    servings: 1,
    preparationTime: 25,
    tags: ["Dinner", "High protein"]
  },

  {
    id: 15,
    name: "Chicken and spinach pasta",
    description:
      "Pasta with chicken breast, spinach and tomatoes.",

    ingredients: [
      { foodId: 26, grams: 400 },
      { foodId: 4, grams: 300 },
      { foodId: 16, grams: 100 },
      { foodId: 14, grams: 200 },
      { foodId: 38, grams: 20 }
    ],

    instructions: [
      "Prepare the cooked pasta.",
      "Chop the tomatoes and spinach.",
      "Cook the vegetables in olive oil.",
      "Add the cooked chicken and pasta.",
      "Heat thoroughly and divide into portions."
    ],

    servings: 2,
    preparationTime: 25,
    tags: ["Dinner", "Lunch", "High protein"]
  },

  {
    id: 16,
    name: "Beef and vegetable rice bowl",
    description:
      "A rice bowl with ground beef and mixed vegetables.",

    ingredients: [
      { foodId: 22, grams: 150 },
      { foodId: 25, grams: 180 },
      { foodId: 17, grams: 100 },
      { foodId: 20, grams: 50 },
      { foodId: 13, grams: 80 },
      { foodId: 38, grams: 5 }
    ],

    instructions: [
      "Chop the vegetables.",
      "Cook the vegetables in olive oil.",
      "Add the cooked ground beef.",
      "Add cooked rice and heat thoroughly.",
      "Mix and serve."
    ],

    servings: 1,
    preparationTime: 20,
    tags: ["Dinner", "High protein"]
  },

  {
    id: 17,
    name: "Tofu and vegetable bowl",
    description:
      "Pan-fried tofu with rice, broccoli and bell peppers.",

    ingredients: [
      { foodId: 34, grams: 180 },
      { foodId: 25, grams: 180 },
      { foodId: 3, grams: 120 },
      { foodId: 17, grams: 100 },
      { foodId: 38, grams: 10 }
    ],

    instructions: [
      "Cut the tofu into cubes.",
      "Heat olive oil in a frying pan.",
      "Cook the tofu until golden.",
      "Add chopped vegetables and cook until tender.",
      "Serve with cooked rice."
    ],

    servings: 1,
    preparationTime: 25,
    tags: ["Dinner", "Lunch", "Vegan"]
  },

  {
    id: 18,
    name: "Lentil and vegetable stew",
    description:
      "A warm plant-based stew with lentils and vegetables.",

    ingredients: [
      { foodId: 33, grams: 400 },
      { foodId: 18, grams: 250 },
      { foodId: 13, grams: 150 },
      { foodId: 20, grams: 80 },
      { foodId: 14, grams: 200 },
      { foodId: 38, grams: 20 }
    ],

    instructions: [
      "Chop the vegetables.",
      "Cook the onion in olive oil.",
      "Add potatoes, carrots, tomatoes and water.",
      "Simmer until the vegetables are tender.",
      "Add cooked lentils and heat thoroughly.",
      "Divide into two portions."
    ],

    servings: 2,
    preparationTime: 35,
    tags: ["Dinner", "Lunch", "Vegan"]
  },

  {
    id: 19,
    name: "Sweet potato chickpea bowl",
    description:
      "Roasted sweet potatoes with chickpeas, spinach and avocado.",

    ingredients: [
      { foodId: 19, grams: 250 },
      { foodId: 32, grams: 150 },
      { foodId: 16, grams: 60 },
      { foodId: 12, grams: 70 },
      { foodId: 38, grams: 10 }
    ],

    instructions: [
      "Chop the sweet potato into cubes.",
      "Coat with olive oil and roast until tender.",
      "Prepare the cooked chickpeas.",
      "Add spinach and sliced avocado to a bowl.",
      "Top with sweet potato and chickpeas."
    ],

    servings: 1,
    preparationTime: 35,
    tags: ["Dinner", "Lunch", "Vegan"]
  },


  // ==========================================
  // SNACKS
  // ==========================================

  {
    id: 3,
    name: "Fresh fruit salad",
    description:
      "A refreshing combination of apple, banana and strawberries.",

    ingredients: [
      { foodId: 1, grams: 150 },
      { foodId: 2, grams: 100 },
      { foodId: 6, grams: 100 }
    ],

    instructions: [
      "Wash the fruit.",
      "Peel the banana.",
      "Cut all fruit into small pieces.",
      "Combine and serve."
    ],

    servings: 2,
    preparationTime: 10,
    tags: ["Snack", "Vegan"],
    imageUrl: "/images/recipes/fruit-salad.jpg"
  },

  {
    id: 20,
    name: "Apple with peanut butter",
    description:
      "Fresh apple slices served with peanut butter.",

    ingredients: [
      { foodId: 1, grams: 180 },
      { foodId: 36, grams: 25 }
    ],

    instructions: [
      "Wash and slice the apple.",
      "Place the peanut butter in a small bowl.",
      "Serve the apple slices with peanut butter."
    ],

    servings: 1,
    preparationTime: 5,
    tags: ["Snack", "Vegan", "Quick"]
  },

  {
    id: 21,
    name: "Cottage cheese toast",
    description:
      "Whole wheat toast topped with cottage cheese and cucumber.",

    ingredients: [
      { foodId: 27, grams: 60 },
      { foodId: 31, grams: 120 },
      { foodId: 15, grams: 60 }
    ],

    instructions: [
      "Toast the bread.",
      "Spread cottage cheese over the toast.",
      "Slice the cucumber and place it on top."
    ],

    servings: 1,
    preparationTime: 5,
    tags: ["Snack", "Breakfast", "Vegetarian"]
  },

  {
    id: 22,
    name: "Yogurt with almonds and honey",
    description:
      "Greek yogurt topped with crunchy almonds and honey.",

    ingredients: [
      { foodId: 29, grams: 200 },
      { foodId: 35, grams: 25 },
      { foodId: 40, grams: 15 }
    ],

    instructions: [
      "Place yogurt in a bowl.",
      "Chop the almonds.",
      "Add almonds and drizzle with honey."
    ],

    servings: 1,
    preparationTime: 5,
    tags: ["Snack", "Breakfast", "Vegetarian"]
  },

  {
    id: 23,
    name: "Blueberry chia pudding",
    description:
      "Chilled chia pudding with milk and blueberries.",

    ingredients: [
      { foodId: 37, grams: 30 },
      { foodId: 7, grams: 200 },
      { foodId: 9, grams: 80 },
      { foodId: 40, grams: 10 }
    ],

    instructions: [
      "Combine chia seeds, milk and honey.",
      "Stir thoroughly.",
      "Refrigerate for at least four hours.",
      "Top with blueberries before serving."
    ],

    servings: 1,
    preparationTime: 10,
    tags: ["Snack", "Breakfast", "Vegetarian"]
  },


  // ==========================================
  // FLEXIBLE RECIPE - NO MEAL-TYPE TAG
  // ==========================================

  {
    id: 24,
    name: "Mediterranean quinoa salad",
    description:
      "A fresh quinoa salad with chickpeas and Mediterranean vegetables.",

    ingredients: [
      { foodId: 28, grams: 300 },
      { foodId: 32, grams: 200 },
      { foodId: 14, grams: 150 },
      { foodId: 15, grams: 150 },
      { foodId: 12, grams: 100 },
      { foodId: 38, grams: 20 }
    ],

    instructions: [
      "Prepare the cooked quinoa and chickpeas.",
      "Chop the vegetables and avocado.",
      "Combine all ingredients in a large bowl.",
      "Add olive oil and mix.",
      "Divide into two portions."
    ],

    servings: 2,
    preparationTime: 15,
    tags: ["Vegan", "Mediterranean"]
  }

]