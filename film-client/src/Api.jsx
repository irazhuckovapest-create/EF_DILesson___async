export const API = "https://localhost:7150/api";

export async function request(path, method = "GET", body) {
    let response;
    try {
        response = await fetch(API + path, {
            method,
            headers: body ? { "Content-Type": "application/json" } : undefined,
            body: body ? JSON.stringify(body) : undefined,
        });
    } catch {
        throw new Error("Сервер недоступний");
    }
    if (response.status === 204) return null;
    const data = await response.json().catch(() => null);
    if (!response.ok) {
        const list = Array.isArray(data)
            ? data.map((e) => e.errorMessage)
            : Object.values(data?.errors ?? {}).flat();
        throw new Error(list.join(". ") || "Помилка запиту");
    }
    return data;
}

export const formatDate = (iso) =>
    new Date(iso).toLocaleString("uk-UA", { dateStyle: "medium", timeStyle: "short" });

export const timeZone = Intl.DateTimeFormat().resolvedOptions().timeZone;