import { useEffect, useState } from "react";
import { getValera, performAction } from "../services/api";

const actions = [
  { id: "work", name: "Пойти на работу", emoji: "💼" },
  { id: "nature", name: "Созерцать природу", emoji: "🌳" },
  { id: "wine", name: "Пить вино и смотреть сериал", emoji: "🍷" },
  { id: "bar", name: "Сходить в бар", emoji: "🍻" },
  { id: "marginals", name: "Выпить с маргиналами", emoji: "🤡" },
  { id: "sing", name: "Петь в метро", emoji: "🎤" },
  { id: "sleep", name: "Спать", emoji: "😴" },
];

export default function ValeraStats({ id, onBack }) {
  const [valera, setValera] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  async function loadValera() {
    try {
      setError("");
      const data = await getValera(id);
      setValera(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadValera();
  }, [id]);

  async function handleAction(action) {
    try {
      setError("");
      await performAction(id, action);
      await loadValera();
    } catch (err) {
      setError(err.message);
    }
  }

  if (loading) return <div className="container">Загрузка...</div>;

  if (!valera) {
    return (
      <div className="container">
        <p>{error || "Валера не найдена"}</p>
        <button onClick={onBack}>Назад</button>
      </div>
    );
  }

  const stats = [
    { name: "Здоровье", value: valera.health, min: 0, max: 100, emoji: "❤️" },
    { name: "Алкоголь", value: valera.alcohol, min: 0, max: 100, emoji: "🍷" },
    { name: "Жизнерадостность", value: valera.joy, min: -10, max: 10, emoji: "😊" },
    { name: "Усталость", value: valera.fatigue, min: 0, max: 100, emoji: "😴" },
  ];

  const canWork = valera.alcohol < 50 && valera.fatigue < 10;

  return (
    <div className="container">
      <button onClick={onBack}>← Назад к списку</button>

      <header className="stats-header">
        <h1>🍺 {valera.name || `Валера №${valera.id}`}</h1>
        <h2>💰 {valera.money}$</h2>
      </header>

      {error && <div className="error">{error}</div>}

      <section className="stats-panel">
        <h2>Характеристики</h2>

        {stats.map((stat) => {
          const percent =
            ((stat.value - stat.min) / (stat.max - stat.min)) * 100;

          return (
            <div className="stat" key={stat.name}>
              <div className="stat-label">
                <span>{stat.emoji} {stat.name}</span>
                <strong>{stat.value}</strong>
              </div>

              <div className="progress">
                <div
                  className="progress-fill"
                  style={{ width: `${percent}%` }}
                />
              </div>
            </div>
          );
        })}

        <div className="money-stat">
          💰 Деньги: {valera.money}$
        </div>
      </section>

      <section className="actions-panel">
        <h2>Действия Валеры</h2>

        <div className="actions-grid">
          {actions.map((action) => (
            <button
              key={action.id}
              disabled={action.id === "work" && !canWork}
              onClick={() => handleAction(action.id)}
              className="action-button"
            >
              {action.emoji} {action.name}
            </button>
          ))}
        </div>

        {!canWork && (
          <p className="warning">
            ⚠️ Валера слишком пьян или устал для работы!
          </p>
        )}
      </section>
    </div>
  );
}