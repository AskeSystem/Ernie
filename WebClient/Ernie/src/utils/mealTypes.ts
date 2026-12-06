export function getMealTypes(mealsPerDay: number): string[] {

  switch (mealsPerDay) {

    case 1:
      return ["Lunch"]

    case 2:
      return ["Lunch", "Dinner"]

    case 3:
      return [
        "Breakfast",
        "Lunch",
        "Dinner"
      ]

    case 4:
      return [
        "Breakfast",
        "Lunch",
        "Snack",
        "Dinner"
      ]

    case 5:
      return [
        "Breakfast",
        "Morning snack",
        "Lunch",
        "Afternoon snack",
        "Dinner"
      ]

    case 6:
      return [
        "Breakfast",
        "Morning snack",
        "Lunch",
        "Afternoon snack",
        "Dinner",
        "Evening snack"
      ]

    default:
      return []
  }
}