let _materijaliCache = [];
let _predmetiCache = [];   // ✅ DODATO
let _sviMaterijaliCache = []; // ✅ DODATO (za dropdown)

// -------------------- RENDER TABELA --------------------
function renderMaterijale(materijali) {
  const tbody = document.getElementById("materijalTable");
  tbody.innerHTML = "";

  if (!materijali || materijali.length === 0) {
    tbody.innerHTML = "<tr><td colspan='10'>Nema rezultata za izabrani filter.</td></tr>";
    return;
  }

  materijali.forEach(m => {
    const id = m.id ?? m.Id;

    const ime = m.ime ?? m.Ime ?? "";
    const tip = m.tip ?? m.Tip ?? "";
    const godina = m.godina ?? m.Godina ?? "";
    const difficulty = m.difficulty ?? m.Difficulty ?? "";
    const url = m.url ?? m.Url ?? "";
    const brojStrana = m.brojStrana ?? m.BrojStrana ?? "";
    const trajanje = m.trajanje ?? m.Trajanje ?? "";

    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${id ?? ""}</td>
      <td>${ime}</td>
      <td>${tip}</td>
      <td>${godina}</td>
      <td>${difficulty}</td>
      <td>${url ? `<a href="${url}" target="_blank">${url}</a>` : ""}</td>
      <td>${brojStrana}</td>
      <td>${trajanje}</td>

      <td>
        <button type="button" onclick="openEdit(${id})">✏️</button>
      </td>
      <td>
        <button type="button" onclick="obrisiMaterijal(${id})">🗑️</button>
      </td>
    `;
    tbody.appendChild(tr);
  });
}

// ✅ DODATO: Učitaj sve materijale (za dropdown + eventualno prikaz)
async function loadSviMaterijali() {
  try {
    // Ako imaš endpoint za sve materijale, zameni ovde.
    // Najčešće: "Materijal/vratiSveMaterijale"
    const data = await apiGet("Materijal/vratiSveMaterijale");
    _sviMaterijaliCache = Array.isArray(data) ? data : [];
  } catch (e) {
    console.warn("Ne mogu da učitam sve materijale za dropdown:", e);
    _sviMaterijaliCache = [];
  }
}

// ✅ DODATO: Učitaj sve predmete (za dropdown)
async function loadSviPredmeti() {
  try {
    // Obrati pažnju: kod tebe je ranije bio 404 na Predmeti/vratiSvePredmete
    // Ako se kod tebe zove drugačije, promeni ovde.
    const data = await apiGet("Predmet/vratiSvePredmete");
    _predmetiCache = Array.isArray(data) ? data : [];
  } catch (e) {
    console.warn("Ne mogu da učitam sve predmete za dropdown:", e);
    _predmetiCache = [];
  }
}

// ✅ DODATO: Popuni dropdown-e
function popuniDropdownPredmeti() {
  const sel = document.getElementById("pmPredmet");
  if (!sel) return;

  sel.innerHTML = `<option value="" selected disabled>Izaberi predmet</option>`;
  sel.innerHTML += _predmetiCache.map(p => {
    const id = p.id ?? p.Id;
    const naziv = p.naziv ?? p.Naziv ?? p.ime ?? p.Ime ?? `Predmet ${id}`;
    return `<option value="${id}">${naziv}</option>`;
  }).join("");
}

function popuniDropdownMaterijali() {
  const sel = document.getElementById("pmMaterijal");
  if (!sel) return;

  sel.innerHTML = `<option value="" selected disabled>Izaberi materijal</option>`;
  sel.innerHTML += _sviMaterijaliCache.map(m => {
    const id = m.id ?? m.Id;
    const naziv = m.ime ?? m.Ime ?? `Materijal ${id}`;
    return `<option value="${id}">${naziv}</option>`;
  }).join("");
}

// Na ulazu: init
document.addEventListener("DOMContentLoaded", async () => {
  const tbody = document.getElementById("materijalTable");
  tbody.innerHTML = "<tr><td colspan='10'>Izaberi filtere i klikni Filtriraj.</td></tr>";
  _materijaliCache = [];

  // ✅ DODATO: napuni dropdown-e za vezu
  await loadSviPredmeti();
  await loadSviMaterijali();
  popuniDropdownPredmeti();
  popuniDropdownMaterijali();
});

// -------------------- DODAVANJE MATERIJALA --------------------
async function dodajMaterijal(e) {
  if (e) e.preventDefault();

  const msgDiv = document.getElementById("materijalMsg");

  const imeEl = document.getElementById("ime");
  const tipEl = document.getElementById("tip");
  const godEl = document.getElementById("godina");
  const diffEl = document.getElementById("difficulty");
  const urlEl = document.getElementById("url");
  const brStrEl = document.getElementById("brojStrana");
  const trEl = document.getElementById("trajanje");

  const materijal = {
    ime: imeEl.value.trim(),
    tip: tipEl.value, // ✅ prepravljeno: select value (ne trim)
    godina: parseInt(godEl.value, 10),
    difficulty: diffEl.value === "" ? null : parseFloat(diffEl.value),
    url: urlEl.value.trim(),
    brojStrana: brStrEl.value === "" ? null : parseInt(brStrEl.value, 10),
    trajanje: trEl.value === "" ? null : parseInt(trEl.value, 10)
  };

  msgDiv.style.color = "red";
  msgDiv.innerText = "";

  if (!materijal.ime || !materijal.tip || !materijal.godina || !materijal.url) {
    msgDiv.innerText = "Popuni obavezna polja!";
    return;
  }

  // mora ili brojStrana ili trajanje
  if (!materijal.brojStrana && !materijal.trajanje) {
    msgDiv.innerText = "Moraš uneti ili broj strana ili trajanje!";
    return;
  }

  try {
    await apiPost("Materijal/dodajMaterijal", materijal);

    imeEl.value = "";
    tipEl.value = "";
    godEl.value = "";
    diffEl.value = "";
    urlEl.value = "";
    brStrEl.value = "";
    trEl.value = "";

    msgDiv.style.color = "green";
    msgDiv.innerText = "Materijal je uspešno dodat!";

    // ✅ DODATO: osveži dropdown materijala
    await loadSviMaterijali();
    popuniDropdownMaterijali();

    setTimeout(() => (msgDiv.innerText = ""), 3000);
  } catch (err) {
    console.error(err);
    msgDiv.style.color = "red";
    msgDiv.innerText = "Greška pri dodavanju materijala!";
  }
}
window.dodajMaterijal = dodajMaterijal;


// -------------------- BRISANJE --------------------
async function obrisiMaterijal(arg) {
  const id = parseInt(arg, 10);
  if (!id) return;

  if (!confirm("Da li ste sigurni da želite da obrišete materijal?")) return;

  try {
    await apiDelete(`Materijal/obrisiMaterijal/${id}`);

    _materijaliCache = _materijaliCache.filter(m => (m.id ?? m.Id) !== id);

    if (_materijaliCache.length === 0) {
      document.getElementById("materijalTable").innerHTML =
        "<tr><td colspan='10'>Izaberi filtere i klikni Filtriraj.</td></tr>";
    } else {
      // ✅ FIX: renderMaterijale (ne renderStudente)
      renderMaterijale(_materijaliCache);
    }

    // ✅ DODATO: osveži dropdown materijala
    await loadSviMaterijali();
    popuniDropdownMaterijali();

  } catch (err) {
    console.error(err);
    alert("Greška pri brisanju materijala!");
  }
}
window.obrisiMaterijal = obrisiMaterijal;


// -------------------- FILTERI --------------------
async function filtrirajPoTipu() {
  const tip = document.getElementById("filterTip").value;

  if (!tip) {
    alert("Izaberi tip!");
    return;
  }

  try {
    const materijali = await apiGet(`Materijal/vratiMaterijalePoTipu/${tip}`);
    _materijaliCache = Array.isArray(materijali) ? materijali : [];
    renderMaterijale(_materijaliCache);
  } catch (e) {
    console.error(e);
    alert("Greška pri filtriranju po tipu!");
  }
}
window.filtrirajPoTipu = filtrirajPoTipu;

async function filtrirajPoTezini() {
  const difficulty = document.getElementById("filterTezina").value;

  if (!difficulty) {
    alert("Izaberi tezinu!");
    return;
  }

  try {
    const materijali = await apiGet(`Materijal/vratiMaterijalePoTezini/${encodeURIComponent(difficulty)}`);
    _materijaliCache = Array.isArray(materijali) ? materijali : [];
    renderMaterijale(_materijaliCache);
  } catch (e) {
    console.error(e);
    alert("Greška pri filtriranju po tezini!");
  }
}
window.filtrirajPoTezini = filtrirajPoTezini;

function ponistiFilter() {
  const tipEl = document.getElementById("filterTip");
  const diffEl = document.getElementById("filterTezina");

  if (tipEl) tipEl.value = "";
  if (diffEl) diffEl.value = "";

  _materijaliCache = [];

  const tbody = document.getElementById("materijalTable");
  tbody.innerHTML = "<tr><td colspan='10'>Izaberi filtere i klikni Filtriraj.</td></tr>";

  zatvoriEdit();
}
window.ponistiFilter = ponistiFilter;


// -------------------- EDIT FORMA --------------------
function openEdit(id) {
  const m = _materijaliCache.find(x => (x.id ?? x.Id) === id);
  if (!m) {
    alert("Materijal nije pronađen u trenutnom prikazu. Prvo filtriraj pa pokušaj ponovo.");
    return;
  }

  const form = document.getElementById("editForm");
  form.style.display = "block";

  document.getElementById("editId").value = id;
  document.getElementById("editIme").value = m.ime ?? m.Ime ?? "";
  document.getElementById("editTip").value = m.tip ?? m.Tip ?? "";
  document.getElementById("editGodina").value = m.godina ?? m.Godina ?? "";
  document.getElementById("editDifficulty").value = m.difficulty ?? m.Difficulty ?? "";
  document.getElementById("editUrl").value = m.url ?? m.Url ?? "";
  document.getElementById("editBrojStrana").value = m.brojStrana ?? m.BrojStrana ?? "";
  document.getElementById("editTrajanje").value = m.trajanje ?? m.Trajanje ?? "";

  form.scrollIntoView({ behavior: "smooth", block: "start" });
}
window.openEdit = openEdit;

function zatvoriEdit() {
  document.getElementById("editForm").style.display = "none";
}
window.zatvoriEdit = zatvoriEdit;

async function sacuvajIzmenu() {
  const id = parseInt(document.getElementById("editId").value, 10);

  const materijal = {
    id: id,
    ime: document.getElementById("editIme").value.trim(),
    tip: document.getElementById("editTip").value.trim(),
    godina: parseInt(document.getElementById("editGodina").value, 10),
    difficulty: parseFloat(document.getElementById("editDifficulty").value),
    url: document.getElementById("editUrl").value.trim(),
    brojStrana: parseInt(document.getElementById("editBrojStrana").value, 10),
    trajanje: parseInt(document.getElementById("editTrajanje").value, 10)
  };

  if (!materijal.ime || !materijal.tip || !materijal.godina || !materijal.url) {
    alert("Popuni sva obavezna polja!");
    return;
  }

  if (!materijal.brojStrana && !materijal.trajanje) {
    alert("Moraš uneti ili broj strana ili trajanje!");
    return;
  }

  try {
    await apiPut(`Materijal/updateMaterijala/${id}`, materijal);

    const idx = _materijaliCache.findIndex(x => (x.id ?? x.Id) === id);
    if (idx !== -1) {
      _materijaliCache[idx] = { ..._materijaliCache[idx], ...materijal };
    }

    renderMaterijale(_materijaliCache);
    zatvoriEdit();

    // ✅ DODATO: osveži dropdown materijala (ako se menja ime)
    await loadSviMaterijali();
    popuniDropdownMaterijali();

  } catch (err) {
    console.error(err);
    alert("Greška pri izmeni materijala!");
  }
}
window.sacuvajIzmenu = sacuvajIzmenu;


/* ============================================================
   ✅ DODATO: POST /api/Admin/dodaj-materijal-u-predmet
   DTO: SadrziMaterijalDto (PascalCase)
   ============================================================ */

async function dodajMaterijalUPredmet(e) {
  if (e) e.preventDefault();

  const msg = document.getElementById("pmMsg");
  msg.style.color = "red";
  msg.innerText = "";

  const predmetId = parseInt(document.getElementById("pmPredmet").value, 10);
  const materijalId = parseInt(document.getElementById("pmMaterijal").value, 10);
  const zvanicanVal = document.getElementById("pmZvanican").value;
  const zvanican = (zvanicanVal === "true");

  const importanceRaw = document.getElementById("pmImportance").value;
  const godinaRaw = document.getElementById("pmGodina").value;
  const akreditacija = document.getElementById("pmAkreditacija").value.trim();

  const importance = parseFloat(importanceRaw);
  const godina = parseInt(godinaRaw, 10);

  if (!predmetId || !materijalId) {
    msg.innerText = "Izaberi predmet i materijal!";
    return;
  }
  if (zvanicanVal !== "true" && zvanicanVal !== "false") {
    msg.innerText = "Izaberi da li je materijal zvaničan!";
    return;
  }
  if (!Number.isFinite(importance)) {
    msg.innerText = "Unesi validan importance (broj)!";
    return;
  }
  if (!Number.isFinite(godina)) {
    msg.innerText = "Unesi validnu godinu (broj)!";
    return;
  }
  if (!akreditacija) {
    msg.innerText = "Unesi akreditaciju (npr. 2019)!";
    return;
  }

  const dto = {
    PredmetId: predmetId,
    MaterijalId: materijalId,
    Zvanican: zvanican,
    Importance: importance,
    Godina: godina,
    Akreditacija: akreditacija
  };

  console.log("SadrziMaterijalDto:", dto);

  try {
    await apiPost("Admin/dodaj-materijal-u-predmet", dto);
    msg.style.color = "green";
    msg.innerText = "Veza između predmeta i materijala je uspešno dodata!";

    // reset
    document.getElementById("pmPredmet").value = "";
    document.getElementById("pmMaterijal").value = "";
    document.getElementById("pmZvanican").value = "";
    document.getElementById("pmImportance").value = "";
    document.getElementById("pmGodina").value = "";
    document.getElementById("pmAkreditacija").value = "";

    setTimeout(() => (msg.innerText = ""), 3000);
  } catch (err) {
    console.error(err);
    msg.style.color = "red";
    msg.innerText = "Greška pri dodavanju veze! (Proveri console/network za detalje)";
  }
}
window.dodajMaterijalUPredmet = dodajMaterijalUPredmet;