
import { useEffect, useState } from "react";
import api from "../services/api";

function MyFavorites() {
    const [favorites, setFavorites] = useState([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        fetchFavorites();
    }, []);

    const fetchFavorites = async () => {
        try {
            const response = await api.get("/favorites");
            setFavorites(response.data);
        } catch (err) {
            alert("Не удалось загрузить ваш список");
        } finally {
            setLoading(false);
        }
    };

    const updateFavorite = async (favorite) => {
        try {
            await api.put(`/favorites/${favorite.id}`, {
                status: favorite.status,
                rating: favorite.rating,
                notes: favorite.notes
            });

            alert("Изменения сохранены");
        } catch (err) {
            alert("Не удалось сохранить изменения");
        }
    };

    const deleteFavorite = async (id) => {
        try {
            await api.delete(`/favorites/${id}`);

            setFavorites(prev =>
                prev.filter(f => f.id !== id)
            );
        } catch (err) {
            alert("Не удалось удалить фильм");
        }
    };

    const changeFavorite = (id, field, value) => {
        setFavorites(prev =>
            prev.map(f =>
                f.id === id
                    ? { ...f, [field]: value }
                    : f
            )
        );
    };

    if (loading) {
        return <p>Загрузка вашего списка...</p>;
    }

    return (
        <section className="favorites-page">
            <h2>Мой список</h2>

            {favorites.length === 0 ? (
                <p>Ваш список пока пуст. Добавьте фильмы из каталога!</p>
            ) : (
                <div className="favorites-list">
                    {favorites.map(favorite => (
                        <div className="favorite-item" key={favorite.id}>
                            <div className="favorite-info">
                                <h3>{favorite.movie.title}</h3>
                                <p>{favorite.movie.releaseYear}</p>
                                <p>{favorite.movie.genre}</p>
                            </div>

                            <div className="favorite-controls">
                                <label>Статус просмотра</label>

                                <select
                                    value={favorite.status}
                                    onChange={e =>
                                        changeFavorite(
                                            favorite.id,
                                            "status",
                                            e.target.value
                                        )
                                    }
                                >
                                    <option value="WantToWatch">
                                        Хочу посмотреть
                                    </option>
                                    <option value="Watching">
                                        Смотрю
                                    </option>
                                    <option value="Watched">
                                        Просмотрено
                                    </option>
                                    <option value="OnHold">
                                        Отложено
                                    </option>
                                </select>

                                <label>Оценка</label>

                                <select
                                    value={favorite.rating ?? ""}
                                    onChange={e =>
                                        changeFavorite(
                                            favorite.id,
                                            "rating",
                                            e.target.value === ""
                                                ? null
                                                : Number(e.target.value)
                                        )
                                    }
                                >
                                    <option value="">Без оценки</option>

                                    {Array.from(
                                        { length: 10 },
                                        (_, i) => i + 1
                                    ).map(rating => (
                                        <option key={rating} value={rating}>
                                            {rating}/10
                                        </option>
                                    ))}
                                </select>

                                <label>Заметка</label>

                                <textarea
                                    value={favorite.notes ?? ""}
                                    onChange={e =>
                                        changeFavorite(
                                            favorite.id,
                                            "notes",
                                            e.target.value
                                        )
                                    }
                                    placeholder="Ваши впечатления..."
                                />

                                <button
                                    onClick={() =>
                                        updateFavorite(favorite)
                                    }
                                >
                                    Сохранить
                                </button>

                                <button
                                    className="delete-button"
                                    onClick={() =>
                                        deleteFavorite(favorite.id)
                                    }
                                >
                                    Удалить из списка
                                </button>
                            </div>
                        </div>
                    ))}
                </div>
            )}
        </section>
    );
}

export default MyFavorites;
