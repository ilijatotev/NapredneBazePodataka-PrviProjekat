let _studentiCache = [];
let _predmetiCache = [];
let _ispitiCache = [];
let _poCache = []; // sve PO za predmete studenta (za dropdown)
let _lastUpisaniPredmeti = [];

/* ============================================================
   ROUTE + FALLBACK (jer imaš 404 za Predmeti/vratiSvePredmete)
   ============================================================ */
const ROUTE = {
  // Studenti
  SVI_STUDENTI: ["Students/vratiSveStudente"],
  STUDENTI_PO_GODINI: (g) => [`Students/vratiStudentePoGodini/${g}`],
  STUDENTI_PO_SMERU: (s) => [`Students/vratiStudentePoSmeru/${encodeURIComponent(s)}`],
  DODAJ_STUDENTA: ["Students/dodajStudenta"],
  UPDATE_STUDENTA: (id) => [`Students/updateStudenta/${id}`],
  OBRISI_STUDENTA: (id) => [`Students/obrisiStudenta/${id}`],

  // Predmeti (proba više varijanti)
  SVI_PREDMETI: [
    "Predmet/vratiSvePredmete",
    "Predmeti/vratiSvePredmete",
    "Predmet/vratiPredmete",
    "Predmeti/vratiPredmete"
  ],

  // Predmeti studenta (ovo je bila “pretpostavka” - ostaje fallback)
  PREDMETI_STUDENTA_TRY: (studentId) => ([
  `Students/${studentId}/slusa`,
  `Students/vratiPredmeteStudenta/${studentId}`,
  `Students/vratiPredmeteZaStudenta/${studentId}`,
  `Student/vratiPredmeteStudenta/${studentId}`,
  `Student/vratiPredmeteZaStudenta/${studentId}`,
  `Studenti/vratiPredmeteStudenta/${studentId}`,
  `Studenti/vratiPredmeteZaStudenta/${studentId}`,
  `Admin/vratiPredmeteStudenta/${studentId}`,
  `Admin/vratiPredmeteZaStudenta/${studentId}`,
  `Students/${studentId}/slusa`
  ]),

  // Admin: upis studenta na predmet
  UPISI_STUDENTA: ["Admin/upisi-studenta"],

  // Ispiti (proba više varijanti)
  SVI_ISPITI: [
    "Ispit/vratiSveIspite",
    "Ispiti/vratiSveIspite",
    "Ispit/vratiIspite",
    "Ispiti/vratiIspite"
  ],

  // Admin: evidentiranje rezultata
  EVIDENTIRAJ_REZULTAT: ["Admin/evidentiraj-rezultat"],

  // lista predispitnih obaveza za dropdown (promeni ako ti je backend drugačiji)
  PO_ZA_PREDMET_TRY: (predmetId) => ([
    `PredispitneObaveze/vratiZaPredmet/${predmetId}`,
    `PredispitneObaveze/vratiPredispitneZaPredmet/${predmetId}`,
    `PredispitneObaveze/vratiPredispitneObavezeZaPredmet/${predmetId}`,
    `PO/vratiZaPredmet/${predmetId}`,
    `PO/vratiPredispitneZaPredmet/${predmetId}`,
    `Admin/vratiPOZaPredmet/${predmetId}`,
  ]),

  // unos bodova na predispitnoj obavezi
  UNESI_BODOVE_PO: "Admin/unesi-bodove-po",
};

/* ============================================================
   HELPERS
   ============================================================ */

function el(id) { return document.getElementById(id); }

async function apiGetFirst(paths) {
  // paths: string[]
  let lastErr = null;
  for (const p of paths) {
    try {
      const data = await apiGet(p);
      return data;
    } catch (e) {
      lastErr = e;
    }
  }
  throw lastErr ?? new Error("GET failed for all candidates");
}

async function apiPostTry(path, dtoCamel, dtoPascal) {
  // prvo camelCase, ako pukne -> PascalCase
  try {
    await apiPost(path, dtoCamel);
    return true;
  } catch (e1) {
    try {
      await apiPost(path, dtoPascal);
      return true;
    } catch (e2) {
      throw e2;
    }
  }
}

