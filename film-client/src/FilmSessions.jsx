import { useState, useEffect } from "react";
import { request, formatDate, timeZone } from "./api";

function FilmSessions({ film, onClose }) {
    const [sessions, setSessions] = useState(null);
    const [error, setError] = useState("");

    useEffect(() => {
        request("/MovieSession?movieId=" + film.id)
            .then(setSessions)
            .catch((e) => setError(e.message));
    }, [film.id]);

    return (
        <div className="modal" onClick={onClose}>
            <div className="modal-box" onClick={(e) => e.stopPropagation()}>
                <h2>{film.title}</h2>
                <p>{film.description}</p>
                <h3>Майбутні сеанси ({timeZone})</h3>
                {error && <p className="error">{error}</p>}
                {!sessions && !error && <p>Завантаження…</p>}
                {sessions?.length === 0 && <p>Сеансів поки немає</p>}
                {sessions?.map((s) => (
                    <p key={s.id}>
                        {formatDate(s.startsAt)} · {s.hallName} · {s.price} грн · місць: {s.availableSeats}
                    </p>
                ))}
                <button onClick={onClose}>Закрити</button>
            </div>
        </div>
    );
}

export default FilmSessions;