async function loadMaterialsStudent() {
  const materials = await apiGet("Materijal");
  const table = document.getElementById("materialTable");
  table.innerHTML = "";

  materials.forEach(m => {
    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${m.id}</td>
      <td>${m.naziv ?? ""}</td>
      <td>${m.opis ?? ""}</td>
    `;
    table.appendChild(tr);
  });
}

loadMaterialsStudent();
