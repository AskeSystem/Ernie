import { useState } from 'react'
import type { FormEvent } from 'react'

import type { Recipe, RecipeIngredient } from '../types/Recipe'
import type { Food } from '../types/Food'

import NutritionSummary from './NutritionSummary'

import {
  calculateRecipeNutrition,
  calculateNutritionPerServing
} from '../utils/nutrition'

import './RecipeForm.css'

interface RecipeFormProps {
  initialRecipe?: Recipe
  foods: Food[]
  availableTags: string[]
  onSave: (recipe: Recipe) => void
  onCancel: () => void
}

function RecipeForm({
  initialRecipe,
  foods,
  availableTags,
  onSave,
  onCancel
}: RecipeFormProps) {

  // 1. BASIC RECIPE INFORMATION

  const [name, setName] = useState(
    initialRecipe?.name ?? ""
  )

  const [description, setDescription] = useState(
    initialRecipe?.description ?? ""
  )

  const [servings, setServings] = useState(
    initialRecipe?.servings ?? 1
  )

  const [preparationTime, setPreparationTime] = useState(
    initialRecipe?.preparationTime ?? 15
  )

  const [imageUrl, setImageUrl] = useState(
    initialRecipe?.imageUrl ?? ""
  )

  const [instructions, setInstructions] = useState(
    initialRecipe?.instructions.join("\n") ?? ""
  )


  // 2. INGREDIENT STATE

  const [ingredients, setIngredients] =
    useState<RecipeIngredient[]>(
      initialRecipe?.ingredients ?? []
    )

  const [selectedFoodId, setSelectedFoodId] =
    useState(foods[0]?.id ?? 0)

  const [grams, setGrams] = useState("100")


  // 3. TAG STATE

  const [tags, setTags] = useState<string[]>(
    initialRecipe?.tags ?? []
  )

  const [newTag, setNewTag] = useState("")

  const [error, setError] = useState("")


  // 4. ADD INGREDIENT

  function addIngredient() {

    const quantity = Number(grams)

    if (!Number.isFinite(quantity) || quantity <= 0) {
      setError("Enter a quantity greater than zero.")
      return
    }

    if (!foods.some(food => food.id === selectedFoodId)) {
      setError("Please select a valid food.")
      return
    }

    setIngredients(previous => {

      const exists = previous.some(
        ingredient => ingredient.foodId === selectedFoodId
      )

      if (exists) {

        return previous.map(ingredient =>
          ingredient.foodId === selectedFoodId
            ? {
                ...ingredient,
                grams: ingredient.grams + quantity
              }
            : ingredient
        )
      }

      return [
        ...previous,
        {
          foodId: selectedFoodId,
          grams: quantity
        }
      ]
    })

    setGrams("100")
    setError("")
  }


  // 5. UPDATE INGREDIENT QUANTITY

  function updateIngredient(
    foodId: number,
    quantity: number
  ) {

    if (!Number.isFinite(quantity) || quantity < 0) {
      return
    }

    setIngredients(previous =>
      previous.map(ingredient =>
        ingredient.foodId === foodId
          ? { ...ingredient, grams: quantity }
          : ingredient
      )
    )
  }


  // 6. REMOVE INGREDIENT

  function removeIngredient(foodId: number) {

    setIngredients(previous =>
      previous.filter(
        ingredient => ingredient.foodId !== foodId
      )
    )
  }


  // 7. ADD OR REUSE TAG

  function addTag(value: string) {

    const trimmedTag = value.trim()

    if (!trimmedTag) {
      setError("Tag names cannot be empty.")
      return
    }

    const existingTag = availableTags.find(
      tag =>
        tag.toLowerCase() === trimmedTag.toLowerCase()
    )

    const tagToAdd = existingTag ?? trimmedTag

    const alreadyAssigned = tags.some(
      tag =>
        tag.toLowerCase() === tagToAdd.toLowerCase()
    )

    if (alreadyAssigned) {
      setError("This tag is already assigned.")
      return
    }

    setTags(previous => [...previous, tagToAdd])

    setNewTag("")
    setError("")
  }


  // 8. REMOVE TAG

  function removeTag(tagToRemove: string) {

    setTags(previous =>
      previous.filter(tag => tag !== tagToRemove)
    )
  }


  // 9. CREATE RECIPE OBJECT

  const recipe: Recipe = {

    id: initialRecipe?.id ?? 0,

    name: name.trim(),

    description: description.trim(),

    servings,

    preparationTime,

    ingredients,

    instructions: instructions
      .split("\n")
      .map(step => step.trim())
      .filter(step => step !== ""),

    tags,

    imageUrl: imageUrl.trim() || undefined
  }


  // 10. LIVE NUTRITION CALCULATIONS

  const totalNutrition =
    calculateRecipeNutrition(recipe, foods)

  const validServings =
    Number.isInteger(servings) && servings >= 1
      ? servings
      : 1

  const nutritionPerServing =
    calculateNutritionPerServing(
      totalNutrition,
      validServings
    )


  // 11. VALIDATE AND SAVE

  function handleSubmit(
    event: FormEvent<HTMLFormElement>
  ) {

    event.preventDefault()

    if (!recipe.name) {
      setError("Please enter a recipe name.")
      return
    }

    if (ingredients.length === 0) {
      setError("Add at least one ingredient.")
      return
    }

    if (ingredients.some(ingredient =>
      !Number.isFinite(ingredient.grams) ||
      ingredient.grams <= 0
    )) {
      setError("All ingredient quantities must be positive.")
      return
    }

    if (recipe.instructions.length === 0) {
      setError("Enter at least one preparation step.")
      return
    }

    if (!Number.isInteger(servings) || servings < 1) {
      setError("Enter at least one whole portion.")
      return
    }

    if (
      !Number.isInteger(preparationTime) ||
      preparationTime < 0
    ) {
      setError("Enter a valid preparation time.")
      return
    }

    setError("")
    onSave(recipe)
  }


  // 12. FORM INTERFACE

  return (

    <form
      className="recipe-form"
      onSubmit={handleSubmit}
    >

      <h2>
        {initialRecipe ? "Edit recipe" : "Create a recipe"}
      </h2>

      <p className="form-description">
        Choose your ingredients and see the nutritional
        information update automatically.
      </p>


      {/* BASIC INFORMATION */}

      <h3>Basic information</h3>

      <div className="form-field">

        <label htmlFor="recipe-name">
          Recipe name *
        </label>

        <input
          id="recipe-name"
          type="text"
          value={name}
          onChange={event => setName(event.target.value)}
          required
        />

      </div>

      <div className="form-field">

        <label htmlFor="recipe-description">
          Description (optional)
        </label>

        <textarea
          id="recipe-description"
          value={description}
          onChange={event =>
            setDescription(event.target.value)
          }
          rows={3}
        />

      </div>

      <div className="form-row">

        <div className="form-field">

          <label htmlFor="recipe-servings">
            Number of portions *
          </label>

          <input
            id="recipe-servings"
            type="number"
            min="1"
            step="1"
            value={servings || ""}
            onChange={event =>
              setServings(Number(event.target.value))
            }
            required
          />

        </div>

        <div className="form-field">

          <label htmlFor="recipe-time">
            Preparation time (minutes)
          </label>

          <input
            id="recipe-time"
            type="number"
            min="0"
            step="1"
            value={preparationTime}
            onChange={event =>
              setPreparationTime(Number(event.target.value))
            }
          />

        </div>

      </div>


      {/* IMAGE */}

      <div className="form-field">

        <label htmlFor="recipe-image">
          Image URL (optional)
        </label>

        <input
          id="recipe-image"
          type="text"
          value={imageUrl}
          onChange={event =>
            setImageUrl(event.target.value)
          }
          placeholder="/images/recipes/example.jpg"
        />

      </div>


      {/* INGREDIENTS */}

      <h3>Ingredients *</h3>

      <div className="ingredient-selector">

        <div className="form-field">

          <label htmlFor="ingredient-food">
            Select food
          </label>

          <select
            id="ingredient-food"
            value={selectedFoodId}
            onChange={event =>
              setSelectedFoodId(Number(event.target.value))
            }
          >

            {foods.map(food => (

              <option key={food.id} value={food.id}>
                {food.name}
              </option>

            ))}

          </select>

        </div>

        <div className="form-field">

          <label htmlFor="ingredient-grams">
            Quantity (g)
          </label>

          <input
            id="ingredient-grams"
            type="number"
            step="any"
            value={grams}
            onChange={event =>
              setGrams(event.target.value)
            }
          />

        </div>

        <button
          type="button"
          className="secondary-button"
          onClick={addIngredient}
          disabled={foods.length === 0}
        >
          + Add ingredient
        </button>

      </div>


      {/* INGREDIENT LIST */}

      {ingredients.length === 0 && (

        <p className="form-description">
          No ingredients added yet.
        </p>

      )}

      <div className="ingredient-list">

        {ingredients.map(ingredient => {

          const food = foods.find(
            food => food.id === ingredient.foodId
          )

          return (

            <div
              className="ingredient-row"
              key={ingredient.foodId}
            >

              <strong>
                {food?.name ?? "Unknown food"}
              </strong>

              <div className="ingredient-quantity">

                <input
                  type="number"
                  min="0"
                  step="any"
                  aria-label={`${food?.name ?? "Food"} quantity`}
                  value={ingredient.grams || ""}
                  onChange={event =>
                    updateIngredient(
                      ingredient.foodId,
                      Number(event.target.value)
                    )
                  }
                  required
                />

                <span>g</span>

              </div>

              <button
                type="button"
                className="remove-button"
                onClick={() =>
                  removeIngredient(ingredient.foodId)
                }
              >
                Remove
              </button>

            </div>

          )
        })}

      </div>


      {/* LIVE NUTRITION */}

      <NutritionSummary
        total={totalNutrition}
        perServing={nutritionPerServing}
        servings={validServings}
        title="Live nutritional information"
      />


      {/* TAGS */}

      <h3>Recipe tags</h3>

      <div className="form-field">

        <label htmlFor="existing-tag">
          Choose an existing tag
        </label>

        <select
          id="existing-tag"
          value=""
          onChange={event => {

            if (event.target.value) {
              addTag(event.target.value)
            }

          }}
        >

          <option value="">
            Select a tag...
          </option>

          {availableTags
            .filter(tag => !tags.some(
              selected =>
                selected.toLowerCase() === tag.toLowerCase()
            ))
            .map(tag => (

              <option key={tag} value={tag}>
                {tag}
              </option>

            ))}

        </select>

      </div>

      <div className="tag-input-row">

        <div className="form-field">

          <label htmlFor="new-tag">
            Create a new tag
          </label>

          <input
            id="new-tag"
            type="text"
            value={newTag}
            onChange={event =>
              setNewTag(event.target.value)
            }
            onKeyDown={event => {

              if (event.key === "Enter") {
                event.preventDefault()
                addTag(newTag)
              }

            }}
            placeholder="e.g. Quick meal"
          />

        </div>

        <button
          type="button"
          className="secondary-button"
          onClick={() => addTag(newTag)}
        >
          + Add tag
        </button>

      </div>

      <div className="selected-tags">

        {tags.map(tag => (

          <span className="selected-tag" key={tag}>

            {tag}

            <button
              type="button"
              aria-label={`Remove tag ${tag}`}
              onClick={() => removeTag(tag)}
            >
              ×
            </button>

          </span>

        ))}

      </div>


      {/* PREPARATION */}

      <h3>Preparation *</h3>

      <div className="form-field">

        <label htmlFor="recipe-instructions">
          Preparation instructions
        </label>

        <textarea
          id="recipe-instructions"
          value={instructions}
          onChange={event =>
            setInstructions(event.target.value)
          }
          rows={6}
          placeholder="Write each step on a new line"
          required
        />

        <small>
          Each line will become a separate preparation step.
        </small>

      </div>


      {/* ERROR MESSAGE */}

      {error && (

        <p className="form-error" role="alert">
          {error}
        </p>

      )}


      {/* ACTION BUTTONS */}

      <div className="form-actions">

        <button
          type="submit"
          className="primary-button"
        >
          {initialRecipe ? "Save changes" : "Create recipe"}
        </button>

        <button
          type="button"
          className="cancel-button"
          onClick={onCancel}
        >
          Cancel
        </button>

      </div>

    </form>

  )
}

export default RecipeForm