function normalizeId(x) { return x?.id ?? x?.Id ?? x?.predmetId ?? x?.PredmetId ?? 0; }
function normalizeNazivPredmeta(p) {
  return p?.naziv ?? p?.Naziv ?? p?.ime ?? p?.Ime ?? `Predmet ${normalizeId(p)}`;
}
function normalizeNazivIspita(i) {
  // nemaš DTO za listu ispita ovde, pa pravimo “label” od onoga što postoji
  const id = i?.id ?? i?.Id ?? 0;
  const rok = i?.rok ?? i?.Rok ?? "";
  const godina = i?.godina ?? i?.Godina ?? "";
  const datum = i?.datum ?? i?.Datum ?? "";
  // datum može biti string ili broj — samo prikaži šta god stigne
  const parts = [
    rok ? `Rok: ${rok}` : null,
    godina ? `God: ${godina}` : null,
    datum ? `Datum: ${datum}` : null
  ].filter(Boolean).join(" | ");
  return parts ? `Ispit ${id} (${parts})` : `Ispit ${id}`;
}

/* ============================================================
   RENDER STUDENATA
   ============================================================ */

function renderStudente(studenti) {
  const tbody = el("studentTable");
  tbody.innerHTML = "";

  if (!studenti || studenti.length === 0) {
    tbody.innerHTML = "<tr><td colspan='9'>Nema rezultata za izabrani filter.</td></tr>";
    return;
  }

  studenti.forEach(s => {
    const id = s.id ?? s.Id;
    const ime = s.ime ?? s.Ime ?? "";
    const brIndeksa = s.brIndeksa ?? s.BrIndeksa ?? "";
    const godina = s.godina ?? s.Godina ?? "";
    const smer = s.smer ?? s.Smer ?? "";
    const akreditacija = s.akreditacija ?? s.Akreditacija ?? "";
    const sifra = s.sifra ?? s.Sifra ?? "";

    const tr = document.createElement("tr");
    tr.style.cursor = "pointer";
    tr.addEventListener("click", () => {
      otvoriStudentDrawer({ id, ime, brIndeksa });
    });

    tr.innerHTML = `
      <td>${id ?? ""}</td>
      <td>${ime}</td>
      <td>${brIndeksa}</td>
      <td>${godina}</td>
      <td>${smer}</td>
      <td>${akreditacija}</td>
      <td>${sifra}</td>
      <td>
        <button type="button" onclick="event.stopPropagation(); openEdit(${id})">✏️</button>
      </td>
      <td>
        <button type="button" onclick="event.stopPropagation(); obrisiStudenta(${id})">🗑️</button>
      </td>
    `;
    tbody.appendChild(tr);
  });
}

document.addEventListener("DOMContentLoaded", () => {
  const tbody = el("studentTable");
  tbody.innerHTML = "<tr><td colspan='9'>Izaberi filtere i klikni Filtriraj.</td></tr>";
  _studentiCache = [];

  // učitaj dropdown podatke (predmeti + ispiti) jednom
  ucitajSvePredmeteZaDrawer();
  ucitajSveIspiteZaDrawer();
});

/* ============================================================
   CRUD STUDENT
   ============================================================ */

async function dodajStudenta(e) {
  if (e) e.preventDefault();
  const msgDiv = el("studentMsg");
  msgDiv.style.color = "red";
  msgDiv.innerText = "";

  const student = {
    ime: el("ime").value.trim(),
    brIndeksa: el("brIndeksa").value.trim(),
    godina: parseInt(el("godina").value, 10),
    smer: el("smer").value.trim(),
    akreditacija: el("akreditacija").value.trim(),
    sifra: el("sifra").value.trim()
  };

  if (!student.ime || !student.brIndeksa || !student.sifra || !student.godina || !student.smer || !student.akreditacija) {
    msgDiv.innerText = "Popuni sva polja!";
    return;
  }

  try {
    await apiPost(ROUTE.DODAJ_STUDENTA[0], student);
    el("ime").value = "";
    el("brIndeksa").value = "";
    el("godina").value = "";
    el("smer").value = "";
    el("akreditacija").value = "";
    el("sifra").value = "";

    msgDiv.style.color = "green";
    msgDiv.innerText = "Student je uspešno dodat!";
    ponistiFilter();
    setTimeout(() => (msgDiv.innerText = ""), 3000);
  } catch (err) {
    console.error(err);
    msgDiv.innerText = "Greška pri dodavanju studenta!";
  }
}
window.dodajStudenta = dodajStudenta;

