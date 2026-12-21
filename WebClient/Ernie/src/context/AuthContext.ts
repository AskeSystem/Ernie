import { createContext, useContext } from 'react'

import type {
  CurrentUser,
  LoginCredentials
} from '../types/Auth'


interface AuthContextType {

  user: CurrentUser | null

  accessToken: string | null

  isAuthenticated: boolean

  signIn: (
    credentials: LoginCredentials
  ) => Promise<void>

  signUp: (
    credentials: LoginCredentials
  ) => Promise<boolean>

  signOut: () => Promise<void>

}


export const AuthContext =
  createContext<AuthContextType | null>(null)


// ACCESS AUTHENTICATION FROM OTHER COMPONENTS

export function useAuth() {

  const context = useContext(AuthContext)

  if (!context) {

    throw new Error(
      'useAuth must be used inside AuthProvider'
    )

  }

  return context

}