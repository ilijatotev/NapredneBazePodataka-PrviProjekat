let _oblastiCache = [];
let _predmetiCache = [];

/* ============================================================
   ✅ DODATO: ROUTE konstante
   - Predmeti rute su različite kod tebe (ranije 404), pa probamo više kandidata
   - Veza Predmet-Oblast ide preko: POST /api/Admin/dodaj-pokrivanje-oblasti
   ============================================================ */
const ROUTE = {
  OBLASTI_SVE: "Oblast/vratiSveOblasti",
  OBLAST_DODAJ: "Oblast/dodajOblast",
  OBLAST_OBRISI: (id) => `Oblast/obrisiOblast/${id}`,
  OBLAST_UPDATE: (id) => `Oblast/updateOblast/${id}`,

  // ✅ DODATO: kandidati za listu predmeta (zbog 404 na jednoj ruti)
  PREDMETI_CANDIDATES: [
    "Predmeti/vratiSvePredmete",
    "Predmet/vratiSvePredmete",
    "Predmeti",
    "Predmet"
  ],

  // ✅ DODATO: dodavanje veze/pokrivanja oblasti
  DODAJ_POKRIVANJE: "Admin/dodaj-pokrivanje-oblasti"
};
/* ============================================================
   ✅ KRAJ DODATOG
   ============================================================ */

function $(id) { return document.getElementById(id); }

function setMsg(id, text, ok = false) {
  const el = $(id);
  if (!el) return;
  el.style.color = ok ? "green" : "red";
  el.innerText = text || "";
}

