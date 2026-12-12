import { useState, useEffect } from "react";
import { request, formatDate, timeZone } from "./api";

const emptyForm = { movieId: "", startsAt: "", hallName: "", price: "", availableSeats: "" };

// дата из API -> значение для поля datetime-local
function toInput(iso) {
    const d = new Date(iso);
    return new Date(d - d.getTimezoneOffset() * 60000).toISOString().slice(0, 16);
}

function Schedule({ onBack }) {
    const [sessions, setSessions] = useState([]);
    const [films, setFilms] = useState([]);
    const [date, setDate] = useState("");
    const [maxPrice, setMaxPrice] = useState("");
    const [form, setForm] = useState(emptyForm);
    const [editingId, setEditingId] = useState(null);
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");

    async function load(day = date, price = maxPrice) {
        setLoading(true);
        const query = new URLSearchParams();
        if (day) {
            const from = new Date(day + "T00:00");
            const to = new Date(from);
            to.setDate(to.getDate() + 1);
            query.set("from", from.toISOString());
            query.set("to", to.toISOString());
        }
        if (price !== "") query.set("maxPrice", price);
        try {
            setSessions(await request("/MovieSession?" + query));
        } catch (e) {
            setError(e.message);
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        load();
        request("/Film").then(setFilms).catch((e) => setError(e.message));
    }, []);

    const change = (e) => setForm({ ...form, [e.target.name]: e.target.value });

    function resetForm() {
        setForm(emptyForm);
        setEditingId(null);
    }

    function startEdit(s) {
        setEditingId(s.id);
        setForm({
            movieId: s.movieId,
            startsAt: toInput(s.startsAt),
            hallName: s.hallName,
            price: s.price,
            availableSeats: s.availableSeats,
        });
        setError("");
        setMessage("");
    }

    // общая обёртка для сохранения и удаления
    async function run(action, successText) {
        setSaving(true);
        setError("");
        setMessage("");
        try {
            await action();
            setMessage(successText);
            await load();
        } catch (e) {
            setError(e.message);
        } finally {
            setSaving(false);
        }
    }

    function save() {
        if (Object.values(form).some((v) => v === "")) {
            setError("Заповніть усі поля");
            return;
        }
        const body = {
            movieId: Number(form.movieId),
            startsAt: new Date(form.startsAt).toISOString(),
            hallName: form.hallName,
            price: Number(form.price),
            availableSeats: Number(form.availableSeats),
        };
        run(async () => {
            if (editingId) await request("/MovieSession/" + editingId, "PUT", body);
            else await request("/MovieSession", "POST", body);
            resetForm();
        }, editingId ? "Сеанс змінено" : "Сеанс створено");
    }

    function remove(id) {
        if (!window.confirm("Видалити сеанс?")) return;
        run(async () => {
            await request("/MovieSession/" + id, "DELETE");
            if (id === editingId) resetForm();
        }, "Сеанс видалено");
    }

    return (
        <div className="films-page">
            <header className="top">
                <h1>Кіноафіша</h1>
                <button onClick={onBack}>← До фільмів</button>
            </header>
            <p>Час вказано за часовим поясом: {timeZone}</p>

            <section className="search-panel">
                <h3>Фільтри</h3>
                <div className="search-grid">
                    <input type="date" value={date} onChange={(e) => setDate(e.target.value)} />
                    <input type="number" min="0" placeholder="Максимальна ціна"
                        value={maxPrice} onChange={(e) => setMaxPrice(e.target.value)} />
                </div>
                <div className="search-actions">
                    <button onClick={() => { setError(""); load(); }}>Шукати</button>
                    <button className="logout-btn"
                        onClick={() => { setDate(""); setMaxPrice(""); load("", ""); }}>
                        Скинути
                    </button>
                </div>
            </section>

            <div className="add-form">
                <h3>{editingId ? "Редагування сеансу" : "Новий сеанс"}</h3>
                <select name="movieId" value={form.movieId} onChange={change}>
                    <option value="">Оберіть фільм</option>
                    {films.map((f) => <option key={f.id} value={f.id}>{f.title}</option>)}
                </select>
                <input type="datetime-local" name="startsAt" value={form.startsAt} onChange={change} />
                <input name="hallName" placeholder="Зал" value={form.hallName} onChange={change} />
                <div className="form-row">
                    <input type="number" name="price" placeholder="Ціна, грн" value={form.price} onChange={change} />
                    <input type="number" name="availableSeats" placeholder="Вільні місця"
                        value={form.availableSeats} onChange={change} />
                </div>
                <button onClick={save} disabled={saving}>{saving ? "Зберігаємо…" : "Зберегти"}</button>
                {editingId && <button className="logout-btn" onClick={resetForm}>Скасувати</button>}
            </div>

            {error && <p className="error">{error}</p>}
            {message && <p className="success">{message}</p>}
            {loading && <p>Завантаження…</p>}
            {!loading && sessions.length === 0 && <p className="empty">Сеансів не знайдено</p>}

            {sessions.map((s) => (
                <div className="session-row" key={s.id}>
                    <div>
                        <strong>{s.movieTitle}</strong>
                        <div>{formatDate(s.startsAt)} · {s.hallName} · {s.price} грн · місць: {s.availableSeats}</div>
                    </div>
                    <div>
                        <button onClick={() => startEdit(s)}>Редагувати</button>
                        <button className="remove-btn" disabled={saving} onClick={() => remove(s.id)}>Видалити</button>
                    </div>
                </div>
            ))}
        </div>
    );
}

export default Schedule;