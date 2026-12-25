import { useState } from "react";
import AuthPage from "./components/AuthPage";
import MovieCatalog from "./components/MovieCatalog";
import MyFavorites from "./components/MyFavorites";
import "./App.css";

function App() {
    const [user, setUser] = useState(() => {
        const savedUser = localStorage.getItem("user");
        return savedUser ? JSON.parse(savedUser) : null;
    });

    const [activePage, setActivePage] = useState("catalog");

    const handleLogout = () => {
        localStorage.removeItem("token");
        localStorage.removeItem("user");
        setUser(null);
    };

    if (!user) {
        return <AuthPage onLoginSuccess={setUser} />;
    }

    return (
        <div className="app">
            <header className="header">
                <h1>MovieTracker</h1>

                <div>
                    <span>
                        {user.username} ({user.role})
                    </span>

                    <button onClick={handleLogout}>
                        Выйти
                    </button>
                </div>
            </header>

            <main className="main-content">
                <nav className="navigation">
                    <button onClick={() => setActivePage("catalog")}>
                        Каталог
                    </button>

                    <button onClick={() => setActivePage("favorites")}>
                        Мой список
                    </button>
                </nav>

                {activePage === "catalog" ? (
                    <MovieCatalog user={user} />
                ) : (
                    <MyFavorites />
                )}
            </main>
        </div>
    );
}

export default App;
