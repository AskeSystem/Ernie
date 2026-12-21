import { apiRequest } from './api'

import type {
  NamedItem,
  FoodCatalogues
} from '../types/FoodApi'


// GET FOOD CATEGORIES

export function getCategories(
  token: string
): Promise<NamedItem[]> {

  return apiRequest<NamedItem[]>(
    '/api/categories',
    {},
    token
  )

}


// GET ALLERGENS

export function getAllergens(
  token: string
): Promise<NamedItem[]> {

  return apiRequest<NamedItem[]>(
    '/api/allergens',
    {},
    token
  )

}


// GET DIETARY LABELS

export function getDiets(
  token: string
): Promise<NamedItem[]> {

  return apiRequest<NamedItem[]>(
    '/api/diets',
    {},
    token
  )

}


// LOAD ALL THREE CATALOGUES

export async function getFoodCatalogues(
  token: string
): Promise<FoodCatalogues> {

  const [
    categories,
    allergens,
    diets
  ] = await Promise.all([

    getCategories(token),

    getAllergens(token),

    getDiets(token)

  ])


  return {

    categories,

    allergens,

    diets

  }

}