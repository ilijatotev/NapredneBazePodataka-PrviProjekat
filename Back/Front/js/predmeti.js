let _predmetiCache = [];

function renderPredmete(predmeti) {
  const tbody = document.getElementById("predmetTable");
  tbody.innerHTML = "";

  if (!predmeti || predmeti.length === 0) {
    tbody.innerHTML = "<tr><td colspan='9'>Nema rezultata za izabrani filter.</td></tr>";
    return;
  }

  predmeti.forEach(p => {
    const id = p.id ?? p.Id;

    const ime = p.ime ?? p.Ime ?? "";
    const semestar = p.semestar ?? p.Semestar ?? "";
    const tip = p.tip ?? p.Tip ?? "";
    const godina = p.godina ?? p.Godina ?? "";
    const espb= p.espb ?? p.Espb ?? "";
    const difficulty = p.difficulty ?? p.Difficulty ?? "";

    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${id ?? ""}</td>
      <td>${ime}</td>
      <td>${semestar}</td>
      <td>${tip}</td>
      <td>${godina}</td>
      <td>${espb}</td>
      <td>${difficulty}</td>

      <td>
        <button type="button" onclick="openEdit(${id})">✏️</button>
      </td>
      <td>
        <button type="button" onclick="obrisiPredmet(${id})">🗑️</button>
      </td>
    `;
    tbody.appendChild(tr);
  });
}

document.addEventListener("DOMContentLoaded", () => {
  const tbody = document.getElementById("predmetTable");
  tbody.innerHTML = "<tr><td colspan='9'>Izaberi filtere i klikni Filtriraj.</td></tr>";
  _studentiCache = [];
});

async function dodajPredmet(e) {
  if (e) e.preventDefault();

  const msgDiv = document.getElementById("predmetMsg");

  const imeEl = document.getElementById("ime");
  const semEl = document.getElementById("semestar");
  const tipEl = document.getElementById("tip");
  const godEl = document.getElementById("godina");
  const espbEl = document.getElementById("espb");
  const diffEl = document.getElementById("difficulty");

  const predmet = {
    ime: imeEl.value.trim(),
    semestar: parseInt(semEl.value, 10),
    tip: tipEl.value.trim(),
    godina: parseInt(godEl.value, 10),
    espb: parseInt(espbEl.value, 10),
    difficulty: parseFloat(diffEl.value)
  };

  msgDiv.style.color = "red";
  msgDiv.innerText = "";

  if (!predmet.ime || !predmet.semestar || !predmet.tip || !predmet.godina || !predmet.espb || !predmet.difficulty) {
    msgDiv.innerText = "Popuni sva polja!";
    return;
  }

  try {
    await apiPost("Predmet/dodajPredmet", predmet);

    imeEl.value = "";
    semEl.value = "";
    tipEl.value = "";
    godEl.value = "";
    espbEl.value = "";
    diffEl.value = "";

    msgDiv.style.color = "green";
    msgDiv.innerText = "Predmet je uspešno dodat!";

    ponistiFilter();

    setTimeout(() => (msgDiv.innerText = ""), 3000);
  } catch (err) {
    console.error(err);
    msgDiv.style.color = "red";
    msgDiv.innerText = "Greška pri dodavanju predmeta!";
  }
}

window.dodajPredmet = dodajPredmet;

async function filtrirajPoSemestru() {
  const semEl = document.getElementById("filterSemestar");
  if (!semEl) return alert("Nedostaje #filterSemestar u HTML-u!");

  const semestar = semEl.value;

  if (!semestar) {
    alert("Izaberi semestar!");
    return;
  }

  try {
    const predmeti = await apiGet(`Predmet/vratiPredmetePoSemestru/${semestar}`);
    _predmetiCache = Array.isArray(predmeti) ? predmeti : [];
    renderPredmete(_predmetiCache);
  } catch (e) {
    console.error(e);
    alert("Greška pri filtriranju po semestru!");
  }
}
window.filtrirajPoSemestru = filtrirajPoSemestru;

document.addEventListener("DOMContentLoaded", () => {
  const semF = document.getElementById("filterSemestar");

  if (!semF) return;
  });

function ponistiFilter() {
  const semEl = document.getElementById("filterSemestar");

  if (semEl) semEl.value = "";

  _predmetiCache = [];

  const tbody = document.getElementById("predmetTable");
  tbody.innerHTML = "<tr><td colspan='9'>Izaberi filtere i klikni Filtriraj.</td></tr>";

  zatvoriEdit();
}
window.ponistiFilter = ponistiFilter;

async function obrisiPredmet(arg) {
  const id = parseInt(arg, 10);
  if (!id) return;

  if (!confirm("Da li ste sigurni da želite da obrišete predmet?")) return;

  try {
    await apiDelete(`Predmet/obrisiPredmet/${id}`);
    const delInput = document.getElementById("deleteId");
    if (delInput) delInput.value = "";

    _predmetiCache = _predmetiCache.filter(p => (p.id ?? p.Id) !== id);

    if (_predmetiCache.length === 0) {
      document.getElementById("predmetTable").innerHTML =
        "<tr><td colspan='9'>Izaberi filtere i klikni Filtriraj.</td></tr>";
    } else {
      renderPredmete(_predmetiCache);
    }
  } catch (err) {
    console.error(err);
    alert("Greška pri brisanju predmeta!");
  }
}

window.obrisiPredmet = obrisiPredmet;

function openEdit(id) {
  const p = _predmetiCache.find(x => (x.id ?? x.Id) === id);
  if (!p) {
    alert("Predmet nije pronađen u trenutnom prikazu. Prvo filtriraj pa pokušaj ponovo.");
    return;
  }

  const form = document.getElementById("editForm");
  form.style.display = "block";

  document.getElementById("editId").value = id;
  document.getElementById("editIme").value = p.ime ?? p.Ime ?? "";
  document.getElementById("editSemestar").value = p.semestar ?? p.Semestar ?? "";
  document.getElementById("editTip").value = p.tip ?? p.Tip ?? "";
  document.getElementById("editGodina").value = p.godina ?? p.Godina ?? "";
  document.getElementById("editEspb").value = p.espb ?? p.Espb ?? "";
  document.getElementById("editDifficulty").value = p.difficulty ?? p.Difficulty ?? "";

  form.scrollIntoView({ behavior: "smooth", block: "start" });
}

window.openEdit = openEdit;

function zatvoriEdit() {
  document.getElementById("editForm").style.display = "none";
}
window.zatvoriEdit = zatvoriEdit;

async function sacuvajIzmenu() {
  const id = parseInt(document.getElementById("editId").value, 10);

  const predmet = {
    id: id,
    ime: document.getElementById("editIme").value.trim(),
    semestar: document.getElementById("editSemestar").value.trim(),
    tip: document.getElementById("editTip").value.trim(),
    godina: parseInt(document.getElementById("editGodina").value, 10),
    espb: parseInt(document.getElementById("editEspb").value, 10),
    difficulty: parseInt(document.getElementById("editEspb").value)
  };

  if (!predmet.ime || !predmet.semestar || !predmet.tip || !predmet.godina || !predmet.espb || !predmet.difficulty) {
    alert("Popuni sva polja u formi za izmenu!");
    return;
  }

  try {
    await apiPut(`Predmet/updatePredmet/${id}`, predmet);

    const idx = _predmetiCache.findIndex(p => (p.id ?? p.Id) === id);
    if (idx !== -1) {
      _predmetiCache[idx] = { ..._predmetiCache[idx], ...predmet };
    }

    renderPredmete(_predmetiCache);
    zatvoriEdit();
  } catch (err) {
    console.error(err);
    alert("Greška pri izmeni predmeta!");
  }
}

window.sacuvajIzmenu = sacuvajIzmenu;