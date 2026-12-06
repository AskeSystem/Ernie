import type { Recipe } from '../types/Recipe'
import type { Food } from '../types/Food'

import {
  calculateRecipeNutrition,
  calculateNutritionPerServing
} from '../utils/nutrition'

import './RecipeCard.css'

interface RecipeCardProps {
  recipe: Recipe
  foods: Food[]
  onSelect: (recipe: Recipe) => void
}

function RecipeCard({
  recipe,
  foods,
  onSelect
}: RecipeCardProps) {

  const totalNutrition =
    calculateRecipeNutrition(recipe, foods)

  const nutritionPerServing =
    calculateNutritionPerServing(
      totalNutrition,
      recipe.servings
    )

  return (
    <article className="recipe-card">

      <div className="recipe-image">

        {recipe.imageUrl ? (
          <img
            src={recipe.imageUrl}
            alt={recipe.name}
          />
        ) : (
          <span>No image available</span>
        )}

      </div>

      <div className="recipe-content">

        <div className="recipe-tags">

          {recipe.tags.map(tag => (
            <span key={tag}>{tag}</span>
          ))}

        </div>

        <h3>{recipe.name}</h3>

        <p>{recipe.description}</p>

        <div className="recipe-calories">

          <strong>
            {nutritionPerServing.calories.toFixed(0)}
          </strong>

          {" "}kcal per portion

        </div>

        <div className="recipe-info">

          <span>{recipe.preparationTime} min</span>

          <span>{recipe.servings} portion(s)</span>

          <span>
            {recipe.ingredients.length} ingredients
          </span>

        </div>

        <button
          type="button"
          className="recipe-button"
          onClick={() => onSelect(recipe)}
        >
          View recipe
        </button>

      </div>

    </article>
  )
}

export default RecipeCard