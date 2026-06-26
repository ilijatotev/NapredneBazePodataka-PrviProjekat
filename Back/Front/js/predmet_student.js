async function loadSubjectsStudent() {
  const subjects = await apiGet("Predmet/VratiSvePredmete");
  const table = document.getElementById("subjectTable");
  table.innerHTML = "";

  subjects.forEach(p => {
    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${p.id}</td>
      <td>${p.naziv ?? ""}</td>
      <td>${p.sifra ?? ""}</td>
    `;
    table.appendChild(tr);
  });
}

loadSubjectsStudent();
