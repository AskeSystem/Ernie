import type { Nutrition } from '../types/Nutrition'

interface NutritionSummaryProps {
  total: Nutrition
  perServing: Nutrition
  servings: number
  title?: string
}

function NutritionSummary({
  total,
  perServing,
  servings,
  title = "Nutritional information"
}: NutritionSummaryProps) {

  const nutrients = [
    {
      name: "Calories",
      key: "calories",
      unit: "kcal"
    },
    {
      name: "Protein",
      key: "protein",
      unit: "g"
    },
    {
      name: "Carbohydrates",
      key: "carbohydrates",
      unit: "g"
    },
    {
      name: "Fat",
      key: "fat",
      unit: "g"
    }
  ] as const

  return (
    <section className="recipe-nutrition">

      <h3>{title}</h3>

      <p>Number of portions: {servings}</p>

      <table className="nutrition-table">

        <thead>
          <tr>
            <th>Nutrient</th>
            <th>Total recipe</th>
            <th>Per portion</th>
          </tr>
        </thead>

        <tbody>

          {nutrients.map(nutrient => (

            <tr key={nutrient.key}>

              <th scope="row">{nutrient.name}</th>

              <td>
                {total[nutrient.key].toFixed(1)}
                {" "}{nutrient.unit}
              </td>

              <td>
                {perServing[nutrient.key].toFixed(1)}
                {" "}{nutrient.unit}
              </td>

            </tr>

          ))}

        </tbody>

      </table>

    </section>
  )
}

export default NutritionSummary