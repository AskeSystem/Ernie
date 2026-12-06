import { Link } from 'react-router-dom'

function HomePage() {
    return (
        <main className="page-container">

            <section className="home-hero">

                <span className="page-label">
                    I can't hear you, I have a banana in my ear
                </span>

                <h1>Welcome to Ernie!</h1>

                <p>
                    Discover delicious recipes, explore ingredients
                    and make meal planning a little more fun.
                </p>

                <div className="hero-actions">

                    <Link to="/foods" className="primary-button">
                        Explore foods
                    </Link>

                    <Link to="/recipes" className="secondary-button">
                        Browse recipes
                    </Link>

                </div>

            </section>

        </main>
    )
}

export default HomePage