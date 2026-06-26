const BASE_URL = "http://localhost:5209/api";

// GET sa dodatnom putanjom (npr. Predmet/vratiSvePredmete)
async function apiGet(path) {
  const res = await fetch(`${BASE_URL}/${path}`);
  if (!res.ok) throw new Error(`GET ${path} failed: ${res.status}`);
  return await res.json();
}

// POST sa dodatnom putanjom
async function apiPost(path, data) {
  const res = await fetch(`${BASE_URL}/${path}`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data)
  });
  if (!res.ok) throw new Error(`POST ${path} failed: ${res.status}`);
}

// PUT sa dodatnom putanjom
async function apiPut(path, data) {
  const res = await fetch(`${BASE_URL}/${path}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data)
  });
  if (!res.ok) throw new Error(`PUT ${path} failed: ${res.status}`);
}

// DELETE sa dodatnom putanjom
async function apiDelete(path) {
  const res = await fetch(`${BASE_URL}/${path}`, { method: "DELETE" });
  if (!res.ok) throw new Error(`DELETE ${path} failed: ${res.status}`);
}