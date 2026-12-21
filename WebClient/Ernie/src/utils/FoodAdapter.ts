import type {
  Food,
  FoodAllergen
} from '../types/Food'

import type {
  FoodDto,
  FoodCatalogues,
  NamedItem,
  ApiNumber
} from '../types/FoodApi'


// FIND NAME USING DATABASE ID

function findName(
  items: NamedItem[],
  id: ApiNumber
): string {

  const item = items.find(

    entry =>
      String(entry.id) === String(id)

  )


  if (!item) {

    throw new Error(
      `Unknown catalogue item: ${id}`
    )

  }


  return item.name

}


// CONVERT ALLERGEN PRESENCE

function convertPresence(
  presence: string
): FoodAllergen['status'] {

  const value = presence
    .trim()
    .toLowerCase()
    .replace(/[_-]/g, ' ')


  if (value === 'contains') {

    return 'contains'

  }


  if (
    value === 'may contain' ||
    value === 'maycontain'
  ) {

    return 'may contain'

  }


  throw new Error(
    `Unknown allergen presence: ${presence}`
  )

}


// CONVERT NUTRITIONAL VALUE

function toNutrient(
  value: ApiNumber
): number {

  const number = Number(value)


  if (

    !Number.isFinite(number) ||

    number < 0 ||

    String(value).trim() === ''

  ) {

    throw new Error(
      'Invalid nutritional value received.'
    )

  }


  return number

}


// CONVERT BACKEND FOOD INTO FRONTEND FOOD

export function adaptFood(

  dto: FoodDto,

  catalogues: FoodCatalogues

): Food {


  const id = Number(dto.id)


  if (!Number.isSafeInteger(id) || id <= 0) {

    throw new Error(
      'Invalid or unsupported food ID.'
    )

  }


  return {

    id,

    name: dto.name,

    category: findName(
      catalogues.categories,
      dto.category
    ),

    calories: toNutrient(dto.calories),

    protein: toNutrient(dto.protein),

    carbohydrates: toNutrient(dto.carbohydrates),

    fat: toNutrient(dto.fat),

    ...(dto.imageUrl
      ? { imageUrl: dto.imageUrl }
      : {}),


    allergens: dto.allergens.map(allergen => ({

      name: findName(
        catalogues.allergens,
        allergen.allergenId
      ),

      status: convertPresence(
        allergen.presence
      )

    })),


    dietaryLabels: dto.dietaryLabels.map(
      dietId => findName(
        catalogues.diets,
        dietId
      )
    )

  }

}