import { Link } from 'react-router-dom'

import type { Food } from '../types/Food'
import type { Recipe } from '../types/Recipe'
import type { NutritionProfile } from '../types/NutritionProfile'
import type { MealPlan } from '../types/MealPlan'

import MealCard from '../components/MealCard'
import DailyNutritionSummary from '../components/DailyNutritionSummary'

import {
  generateMealPlan,
  calculateDailyNutrition,
  hasValidRecipeNutrition
} from '../utils/mealPlanner'

import {
  getCompatibilityIssues
} from '../utils/recipeCompatibility'

import './MealPlannerPage.css'


interface MealPlannerPageProps {
  foods: Food[]
  recipes: Recipe[]
  profile: NutritionProfile | null
  plan: MealPlan | null
  onPlanChange: (plan: MealPlan) => void
}


// GET TODAY'S LOCAL DATE

function getTodayDate(): string {

  const today = new Date()

  const year = today.getFullYear()

  const month = String(
    today.getMonth() + 1
  ).padStart(2, "0")

  const day = String(
    today.getDate()
  ).padStart(2, "0")

  return `${year}-${month}-${day}`

}


function MealPlannerPage({
  foods,
  recipes,
  profile,
  plan,
  onPlanChange
}: MealPlannerPageProps) {


  // 1. REQUIRE A NUTRITION PROFILE

  if (!profile) {

    return (

      <main className="page-container">

        <header className="page-header">

          <span className="page-label">
            DAILY MEAL PLANNER
          </span>

          <h1>Plan your meals</h1>

          <p>
            Create a personalized daily meal plan.
          </p>

        </header>

        <div className="empty-state">

          <h2>Create your nutrition profile first</h2>

          <p>
            Set your nutritional targets and
            preferences before generating a plan.
          </p>

          <Link
            to="/profile"
            className="primary-button"
          >
            Create nutrition profile
          </Link>

        </div>

      </main>

    )

  }


  // 2. GENERATE PLAN

  function handleGenerate() {

    if (!profile) return

    if (
      plan &&
      !window.confirm(
        "Generate a new plan? Your current draft will be replaced."
      )
    ) {

      return

    }

    const newPlan = generateMealPlan(
      plan?.date ?? getTodayDate(),
      profile,
      recipes,
      foods
    )

    onPlanChange(newPlan)

  }


  // 3. CHANGE PLAN DATE

  function changeDate(date: string) {

    if (!date || !plan) return

    onPlanChange({
      ...plan,
      date
    })

  }


  // 4. REPLACE A RECIPE

  function changeRecipe(
    mealId: number,
    recipeId: number | null
  ) {

    if (!plan) return

    if (recipeId !== null) {

      const recipe = recipes.find(
        item => item.id === recipeId
      )

      if (
        !recipe ||
        !hasValidRecipeNutrition(recipe, foods)
      ) {

        return

      }

    }

    const updatedMeals = plan.meals.map(meal =>

      meal.id === mealId

        ? {
            ...meal,
            recipeId,
            portions: 1
          }

        : meal

    )

    onPlanChange({
      ...plan,
      meals: updatedMeals
    })

  }


  // 5. CHANGE PORTION SIZE

  function changePortions(
    mealId: number,
    portions: number
  ) {

    if (
      !plan ||
      !Number.isFinite(portions) ||
      portions <= 0
    ) {

      return

    }

    const updatedMeals = plan.meals.map(meal =>

      meal.id === mealId

        ? {
            ...meal,
            portions
          }

        : meal

    )

    onPlanChange({
      ...plan,
      meals: updatedMeals
    })

  }


  // 6. CALCULATE DAILY NUTRITION

  const dailyTotal = plan

    ? calculateDailyNutrition(
        plan.meals,
        recipes,
        foods
      )

    : null


  // 7. CHECK INCOMPLETE MEALS

  const incomplete = plan?.meals.some(meal => {

    const recipe = recipes.find(
      item => item.id === meal.recipeId
    )

    return (
      !recipe ||
      !hasValidRecipeNutrition(recipe, foods)
    )

  }) ?? false


  // 8. CHECK CURRENT PROFILE COMPATIBILITY

  const hasConflicts = plan?.meals.some(meal => {

    const recipe = recipes.find(
      item => item.id === meal.recipeId
    )

    return recipe

      ? getCompatibilityIssues(
          recipe,
          foods,
          profile
        ).length > 0

      : false

  }) ?? false


  // 9. DISPLAY PAGE

  return (

    <main className="page-container">


      {/* PAGE HEADER */}

      <header className="page-header">

        <span className="page-label">
          DAILY MEAL PLANNER
        </span>

        <h1>Plan your meals</h1>

        <p>
          Generate and customize meals based on
          your nutrition profile.
        </p>

      </header>


      {/* PLANNER SETTINGS */}

      <section className="planner-settings">

        <div>

          <h2>Your meal plan</h2>

          <p>
            {profile.mealsPerDay} meals per day
          </p>

        </div>

        <div className="planner-settings-actions">

          {plan && (

            <div className="form-field">

              <label htmlFor="plan-date">
                Plan date
              </label>

              <input
                id="plan-date"
                type="date"
                value={plan.date}
                onChange={event =>
                  changeDate(event.target.value)
                }
              />

            </div>

          )}

          <Link
            to="/profile"
            className="secondary-button"
          >
            Edit profile
          </Link>

          <button
            type="button"
            className="primary-button"
            onClick={handleGenerate}
            disabled={recipes.length === 0}
          >

            {plan

              ? "Regenerate plan"

              : "Generate meal plan"

            }

          </button>

        </div>

      </section>


      {/* EMPTY RECIPE COLLECTION */}

      {recipes.length === 0 && (

        <div className="empty-state">

          <h2>No recipes available</h2>

          <p>
            Create recipes before generating
            your daily meal plan.
          </p>

          <Link
            to="/recipes"
            className="primary-button"
          >
            Create recipes
          </Link>

        </div>

      )}


      {/* INITIAL EMPTY STATE */}

      {!plan && recipes.length > 0 && (

        <div className="empty-state">

          <h2>Ready to plan your day?</h2>

          <p>
            Select Generate meal plan to receive
            recipe and portion suggestions.
          </p>

        </div>

      )}


      {/* GENERATED PLAN */}

      {plan && dailyTotal && (

        <>


          {/* WARN IF PROFILE HAS CHANGED */}

          {plan.meals.length !== profile.mealsPerDay && (

            <p className="meal-warning" role="alert">

              Your meal count has changed.
              Regenerate the plan to use the
              updated number of meals.

            </p>

          )}


          {hasConflicts && (

            <p className="meal-warning" role="alert">

              Some selected recipes conflict with
              your current nutrition profile.
              Review the warnings below before
              using this plan.

            </p>

          )}


          {/* DAILY NUTRITION SUMMARY */}

          <DailyNutritionSummary
            total={dailyTotal}
            targets={profile.targets}
            incomplete={incomplete}
          />


          {/* INDIVIDUAL MEALS */}

          <h2 className="planner-section-title">
            Your meals
          </h2>

          <div className="meal-grid">

            {plan.meals.map(meal => (

              <MealCard
                key={meal.id}
                meal={meal}
                recipes={recipes}
                foods={foods}
                profile={profile}
                onRecipeChange={changeRecipe}
                onPortionChange={changePortions}
              />

            ))}

          </div>

        </>

      )}


      {/* DISCLAIMER */}

      <p className="planner-disclaimer">

        Meal suggestions are informational and
        depend on the accuracy of the food database.
        Always verify allergen information.
        Ernie does not provide medical advice.

      </p>

    </main>

  )
}

export default MealPlannerPage