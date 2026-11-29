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
        imageUrl: "/images/foods/apple.jpg"
    },
    {
        id: 2,
        name: "Banana",
        category: "Fruit",
        calories: 89,
        protein: 1.1,
        carbohydrates: 22.8,
        fat: 0.3,
        imageUrl: "/images/foods/banana.jpg"
    },
    {
        id: 3,
        name: "Broccoli",
        category: "Vegetables",
        calories: 34,
        protein: 2.8,
        carbohydrates: 6.6,
        fat: 0.4,
        imageUrl: "/images/foods/broccoli.jpg"
    },
    {
        id: 4,
        name: "Chicken breast",
        category: "Meat",
        calories: 165,
        protein: 31,
        carbohydrates: 0,
        fat: 3.6,
        imageUrl: "/images/foods/chicken.jpg"
    },
    {
        id: 5,
        name: "Oats",
        category: "Grains",
        calories: 389,
        protein: 16.9,
        carbohydrates: 66.3,
        fat: 6.9,
        imageUrl: "/images/foods/oats.jpg"
    },
    {
        id: 6,
        name: "Strawberry",
        category: "Berry",
        calories: 32,
        protein: 0.7,
        carbohydrates: 7.7,
        fat: 0.3,
        imageUrl: "/images/foods/strawberries.jpg"
    }
]