async function obrisiStudenta(arg) {
  // klik iz forme (event)
  if (arg && typeof arg === "object" && typeof arg.preventDefault === "function") {
    arg.preventDefault();
    const id = parseInt(el("deleteId").value, 10);
    if (!id) { alert("Unesi ID!"); return; }
    return await obrisiStudenta(id);
  }

  const id = parseInt(arg, 10);
  if (!id) return;
  if (!confirm("Da li ste sigurni da želite da obrišete studenta?")) return;

  try {
    await apiDelete(ROUTE.OBRISI_STUDENTA(id)[0]);
    if (el("deleteId")) el("deleteId").value = "";

    _studentiCache = _studentiCache.filter(s => (s.id ?? s.Id) !== id);
    if (_studentiCache.length === 0) {
      el("studentTable").innerHTML = "<tr><td colspan='9'>Izaberi filtere i klikni Filtriraj.</td></tr>";
    } else {
      renderStudente(_studentiCache);
    }

    const selectedId = Number(el("selectedStudentId")?.value || 0);
    if (selectedId === id) zatvoriStudentDrawer();

  } catch (err) {
    console.error(err);
    alert("Greška pri brisanju studenta!");
  }
}
window.obrisiStudenta = obrisiStudenta;

async function filtrirajPoGodini() {
  const godina = document.getElementById("filterGodina").value;

  if (!godina) {
    alert("Izaberi godinu!");
    return;
  }

  try {
    const studenti = await apiGet(`Students/vratiStudentePoGodini/${godina}`);
    _studentiCache = Array.isArray(studenti) ? studenti : [];
    renderStudente(_studentiCache);
  } catch (e) {
    const msg = (e?.message || "").toLowerCase();

    // ✅ Backend ti vraća 404 kad nema studenata – tretiraj kao prazno
    if (msg.includes("404") && msg.includes("ne postoje studenti")) {
      _studentiCache = [];
      renderStudente(_studentiCache); // prikazaće "Nema rezultata..."
      return;
    }

    console.error(e);
    alert("Greška pri filtriranju po godini!");
  }
}
window.filtrirajPoGodini = filtrirajPoGodini;


async function filtrirajPoSmeru() {
  const smer = el("filterSmer").value;
  if (!smer) { alert("Izaberi smer!"); return; }

  try {
    const studenti = await apiGetFirst(ROUTE.STUDENTI_PO_SMERU(smer));
    _studentiCache = Array.isArray(studenti) ? studenti : [];
    renderStudente(_studentiCache);
  } catch (e) {
    console.error(e);
    alert("Greška pri filtriranju po smeru!");
  }
}
window.filtrirajPoSmeru = filtrirajPoSmeru;

document.addEventListener("DOMContentLoaded", () => {
  const godinaF = el("filterGodina");
  const smerF = el("filterSmer");
  if (godinaF && smerF) {
    godinaF.addEventListener("change", () => { smerF.value = ""; });
  }
});

function ponistiFilter() {
  if (el("filterGodina")) el("filterGodina").value = "";
  if (el("filterSmer")) el("filterSmer").value = "";

  _studentiCache = [];
  el("studentTable").innerHTML = "<tr><td colspan='9'>Izaberi filtere i klikni Filtriraj.</td></tr>";

  zatvoriEdit();
  zatvoriStudentDrawer();
}
window.ponistiFilter = ponistiFilter;

function openEdit(id) {
  const s = _studentiCache.find(x => (x.id ?? x.Id) === id);
  if (!s) { alert("Student nije pronađen u trenutnom prikazu. Prvo filtriraj pa pokušaj ponovo."); return; }

  el("editForm").style.display = "block";
  el("editId").value = id;
  el("editIme").value = s.ime ?? s.Ime ?? "";
  el("editBrIndeksa").value = s.brIndeksa ?? s.BrIndeksa ?? "";
  el("editGodina").value = s.godina ?? s.Godina ?? "";
  el("editSmer").value = s.smer ?? s.Smer ?? "";
  el("editAkreditacija").value = s.akreditacija ?? s.Akreditacija ?? "";
  el("editSifra").value = s.sifra ?? s.Sifra ?? "";

  el("editForm").scrollIntoView({ behavior: "smooth", block: "start" });
}
window.openEdit = openEdit;

