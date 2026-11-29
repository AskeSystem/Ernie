import { useState } from 'react'
import FoodCard from '../components/FoodCard'
import { mockFoods } from '../data/mockFoods'

const categories = [
    "All",
    ...new Set(mockFoods.map(food => food.category))
]

function FoodsPage() {

    const [search, setSearch] = useState("")
    const [selectedCategory, setSelectedCategory] = useState("All")

    const filteredFoods = mockFoods.filter(food => {

        const matchesSearch = food.name
            .toLowerCase()
            .includes(search.trim().toLowerCase())

        const matchesCategory =
            selectedCategory === "All" ||
            food.category === selectedCategory

        return matchesSearch && matchesCategory
    })

    return (
        <main className="page-container">

            <header className="page-header">
                <span className="page-label">FOOD DATABASE</span>

                <h1>Explore foods</h1>

                <p>
                    Discover ingredients and explore their nutritional values.
                </p>
            </header>

            <div className="food-filters">

                <input
                    type="text"
                    placeholder="Search for a food..."
                    aria-label="Search for a food"
                    value={search}
                    onChange={event => setSearch(event.target.value)}
                />

                <select
                    aria-label="Food category"
                    value={selectedCategory}
                    onChange={event =>
                        setSelectedCategory(event.target.value)
                    }
                >
                    {categories.map(category => (
                        <option key={category} value={category}>
                            {category === "All"
                                ? "All categories"
                                : category}
                        </option>
                    ))}
                </select>

            </div>

            <p className="results-count">
                {filteredFoods.length} foods found
            </p>

            {filteredFoods.length === 0 ? (
                <div className="empty-state">
                    <h2>No foods found</h2>
                    <p>Try a different search or category.</p>
                </div>
            ) : (
                <div className="food-grid">

                    {filteredFoods.map(food => (
                        <FoodCard key={food.id} food={food} />
                    ))}

                </div>
            )}

        </main>
    )
}

export default FoodsPage