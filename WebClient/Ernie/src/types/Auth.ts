export interface LoginCredentials {

  email: string
  password: string

}


export interface AuthResponse {

  access_token?: string
  refresh_token?: string
  expires_in?: number
  token_type?: string

  user?: {
    id: string
    email?: string
  }

  id?: string
  email?: string

}


export interface CurrentUser {

  userId: string
  email: string
  role: string | number

}