function zatvoriEdit() {
  if (el("editForm")) el("editForm").style.display = "none";
}
window.zatvoriEdit = zatvoriEdit;

async function sacuvajIzmenu() {
  const id = parseInt(el("editId").value, 10);

  const student = {
    id: id,
    ime: el("editIme").value.trim(),
    brIndeksa: el("editBrIndeksa").value.trim(),
    godina: parseInt(el("editGodina").value, 10),
    smer: el("editSmer").value.trim(),
    akreditacija: el("editAkreditacija").value.trim(),
    sifra: el("editSifra").value.trim()
  };

  if (!student.ime || !student.brIndeksa || !student.sifra || !student.godina || !student.smer || !student.akreditacija) {
    alert("Popuni sva polja u formi za izmenu!");
    return;
  }

  try {
    await apiPut(ROUTE.UPDATE_STUDENTA(id)[0], student);

    const idx = _studentiCache.findIndex(s => (s.id ?? s.Id) === id);
    if (idx !== -1) _studentiCache[idx] = { ..._studentiCache[idx], ...student };

    renderStudente(_studentiCache);
    zatvoriEdit();
  } catch (err) {
    console.error(err);
    alert("Greška pri izmeni studenta!");
  }
}
window.sacuvajIzmenu = sacuvajIzmenu;

/* ============================================================
   DRAWER
   ============================================================ */

function otvoriStudentDrawer(student) {
  const overlay = el("studentDrawerOverlay");
  const drawer = el("studentDrawer");
  if (!overlay || !drawer) {
    console.error("Drawer elementi ne postoje u HTML-u.");
    return;
  }

  el("selectedStudentId").value = student.id;

  const title = el("drawerStudentTitle");
  if (title) title.innerText = `Student: ${student.ime} (${student.brIndeksa})`;

  // reset poruke/inputs
  if (el("drawerUpisMsg")) el("drawerUpisMsg").innerText = "";
  if (el("drawerRezultatMsg")) el("drawerRezultatMsg").innerText = "";
  if (el("drawerBodovi")) el("drawerBodovi").value = "";
  if (el("drawerOcena")) el("drawerOcena").value = "";
  if (el("drawerIspitSelect")) el("drawerIspitSelect").value = "";

  overlay.style.display = "block";
  drawer.classList.add("open");

  ucitajPredmeteZaStudenta(student.id);
  ucitajPOZaPredmeteStudenta(_lastUpisaniPredmeti || []);
}
window.otvoriStudentDrawer = otvoriStudentDrawer;

function zatvoriStudentDrawer() {
  const overlay = el("studentDrawerOverlay");
  const drawer = el("studentDrawer");
  if (overlay) overlay.style.display = "none";
  if (drawer) drawer.classList.remove("open");

  if (el("selectedStudentId")) el("selectedStudentId").value = "";
  if (el("drawerPredmetiList")) el("drawerPredmetiList").innerHTML = "";
  if (el("drawerPredmetiMsg")) el("drawerPredmetiMsg").innerText = "";
}
window.zatvoriStudentDrawer = zatvoriStudentDrawer;

/* ============================================================
   DROPDOWN: Predmeti
   ============================================================ */

async function ucitajSvePredmeteZaDrawer() {
  const select = el("drawerPredmetSelect");
  if (!select) return;

  select.innerHTML = `<option value="" selected disabled>Učitavanje predmeta...</option>`;

  try {
    const predmeti = await apiGetFirst(ROUTE.SVI_PREDMETI);
    _predmetiCache = Array.isArray(predmeti) ? predmeti : [];

    const options = _predmetiCache.map(p => {
      const pid = p.id ?? p.Id;
      const naziv = normalizeNazivPredmeta(p);
      return `<option value="${pid}">${naziv}</option>`;
    });

    select.innerHTML = `<option value="" selected disabled>Izaberi predmet</option>` + options.join("");
  } catch (e) {
    console.error(e);
    select.innerHTML = `<option value="" selected disabled>Greška pri učitavanju predmeta</option>`;
  }
}

