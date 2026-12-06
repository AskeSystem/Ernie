import type { Nutrition } from '../types/Nutrition'

import { getGoalStatus } from '../utils/mealPlanner'


interface DailyNutritionSummaryProps {
  total: Nutrition
  targets: Nutrition
  incomplete: boolean
}


function DailyNutritionSummary({
  total,
  targets,
  incomplete
}: DailyNutritionSummaryProps) {

  const nutrients = [

    {
      key: "calories",
      name: "Calories",
      unit: "kcal"
    },

    {
      key: "protein",
      name: "Protein",
      unit: "g"
    },

    {
      key: "carbohydrates",
      name: "Carbohydrates",
      unit: "g"
    },

    {
      key: "fat",
      name: "Fat",
      unit: "g"
    }

  ] as const


  return (

    <section className="daily-summary">

      <h2>Daily nutritional overview</h2>

      <p className="summary-description">

        Compare your planned meals with
        your daily nutritional targets.

      </p>


      {incomplete && (

        <p className="meal-warning" role="status">

          This plan is incomplete. Some meals have
          no valid recipe, so the totals are partial.

        </p>

      )}


      <div className="daily-summary-grid">

        {nutrients.map(nutrient => {

          const actual = total[nutrient.key]

          const target = targets[nutrient.key]

          const status = getGoalStatus(
            actual,
            target
          )

          const percentage = target > 0

            ? actual / target * 100

            : null


          const progressWidth =
            percentage === null

              ? actual === 0 ? 100 : 0

              : Math.min(
                  100,
                  Math.max(0, percentage)
                )


          return (

            <div
              className="daily-nutrient"
              key={nutrient.key}
            >

              <span className="daily-nutrient-name">
                {nutrient.name}
              </span>


              <div className="daily-nutrient-values">

                <strong>
                  {actual.toFixed(1)}
                </strong>

                <span>
                  / {target.toFixed(1)} {nutrient.unit}
                </span>

              </div>


              <div className="goal-progress">

                <div
                  className={`goal-progress-fill goal-${status}`}
                  style={{
                    width: `${progressWidth}%`
                  }}
                />

              </div>


              <div className="goal-information">

                <span>

                  {percentage === null

                    ? "Zero target"

                    : `${percentage.toFixed(1)}% of target`

                  }

                </span>

                <span
                  className={`goal-status status-${status}`}
                >

                  {status === "met"

                    ? "Met"

                    : status === "under"

                      ? "Under"

                      : "Over"

                  }

                </span>

              </div>

            </div>

          )

        })}

      </div>

      <p className="summary-note">

        A goal is considered met when its value
        is within 5% of the target.

      </p>

    </section>

  )
}

export default DailyNutritionSummary