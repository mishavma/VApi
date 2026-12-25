import { useEffect, useState } from "react";
import {
  getValeras,
  createValera,
} from "../services/api";

export default function ValeraList({ onSelect }) {
  const [valeras, setValeras] = useState([]);
  const [search, setSearch] = useState("");
  const [showForm, setShowForm] = useState(false);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const [form, setForm] = useState({
    name: "",
    health: 100,
    alcohol: 0,
    joy: 5,
    fatigue: 0,
    money: 500,
  });

  async function loadValeras() {
    try {
      setLoading(true);
      setError("");
      const data = await getValeras();
      setValeras(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadValeras();
  }, []);

  async function handleCreate(e) {
    e.preventDefault();

    try {
      await createValera({
        name: form.name,
        health: Number(form.health),
        alcohol: Number(form.alcohol),
        joy: Number(form.joy),
        fatigue: Number(form.fatigue),
        money: Number(form.money),
      });

      setForm({
        name: "",
        health: 100,
        alcohol: 0,
        joy: 5,
        fatigue: 0,
        money: 500,
      });

      setShowForm(false);
      await loadValeras();
    } catch (err) {
      setError(err.message);
    }
  }

  const filteredValeras = valeras.filter((valera) =>
    valera.name?.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <div className="container">
      <header className="header">
        <div>
          <h1>🍷 Маргинал Валера</h1>
          <p>Управляй судьбой своего Валеры</p>
        </div>

        <button onClick={() => setShowForm(!showForm)}>
          + Создать Валеру
        </button>
      </header>

      {error && <div className="error">{error}</div>}

      {showForm && (
        <form className="create-form" onSubmit={handleCreate}>
          <h2>Создание нового Валеры</h2>

          <label>Имя</label>
          <input
            required
            value={form.name}
            onChange={(e) =>
              setForm({ ...form, name: e.target.value })
            }
            placeholder="Например, Валера"
          />

          {[
            ["health", "Здоровье", 0, 100],
            ["alcohol", "Алкоголь", 0, 100],
            ["joy", "Жизнерадостность", -10, 10],
            ["fatigue", "Усталость", 0, 100],
            ["money", "Деньги", 0, 100000],
          ].map(([key, label, min, max]) => (
            <div key={key}>
              <label>{label}</label>
              <input
                type="number"
                min={min}
                max={max}
                value={form[key]}
                onChange={(e) =>
                  setForm({ ...form, [key]: e.target.value })
                }
                required
              />
            </div>
          ))}

          <button type="submit">Создать</button>
          <button
            type="button"
            className="secondary"
            onClick={() => setShowForm(false)}
          >
            Отмена
          </button>
        </form>
      )}

      <div className="search">
        <input
          placeholder="🔍 Поиск Валеры по имени..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
      </div>

      <h2>Список Валер</h2>

      {loading ? (
        <p>Загрузка...</p>
      ) : filteredValeras.length === 0 ? (
        <p>Валеры не найдены.</p>
      ) : (
        <div className="valera-grid">
          {filteredValeras.map((valera) => (
            <div
              className="valera-card"
              key={valera.id}
              onClick={() => onSelect(valera.id)}
            >
              <div className="avatar">🍺</div>
              <h3>{valera.name}</h3>
              <p>❤️ Здоровье: {valera.health}</p>
              <p>🍷 Алкоголь: {valera.alcohol}</p>
              <p>💰 Деньги: {valera.money}$</p>
              <button>Посмотреть состояние →</button>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}