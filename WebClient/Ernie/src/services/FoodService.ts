import { apiRequest } from './api'

import type {
  FoodDto,
  FoodQuery
} from '../types/FoodApi'


// GET FOODS

export function getFoods(
  token: string,
  filters: FoodQuery = {}
): Promise<FoodDto[]> {


  const params = new URLSearchParams()


  // SEARCH BY NAME

  if (filters.name?.trim()) {

    params.set(
      'name',
      filters.name.trim()
    )

  }


  // FILTER BY CATEGORY

  if (filters.categoryId !== undefined) {

    params.set(
      'categoryId',
      String(filters.categoryId)
    )

  }


  // FILTER BY DIETARY LABEL

  if (filters.dietId !== undefined) {

    params.set(
      'dietId',
      String(filters.dietId)
    )

  }


  // PAGINATION

  params.set(
    'offset',
    String(filters.offset ?? 0)
  )

  params.set(
    'limit',
    String(filters.limit ?? 50)
  )


  return apiRequest<FoodDto[]>(

    `/api/foods?${params.toString()}`,

    {},

    token

  )

}


// GET ONE FOOD BY ID

export function getFoodById(
  id: number,
  token: string
): Promise<FoodDto> {

  return apiRequest<FoodDto>(

    `/api/foods/${id}`,

    {},

    token

  )

}