
import { useEffect, useState } from "react";
import api from "../services/api";
import MovieDetails from "./MovieDetails";

function MovieCatalog() {
    const [movies, setMovies] = useState([]);
    const [favorites, setFavorites] = useState([]);

    const [selectedMovie, setSelectedMovie] = useState(null);

    const [search, setSearch] = useState("");
    const [selectedGenre, setSelectedGenre] = useState("All");
    const [selectedType, setSelectedType] = useState("All");

    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    const fetchData = async () => {
        try {
            const [moviesResponse, favoritesResponse] =
                await Promise.all([
                    api.get("/movies"),
                    api.get("/favorites")
                ]);

            setMovies(moviesResponse.data);
            setFavorites(favoritesResponse.data);
        } catch (err) {
            setError("Не удалось загрузить данные");
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchData();
    }, []);

    const toggleFavorite = async (movieId) => {
        const favorite = favorites.find(
            item => item.movieId === movieId
        );

        try {
            if (favorite) {
                await api.delete(`/favorites/${favorite.id}`);

                setFavorites(prev =>
                    prev.filter(item => item.id !== favorite.id)
                );
            } else {
                await api.post("/favorites", { movieId });

                const response = await api.get("/favorites");
                setFavorites(response.data);
            }
        } catch (err) {
            if (err.response?.status === 409) {
                const response = await api.get("/favorites");
                setFavorites(response.data);
            } else {
                alert("Не удалось изменить список");
            }
        }
    };

    const genres = [
        ...new Set(movies.map(movie => movie.genre).filter(Boolean))
    ];

    const filteredMovies = movies.filter(movie => {
        const matchesSearch = movie.title
            .toLowerCase()
            .includes(search.toLowerCase());

        const matchesGenre =
            selectedGenre === "All" ||
            movie.genre === selectedGenre;

        const matchesType =
            selectedType === "All" ||
            movie.type === selectedType;

        return matchesSearch && matchesGenre && matchesType;
    });

    if (loading) {
        return <p>Загрузка каталога...</p>;
    }

    if (error) {
        return <p>{error}</p>;
    }

    // Если выбран фильм, показываем его подробную страницу
    if (selectedMovie) {
        const isFavorite = favorites.some(
            item => item.movieId === selectedMovie.id
        );

        return (
            <MovieDetails
                movie={selectedMovie}
                isFavorite={isFavorite}
                onToggleFavorite={toggleFavorite}
                onBack={() => setSelectedMovie(null)}
            />
        );
    }

    return (
        <section className="catalog">
            <h2>Каталог фильмов и сериалов</h2>

            <div className="catalog-filters">
                <input
                    type="text"
                    placeholder="Поиск по названию..."
                    value={search}
                    onChange={e => setSearch(e.target.value)}
                />

                <select
                    value={selectedGenre}
                    onChange={e => setSelectedGenre(e.target.value)}
                >
                    <option value="All">Все жанры</option>

                    {genres.map(genre => (
                        <option key={genre} value={genre}>
                            {genre}
                        </option>
                    ))}
                </select>

                <select
                    value={selectedType}
                    onChange={e => setSelectedType(e.target.value)}
                >
                    <option value="All">Все типы</option>
                    <option value="Movie">Фильмы</option>
                    <option value="Series">Сериалы</option>
                </select>

                <button
                    onClick={() => {
                        setSearch("");
                        setSelectedGenre("All");
                        setSelectedType("All");
                    }}
                >
                    Сбросить
                </button>
            </div>

            {filteredMovies.length === 0 ? (
                <p>Фильмы не найдены.</p>
            ) : (
                <div className="movie-grid">
                    {filteredMovies.map(movie => {
                        const isFavorite = favorites.some(
                            item => item.movieId === movie.id
                        );

                        return (
                            <div
                                className="movie-card"
                                key={movie.id}
                                onClick={() => setSelectedMovie(movie)}
                                role="button"
                                tabIndex={0}
                                onKeyDown={e => {
                                    if (e.key === "Enter") {
                                        setSelectedMovie(movie);
                                    }
                                }}
                            >
                                <button
                                    className={`favorite-star ${
                                        isFavorite ? "active" : ""
                                    }`}
                                    onClick={e => {
                                        e.stopPropagation();
                                        toggleFavorite(movie.id);
                                    }}
                                    title={
                                        isFavorite
                                            ? "Удалить из моего списка"
                                            : "Добавить в мой список"
                                    }
                                >
                                    {isFavorite ? "★" : "☆"}
                                </button>

                                {movie.posterUrl && (
                                    <img
                                        src={movie.posterUrl}
                                        alt={movie.title}
                                    />
                                )}

                                <h3>{movie.title}</h3>
                                <p>{movie.releaseYear}</p>
                                <p>{movie.genre}</p>
                                <p>
                                    {movie.type === "Series"
                                        ? "Сериал"
                                        : "Фильм"}
                                </p>

                                <p className="movie-description">
                                    {movie.description}
                                </p>
                            </div>
                        );
                    })}
                </div>
            )}
        </section>
    );
}

export default MovieCatalog;
