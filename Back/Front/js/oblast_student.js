async function loadAreasStudent() {
  const areas = await apiGet("Oblast");
  const table = document.getElementById("areaTable");
  table.innerHTML = "";

  areas.forEach(o => {
    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${o.id}</td>
      <td>${o.naziv ?? ""}</td>
    `;
    table.appendChild(tr);
  });
}

loadAreasStudent();
