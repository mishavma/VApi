import { useState } from "react";
import api from "../services/api";

function AuthPage({ onLoginSuccess }) {
    const [isRegister, setIsRegister] = useState(false);

    const [email, setEmail] = useState("");
    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");

    const [error, setError] = useState("");
    const [loading, setLoading] = useState(false);

    const handleSubmit = async (e) => {
        e.preventDefault();

        setError("");
        setLoading(true);

        try {
            let response;

            if (isRegister) {
                response = await api.post("/auth/register", {
                    email,
                    username,
                    password
                });
            } else {
                response = await api.post("/auth/login", {
                    login: email,
                    password
                });
            }

            const user = response.data;

            localStorage.setItem("token", user.token);
            localStorage.setItem("user", JSON.stringify(user));

            onLoginSuccess(user);
        } catch (err) {
            setError(
                err.response?.data?.message ||
                "Не удалось выполнить запрос. Проверьте данные."
            );
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="auth-container">
            <form className="auth-form" onSubmit={handleSubmit}>
                <h1>MovieTracker</h1>

                <p className="auth-subtitle">
                    {isRegister
                        ? "Создайте аккаунт"
                        : "Войдите в свой аккаунт"}
                </p>

                {isRegister && (
                    <>
                        <input
                            type="email"
                            placeholder="Email"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            required
                        />

                        <input
                            type="text"
                            placeholder="Имя пользователя"
                            value={username}
                            onChange={(e) => setUsername(e.target.value)}
                            required
                        />
                    </>
                )}

                {!isRegister && (
                    <input
                        type="text"
                        placeholder="Email или имя пользователя"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        required
                    />
                )}

                <input
                    type="password"
                    placeholder="Пароль"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    required
                />

                {error && <p className="auth-error">{error}</p>}

                <button type="submit" disabled={loading}>
                    {loading
                        ? "Подождите..."
                        : isRegister
                            ? "Зарегистрироваться"
                            : "Войти"}
                </button>

                <p className="auth-switch">
                    {isRegister
                        ? "Уже есть аккаунт?"
                        : "Ещё нет аккаунта?"}

                    <span
                        onClick={() => {
                            setIsRegister(!isRegister);
                            setError("");
                        }}
                    >
                        {isRegister ? " Войти" : " Регистрация"}
                    </span>
                </p>
            </form>
        </div>
    );
}

export default AuthPage;
