import { useState } from 'react'
import type { ReactNode } from 'react'

import { AuthContext } from './AuthContext'

import {
  login,
  register,
  logout,
  getCurrentUser
} from '../services/authService'

import type {
  LoginCredentials,
  CurrentUser,
  AuthResponse
} from '../types/Auth'


interface AuthProviderProps {

  children: ReactNode

}


function AuthProvider({
  children
}: AuthProviderProps) {


  const [user, setUser] =
    useState<CurrentUser | null>(null)

  const [session, setSession] =
    useState<AuthResponse | null>(null)


  // COMPLETE AUTHENTICATION

  async function completeAuthentication(
    response: AuthResponse
  ) {

    if (!response.access_token) {

      throw new Error(
        'No authentication token was received.'
      )

    }


    const currentUser = await getCurrentUser(
      response.access_token
    )


    setSession(response)

    setUser(currentUser)

  }


  // LOGIN

  async function signIn(
    credentials: LoginCredentials
  ) {

    const response = await login(credentials)

    await completeAuthentication(response)

  }


  // REGISTER

  async function signUp(
    credentials: LoginCredentials
  ): Promise<boolean> {

    const response = await register(credentials)


    // REGISTRATION REQUIRES EMAIL CONFIRMATION

    if (!response.access_token) {

      return false

    }


    // REGISTRATION CREATED A SESSION

    await completeAuthentication(response)

    return true

  }


  // LOGOUT

  async function signOut() {

    const token = session?.access_token


    setUser(null)

    setSession(null)


    if (token) {

      await logout(token)

    }

  }


  return (

    <AuthContext.Provider
      value={{

        user,

        accessToken:
          session?.access_token ?? null,

        isAuthenticated:
          user !== null && !!session?.access_token,

        signIn,

        signUp,

        signOut

      }}
    >

      {children}

    </AuthContext.Provider>

  )

}

export default AuthProvider