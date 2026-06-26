let _ispitiCache = [];
let _predmetiCache = [];

/* ============================================================
   ✅ RUTE iz Swagger-a
   ============================================================ */
const ROUTE = {
  // ✅ GET lista ispita (ako imaš drugi endpoint, promeni ovde)
  GET_ISPITI: "Ispit", // često bude "Ispit" ili "Ispit/" ili "Ispit/vratiSve..."

  // ✅ POST /api/Ispit/add/{predmetId}
  ADD_ISPIT: (predmetId) => `Ispit/add/${predmetId}`,

  // ✅ POST /api/PredispitneObaveze/add/{predmetId}
  ADD_PREDISPITNA: (predmetId) => `PredispitneObaveze/add/${predmetId}`,

  // ✅ GET predmeti (kod tebe je ranije bilo 404 za Predmeti/vratiSvePredmete)
  SVI_PREDMETI_PRIMARY: "Predmet/vratiSvePredmete",
  SVI_PREDMETI_FALLBACK: "Predmeti/vratiSvePredmete",

  // ✅ povezivanje ispit-predmet (TI ZAMENI tačnu rutu iz Swagger-a!)
  // npr. može biti: "Admin/povezi-ispit", "Admin/povezi-ispit-sa-predmetom", itd.
  POVEZI_ISPIT_PREDMET: "Admin/povezi-ispit-sa-predmetom",
};
/* ============================================================
   KRAJ RUTA
   ============================================================ */


