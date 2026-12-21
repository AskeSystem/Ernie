import { useState } from 'react'

import type { FormEvent } from 'react'

import {
  Link,
  useNavigate,
  Navigate
} from 'react-router-dom'

import { useAuth } from '../context/AuthContext'

import './AuthPage.css'


interface AuthPageProps {

  mode: 'login' | 'register'

}


function AuthPage({ mode }: AuthPageProps) {


  const {
    signIn,
    signUp,
    isAuthenticated
  } = useAuth()


  const navigate = useNavigate()

  const isRegister = mode === 'register'


  const [email, setEmail] =
    useState('')

  const [password, setPassword] =
    useState('')

  const [confirmPassword, setConfirmPassword] =
    useState('')

  const [error, setError] =
    useState('')

  const [success, setSuccess] =
    useState('')

  const [loading, setLoading] =
    useState(false)


  // HANDLE FORM SUBMISSION

  async function handleSubmit(
    event: FormEvent<HTMLFormElement>
  ) {

    event.preventDefault()

    setError('')

    setSuccess('')


    if (
      isRegister &&
      password !== confirmPassword
    ) {

      setError('Passwords do not match.')

      return

    }


    setLoading(true)


    try {

      const credentials = {

        email: email.trim(),

        password

      }


      if (isRegister) {

        const authenticated = await signUp(
          credentials
        )


        if (authenticated) {

          navigate('/')

        } else {

          setSuccess(
            'Registration completed. Check your email before signing in.'
          )

          setPassword('')

          setConfirmPassword('')

        }

      } else {

        await signIn(credentials)

        navigate('/')

      }

    } catch (error) {

      setError(

        error instanceof Error

          ? error.message

          : 'Something went wrong.'

      )

    } finally {

      setLoading(false)

    }

  }


  if (isAuthenticated) {

    return <Navigate to="/" replace />

  }


  return (

    <main className="auth-page">

      <div className="auth-card">

        <h1>

          {isRegister
            ? 'Create your account'
            : 'Welcome back!'}

        </h1>


        <p className="auth-description">

          {isRegister

            ? 'Start organising your meals with Ernie.'

            : 'Log in to your Ernie account.'}

        </p>


        <form
          className="auth-form"
          onSubmit={handleSubmit}
        >

          <label htmlFor="email">

            Email address

          </label>

          <input
            id="email"
            type="email"
            autoComplete="email"
            maxLength={128}
            value={email}
            onChange={event =>
              setEmail(event.target.value)
            }
            required
          />


          <label htmlFor="password">

            Password

          </label>

          <input
            id="password"
            type="password"
            autoComplete={
              isRegister
                ? 'new-password'
                : 'current-password'
            }
            value={password}
            onChange={event =>
              setPassword(event.target.value)
            }
            required
          />


          {isRegister && (

            <>

              <label htmlFor="confirm-password">

                Confirm password

              </label>

              <input
                id="confirm-password"
                type="password"
                autoComplete="new-password"
                value={confirmPassword}
                onChange={event =>
                  setConfirmPassword(
                    event.target.value
                  )
                }
                required
              />

            </>

          )}


          {error && (

            <p
              className="auth-error"
              role="alert"
            >
              {error}
            </p>

          )}


          {success && (

            <p
              className="auth-success"
              role="status"
            >
              {success}
            </p>

          )}


          <button
            className="auth-button"
            type="submit"
            disabled={loading}
          >

            {loading

              ? 'Please wait...'

              : isRegister

                ? 'Create account'

                : 'Log in'}

          </button>

        </form>


        <p className="auth-switch">

          {isRegister ? (

            <>

              Already have an account?

              {' '}

              <Link to="/login">
                Log in
              </Link>

            </>

          ) : (

            <>

              Don't have an account?

              {' '}

              <Link to="/register">
                Register
              </Link>

            </>

          )}

        </p>

      </div>

    </main>

  )

}

export default AuthPage