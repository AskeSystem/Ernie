import { useState } from 'react'

import {
  BrowserRouter,
  Routes,
  Route
} from 'react-router-dom'

import Navbar from './components/Navbar'

import AuthProvider from './context/AuthProvider'
import { useAuth } from './context/AuthContext'

import HomePage from './pages/HomePage'
import FoodsPage from './pages/FoodsPage'
import RecipesPage from './pages/RecipesPage'
import MealPlannerPage from './pages/MealPlannerPage'
import ProfilePage from './pages/ProfilePage'
import AuthPage from './pages/AuthPage'

import { mockRecipes } from './data/mockRecipes'
import { mockFoods } from './data/mockFoods'

import type { Recipe } from './types/Recipe'
import type { Food } from './types/Food'
import type { NutritionProfile } from './types/NutritionProfile'

import type {
  MealPlan,
  SavedMealPlan
} from './types/MealPlan'

import './App.css'


function AppContent() {


  const { isAuthenticated } = useAuth()


  const [recipes, setRecipes] =
    useState<Recipe[]>(mockRecipes)

  const [foods] =
    useState<Food[]>(mockFoods)

  const [profile, setProfile] =
    useState<NutritionProfile | null>(null)

  const [plan, setPlan] =
    useState<MealPlan | null>(null)

  const [savedPlans, setSavedPlans] =
    useState<SavedMealPlan[]>([])


  // SAVE OR UPDATE A PLAN

  function saveMealPlan(
    newPlan: SavedMealPlan
  ) {

    setSavedPlans(previousPlans => {

      const existingPlan = previousPlans.some(
        item => item.date === newPlan.date
      )


      if (existingPlan) {

        return previousPlans.map(item =>

          item.date === newPlan.date
            ? newPlan
            : item

        )

      }


      return [...previousPlans, newPlan]

    })

  }


  // DELETE SAVED MEAL PLAN

  function deleteMealPlan(date: string) {

    setSavedPlans(previousPlans =>

      previousPlans.filter(
        plan => plan.date !== date
      )

    )

  }


  return (

    <>

      <Navbar />


      {isAuthenticated && (

        <div className="demo-notice">

          Signed in. Food, recipe and meal plan
          pages are still using demo data.

        </div>

      )}


      <Routes>

        <Route
          path="/"
          element={<HomePage />}
        />


        <Route
          path="/login"
          element={
            <AuthPage
              key="login"
              mode="login"
            />
          }
        />


        <Route
          path="/register"
          element={
            <AuthPage
              key="register"
              mode="register"
            />
          }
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
              savedPlans={savedPlans}
              onSavePlan={saveMealPlan}
              onDeletePlan={deleteMealPlan}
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

    </>

  )

}


// RESET TEMPORARY DATA WHEN ACCOUNT CHANGES

function SessionContent() {

  const { user } = useAuth()

  return (

    <AppContent
      key={user?.userId ?? 'guest'}
    />

  )

}


// MAIN APPLICATION

function App() {

  return (

    <BrowserRouter>

      <AuthProvider>

        <SessionContent />

      </AuthProvider>

    </BrowserRouter>

  )

}

export default App