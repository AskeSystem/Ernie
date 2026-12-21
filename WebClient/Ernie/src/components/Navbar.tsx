import {
  NavLink,
  useNavigate
} from 'react-router-dom'

import { useAuth } from '../context/AuthContext'

import './Navbar.css'


function Navbar() {


  const {
    user,
    isAuthenticated,
    signOut
  } = useAuth()


  const navigate = useNavigate()


  async function handleLogout() {

    try {

      await signOut()

    } catch {

      window.alert(
        'Your local session was cleared, but the server logout could not be completed.'
      )

    } finally {

      navigate('/login')

    }

  }


  return (

    <header className="navbar">

      <div className="navbar-content">

        <NavLink to="/" className="brand">

          ernie<span>.</span>

        </NavLink>


        <nav className="nav-links">

          <NavLink to="/" end>
            Home
          </NavLink>

          <NavLink to="/foods">
            Foods
          </NavLink>

          <NavLink to="/recipes">
            Recipes
          </NavLink>

          <NavLink to="/meal-planner">
            Meal Planner
          </NavLink>

          <NavLink to="/profile">
            Profile
          </NavLink>


          {isAuthenticated ? (

            <>

              <span className="nav-user">

                {user?.email}

              </span>


              <button
                className="nav-auth-button"
                onClick={handleLogout}
              >

                Log out

              </button>

            </>

          ) : (

            <>

              <NavLink to="/login">

                Log in

              </NavLink>


              <NavLink
                to="/register"
                className="nav-register"
              >

                Register

              </NavLink>

            </>

          )}

        </nav>

      </div>

      <div className="navbar-stripes"></div>

    </header>

  )

}

export default Navbar