const studentId = localStorage.getItem("studentId");

document.addEventListener("DOMContentLoaded", () => {
    if (!studentId) {
        window.location.href = "login.html";
        return;
    }
    inicijalizujStranicu();
});

async function inicijalizujStranicu() {
    await ucitajOblastiZaOcenjivanje();
    osveziSvePreporuke();
}

async function ucitajOblastiZaOcenjivanje() {
    const container = document.getElementById("oblastiOcenjivanje");
    try {
        const oblasti = await apiGet(`Oblast/vratiSveOblasti`); 
        
        let html = `
            <div class="oblast-row" style="background: #f0f0f0; font-weight: bold; border: 1px solid #ddd;">
                <div>Naziv Oblasti</div>
                <div>Interesovanje (1-10)</div>
                <div>Razumevanje (1-10)</div>
            </div>`;

        oblasti.forEach(o => {
            html += `
                <div class="oblast-row" data-id="${o.id || o.Id}">
                    <div style="font-weight: 500;">${o.ime || o.Ime}</div>
                    <input type="number" class="input-mini interes" value="5" min="1" max="10">
                    <input type="number" class="input-mini razume" value="5" min="1" max="10">
                </div>`;
        });
        container.innerHTML = html;
    } catch (e) { 
        container.innerHTML = "Greška pri učitavanju oblasti. Proverite rutu /api/Oblast."; 
    }
}

async function sacuvajOceneOblasti() {
    const rows = document.querySelectorAll(".oblast-row[data-id]");
    const trenutniDatum = new Date().toISOString();

    try {
        for (let row of rows) {
            const body = {
                studentId: parseInt(studentId),
                oblastId: parseInt(row.dataset.id),
                ocenaInteresovanje: parseInt(row.querySelector(".interes").value),
                ocenaRazumevanje: parseInt(row.querySelector(".razume").value),
                datum: trenutniDatum
            };
            await apiPost(`Admin/bavi-se`, body);
        }

        alert("Ocene su uspešno sačuvane!");
        osveziSvePreporuke();
    } catch (e) {
        console.error(e);
        alert("Došlo je do greške pri čuvanju ocena.");
    }
}

async function osveziSvePreporuke() {
    const studentId = localStorage.getItem("studentId");
    const semestar = document.getElementById("selectSemestar").value;
    
    const query = `?semestar=${semestar}`;

    puniPreporuku("preporukaAfiniteti", `Preporuka/${studentId}/interesovanje${query}`, "Afinitet");
    puniPreporuku("preporukaMaterijali", `Preporuka/${studentId}/materijali${query}`, "Materijala");
    puniPreporuku("preporukaProlaznost", `Preporuka/${studentId}/prolaznost${query}`, "Prolaznost", "%");
    puniPreporuku("preporukaOcena", `Preporuka/${studentId}/ocena${query}`, "Ocena");
    puniPreporuku("preporukaPredispitne", `Preporuka/${studentId}/predispitne${query}`, "Poena");
}

async function puniPreporuku(elementId, endpoint, label, sufiks = "") {
    const container = document.getElementById(elementId);
    try {
        const podaci = await apiGet(endpoint);
        
        if (!podaci || podaci.length === 0) {
            container.innerHTML = "<p style='font-size:12px; color:#888; padding:10px;'>Nema preporuka.</p>";
            return;
        }

        container.innerHTML = podaci.map(p => {
            const id = p.id || p.Id;
            const ime = p.ime || p.Ime;
            const vrednost = p.vrednost ?? p.Vrednost ?? 0;

            return `
                <div class="recommendation-item">
                    <div>
                        <a href="predmet_detalji.html?id=${id}" style="color: #0056b3; font-weight: bold; text-decoration: none;">
                            ${ime}
                        </a>
                        <br>
                        <small style="color: #666;">${label}: <strong>${vrednost}${sufiks}</strong></small>
                    </div>
                    <button class="btn-view" onclick="window.location.href='predmet_detalji.html?id=${id}'">Detalji</button>
                </div>
            `;
        }).join("");
    } catch (e) {
        container.innerHTML = "<p style='color:red; font-size:11px; padding:10px;'>Greška u komunikaciji.</p>";
    }
}