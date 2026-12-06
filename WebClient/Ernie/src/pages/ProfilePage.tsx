import { useState } from 'react'
import type { FormEvent } from 'react'

import type { Food } from '../types/Food'
import type { Nutrition } from '../types/Nutrition'
import type { NutritionProfile } from '../types/NutritionProfile'

import { getMealTypes } from '../utils/mealTypes'

import './ProfilePage.css'

interface ProfilePageProps {
  profile: NutritionProfile | null
  foods: Food[]
  onSave: (profile: NutritionProfile) => void
}

function ProfilePage({
  profile,
  foods,
  onSave
}: ProfilePageProps) {

  // 1. NUTRITIONAL TARGETS

  const [targets, setTargets] = useState<Nutrition>(
    profile?.targets ?? {
      calories: 0,
      protein: 0,
      carbohydrates: 0,
      fat: 0
    }
  )


  // 2. PREFERENCES AND RESTRICTIONS

  const [dietaryPreferences, setDietaryPreferences] =
    useState<string[]>(
      profile?.dietaryPreferences ?? []
    )

  const [allergies, setAllergies] =
    useState<string[]>(
      profile?.allergies ?? []
    )

  const [avoidedFoodIds, setAvoidedFoodIds] =
    useState<number[]>(
      profile?.avoidedFoodIds ?? []
    )


  // 3. MEAL PREFERENCES

  const [mealsPerDay, setMealsPerDay] =
    useState(profile?.mealsPerDay ?? 3)

  const [selectedFoodId, setSelectedFoodId] =
    useState("")


  // 4. FORM MESSAGES

  const [error, setError] = useState("")

  const [success, setSuccess] = useState("")


  // 5. AVAILABLE DIETARY LABELS

  const availableLabels = [

    ...new Set(
      foods.flatMap(food => food.dietaryLabels)
    )

  ].sort((a, b) => a.localeCompare(b))


  // 6. AVAILABLE ALLERGENS

  const availableAllergens = [

    ...new Set(
      foods.flatMap(food =>
        food.allergens.map(allergen => allergen.name)
      )
    )

  ].sort((a, b) => a.localeCompare(b))


  // 7. UPDATE A NUTRITIONAL TARGET

  function updateTarget(
    nutrient: keyof Nutrition,
    value: number
  ) {

    setTargets(previous => ({

      ...previous,

      [nutrient]: value

    }))

    setSuccess("")
  }


  // 8. TOGGLE DIETARY PREFERENCE

  function togglePreference(label: string) {

    setDietaryPreferences(previous =>

      previous.includes(label)

        ? previous.filter(item => item !== label)

        : [...previous, label]

    )

    setSuccess("")
  }


  // 9. TOGGLE ALLERGY

  function toggleAllergy(allergen: string) {

    setAllergies(previous =>

      previous.includes(allergen)

        ? previous.filter(item => item !== allergen)

        : [...previous, allergen]

    )

    setSuccess("")
  }


  // 10. ADD FOOD TO AVOID LIST

  function addAvoidedFood() {

    const foodId = Number(selectedFoodId)

    if (
      selectedFoodId === "" ||
      !foods.some(food => food.id === foodId)
    ) {
      setError("Please select a food.")
      return
    }

    if (avoidedFoodIds.includes(foodId)) {
      setError("This food is already in your avoid list.")
      return
    }

    setAvoidedFoodIds(previous => [
      ...previous,
      foodId
    ])

    setSelectedFoodId("")
    setError("")
    setSuccess("")
  }


  // 11. REMOVE AVOIDED FOOD

  function removeAvoidedFood(foodId: number) {

    setAvoidedFoodIds(previous =>
      previous.filter(id => id !== foodId)
    )

    setSuccess("")
  }


  // 12. SAVE PROFILE

  function handleSubmit(
    event: FormEvent<HTMLFormElement>
  ) {

    event.preventDefault()

    const targetValues = Object.values(targets)

    const invalidTarget = targetValues.some(
      value => !Number.isFinite(value) || value < 0
    )

    if (invalidTarget) {

      setError(
        "Nutritional targets must be zero or greater."
      )

      return
    }

    if (
      !Number.isInteger(mealsPerDay) ||
      mealsPerDay < 1 ||
      mealsPerDay > 6
    ) {

      setError("Select a valid number of meals.")

      return
    }

    const updatedProfile: NutritionProfile = {

      targets: { ...targets },

      dietaryPreferences: [...dietaryPreferences],

      allergies: [...allergies],

      avoidedFoodIds: [...avoidedFoodIds],

      mealsPerDay

    }

    onSave(updatedProfile)

    setError("")
    setSuccess("Your nutrition profile has been saved for this session.")
  }


  // 13. DISPLAY PAGE

  return (

    <main className="page-container">

      <header className="page-header">

        <span className="page-label">
          YOUR PREFERENCES
        </span>

        <h1>Nutrition profile</h1>

        <p>
          Personalize your nutritional targets,
          dietary preferences and daily meal plan.
        </p>

      </header>


      <form
        className="profile-form"
        onSubmit={handleSubmit}
      >


        {/* DAILY NUTRITIONAL TARGETS */}

        <section className="profile-section">

          <h2>Daily nutritional targets</h2>

          <p className="profile-description">
            Enter your daily targets manually.
          </p>

          <div className="profile-target-grid">

            <div className="form-field">

              <label htmlFor="target-calories">
                Calories (kcal)
              </label>

              <input
                id="target-calories"
                type="number"
                min="0"
                step="any"
                value={targets.calories}
                onChange={event =>
                  updateTarget(
                    "calories",
                    Number(event.target.value)
                  )
                }
                required
              />

            </div>

            <div className="form-field">

              <label htmlFor="target-protein">
                Protein (g)
              </label>

              <input
                id="target-protein"
                type="number"
                min="0"
                step="any"
                value={targets.protein}
                onChange={event =>
                  updateTarget(
                    "protein",
                    Number(event.target.value)
                  )
                }
                required
              />

            </div>

            <div className="form-field">

              <label htmlFor="target-carbs">
                Carbohydrates (g)
              </label>

              <input
                id="target-carbs"
                type="number"
                min="0"
                step="any"
                value={targets.carbohydrates}
                onChange={event =>
                  updateTarget(
                    "carbohydrates",
                    Number(event.target.value)
                  )
                }
                required
              />

            </div>

            <div className="form-field">

              <label htmlFor="target-fat">
                Fat (g)
              </label>

              <input
                id="target-fat"
                type="number"
                min="0"
                step="any"
                value={targets.fat}
                onChange={event =>
                  updateTarget(
                    "fat",
                    Number(event.target.value)
                  )
                }
                required
              />

            </div>

          </div>

        </section>


        {/* DIETARY PREFERENCES */}

        <section className="profile-section">

          <h2>Dietary preferences</h2>

          <p className="profile-description">
            Select the dietary labels that apply to you.
          </p>

          <div className="profile-options">

            {availableLabels.map(label => (

              <label
                className="profile-option"
                key={label}
              >

                <input
                  type="checkbox"
                  checked={dietaryPreferences.includes(label)}
                  onChange={() => togglePreference(label)}
                />

                <span>{label}</span>

              </label>

            ))}

          </div>

          {availableLabels.length === 0 && (

            <p className="profile-description">
              No dietary labels available.
            </p>

          )}

        </section>


        {/* ALLERGIES */}

        <section className="profile-section">

          <h2>Allergies</h2>

          <p className="profile-description">
            Select allergens that should be excluded
            from your suggested meals.
          </p>

          <div className="profile-options">

            {availableAllergens.map(allergen => (

              <label
                className="profile-option allergy-option"
                key={allergen}
              >

                <input
                  type="checkbox"
                  checked={allergies.includes(allergen)}
                  onChange={() => toggleAllergy(allergen)}
                />

                <span>{allergen}</span>

              </label>

            ))}

          </div>

          {availableAllergens.length === 0 && (

            <p className="profile-description">
              No allergens available.
            </p>

          )}

          <p className="profile-note">

            Meal suggestions will exclude recorded
            allergens marked as either "contains"
            or "may contain".

          </p>

        </section>


        {/* INGREDIENTS TO AVOID */}

        <section className="profile-section">

          <h2>Ingredients to avoid</h2>

          <p className="profile-description">
            Add foods you do not want included
            in your suggested meals.
          </p>

          <div className="avoid-food-selector">

            <div className="form-field">

              <label htmlFor="avoid-food">
                Select a food
              </label>

              <select
                id="avoid-food"
                value={selectedFoodId}
                onChange={event =>
                  setSelectedFoodId(event.target.value)
                }
              >

                <option value="">
                  Choose a food...
                </option>

                {foods
                  .filter(food =>
                    !avoidedFoodIds.includes(food.id)
                  )
                  .map(food => (

                    <option
                      key={food.id}
                      value={food.id}
                    >
                      {food.name}
                    </option>

                  ))}

              </select>

            </div>

            <button
              type="button"
              className="secondary-button"
              onClick={addAvoidedFood}
              disabled={selectedFoodId === ""}
            >
              + Add food
            </button>

          </div>


          {/* AVOIDED FOOD LIST */}

          {avoidedFoodIds.length === 0 ? (

            <p className="profile-description">
              No foods added to your avoid list.
            </p>

          ) : (

            <div className="selected-tags">

              {avoidedFoodIds.map(foodId => {

                const food = foods.find(
                  food => food.id === foodId
                )

                return (

                  <span
                    className="selected-tag"
                    key={foodId}
                  >

                    {food?.name ?? `Food ${foodId}`}

                    <button
                      type="button"
                      aria-label={`Remove ${food?.name ?? foodId}`}
                      onClick={() =>
                        removeAvoidedFood(foodId)
                      }
                    >
                      ×
                    </button>

                  </span>

                )
              })}

            </div>

          )}

        </section>


        {/* NUMBER OF MEALS */}

        <section className="profile-section">

          <h2>Meal preferences</h2>

          <p className="profile-description">
            Choose how many meals you want
            in your daily plan.
          </p>

          <div className="form-field">

            <label htmlFor="meals-per-day">
              Meals per day
            </label>

            <select
              id="meals-per-day"
              value={mealsPerDay}
              onChange={event => {

                setMealsPerDay(Number(event.target.value))
                setSuccess("")

              }}
            >

              {[1, 2, 3, 4, 5, 6].map(number => (

                <option
                  key={number}
                  value={number}
                >
                  {number} meal(s)
                </option>

              ))}

            </select>

          </div>


          {/* MEAL TYPE PREVIEW */}

          <div className="meal-type-preview">

            {getMealTypes(mealsPerDay).map(meal => (

              <span key={meal}>
                {meal}
              </span>

            ))}

          </div>

        </section>


        {/* DISCLAIMER */}

        <p className="profile-disclaimer">

          Ernie provides nutritional information and
          meal suggestions for informational purposes
          only. It does not provide medical advice.
          Always verify food allergen information.

        </p>


        {/* VALIDATION MESSAGES */}

        {error && (

          <p className="form-error" role="alert">
            {error}
          </p>

        )}

        {success && (

          <p className="profile-success" role="status">
            {success}
          </p>

        )}


        {/* SAVE BUTTON */}

        <div className="profile-actions">

          <button
            type="submit"
            className="primary-button"
          >
            {profile ? "Save changes" : "Create profile"}
          </button>

        </div>

      </form>

    </main>

  )
}

export default ProfilePage