export class ApiError extends Error {

  status: number

  constructor(status: number, message: string) {

    super(message)

    this.name = 'ApiError'
    this.status = status

  }

}


// SEND REQUEST TO BACKEND

export async function apiRequest<T>(
  endpoint: string,
  options: RequestInit = {},
  token?: string
): Promise<T> {

  const headers = new Headers(options.headers)

  // SEND JSON DATA

  if (options.body && !headers.has('Content-Type')) {

    headers.set(
      'Content-Type',
      'application/json'
    )

  }


  // INCLUDE AUTHENTICATION TOKEN

  if (token) {

    headers.set(
      'Authorization',
      `Bearer ${token}`
    )

  }


  // SEND REQUEST

  const response = await fetch(endpoint, {

    ...options,
    headers

  })


  // HANDLE ERRORS

  if (!response.ok) {

    let message = 'The request could not be completed.'

    switch (response.status) {

      case 400:
        message = 'Please check the information you entered.'
        break

      case 401:
        message = 'Authentication failed or login is required.'
        break

      case 403:
        message = 'You do not have permission to perform this action.'
        break

      case 404:
        message = 'The requested information was not found.'
        break

      case 409:
        message = 'The request conflicts with existing data.'
        break

      case 429:
        message = 'Too many requests. Please try again later.'
        break

      case 503:
        message = 'The server is temporarily unavailable.'
        break

    }

    throw new ApiError(
      response.status,
      message
    )

  }


  // HANDLE EMPTY RESPONSES

  const data = await response.text()

  if (!data) {

    return undefined as T

  }


  // HANDLE JSON RESPONSES

  const contentType =
    response.headers.get('Content-Type') ?? ''

  if (contentType.includes('json')) {

    return JSON.parse(data) as T

  }

  return data as T

}