// -------------------- RENDER TABELA --------------------
function renderOblasti(oblasti) {
  const tbody = $("oblastTable");
  tbody.innerHTML = "";

  if (!oblasti || oblasti.length === 0) {
    tbody.innerHTML = "<tr><td colspan='6'>Trenutno nema dodatih oblasti.</td></tr>";
    return;
  }

  oblasti.forEach(o => {
    const id = o.id ?? o.Id;

    const ime = o.ime ?? o.Ime ?? "";
    const opis = o.opis ?? o.Opis ?? "";
    const difficulty = o.difficulty ?? o.Difficulty ?? "";
    const importance = o.importance ?? o.Importance ?? "";

    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${id ?? ""}</td>
      <td>${ime}</td>
      <td>${opis}</td>
      <td>${difficulty}</td>
      <td>${importance}</td>

      <td>
        <button type="button" onclick="openEdit(${id})">✏️</button>
      </td>
      <td>
        <button type="button" onclick="obrisiOblast(${id})">🗑️</button>
      </td>
    `;
    tbody.appendChild(tr);
  });
}

// -------------------- UCITAJ SVE OBLASTI --------------------
async function loadOblasti() {
  const tbody = $("oblastTable");
  tbody.innerHTML = "<tr><td colspan='6'>Učitavanje...</td></tr>";

  try {
    const oblasti = await apiGet(ROUTE.OBLASTI_SVE);
    _oblastiCache = Array.isArray(oblasti) ? oblasti : [];
    renderOblasti(_oblastiCache);

    // ✅ DODATO: popuni dropdown oblasti (za pokrivanje)
    popuniDropdownOblasti();
  } catch (e) {
    console.error(e);
    tbody.innerHTML = "<tr><td colspan='6'>Greška pri učitavanju oblasti.</td></tr>";

    // ✅ DODATO: i dalje pokušaj da popuni dropdown (biće prazno)
    popuniDropdownOblasti();
  }
}

// -------------------- DODAVANJE OBLASTI --------------------
async function dodajOblast(e) {
  if (e) e.preventDefault();

  const imeEl = $("ime");
  const opisEl = $("opis");
  const diffEl = $("difficulty");
  const impEl = $("importance");

  const oblast = {
    ime: imeEl.value.trim(),
    opis: opisEl.value.trim(),
    difficulty: parseFloat(diffEl.value),
    importance: parseFloat(impEl.value)
  };

  setMsg("oblastMsg", "");

  // ✅ IZMENA: dozvoli difficulty/importance = 0 ako je validno
  if (!oblast.ime || !oblast.opis || !Number.isFinite(oblast.difficulty) || !Number.isFinite(oblast.importance)) {
    setMsg("oblastMsg", "Popuni sva polja (difficulty/importance moraju biti brojevi)!");
    return;
  }

  try {
    await apiPost(ROUTE.OBLAST_DODAJ, oblast);

    imeEl.value = "";
    opisEl.value = "";
    diffEl.value = "";
    impEl.value = "";

    setMsg("oblastMsg", "Oblast je uspešno dodata!", true);

    // ✅ DODATO: osveži listu + dropdown oblasti
    await loadOblasti();

    setTimeout(() => setMsg("oblastMsg", ""), 3000);
  } catch (err) {
    console.error(err);
    setMsg("oblastMsg", "Greška pri dodavanju oblasti!");
  }
}
window.dodajOblast = dodajOblast;

// -------------------- BRISANJE OBLASTI --------------------
async function obrisiOblast(id) {
  id = parseInt(id, 10);
  if (!id) return;

  if (!confirm("Da li ste sigurni da želite da obrišete oblast?")) return;

  try {
    await apiDelete(ROUTE.OBLAST_OBRISI(id));

    _oblastiCache = _oblastiCache.filter(o => (o.id ?? o.Id) !== id);
    renderOblasti(_oblastiCache);

    // ✅ DODATO: osveži dropdown oblasti
    popuniDropdownOblasti();
  } catch (err) {
    console.error(err);
    alert("Greška pri brisanju oblasti!");
  }
}
window.obrisiOblast = obrisiOblast;

// -------------------- EDIT FORMA --------------------
function openEdit(id) {
  const o = _oblastiCache.find(x => (x.id ?? x.Id) === id);
  if (!o) {
    alert("Oblast nije pronađena u trenutnom prikazu.");
    return;
  }

  const form = $("editForm");
  form.style.display = "block";

  $("editId").value = id;
  $("editIme").value = o.ime ?? o.Ime ?? "";
  $("editOpis").value = o.opis ?? o.Opis ?? "";
  $("editDifficulty").value = o.difficulty ?? o.Difficulty ?? "";
  $("editImportance").value = o.importance ?? o.Importance ?? "";

  form.scrollIntoView({ behavior: "smooth", block: "start" });
}
window.openEdit = openEdit;

function zatvoriEdit() {
  $("editForm").style.display = "none";
}
window.zatvoriEdit = zatvoriEdit;

// -------------------- SAVE IZMENI --------------------
async function sacuvajIzmenu() {
  const id = parseInt($("editId").value, 10);

  const oblast = {
    id: id,
    ime: $("editIme").value.trim(),
    opis: $("editOpis").value.trim(),
    difficulty: parseFloat($("editDifficulty").value),
    importance: parseFloat($("editImportance").value)
  };

  // ✅ IZMENA: dozvoli 0 vrednosti ako su validne
  if (!oblast.ime || !oblast.opis || !Number.isFinite(oblast.difficulty) || !Number.isFinite(oblast.importance)) {
    alert("Popuni sva polja u formi za izmenu!");
    return;
  }

  try {
    await apiPut(ROUTE.OBLAST_UPDATE(id), oblast);

    const idx = _oblastiCache.findIndex(o => (o.id ?? o.Id) === id);
    if (idx !== -1) _oblastiCache[idx] = { ..._oblastiCache[idx], ...oblast };

    renderOblasti(_oblastiCache);
    popuniDropdownOblasti(); // ✅ DODATO
    zatvoriEdit();
  } catch (err) {
    console.error(err);
    alert("Greška pri izmeni oblasti!");
  }
}
window.sacuvajIzmenu = sacuvajIzmenu;

/* ============================================================
   ✅ DODATO: POKRIVANJE OBLASTI (Predmet ↔ Oblast)
   Endpoint: POST /api/Admin/dodaj-pokrivanje-oblasti
   Body:
   {
     "predmetId": 0,
     "oblastId": 0,
     "weight": 0,
     "required": true,
     "dubina": 0
   }
   ============================================================ */

// ✅ popuni dropdown oblasti iz _oblastiCache
function popuniDropdownOblasti() {
  const sel = $("pkOblast");
  if (!sel) return; // ako HTML nema sekciju, samo preskoči

  if (!_oblastiCache || _oblastiCache.length === 0) {
    sel.innerHTML = `<option value="" selected disabled>Nema oblasti</option>`;
    return;
  }

  const opts = _oblastiCache.map(o => {
    const id = o.id ?? o.Id;
    const ime = o.ime ?? o.Ime ?? `Oblast ${id}`;
    return `<option value="${id}">${ime}</option>`;
  });

  sel.innerHTML = `<option value="" selected disabled>Izaberi oblast</option>` + opts.join("");
}

// ✅ učitaj predmete u dropdown (fallback preko više ruta)
async function ucitajPredmeteDropdown() {
  const sel = $("pkPredmet");
  if (!sel) return; // ako HTML nema sekciju, preskoči

  sel.innerHTML = `<option value="" selected disabled>Učitavanje predmeta...</option>`;

  for (const route of ROUTE.PREDMETI_CANDIDATES) {
    try {
      const predmeti = await apiGet(route);
      const arr = Array.isArray(predmeti) ? predmeti : [];
      if (arr.length === 0) continue;

      _predmetiCache = arr;

      const opts = _predmetiCache.map(p => {
        const id = p.id ?? p.Id;
        const naziv = p.naziv ?? p.Naziv ?? p.ime ?? p.Ime ?? `Predmet ${id}`;
        return `<option value="${id}">${naziv}</option>`;
      });

      sel.innerHTML = `<option value="" selected disabled>Izaberi predmet</option>` + opts.join("");
      return; // ✅ uspelo
    } catch (e) {
      // probaj sledeću rutu
    }
  }

  sel.innerHTML = `<option value="" selected disabled>Nije pronađena ruta za predmete (proveri Swagger)</option>`;
}

// ✅ POST dodaj pokrivanje
async function dodajPokrivanjeOblasti(e) {
  if (e) e.preventDefault();

  const predmetId = parseInt(document.getElementById("pkPredmet").value, 10);
  const oblastId  = parseInt(document.getElementById("pkOblast").value, 10);
  const weight    = parseInt(document.getElementById("pkWeight").value, 10);
  const dubina    = parseFloat(document.getElementById("pkDubina").value);
  const required  = document.getElementById("pkRequired").value === "true";

  const msg = document.getElementById("pkMsg");
  msg.style.color = "red";
  msg.innerText = "";

  if (!predmetId || !oblastId || isNaN(weight) || isNaN(dubina)) {
    msg.innerText = "Popuni sva polja ispravno!";
    return;
  }

  // ✅ DTO mora biti identičan C# klasi
  const dto = {
    PredmetId: predmetId,
    OblastId: oblastId,
    Weight: weight,
    Required: required,
    Dubina: dubina
  };

  console.log("DTO koji šaljem:", dto);

  try {
    await apiPost("Admin/dodaj-pokrivanje-oblasti", dto);

    msg.style.color = "green";
    msg.innerText = "Veza između predmeta i oblasti je uspešno dodata!";

    // reset forme
    document.getElementById("pkPredmet").value = "";
    document.getElementById("pkOblast").value = "";
    document.getElementById("pkWeight").value = "";
    document.getElementById("pkDubina").value = "";
    document.getElementById("pkRequired").value = "";

  } catch (err) {
    console.error(err);
    msg.style.color = "red";
    msg.innerText = "Greška pri dodavanju veze!";
  }
}
window.dodajPokrivanjeOblasti = dodajPokrivanjeOblasti;

/* ============================================================
   ✅ INIT
   ============================================================ */
document.addEventListener("DOMContentLoaded", async () => {
  await loadOblasti();          // popunjava tabelu + dropdown oblasti
  await ucitajPredmeteDropdown(); // popunjava dropdown predmeta
});