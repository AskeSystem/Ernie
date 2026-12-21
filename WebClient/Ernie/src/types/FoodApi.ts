// NUMBER VALUES RETURNED BY THE API

export type ApiNumber = number | string


// CATEGORY, ALLERGEN OR DIETARY LABEL

export interface NamedItem {

  id: ApiNumber

  name: string

}


// ALLERGEN INFORMATION FROM BACKEND

export interface FoodAllergenDto {

  allergenId: ApiNumber

  presence: string

}


// FOOD DATA FROM BACKEND

export interface FoodDto {

  id: ApiNumber

  name: string

  imageUrl: string | null

  category: ApiNumber

  calories: ApiNumber

  protein: ApiNumber

  carbohydrates: ApiNumber

  fat: ApiNumber

  allergens: FoodAllergenDto[]

  dietaryLabels: ApiNumber[]

}


// FOOD SEARCH PARAMETERS

export interface FoodQuery {

  name?: string

  categoryId?: number

  dietId?: number

  offset?: number

  limit?: number

}


// SHARED FOOD CATALOGUES

export interface FoodCatalogues {

  categories: NamedItem[]

  allergens: NamedItem[]

  diets: NamedItem[]

}