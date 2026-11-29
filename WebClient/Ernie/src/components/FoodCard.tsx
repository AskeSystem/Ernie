import type { Food } from '../types/Food'
import './FoodCard.css'

interface FoodCardProps {
    food: Food
}

function FoodCard({ food }: FoodCardProps) {
    return (
        <article className="food-card">

            <div className="food-image">
                {food.imageUrl ? (
                    <img src={food.imageUrl} alt={food.name} />
                ) : (
                    <span>No image available</span>
                )}
            </div>

            <div className="food-content">

                <span className="food-category">
                    {food.category}
                </span>

                <h3>{food.name}</h3>

                <div className="food-calories">
                    <strong>{food.calories}</strong> kcal
                </div>

                <p className="food-serving">Per 100 g</p>

                <div className="food-macros">

                    <div>
                        <span>Protein</span>
                        <strong>{food.protein} g</strong>
                    </div>

                    <div>
                        <span>Carbs</span>
                        <strong>{food.carbohydrates} g</strong>
                    </div>

                    <div>
                        <span>Fat</span>
                        <strong>{food.fat} g</strong>
                    </div>

                </div>

            </div>

        </article>
    )
}

export default FoodCard