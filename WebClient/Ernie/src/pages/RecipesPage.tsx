import { useState } from 'react'
import type { Dispatch, SetStateAction } from 'react'

import RecipeCard from '../components/RecipeCard'
import RecipeForm from '../components/RecipeForm'
import NutritionSummary from '../components/NutritionSummary'

import type { Recipe } from '../types/Recipe'
import type { Food } from '../types/Food'

import {
  calculateRecipeNutrition,
  calculateNutritionPerServing
} from '../utils/nutrition'

interface RecipesPageProps {
  recipes: Recipe[]
  setRecipes: Dispatch<SetStateAction<Recipe[]>>
  foods: Food[]
}

function RecipesPage({
  recipes,
  setRecipes,
  foods
}: RecipesPageProps) {

  // 1. PAGE STATE

  const [search, setSearch] = useState("")

  const [selectedTag, setSelectedTag] = useState("")

  const [selectedRecipeId, setSelectedRecipeId] =
    useState<number | null>(null)

  const [showForm, setShowForm] = useState(false)

  const [editingRecipe, setEditingRecipe] =
    useState<Recipe | null>(null)

  const [showTagManager, setShowTagManager] =
    useState(false)

  const [tagToRename, setTagToRename] = useState("")

  const [newTagName, setNewTagName] = useState("")

  const [tagError, setTagError] = useState("")


  // 2. DERIVE EXISTING TAGS

  const tags = [
    ...new Set(recipes.flatMap(recipe => recipe.tags))
  ].sort((a, b) => a.localeCompare(b))


  // 3. FIND SELECTED RECIPE

  const selectedRecipe = recipes.find(
    recipe => recipe.id === selectedRecipeId
  )


  // 4. FILTER RECIPES

  const filteredRecipes = recipes.filter(recipe => {

    const matchesSearch = recipe.name
      .toLowerCase()
      .includes(search.trim().toLowerCase())

    const matchesTag =
      selectedTag === "" ||
      recipe.tags.includes(selectedTag)

    return matchesSearch && matchesTag
  })


  // 5. CALCULATE SELECTED RECIPE NUTRITION

  const totalNutrition = selectedRecipe
    ? calculateRecipeNutrition(selectedRecipe, foods)
    : null

  const nutritionPerServing =
    selectedRecipe && totalNutrition
      ? calculateNutritionPerServing(
          totalNutrition,
          selectedRecipe.servings
        )
      : null


  // 6. OPEN CREATE FORM

  function openCreateForm() {

    setEditingRecipe(null)
    setSelectedRecipeId(null)
    setShowTagManager(false)
    setShowForm(true)
  }


  // 7. OPEN EDIT FORM

  function openEditForm(recipe: Recipe) {

    setEditingRecipe(recipe)
    setSelectedRecipeId(null)
    setShowTagManager(false)
    setShowForm(true)

    window.scrollTo({
      top: 0,
      behavior: "smooth"
    })
  }


  // 8. CREATE OR UPDATE RECIPE

  function saveRecipe(recipe: Recipe) {

    let savedRecipe: Recipe

    if (editingRecipe) {

      savedRecipe = {
        ...recipe,
        id: editingRecipe.id
      }

      setRecipes(previous =>
        previous.map(existing =>
          existing.id === savedRecipe.id
            ? savedRecipe
            : existing
        )
      )

    } else {

      const newId = Math.max(
        0,
        ...recipes.map(existing => existing.id)
      ) + 1

      savedRecipe = {
        ...recipe,
        id: newId
      }

      setRecipes(previous => [
        ...previous,
        savedRecipe
      ])
    }

    setShowForm(false)
    setEditingRecipe(null)

    setSearch("")
    setSelectedTag("")

    setSelectedRecipeId(savedRecipe.id)
  }


  // 9. DELETE RECIPE

  function deleteRecipe(recipeId: number) {

    const confirmed = window.confirm(
      "Are you sure you want to delete this recipe?"
    )

    if (!confirmed) {
      return
    }

    setRecipes(previous =>
      previous.filter(recipe => recipe.id !== recipeId)
    )

    setSelectedRecipeId(null)
    setSelectedTag("")
    setTagToRename("")
    setNewTagName("")
    setTagError("")
  }


  // 10. CANCEL FORM

  function cancelForm() {

    if (editingRecipe) {
      setSelectedRecipeId(editingRecipe.id)
    }

    setShowForm(false)
    setEditingRecipe(null)
  }


  // 11. RENAME TAG ACROSS ALL RECIPES

  function renameTag() {

    const trimmedName = newTagName.trim()

    if (!tagToRename || !trimmedName) {
      setTagError("Select a tag and enter its new name.")
      return
    }

    if (!tags.includes(tagToRename)) {
      setTagError("This tag no longer exists.")
      return
    }

    const duplicate = tags.some(tag =>
      tag !== tagToRename &&
      tag.toLowerCase() === trimmedName.toLowerCase()
    )

    if (duplicate) {
      setTagError("A tag with this name already exists.")
      return
    }

    setRecipes(previous =>
      previous.map(recipe => ({

        ...recipe,

        tags: recipe.tags.map(tag =>
          tag === tagToRename
            ? trimmedName
            : tag
        )

      }))
    )

    if (selectedTag === tagToRename) {
      setSelectedTag(trimmedName)
    }

    setTagToRename("")
    setNewTagName("")
    setTagError("")
  }


  // 12. DISPLAY PAGE

  return (

    <main className="page-container">

      <header className="page-header recipe-page-header">

        <div>

          <span className="page-label">
            RECIPE COLLECTION
          </span>

          <h1>Discover recipes</h1>

          <p>Find delicious meals for every occasion.</p>

        </div>

        {!showForm && (

          <div className="recipe-header-actions">

            <button
              type="button"
              className="secondary-button"
              onClick={() => {

                setShowTagManager(previous => !previous)
                setTagToRename("")
                setNewTagName("")
                setTagError("")

              }}
            >
              Manage tags
            </button>

            <button
              type="button"
              className="primary-button"
              onClick={openCreateForm}
            >
              + Create recipe
            </button>

          </div>

        )}

      </header>


      {/* RECIPE FORM */}

      {showForm && (

        <RecipeForm
          key={editingRecipe?.id ?? "new"}
          initialRecipe={editingRecipe ?? undefined}
          foods={foods}
          availableTags={tags}
          onSave={saveRecipe}
          onCancel={cancelForm}
        />

      )}


      {/* TAG MANAGER */}

      {showTagManager && !showForm && (

        <section className="recipe-form">

          <h2>Manage recipe tags</h2>

          <p className="form-description">
            Rename a tag across all recipes that use it.
            Unused tags are removed automatically from
            this collection.
          </p>

          <div className="form-field">

            <label htmlFor="rename-tag">
              Select a tag
            </label>

            <select
              id="rename-tag"
              value={tagToRename}
              onChange={event => {

                setTagToRename(event.target.value)
                setNewTagName(event.target.value)
                setTagError("")

              }}
            >

              <option value="">Select a tag...</option>

              {tags.map(tag => (

                <option key={tag} value={tag}>
                  {tag}
                </option>

              ))}

            </select>

          </div>

          <div className="form-field">

            <label htmlFor="new-tag-name">
              New tag name
            </label>

            <input
              id="new-tag-name"
              type="text"
              value={newTagName}
              onChange={event =>
                setNewTagName(event.target.value)
              }
            />

          </div>

          {tagError && (

            <p className="form-error" role="alert">
              {tagError}
            </p>

          )}

          <div className="form-actions">

            <button
              type="button"
              className="primary-button"
              onClick={renameTag}
            >
              Rename tag
            </button>

            <button
              type="button"
              className="cancel-button"
              onClick={() => setShowTagManager(false)}
            >
              Close
            </button>

          </div>

        </section>

      )}


      {/* SEARCH AND FILTER */}

      <div className="food-filters">

        <input
          type="text"
          placeholder="Search for a recipe..."
          aria-label="Search for a recipe"
          value={search}
          onChange={event =>
            setSearch(event.target.value)
          }
        />

        <select
          aria-label="Filter by tag"
          value={selectedTag}
          onChange={event =>
            setSelectedTag(event.target.value)
          }
        >

          <option value="">All recipes</option>

          {tags.map(tag => (

            <option key={tag} value={tag}>
              {tag}
            </option>

          ))}

        </select>

      </div>

      <p className="results-count">
        {filteredRecipes.length} recipes found
      </p>


      {/* RECIPE COLLECTION */}

      {filteredRecipes.length === 0 ? (

        <div className="empty-state">

          <h2>No recipes found</h2>

          <p>Try a different search or tag.</p>

        </div>

      ) : (

        <div className="recipe-grid">

          {filteredRecipes.map(recipe => (

            <RecipeCard
              key={recipe.id}
              recipe={recipe}
              foods={foods}
              onSelect={recipe => {

                if (!showForm) {
                  setSelectedRecipeId(recipe.id)
                }

              }}
            />

          ))}

        </div>

      )}


      {/* RECIPE DETAILS */}

      {selectedRecipe && !showForm && (

        <section className="recipe-details">

          <div className="recipe-detail-actions">

            <button
              type="button"
              className="secondary-button"
              onClick={() => setSelectedRecipeId(null)}
            >
              Close recipe
            </button>

            <button
              type="button"
              className="edit-button"
              onClick={() => openEditForm(selectedRecipe)}
            >
              Edit recipe
            </button>

            <button
              type="button"
              className="delete-button"
              onClick={() =>
                deleteRecipe(selectedRecipe.id)
              }
            >
              Delete recipe
            </button>

          </div>

          <h2>{selectedRecipe.name}</h2>

          <p>{selectedRecipe.description}</p>

          {selectedRecipe.imageUrl && (

            <img
              className="recipe-detail-image"
              src={selectedRecipe.imageUrl}
              alt={selectedRecipe.name}
            />

          )}

          <p>
            {selectedRecipe.preparationTime} minutes
            {" · "}
            {selectedRecipe.servings} portion(s)
          </p>

          <div className="recipe-tags">

            {selectedRecipe.tags.map(tag => (
              <span key={tag}>{tag}</span>
            ))}

          </div>


          {/* NUTRITION */}

          {totalNutrition && nutritionPerServing && (

            <NutritionSummary
              total={totalNutrition}
              perServing={nutritionPerServing}
              servings={selectedRecipe.servings}
            />

          )}


          {/* INGREDIENTS */}

          <h3>Ingredients</h3>

          <ul>

            {selectedRecipe.ingredients.map(ingredient => {

              const food = foods.find(
                food => food.id === ingredient.foodId
              )

              return (

                <li key={ingredient.foodId}>

                  {food?.name ?? "Unknown ingredient"}:
                  {" "}{ingredient.grams} g

                </li>

              )
            })}

          </ul>


          {/* PREPARATION */}

          <h3>Preparation</h3>

          <ol>

            {selectedRecipe.instructions.map((step, index) => (

              <li key={index}>{step}</li>

            ))}

          </ol>

        </section>

      )}

    </main>
  )
}

export default RecipesPage