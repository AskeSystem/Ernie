import { useState } from 'react'

import FoodCard from '../components/FoodCard'
import FoodDetails from '../components/FoodDetails'

import type { Food } from '../types/Food'

interface FoodsPageProps {
  foods: Food[]
}

function FoodsPage({
  foods
}: FoodsPageProps) {

  // 1. STATE

  const [search, setSearch] = useState("")

  const [selectedCategory, setSelectedCategory] =
    useState("")

  const [selectedLabel, setSelectedLabel] =
    useState("")

  const [selectedFoodId, setSelectedFoodId] =
    useState<number | null>(null)


  // 2. AVAILABLE CATEGORIES

  const categories = [

    ...new Set(
      foods.map(food => food.category)
    )

  ].sort((a, b) => a.localeCompare(b))


  // 3. AVAILABLE DIETARY LABELS

  const dietaryLabels = [

    ...new Set(
      foods.flatMap(food => food.dietaryLabels)
    )

  ].sort((a, b) => a.localeCompare(b))


  // 4. FILTER FOODS

  const filteredFoods = foods.filter(food => {

    const matchesSearch = food.name
      .toLowerCase()
      .includes(search.trim().toLowerCase())

    const matchesCategory =
      selectedCategory === "" ||
      food.category === selectedCategory

    const matchesLabel =
      selectedLabel === "" ||
      food.dietaryLabels.includes(selectedLabel)

    return (
      matchesSearch &&
      matchesCategory &&
      matchesLabel
    )

  })


  // 5. FIND SELECTED FOOD

  const selectedFood = foods.find(
    food => food.id === selectedFoodId
  )


  // 6. CLEAR ALL FILTERS

  function clearFilters() {

    setSearch("")
    setSelectedCategory("")
    setSelectedLabel("")
    setSelectedFoodId(null)

  }


  // 7. OPEN FOOD DETAILS

  function openFoodDetails(food: Food) {

    setSelectedFoodId(food.id)

    window.scrollTo({
      top: 0,
      behavior: "smooth"
    })

  }


  // 8. DISPLAY PAGE

  return (

    <main className="page-container">

      <header className="page-header">

        <span className="page-label">
          FOOD DATABASE
        </span>

        <h1>Explore foods</h1>

        <p>
          Discover ingredients and explore their
          nutritional values.
        </p>

      </header>


      {/* SELECTED FOOD DETAILS */}

      {selectedFood && (

        <FoodDetails
          food={selectedFood}
          onClose={() => setSelectedFoodId(null)}
        />

      )}


      {/* SEARCH AND FILTERS */}

      <div className="food-filters">

        <input
          type="text"
          placeholder="Search for a food..."
          aria-label="Search for a food"
          value={search}
          onChange={event => {

            setSearch(event.target.value)
            setSelectedFoodId(null)

          }}
        />


        {/* CATEGORY FILTER */}

        <select
          aria-label="Food category"
          value={selectedCategory}
          onChange={event => {

            setSelectedCategory(event.target.value)
            setSelectedFoodId(null)

          }}
        >

          <option value="">
            All categories
          </option>

          {categories.map(category => (

            <option
              key={category}
              value={category}
            >
              {category}
            </option>

          ))}

        </select>


        {/* DIETARY LABEL FILTER */}

        <select
          aria-label="Dietary label"
          value={selectedLabel}
          onChange={event => {

            setSelectedLabel(event.target.value)
            setSelectedFoodId(null)

          }}
        >

          <option value="">
            All dietary labels
          </option>

          {dietaryLabels.map(label => (

            <option
              key={label}
              value={label}
            >
              {label}
            </option>

          ))}

        </select>


        {/* RESET FILTERS */}

        <button
          type="button"
          className="clear-filters-button"
          onClick={clearFilters}
        >
          Clear filters
        </button>

      </div>


      {/* RESULTS COUNT */}

      <p className="results-count">

        {filteredFoods.length}
        {" of "}
        {foods.length}
        {" foods found"}

      </p>


      {/* FOOD COLLECTION */}

      {filteredFoods.length === 0 ? (

        <div className="empty-state">

          <h2>No foods found</h2>

          <p>
            Try a different search, category
            or dietary label.
          </p>

          <button
            type="button"
            className="secondary-button"
            onClick={clearFilters}
          >
            Clear filters
          </button>

        </div>

      ) : (

        <div className="food-grid">

          {filteredFoods.map(food => (

            <FoodCard
              key={food.id}
              food={food}
              onSelect={openFoodDetails}
            />

          ))}

        </div>

      )}

    </main>

  )
}

export default FoodsPage