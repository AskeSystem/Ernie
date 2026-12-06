import { useState } from 'react'

import type { SavedMealPlan } from '../types/MealPlan'

import DailyNutritionSummary from './DailyNutritionSummary'


interface SavedMealPlansProps {

  savedPlans: SavedMealPlan[]

  onEdit: (plan: SavedMealPlan) => void

  onDelete: (date: string) => void

}


// FORMAT DATE FOR DISPLAY

function formatDate(date: string): string {

  return new Date(
    `${date}T00:00:00`
  ).toLocaleDateString("en-GB", {

    day: "numeric",
    month: "long",
    year: "numeric"

  })

}


function SavedMealPlans({
  savedPlans,
  onEdit,
  onDelete
}: SavedMealPlansProps) {

  const [selectedDate, setSelectedDate] =
    useState<string | null>(null)


  // DISPLAY MOST RECENT PLAN DATES FIRST

  const sortedPlans = [...savedPlans].sort(
    (a, b) => b.date.localeCompare(a.date)
  )


  const selectedPlan = savedPlans.find(
    plan => plan.date === selectedDate
  )

  // HANDLE SAVED PLAN DELETION

function handleDelete(date: string) {

  const confirmed = window.confirm(
    `Are you sure you want to delete the meal plan for ${date}? This action cannot be undone.`
  )

  if (!confirmed) {

    return

  }

  onDelete(date)

  setSelectedDate(null)

}


  return (

    <section className="saved-plans-section">

      <h2>Saved meal plans</h2>

      <p className="saved-plans-description">

        Return to your previously saved plans
        and review your meals.

      </p>


      {/* EMPTY STATE */}

      {savedPlans.length === 0 && (

        <div className="empty-state">

          <h3>No saved plans yet</h3>

          <p>
            Generate and save a meal plan
            to see it here.
          </p>

        </div>

      )}


      {/* SAVED PLAN LIST */}

      <div className="saved-plans-grid">

        {sortedPlans.map(plan => (

          <article
            className="saved-plan-card"
            key={plan.date}
          >

            <span className="saved-plan-label">
              SAVED PLAN
            </span>

            <h3>{formatDate(plan.date)}</h3>

            <p>
              {plan.meals.length} meals
            </p>

            <strong className="saved-plan-calories">

              {Math.round(
                plan.totalNutrition.calories
              )} kcal

            </strong>

            <button
              type="button"
              className="secondary-button"
              onClick={() =>
                setSelectedDate(plan.date)
              }
            >
              View plan
            </button>

          </article>

        ))}

      </div>


      {/* SELECTED SAVED PLAN */}

      {selectedPlan && (

        <section className="saved-plan-details">

          <div className="saved-plan-header">

            <div>

              <span className="saved-plan-label">
                SAVED MEAL PLAN
              </span>

              <h2>
                {formatDate(selectedPlan.date)}
              </h2>

            </div>

            <div className="saved-plan-actions">

              <button
                type="button"
                className="primary-button"
                onClick={() => onEdit(selectedPlan)}
              >
                Edit plan
              </button>

              <button
                type="button"
                className="delete-plan-button"
                onClick={() =>
                    handleDelete(selectedPlan.date)
                }
                >
                Delete plan
                </button>

              <button
                type="button"
                className="secondary-button"
                onClick={() =>
                  setSelectedDate(null)
                }
              >
                Close
              </button>

            </div>

          </div>


          <p className="saved-plans-description">

            These values reflect the meals and
            nutritional targets at the time
            this plan was saved.

          </p>


          {/* HISTORICAL DAILY NUTRITION */}

          <DailyNutritionSummary
            total={selectedPlan.totalNutrition}
            targets={selectedPlan.targets}
            incomplete={false}
          />


          {/* HISTORICAL MEALS */}

          <div className="saved-meals-list">

            {selectedPlan.meals.map(meal => (

              <article
                className="saved-meal-row"
                key={meal.id}
              >

                <div>

                  <span className="saved-meal-type">
                    {meal.mealType}
                  </span>

                  <h3>{meal.recipeName}</h3>

                  <p>
                    {meal.portions} portion(s)
                  </p>

                </div>


                <div className="saved-meal-nutrition">

                  <div>

                    <span>Calories</span>

                    <strong>
                      {meal.nutrition.calories.toFixed(1)} kcal
                    </strong>

                  </div>

                  <div>

                    <span>Protein</span>

                    <strong>
                      {meal.nutrition.protein.toFixed(1)} g
                    </strong>

                  </div>

                  <div>

                    <span>Carbs</span>

                    <strong>
                      {meal.nutrition.carbohydrates.toFixed(1)} g
                    </strong>

                  </div>

                  <div>

                    <span>Fat</span>

                    <strong>
                      {meal.nutrition.fat.toFixed(1)} g
                    </strong>

                  </div>

                </div>

              </article>

            ))}

          </div>

        </section>

      )}

    </section>

  )

}

export default SavedMealPlans