async function ucitajPredmeteZaStudenta(studentId) {
  const list = el("drawerPredmetiList");
  const msg = el("drawerPredmetiMsg");
  const select = el("drawerPredmetSelect");

  if (msg) msg.innerText = "Učitavanje predmeta...";
  if (list) list.innerHTML = "";

  try {
    const predmeti = await apiGetFirst(ROUTE.PREDMETI_STUDENTA_TRY(studentId));
    const arr = Array.isArray(predmeti) ? predmeti : [];

    _lastUpisaniPredmeti = arr;   // ✅ DODATO

    if (arr.length === 0) {
      if (msg) msg.innerText = "Student još nije upisan ni na jedan predmet.";
    } else {
      if (msg) msg.innerText = "";
    }

    if (list) {
      list.innerHTML = arr.map(x => {
        const pid = x.predmetId ?? x.PredmetId ?? x.id ?? x.Id;
        const naziv = normalizeNazivPredmeta(x);
        const godina = x.godina ?? x.Godina ?? ""; // ako backend vraća školsku godinu
        return `
          <li>
            <div>
              <div><b>${naziv}</b></div>
              <div class="predmet-meta">${godina ? `Šk. godina: ${godina}` : ""}</div>
            </div>
          </li>
        `;
      }).join("");
    }

    // UX: ukloni upisane iz dropdown-a
    if (select && _predmetiCache.length > 0) {
      const upisaniIds = new Set(arr.map(x => Number(x.predmetId ?? x.PredmetId ?? x.id ?? x.Id)));
      const options = _predmetiCache
        .filter(p => !upisaniIds.has(Number(p.id ?? p.Id)))
        .map(p => {
          const pid = p.id ?? p.Id;
          const naziv = normalizeNazivPredmeta(p);
          return `<option value="${pid}">${naziv}</option>`;
        });
      select.innerHTML = `<option value="" selected disabled>Izaberi predmet</option>` + options.join("");
    }

    return arr;

  } catch (e) {
    console.error(e);
    if (msg) msg.innerText = "Greška pri učitavanju predmeta studenta. (Proveri endpoint u ROUTE.PREDMETI_STUDENTA)";
  }
}

/* ============================================================
   POST: UpisiStudentaDto -> Admin/upisi-studenta
   DTO:
     StudentId, PredmetId, Godina
   ============================================================ */

async function upisiSelektovanogStudentaNaPredmet() {
  const studentId = Number(el("selectedStudentId")?.value || 0);
  const predmetId = Number(el("drawerPredmetSelect")?.value || 0);
  const godina = (el("drawerGodina")?.value || "").trim();

  const msg = el("drawerUpisMsg");
  if (msg) { msg.style.color = "red"; msg.innerText = ""; }

  if (!studentId) { if (msg) msg.innerText = "Nije izabran student."; return; }
  if (!predmetId) { if (msg) msg.innerText = "Izaberi predmet."; return; }
  if (!godina) { if (msg) msg.innerText = "Unesi školsku godinu."; return; }

  // camelCase i PascalCase
  const dtoCamel = { studentId, predmetId, godina };
  const dtoPascal = { StudentId: studentId, PredmetId: predmetId, Godina: godina };

  try {
    await apiPostTry(ROUTE.UPISI_STUDENTA[0], dtoCamel, dtoPascal);

    if (msg) { msg.style.color = "green"; msg.innerText = "Student je uspešno upisan na predmet!"; }
    await ucitajPredmeteZaStudenta(studentId);

    if (el("drawerPredmetSelect")) el("drawerPredmetSelect").value = "";

  } catch (e) {
    console.error(e);
    _lastUpisaniPredmeti = []; // ✅ DODATO
    if (msg) msg.innerText = "Greška pri učitavanju predmeta studenta.";
    return [];                 // ✅ DODATO
  }
}
window.upisiSelektovanogStudentaNaPredmet = upisiSelektovanogStudentaNaPredmet;

/* ============================================================
   DROPDOWN: Ispiti
   ============================================================ */