// -------------------- RENDER TABELA --------------------
function renderIspite(ispiti) {
  const tbody = document.getElementById("ispitTable");
  tbody.innerHTML = "";

  if (!ispiti || ispiti.length === 0) {
    tbody.innerHTML = "<tr><td colspan='5'>Trenutno nema ispita.</td></tr>";
    return;
  }

  ispiti.forEach(i => {
    const id = i.id ?? i.Id;

    const rok = i.rok ?? i.Rok ?? "";
    const godina = i.godina ?? i.Godina ?? "";
    const datum = i.datum ?? i.Datum ?? "";
    const maxBodova = i.maxBodova ?? i.MaxBodova ?? "";

    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${id ?? ""}</td>
      <td>${rok}</td>
      <td>${godina}</td>
      <td>${datum}</td>
      <td>${maxBodova}</td>
    `;
    tbody.appendChild(tr);
  });
}


// -------------------- UCITAJ ISPITE --------------------
async function loadIspite() {
  const tbody = document.getElementById("ispitTable");
  tbody.innerHTML = "<tr><td colspan='5'>Učitavanje...</td></tr>";

  try {
    // pokušaj 1
    let ispiti;
    try {
      ispiti = await apiGet(ROUTE.GET_ISPITI);
    } catch {
      // pokušaj 2 - ako backend traži "Ispit/"
      ispiti = await apiGet("Ispit/vratiSveIspite");
    }

    _ispitiCache = Array.isArray(ispiti) ? ispiti : [];
    renderIspite(_ispitiCache);

    // ✅ osveži dropdown za povezivanje
    popuniIspiteDropdown();

  } catch (e) {
    console.error(e);
    tbody.innerHTML = "<tr><td colspan='5'>Greška pri učitavanju ispita.</td></tr>";
  }
}


// -------------------- UCITAJ PREDMETE (dropdown) --------------------
async function ucitajPredmeteDropdown() {
  // svi select-ovi koji koriste predmete
  const selects = [
    document.getElementById("ispitPredmetId"),
    document.getElementById("poPredmetId"),
    document.getElementById("piPredmet"),
  ].filter(Boolean);

  if (selects.length === 0) return;

  // placeholder svima
  selects.forEach(sel => {
    sel.innerHTML = `<option value="" selected disabled>Izaberi predmet</option>`;
  });

  try {
    let predmeti;
    try {
      predmeti = await apiGet(ROUTE.SVI_PREDMETI_PRIMARY);
    } catch (e1) {
      // fallback ako ti je controller "Predmeti"
      predmeti = await apiGet(ROUTE.SVI_PREDMETI_FALLBACK);
    }

    _predmetiCache = Array.isArray(predmeti) ? predmeti : [];

    const options = _predmetiCache.map(p => {
      const id = p.id ?? p.Id;
      const naziv = p.naziv ?? p.Naziv ?? p.ime ?? p.Ime ?? `Predmet ${id}`;
      return `<option value="${id}">${naziv}</option>`;
    }).join("");

    selects.forEach(sel => {
      sel.innerHTML = `<option value="" selected disabled>Izaberi predmet</option>` + options;
    });

  } catch (e) {
    console.error(e);
    selects.forEach(sel => {
      sel.innerHTML = `<option value="" selected disabled>Greška pri učitavanju predmeta</option>`;
    });
  }
}


// -------------------- POPUNI ISPITE DROPDOWN (za povezivanje) --------------------
function popuniIspiteDropdown() {
  const sel = document.getElementById("piIspit");
  if (!sel) return;

  sel.innerHTML = `<option value="" selected disabled>Izaberi ispit</option>`;

  const options = _ispitiCache.map(i => {
    const id = i.id ?? i.Id;
    const rok = i.rok ?? i.Rok ?? "";
    const godina = i.godina ?? i.Godina ?? "";
    return `<option value="${id}">${rok} (${godina}) [${id}]</option>`;
  }).join("");

  sel.innerHTML += options;
}


// -------------------- DODAJ ISPIT (POST /Ispit/add/{predmetId}) --------------------
async function addIspit(e) {
  if (e) e.preventDefault();

  const msgDiv = document.getElementById("ispitMsg");
  msgDiv.style.color = "red";
  msgDiv.innerText = "";

  const predmetId = parseInt(document.getElementById("ispitPredmetId").value, 10);
  const rokEl = document.getElementById("ispitniRok");
  const godEl = document.getElementById("ispitGodina");
  const datumEl = document.getElementById("ispitDatum");
  const maxBodEl = document.getElementById("ispitMaxBodova");

  const rok = (rokEl.value || "").trim();
  const godina = parseInt(godEl.value, 10);
  const datum = (datumEl.value || "").trim();  // input type="date" → "YYYY-MM-DD"
  const maxBodova = parseInt(maxBodEl.value, 10);

  if (!predmetId || !rok || !godina || !datum || !maxBodova) {
    msgDiv.innerText = "Popuni sva polja i izaberi predmet!";
    return;
  }

  // ✅ payload (tipično ide u body)
  const ispit = { Rok: rok, Godina: godina, Datum: datum, MaxBodova: maxBodova };

  try {
    await apiPost(ROUTE.ADD_ISPIT(predmetId), ispit);

    msgDiv.style.color = "green";
    msgDiv.innerText = "Ispit je uspešno dodat!";

    // reset
    document.getElementById("ispitPredmetId").value = "";
    rokEl.value = "";
    godEl.value = "";
    datumEl.value = "";
    maxBodEl.value = "";

    // osveži tabelu + dropdown
    await loadIspite();

    setTimeout(() => (msgDiv.innerText = ""), 3000);
  } catch (err) {
    console.error(err);
    msgDiv.innerText = "Greška pri dodavanju ispita! (proveri payload u Swagger-u)";
  }
}
window.addIspit = addIspit;


// -------------------- DODAJ PREDISPITNU (POST /PredispitneObaveze/add/{predmetId}) --------------------
async function addPredispitna(e) {
  if (e) e.preventDefault();

  const msgDiv = document.getElementById("obavezaMsg");
  msgDiv.style.color = "red";
  msgDiv.innerText = "";

  const predmetId = parseInt(document.getElementById("poPredmetId").value, 10);
  const tip = (document.getElementById("poTip").value || "").trim();
  const maxBodova = parseInt(document.getElementById("poMaxBodova").value, 10);
  const obavezna = (document.getElementById("poObavezna").value || "") === "true";

  if (!predmetId || !tip || !maxBodova || isNaN(maxBodova)) {
    msgDiv.innerText = "Popuni sva polja i izaberi predmet!";
    return;
  }

  // ✅ payload - prilagođen tipičnom DTO-u
  // Ako backend očekuje druga imena polja, promeni ovde (PascalCase je najbezbolnije).
  const dto = { Tip: tip, MaxBodova: maxBodova, Obavezna: obavezna };

  try {
    await apiPost(ROUTE.ADD_PREDISPITNA(predmetId), dto);

    msgDiv.style.color = "green";
    msgDiv.innerText = "Predispitna obaveza je uspešno dodata!";

    // reset
    document.getElementById("poPredmetId").value = "";
    document.getElementById("poTip").value = "";
    document.getElementById("poMaxBodova").value = "";
    document.getElementById("poObavezna").value = "";

    setTimeout(() => (msgDiv.innerText = ""), 3000);
  } catch (err) {
    console.error(err);
    msgDiv.innerText = "Greška pri dodavanju predispitne obaveze! (proveri payload u Swagger-u)";
  }
}
window.addPredispitna = addPredispitna;


// -------------------- POVEŽI ISPIT ↔ PREDMET (PoveziIspitDto) --------------------
async function poveziIspitPredmet(e) {
  if (e) e.preventDefault();

  const msg = document.getElementById("piMsg");
  msg.style.color = "red";
  msg.innerText = "";

  const ispitId = parseInt(document.getElementById("piIspit").value, 10);
  const predmetId = parseInt(document.getElementById("piPredmet").value, 10);

  if (!ispitId || !predmetId) {
    msg.innerText = "Izaberi i ispit i predmet!";
    return;
  }

  // ✅ DTO koji si poslala (PascalCase!)
  const dto = { IspitId: ispitId, PredmetId: predmetId };

  try {
    await apiPost(ROUTE.POVEZI_ISPIT_PREDMET, dto);

    msg.style.color = "green";
    msg.innerText = "Ispit je uspešno povezan sa predmetom!";

    document.getElementById("piIspit").value = "";
    document.getElementById("piPredmet").value = "";

    setTimeout(() => (msg.innerText = ""), 3000);
  } catch (err) {
    console.error(err);
    msg.innerText = "Greška pri povezivanju (proveri tačnu Admin rutu u Swagger-u).";
  }
}
window.poveziIspitPredmet = poveziIspitPredmet;


// -------------------- INIT --------------------
document.addEventListener("DOMContentLoaded", async () => {
  await ucitajPredmeteDropdown();
  await loadIspite();
});