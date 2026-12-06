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
import type { Food } from './types/Food'
import type { NutritionProfile } from './types/NutritionProfile'
import type { MealPlan } from './types/MealPlan'

import './App.css'


function App() {

  const [recipes, setRecipes] =
    useState<Recipe[]>(mockRecipes)

  const [foods] =
    useState<Food[]>(mockFoods)

  const [profile, setProfile] =
    useState<NutritionProfile | null>(null)

  const [plan, setPlan] =
    useState<MealPlan | null>(null)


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
          element={
            <FoodsPage
              foods={foods}
            />
          }
        />

        <Route
          path="/recipes"
          element={
            <RecipesPage
              recipes={recipes}
              setRecipes={setRecipes}
              foods={foods}
            />
          }
        />

        <Route
          path="/meal-planner"
          element={
            <MealPlannerPage
              foods={foods}
              recipes={recipes}
              profile={profile}
              plan={plan}
              onPlanChange={setPlan}
            />
          }
        />

        <Route
          path="/profile"
          element={
            <ProfilePage
              profile={profile}
              foods={foods}
              onSave={setProfile}
            />
          }
        />

      </Routes>

    </BrowserRouter>

  )
}

export default App