async function ucitajSveIspiteZaDrawer() {
  const select = el("drawerIspitSelect");
  if (!select) return;

  select.innerHTML = `<option value="" selected disabled>Učitavanje ispita...</option>`;

  try {
    const ispiti = await apiGetFirst(ROUTE.SVI_ISPITI);
    _ispitiCache = Array.isArray(ispiti) ? ispiti : [];

    const options = _ispitiCache.map(i => {
      const id = i.id ?? i.Id;
      return `<option value="${id}">${normalizeNazivIspita(i)}</option>`;
    });

    select.innerHTML = `<option value="" selected disabled>Izaberi ispit</option>` + options.join("");
  } catch (e) {
    console.error(e);
    select.innerHTML = `<option value="" selected disabled>Greška pri učitavanju ispita</option>`;
  }
}

/* ============================================================
   POST: EvidentirajRezultatDto -> Admin/evidentiraj-rezultat
   DTO:
     StudentId, IspitId, Bodovi, Ocena
   ============================================================ */

async function evidentirajRezultatZaStudenta() {
  const studentId = Number(el("selectedStudentId")?.value || 0);
  const ispitId = Number(el("drawerIspitSelect")?.value || 0);
  const bodovi = Number(el("drawerBodovi")?.value || 0);
  const ocena = Number(el("drawerOcena")?.value || 0);

  const msg = el("drawerRezultatMsg");
  if (msg) { msg.style.color = "red"; msg.innerText = ""; }

  if (!studentId) { if (msg) msg.innerText = "Nije izabran student."; return; }
  if (!ispitId) { if (msg) msg.innerText = "Izaberi ispit."; return; }
  if (!Number.isFinite(bodovi) || bodovi < 0) { if (msg) msg.innerText = "Bodovi nisu validni."; return; }
  if (!Number.isFinite(ocena) || ocena < 5 || ocena > 10) { if (msg) msg.innerText = "Ocena mora biti 5-10."; return; }

  // camelCase i PascalCase
  const dtoCamel = { studentId, ispitId, bodovi, ocena };
  const dtoPascal = { StudentId: studentId, IspitId: ispitId, Bodovi: bodovi, Ocena: ocena };

  try {
    await apiPostTry(ROUTE.EVIDENTIRAJ_REZULTAT[0], dtoCamel, dtoPascal);

    if (msg) { msg.style.color = "green"; msg.innerText = "Rezultat je uspešno evidentiran!"; }

    // reset
    if (el("drawerIspitSelect")) el("drawerIspitSelect").value = "";
    if (el("drawerBodovi")) el("drawerBodovi").value = "";
    if (el("drawerOcena")) el("drawerOcena").value = "";

  } catch (e) {
    console.error(e);
    if (msg) { msg.style.color = "red"; msg.innerText = "Greška pri evidentiranju rezultata (proveri DTO / endpoint)."; }
  }
}
window.evidentirajRezultatZaStudenta = evidentirajRezultatZaStudenta;

async function ucitajPredispitneObavezeZaDrawer() {
  const select = document.getElementById("drawerPoSelect");
  const msg = document.getElementById("drawerPoMsg");
  if (!select) return;

  select.innerHTML = `<option value="" selected disabled>Učitavanje...</option>`;
  if (msg) { msg.style.color = "#666"; msg.innerText = ""; }

  try {
    const poList = await apiGetFirst(ROUTE.SVE_PO_TRY);
    const arr = Array.isArray(poList) ? poList : [];

    if (arr.length === 0) {
      select.innerHTML = `<option value="" selected disabled>Nema predispitnih obaveza</option>`;
      return;
    }

    const options = arr.map(po => {
      const id = po.id ?? po.Id ?? po.poId ?? po.PoId;
      const tip = po.tip ?? po.Tip ?? po.naziv ?? po.Naziv ?? `PO ${id}`;
      return `<option value="${id}">${tip} (ID: ${id})</option>`;
    });

    select.innerHTML =
      `<option value="" selected disabled>Izaberi predispitnu obavezu</option>` +
      options.join("");

  } catch (e) {
    console.error(e);
    select.innerHTML = `<option value="" selected disabled>Greška pri učitavanju PO</option>`;
    if (msg) { msg.style.color = "red"; msg.innerText = "Ne mogu da učitam predispitne obaveze (proveri endpoint u backend-u)."; }
  }
}

