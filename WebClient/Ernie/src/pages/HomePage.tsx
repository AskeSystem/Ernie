import { Link } from "react-router-dom";

function HomePage() {
    return (
        <main className="page-container">
            <section className="home-hero">

                <div className="hero-text">
                    <span className="page-label">
                        GOOD FOOD. GOOD MOOD.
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
                </div>

                <div className="hero-image">
                    <img src="/ernie.png" alt="Ernie mascot" />
                </div>

            </section>
        </main>
    );
}

export default HomePage;