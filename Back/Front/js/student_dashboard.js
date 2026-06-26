async function loadStudentDashboard() {
    const studentId = localStorage.getItem("studentId");
    if (!studentId) {
        window.location.href = "login.html";
        return;
    }

    try {
        const slusa = await apiGet(`Students/${studentId}/slusa`);
        fillSlusaTable(slusa);

        const polozeni = await apiGet(`Students/${studentId}/polozeni`);
        fillTable("polozeniTable", polozeni, ["Predmet", "Ocena", "Rok"]);

        const istorija = await apiGet(`Students/${studentId}/istorija-ispita`);
        fillTable("istorijaTable", istorija, ["Predmet", "Ocena", "Rok"]);

        const predispitne = await apiGet(`Students/${studentId}/predispitne-rezultati`);
        fillTable("predispitneTable", predispitne, ["predmet", "obaveza", "osvojeno"]);

        if (polozeni && polozeni.length > 0) {
        let ukupnoEspb = 0;
        let sumaOcena = 0;

        polozeni.forEach(ispit => {
            const espb = ispit.espb || 0;
            const ocena = ispit.ocena || 0;
            
            ukupnoEspb += espb;
            sumaOcena += ocena;
        });

        const prosek = sumaOcena / polozeni.length;

        document.getElementById("statEspb").innerText = ukupnoEspb;
        document.getElementById("statProsek").innerText = prosek.toFixed(2);
        document.getElementById("statPolozeno").innerText = polozeni.length;
    } else {
        document.getElementById("statEspb").innerText = "0";
        document.getElementById("statProsek").innerText = "0.00";
        document.getElementById("statPolozeno").innerText = "0";
    }

    } catch (err) {
        console.error("Greška pri učitavanju panela:", err);
    }
}

function fillTable(tableId, data, properties) {
    const table = document.getElementById(tableId);
    if (!table) return;

    if (!data || data.length === 0) {
        table.innerHTML = `<tr><td colspan="${properties.length}">Nema zabeleženih podataka.</td></tr>`;
        return;
    }

    table.innerHTML = data.map(item => `
        <tr>
            ${properties.map(prop => {
                const val = item[prop] ?? item[prop.toLowerCase()] ?? "-";
                return `<td>${val}</td>`;
            }).join("")}
        </tr>
    `).join("");
}

function fillSlusaTable(data) {
    const table = document.getElementById("slusaTable");
    if (!table) return;

    if (!data || data.length === 0) {
        table.innerHTML = "<tr><td colspan='3'>Nema upisanih predmeta.</td></tr>";
        return;
    }

    table.innerHTML = data.map(p => {
        const id = p.id;
        const ime = p.ime;
        const semestar = p.semestar || "-";
        const espb = p.espb || "-";

        return `
            <tr>
                <td>
                    <a href="predmet_detalji.html?id=${id}" 
                       style="color: #0056b3; font-weight: 600; text-decoration: none;">
                       ${ime}
                    </a>
                </td>
                <td>${semestar}.</td>
                <td>${espb}</td>
            </tr>
        `;
    }).join("");
}

document.addEventListener("DOMContentLoaded", loadStudentDashboard);