import { NavLink } from 'react-router-dom'
import './Navbar.css'

function Navbar() {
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

                </nav>

            </div>

            <div className="navbar-stripes"></div>

        </header>
    )
}

export default Navbar