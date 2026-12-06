import type { Food } from '../types/Food'

interface FoodDetailsProps {
  food: Food
  onClose: () => void
}

function FoodDetails({
  food,
  onClose
}: FoodDetailsProps) {

  const contains = food.allergens.filter(
    allergen => allergen.status === "contains"
  )

  const mayContain = food.allergens.filter(
    allergen => allergen.status === "may contain"
  )

  return (

    <section
      className="food-details"
      aria-labelledby="food-details-title"
    >

      <button
        type="button"
        className="secondary-button"
        onClick={onClose}
      >
        Close details
      </button>


      {/* FOOD HEADER */}

      <div className="food-detail-layout">

        <div className="food-detail-image">

          {food.imageUrl ? (

            <img
              src={food.imageUrl}
              alt={food.name}
            />

          ) : (

            <span>No image available</span>

          )}

        </div>

        <div>

          <span className="food-category">
            {food.category}
          </span>

          <h2 id="food-details-title">
            {food.name}
          </h2>

          <p>
            Nutritional information per 100 g
          </p>

          <div className="food-dietary-labels">

            {food.dietaryLabels.map(label => (

              <span key={label}>
                {label}
              </span>

            ))}

          </div>

          {food.dietaryLabels.length === 0 && (

            <p>No dietary labels assigned.</p>

          )}

        </div>

      </div>


      {/* NUTRITIONAL INFORMATION */}

      <h3>Nutritional information</h3>

      <div className="nutrition-grid">

        <div className="nutrition-item">

          <span>Calories</span>

          <strong>{food.calories} kcal</strong>

        </div>

        <div className="nutrition-item">

          <span>Protein</span>

          <strong>{food.protein} g</strong>

        </div>

        <div className="nutrition-item">

          <span>Carbohydrates</span>

          <strong>{food.carbohydrates} g</strong>

        </div>

        <div className="nutrition-item">

          <span>Fat</span>

          <strong>{food.fat} g</strong>

        </div>

      </div>


      {/* ALLERGEN INFORMATION */}

      <h3>Allergens</h3>

      {food.allergens.length === 0 ? (

        <p className="allergen-empty">
          No allergens listed in the database.
        </p>

      ) : (

        <div className="allergen-list">

          {contains.map(allergen => (

            <div
              className="allergen-item allergen-contains"
              key={`contains-${allergen.name}`}
            >

              <strong>Contains</strong>

              <span>{allergen.name}</span>

            </div>

          ))}

          {mayContain.map(allergen => (

            <div
              className="allergen-item allergen-may-contain"
              key={`may-contain-${allergen.name}`}
            >

              <strong>May contain</strong>

              <span>{allergen.name}</span>

            </div>

          ))}

        </div>

      )}

      <p className="allergen-note">
        Always verify allergen information against
        the original product packaging.
      </p>

    </section>

  )
}

export default FoodDetails