import type { PlannedMeal } from '../types/MealPlan'
import type { Recipe } from '../types/Recipe'
import type { Food } from '../types/Food'
import type { NutritionProfile } from '../types/NutritionProfile'

import {
  calculateMealNutrition,
  getSuitableRecipes,
  hasValidRecipeNutrition
} from '../utils/mealPlanner'

import {
  getCompatibilityIssues,
  matchesMealType
} from '../utils/recipeCompatibility'


interface MealCardProps {
  meal: PlannedMeal
  recipes: Recipe[]
  foods: Food[]
  profile: NutritionProfile

  onRecipeChange: (
    mealId: number,
    recipeId: number | null
  ) => void

  onPortionChange: (
    mealId: number,
    portions: number
  ) => void
}


function MealCard({
  meal,
  recipes,
  foods,
  profile,
  onRecipeChange,
  onPortionChange
}: MealCardProps) {


  // SELECTED RECIPE

  const recipe = recipes.find(
    item => item.id === meal.recipeId
  )


  // COMPATIBLE ALTERNATIVES

  const suitableRecipes = getSuitableRecipes(
    meal.mealType,
    recipes,
    foods,
    profile
  )

  const suitableIds = new Set(
    suitableRecipes.map(item => item.id)
  )


  // OTHER MANUALLY SELECTABLE RECIPES

  const otherRecipes = recipes.filter(
    item => !suitableIds.has(item.id)
  )


  // COMPATIBILITY WARNINGS

  const issues = recipe

    ? getCompatibilityIssues(
        recipe,
        foods,
        profile
      )

    : []


  if (
    recipe &&
    !matchesMealType(recipe, meal.mealType)
  ) {

    issues.push(
      "This recipe has a different meal-type tag."
    )

  }


  if (
    recipe &&
    !hasValidRecipeNutrition(recipe, foods)
  ) {

    issues.push(
      "Nutrition cannot be calculated for this recipe."
    )

  }


  // CALCULATE MEAL NUTRITION

  const nutrition = calculateMealNutrition(
    meal,
    recipes,
    foods
  )


  return (

    <article className="meal-card">


      {/* MEAL TYPE */}

      <header className="meal-card-header">

        <h2>{meal.mealType}</h2>

      </header>


      <div className="meal-card-content">


        {/* RECIPE IMAGE AND NAME */}

        {recipe ? (

          <>

            {recipe.imageUrl && (

              <img
                className="meal-recipe-image"
                src={recipe.imageUrl}
                alt={recipe.name}
              />

            )}

            <h3>{recipe.name}</h3>

          </>

        ) : (

          <div className="meal-empty">

            <h3>No recipe selected</h3>

            <p>
              {suitableRecipes.length === 0

                ? "No compatible recipes are available for this meal."

                : "Select a recipe below."

              }
            </p>

          </div>

        )}


        {/* RECIPE SELECTION */}

        <div className="form-field">

          <label htmlFor={`meal-recipe-${meal.id}`}>
            Recipe
          </label>

          <select
            id={`meal-recipe-${meal.id}`}
            value={recipe?.id ?? ""}
            onChange={event =>

              onRecipeChange(

                meal.id,

                event.target.value === ""
                  ? null
                  : Number(event.target.value)

              )

            }
          >

            <option value="">
              No recipe selected
            </option>

            {suitableRecipes.length > 0 && (

              <optgroup label="Compatible recipes">

                {suitableRecipes.map(item => (

                  <option
                    key={item.id}
                    value={item.id}
                  >
                    {item.name}
                  </option>

                ))}

              </optgroup>

            )}


            {otherRecipes.length > 0 && (

              <optgroup label="Other recipes — check warnings">

                {otherRecipes.map(item => (

                  <option
                    key={item.id}
                    value={item.id}
                    disabled={
                      !hasValidRecipeNutrition(
                        item,
                        foods
                      )
                    }
                  >
                    {item.name}
                  </option>

                ))}

              </optgroup>

            )}

          </select>

        </div>


        {/* COMPATIBILITY WARNING */}

        {issues.length > 0 && (

          <div
            className="meal-warning"
            role="alert"
          >

            <strong>
              Compatibility warning
            </strong>

            <ul>

              {issues.map(issue => (

                <li key={issue}>
                  {issue}
                </li>

              ))}

            </ul>

          </div>

        )}


        {/* PORTION CONTROLS */}

        {recipe && (

          <>

            <div className="form-field">

              <label>
                Number of portions
              </label>

              <div className="portion-control">

                <button
                  type="button"
                  aria-label="Decrease portions"
                  disabled={meal.portions <= 0.25}
                  onClick={() =>

                    onPortionChange(
                      meal.id,
                      Math.max(
                        0.25,
                        meal.portions - 0.25
                      )
                    )

                  }
                >
                  −
                </button>

                <input
                  type="number"
                  aria-label={`Portions for ${meal.mealType}`}
                  min="0.01"
                  step="any"
                  value={meal.portions}
                  onChange={event => {

                    const value =
                      Number(event.target.value)

                    if (
                      Number.isFinite(value) &&
                      value > 0
                    ) {

                      onPortionChange(
                        meal.id,
                        value
                      )

                    }

                  }}
                />

                <button
                  type="button"
                  aria-label="Increase portions"
                  onClick={() =>

                    onPortionChange(
                      meal.id,
                      meal.portions + 0.25
                    )

                  }
                >
                  +
                </button>

              </div>

            </div>


            {/* MEAL NUTRITION */}

            <div className="meal-nutrition">

              <div>
                <span>Calories</span>
                <strong>
                  {nutrition.calories.toFixed(1)} kcal
                </strong>
              </div>

              <div>
                <span>Protein</span>
                <strong>
                  {nutrition.protein.toFixed(1)} g
                </strong>
              </div>

              <div>
                <span>Carbs</span>
                <strong>
                  {nutrition.carbohydrates.toFixed(1)} g
                </strong>
              </div>

              <div>
                <span>Fat</span>
                <strong>
                  {nutrition.fat.toFixed(1)} g
                </strong>
              </div>

            </div>

          </>

        )}

      </div>

    </article>

  )
}

export default MealCard