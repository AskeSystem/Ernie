import { useState } from 'react'
import { BrowserRouter, Routes, Route } from 'react-router-dom'

import Navbar from './components/Navbar'

import HomePage from './pages/HomePage'
import FoodsPage from './pages/FoodsPage'
import RecipesPage from './pages/RecipesPage'
import MealPlannerPage from './pages/MealPlannerPage'
import ProfilePage from './pages/ProfilePage'

import { mockRecipes } from './data/mockRecipes'
import { mockFoods } from './data/mockFoods'
import type { Recipe } from './types/Recipe'

import './App.css'

function App() {

  const [recipes, setRecipes] =
    useState<Recipe[]>(mockRecipes)

  return (
    <BrowserRouter>

      <Navbar />

      <Routes>

        <Route
          path="/"
          element={<HomePage />}
        />

        <Route
          path="/foods"
          element={<FoodsPage />}
        />

        <Route
          path="/recipes"
          element={
            <RecipesPage
              recipes={recipes}
              setRecipes={setRecipes}
              foods={mockFoods}
            />
          }
        />

        <Route
          path="/meal-planner"
          element={<MealPlannerPage />}
        />

        <Route
          path="/profile"
          element={<ProfilePage />}
        />

      </Routes>

    </BrowserRouter>
  )
}

export default App