const params = new URLSearchParams(window.location.search);
const trenutniPredmetId = params.get('id');

document.addEventListener("DOMContentLoaded", () => {
    if (trenutniPredmetId) {
        inicijalizujStranicu();
    }
});

async function inicijalizujStranicu() {
    await Promise.all([
        ucitajOsnovneInfo(),
        ucitajSrodneINastavak(trenutniPredmetId),
        ucitajPredispitne(),
        ucitajNajboljiRok(),
        osveziMaterijale()
    ]);
}

async function ucitajOsnovneInfo() {
    try {
        const p = await apiGet(`Predmet/detalji/${trenutniPredmetId}`);
        document.getElementById("naslovPredmeta").innerText = p.ime || p.Ime;
        document.getElementById("espb").innerText = p.espb || p.Espb;
        document.getElementById("semestar").innerText = p.semestar || p.Semestar;
        document.getElementById("tipPredmeta").innerText = p.tip || p.Tip;
    } catch (e) { console.error(e); }
}

async function ucitajSrodneINastavak(predmetId) {
    const slicniContainer = document.getElementById("slicniPredmeti");
    const nastavakContainer = document.getElementById("nastavakPredmeti");

    try {
        const data = await apiGet(`Admin/${predmetId}/srodni-i-nastavak`);

        if (data.slicniPoOblastima && data.slicniPoOblastima.length > 0) {
            slicniContainer.innerHTML = data.slicniPoOblastima.map(p => `
                <div class="recommendation-item">
                    <div style="cursor:pointer;" onclick="window.location.href='predmet_detalji.html?id=${p.id}'">
                        <strong>${p.ime}</strong><br>
                        <small style="color: #666;">Oblast: ${p.zajednickaOblast}</small>
                    </div>
                </div>
            `).join("");
        } else {
            slicniContainer.innerHTML = "<p>Nema sličnih predmeta.</p>";
        }

        if (data.preporuceniNastavak && data.preporuceniNastavak.length > 0) {
            nastavakContainer.innerHTML = data.preporuceniNastavak.map(p => `
                <div class="recommendation-item">
                    <div style="cursor:pointer;" onclick="window.location.href='predmet_detalji.html?id=${p.id}'">
                        <strong>${p.ime}</strong>
                        ${p.isMandatory ? '<span class="tag" style="background:#ffebee; color:#c62828;">Obavezno</span>' : ''}
                    </div>
                </div>
            `).join("");
        } else {
            nastavakContainer.innerHTML = "<p>Nema predviđenog nastavka.</p>";
        }

    } catch (e) {
        console.error("Greška pri učitavanju srodnih podataka:", e);
    }
}

async function ucitajPredispitne() {
    const container = document.getElementById("predispitneSadrzaj");
    try {
        const podaci = await apiGet(`Predmet/${trenutniPredmetId}/predispitne`);
        if (!podaci || podaci.length === 0) return;

        let html = '<div style="display: flex; flex-direction: column; gap: 10px;">';
        podaci.forEach(o => {
            const isObavezna = o.obavezna === true;
            const klasa = isObavezna ? 'status-required' : 'status-optional';
            html += `
                <div class="row-item">
                    <div>
                        <span class="badge ${klasa}">${isObavezna ? 'Obavezno' : 'Opciono'}</span>
                        <span style="margin-left: 10px; font-weight: 500;">${o.tip}</span>
                    </div>
                    <div style="font-weight: bold;">${o.maxBodova} poena</div>
                </div>`;
        });
        container.innerHTML = html + '</div>';
    } catch (e) { container.innerHTML = "Podaci o obavezama nisu dostupni."; }
}

async function ucitajNajboljiRok() {
    try {
        const n = await apiGet(`Admin/najbolji-rok/${trenutniPredmetId}`);
        if (n) {
            document.getElementById("rokNaziv").innerText = n.rok;
            document.getElementById("rokStatistika").innerHTML = 
                `Prolaznost: ${n.procenatProlaznosti}% | Izašlo: ${n.ukupnoIzaslo}`;
        }
    } catch (e) { document.getElementById("rokNaziv").innerText = "Nema podataka"; }
}

async function osveziMaterijale() {
    const metoda = document.getElementById("metodaPreporuke").value;
    const container = document.getElementById("materijaliSadrzaj");
    
    container.innerHTML = "Učitavanje preporuka...";

    try {
        const urlRute = `Preporuka/predmet/${trenutniPredmetId}/preporuka-materijala/${metoda}`;
        const materijali = await apiGet(urlRute);
        
        if (!materijali || materijali.length === 0) {
            container.innerHTML = "Trenutno nema materijala za izabrani kriterijum.";
            return;
        }

        container.innerHTML = materijali.map(m => {
            const naziv = m.ime || m.Ime || "Bez naziva";
            const tip = m.tip || m.Tip || "Materijal";
            const url = m.url || m.Url || "#";

            let opis = "";

            if (metoda === "oblasti") {
                const oblasti = m.naziviOblasti || m.NaziviOblasti || [];
                const broj = m.brojZajednickihOblasti || m.BrojZajednickihOblasti || 0;
                opis = `Pokriva oblasti (${broj}): ${oblasti.join(", ")}`;
            } 
            else if (metoda === "godina") {
                const g = m.vrednost ?? m.Vrednost ?? "Nije navedena";
                opis = `Godina izdanja/akreditacije: ${g}.`;
            }
            else if (metoda === "vaznost") {
                const v = m.vrednost ?? m.Vrednost ?? 0;
                const formatiranaVrednost = typeof v === 'number' ? v.toFixed(2) : v;
                opis = `Stepen važnosti za pripremu ispita: ${formatiranaVrednost}`;
            }

            return `
                <div class="row-item">
                    <div style="display: flex; flex-direction: column;">
                        <span style="font-weight: 600;">
                            <small style="color:#888; font-weight: 400;">[${tip}]</small> ${naziv}
                        </span>
                        <span style="font-size: 13px; color: #666; margin-top: 4px;">${opis}</span>
                    </div>
                    <button type="button" onclick="window.open('${url}')" style="padding: 4px 12px; cursor: pointer; background: #fff; border: 1px solid #ccc;">Pristupi</button>
                </div>
            `;
        }).join("");

    } catch (e) {
        console.error("Greška pri učitavanju:", e);
        container.innerHTML = "Greška u komunikaciji sa serverom pri dobavljanju preporuka.";
    }
}