async function ucitajPOZaPredmeteStudenta(upisaniPredmeti) {
  const poSelect = document.getElementById("drawerPoSelect");
  const poMsg = document.getElementById("drawerPoMsg");

  _poCache = [];
  if (poMsg) { poMsg.style.color = "#666"; poMsg.innerText = "Učitavanje predispitnih obaveza..."; }

  if (!poSelect) return;

  // reset dropdown
  poSelect.innerHTML = `<option value="" selected disabled>Izaberi predispitnu obavezu</option>`;

  const predmetIds = (upisaniPredmeti || [])
    .map(p => Number(p.predmetId ?? p.PredmetId ?? p.id ?? p.Id))
    .filter(x => !!x);

  if (predmetIds.length === 0) {
    if (poMsg) poMsg.innerText = "Student nije upisan ni na jedan predmet, nema PO.";
    return;
  }

  // za svaki predmet: probaj više ruta dok jedna ne uspe
  const results = await Promise.allSettled(
    predmetIds.map(async (pid) => {
      try {
        // očekujemo niz PO
        const poList = await apiGetFirst(ROUTE.PO_ZA_PREDMET_TRY(pid));
        return Array.isArray(poList) ? poList : [];
      } catch (e) {
        // Ako backend vraća 404 kad nema PO – tretiraj kao prazno
        const msg = (e?.message || "").toLowerCase();
        if (msg.includes("404")) return [];
        throw e;
      }
    })
  );

  // spoji i deduplikuj po id-u
  const merged = [];
  for (const r of results) {
    if (r.status === "fulfilled") merged.push(...r.value);
  }

  const seen = new Set();
  _poCache = merged.filter(x => {
    const id = Number(x.id ?? x.Id ?? x.poId ?? x.PoId);
    if (!id) return false;
    if (seen.has(id)) return false;
    seen.add(id);
    return true;
  });

  if (_poCache.length === 0) {
    if (poMsg) poMsg.innerText = "Nema predispitnih obaveza za predmete na koje je student upisan.";
    return;
  }

  // napuni dropdown
  const options = _poCache.map(po => {
    const poId = Number(po.id ?? po.Id ?? po.poId ?? po.PoId);
    const tip = po.tip ?? po.Tip ?? "PO";
    const max = po.maxBodova ?? po.MaxBodova ?? "";
    const label = max !== "" ? `${tip} (max ${max})` : `${tip} (ID ${poId})`;
    return `<option value="${poId}">${label}</option>`;
  });

  poSelect.innerHTML = `<option value="" selected disabled>Izaberi predispitnu obavezu</option>` + options.join("");
  if (poMsg) poMsg.innerText = "";
}

async function unesiBodoveZaPO() {
  const studentId = Number(document.getElementById("selectedStudentId")?.value || 0);
  const poId = Number(document.getElementById("drawerPoSelect")?.value || 0);
  const bodovi = Number(document.getElementById("drawerPoBodovi")?.value || 0);

  const msg = document.getElementById("drawerPoMsg");
  if (msg) { msg.style.color = "red"; msg.innerText = ""; }

  if (!studentId) { if (msg) msg.innerText = "Nije izabran student."; return; }
  if (!poId) { if (msg) msg.innerText = "Izaberi predispitnu obavezu."; return; }
  if (Number.isNaN(bodovi) || bodovi < 0) { if (msg) msg.innerText = "Unesi validne bodove."; return; }

  // DTO: UnesiBodovePODto
  const dto = { studentId, poId, bodovi };

  try {
    await apiPost(ROUTE.UNESI_BODOVE_PO, dto);
    if (msg) { msg.style.color = "green"; msg.innerText = "Bodovi su uspešno evidentirani!"; }
  } catch (e) {
    console.error(e);

    // fallback ako backend traži PascalCase
    try {
      await apiPost(ROUTE.UNESI_BODOVE_PO, {
        StudentId: studentId,
        PoId: poId,
        Bodovi: bodovi
      });
      if (msg) { msg.style.color = "green"; msg.innerText = "Bodovi su uspešno evidentirani!"; }
    } catch (e2) {
      console.error(e2);
      if (msg) msg.innerText = "Greška pri evidenciji bodova (proveri DTO/endpoint u Network tabu).";
    }
  }
}
window.unesiBodoveZaPO = unesiBodoveZaPO;