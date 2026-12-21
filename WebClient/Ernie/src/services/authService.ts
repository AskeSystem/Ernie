import { apiRequest } from './api'

import type {
  LoginCredentials,
  AuthResponse,
  CurrentUser
} from '../types/Auth'


// LOG IN

export function login(
  credentials: LoginCredentials
): Promise<AuthResponse> {

  return apiRequest<AuthResponse>(
    '/api/auth/login',
    {
      method: 'POST',
      body: JSON.stringify(credentials)
    }
  )

}


// REGISTER

export function register(
  credentials: LoginCredentials
): Promise<AuthResponse> {

  return apiRequest<AuthResponse>(
    '/api/auth/register',
    {
      method: 'POST',
      body: JSON.stringify(credentials)
    }
  )

}


// GET CURRENT USER

export function getCurrentUser(
  token: string
): Promise<CurrentUser> {

  return apiRequest<CurrentUser>(
    '/api/me',
    {
      method: 'GET'
    },
    token
  )

}


// REFRESH AUTHENTICATION TOKEN

export function refreshSession(
  refreshToken: string
): Promise<AuthResponse> {

  return apiRequest<AuthResponse>(
    '/api/auth/refresh',
    {
      method: 'POST',
      body: JSON.stringify({
        refreshToken
      })
    }
  )

}


// LOG OUT

export function logout(
  token: string
): Promise<void> {

  return apiRequest<void>(
    '/api/auth/logout',
    {
      method: 'POST'
    },
    token
  )

}