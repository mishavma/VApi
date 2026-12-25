function MovieDetails({ movie, isFavorite, onToggleFavorite, onBack }) {
    return (
        <section className="movie-details">
            <button className="back-button" onClick={onBack}>
                ← Назад в каталог
            </button>

            <div className="movie-details-content">
                <div className="movie-details-poster">
                    {movie.posterUrl ? (
                        <img src={movie.posterUrl} alt={movie.title} />
                    ) : (
                        <div className="poster-placeholder">
                            Нет постера
                        </div>
                    )}
                </div>

                <div className="movie-details-info">
                    <h2>{movie.title}</h2>

                    <div className="movie-details-meta">
                        <span>{movie.releaseYear}</span>
                        <span>{movie.genre}</span>
                        <span>
                            {movie.type === "Series" ? "Сериал" : "Фильм"}
                        </span>
                        {movie.seasons && (
                            <span>Сезонов: {movie.seasons}</span>
                        )}
                    </div>

                    <h3>Описание</h3>
                    <p className="movie-full-description">
                        {movie.description || "Описание отсутствует."}
                    </p>

                    <button
                        className={`details-favorite-button ${
                            isFavorite ? "active" : ""
                        }`}
                        onClick={() => onToggleFavorite(movie.id)}
                    >
                        {isFavorite ? "★ В моём списке" : "☆ Добавить в мой список"}
                    </button>
                </div>
            </div>
        </section>
    );
}

export default MovieDetails;
