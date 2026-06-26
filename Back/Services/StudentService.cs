using Neo4j.Driver;
using Back.Models;

namespace Back.Services
{
    public class StudentService
    {
        private readonly IDriver _driver;
        public StudentService(IDriver driver)
        {
            _driver = driver;
        }

        public async Task<List<Student>> VratiSveStudente()
        {
            const string query = @"
                MATCH (s:Student)
                RETURN s
                ORDER BY s.ID
            ";

            var studenti = new List<Student>();

            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Read));
            var cursor = await session.RunAsync(query);

            await cursor.ForEachAsync(record =>
            {
                var node = record["s"].As<INode>();

                studenti.Add(new Student
                {
                    Id = node.Properties.TryGetValue("Id", out var idVal) ? Convert.ToInt32(idVal) : 0,
                    BrIndeksa = node.Properties.TryGetValue("BrIndeksa", out var brIndVal) ? brIndVal?.ToString() ?? "" : "",
                    Ime = node.Properties.TryGetValue("Ime", out var imeVal) ? imeVal?.ToString() ?? "" : "",
                    Godina = node.Properties.TryGetValue("Godina", out var godVal) ? Convert.ToInt32(godVal) : 0,
                    Smer = node.Properties.TryGetValue("Smer", out var smerVal) ? smerVal?.ToString() ?? "" : "",
                    Akreditacija = node.Properties.TryGetValue("Akreditacija", out var akrVal) ? akrVal?.ToString() ?? "" : "",
                    Sifra = node.Properties.TryGetValue("Sifra", out var sifraVal) ? sifraVal?.ToString() ?? "" : ""
                });
            });

            return studenti;
        }

        public async Task<Student?> VratiStudentaPoId(int id)
        {
            const string query = @"
                MATCH (s:Student {Id: $id})
                RETURN s
                LIMIT 1
            ";

            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Read));
            var cursor = await session.RunAsync(query, new { id });

            var record = await cursor.SingleOrDefaultAsync();
            if (record == null) return null;

            var node = record["s"].As<INode>();

            return new Student
            {
                Id = node.Properties.TryGetValue("Id", out var idVal) ? Convert.ToInt32(idVal) : 0,
                BrIndeksa = node.Properties.TryGetValue("BrIndeksa", out var brIndVal) ? brIndVal?.ToString() ?? "" : "",
                Ime = node.Properties.TryGetValue("Ime", out var imeVal) ? imeVal?.ToString() ?? "" : "",
                Godina = node.Properties.TryGetValue("Godina", out var godVal) ? Convert.ToInt32(godVal) : 0,
                Smer = node.Properties.TryGetValue("Smer", out var smerVal) ? smerVal?.ToString() ?? "" : "",
                Akreditacija = node.Properties.TryGetValue("Akreditacija", out var akrVal) ? akrVal?.ToString() ?? "" : "",
                Sifra = node.Properties.TryGetValue("Sifra", out var sifraVal) ? sifraVal?.ToString() ?? "" : ""
            };
        }

        public async Task<List<Student>> VratiStudentePoGodini(int godina)
        {
            await using var session = _driver.AsyncSession();

            var query = @"
            MATCH (s:Student)
            WHERE s.Godina = $godina
            RETURN s
            ORDER BY s.Id
            ";

            var result = await session.RunAsync(query, new { godina });

            var studenti = await result.ToListAsync(r =>
            {
                var node = r["s"].As<INode>();
                return new Student
                {
                    Id = Convert.ToInt32(node.Properties["Id"]),
                    Ime = node.Properties["Ime"].ToString(),
                    BrIndeksa = node.Properties["BrIndeksa"].ToString(),
                    Godina = Convert.ToInt32(node.Properties["Godina"]),
                    Smer = node.Properties["Smer"].ToString(),
                    Akreditacija = node.Properties["Akreditacija"].ToString(),
                    Sifra = node.Properties["Sifra"].ToString()
                };
            });

            return studenti;
        }

        public async Task<List<Student>> VratiStudentePoSmeru(string smer)
        {
            await using var session = _driver.AsyncSession();

            var query = @"
            MATCH (s:Student)
            WHERE s.Smer = $smer
            RETURN s
            ORDER BY s.Id
            ";

            var result = await session.RunAsync(query, new { smer });

            var studenti = await result.ToListAsync(r =>
            {
                var node = r["s"].As<INode>();
                return new Student
                {
                    Id = Convert.ToInt32(node.Properties["Id"]),
                    Ime = node.Properties["Ime"].ToString(),
                    BrIndeksa = node.Properties["BrIndeksa"].ToString(),
                    Godina = Convert.ToInt32(node.Properties["Godina"]),
                    Smer = node.Properties["Smer"].ToString(),
                    Akreditacija = node.Properties["Akreditacija"].ToString(),
                    Sifra = node.Properties["Sifra"].ToString()
                };
            });

            return studenti;
        }

        public async Task<long> UpdateStudenta(Student student)
        {
            const string query = @"
                MATCH (s:Student {Id: $id})
                SET s.Ime = $ime,
                    s.Godina = $godina,
                    s.Smer = $smer,
                    s.Akreditacija = $akreditacija
                RETURN count(s) AS updated
            ";

            await using var session = _driver.AsyncSession(o => o
            .WithDefaultAccessMode(AccessMode.Write)
            .WithDatabase("neo4j"));

            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new
                {
                    id = student.Id,
                    ime = student.Ime,
                    godina = student.Godina,
                    smer = student.Smer,
                    akreditacija = student.Akreditacija
            });

            var record = await cursor.SingleAsync();
            return record["updated"].As<long>();
            });
        }

        public async Task<long> ObrisiStudenta(int id)
        {
            const string query = @"
            MATCH (s:Student {Id: $id})
            WITH s, count(s) AS found
            DETACH DELETE s
            RETURN found AS deleted
            ";

            await using var session = _driver.AsyncSession(o => o
            .WithDefaultAccessMode(AccessMode.Write)
            .WithDatabase("neo4j"));

            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { id });
                var record = await cursor.SingleAsync();
                return record["deleted"].As<long>();
            });
        }

        public async Task<int> DodajStudenta(Student student)
        {
            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Write));

            return await session.ExecuteWriteAsync(async tx =>
            {
                var query = @"
                MATCH (s:Student)
                WITH coalesce(max(s.Id), 0) + 1 AS newId
                CREATE (st:Student {
                Id: newId,
                BrIndeksa: $brIndeksa,
                Ime: $ime,
                Godina: $godina,
                Smer: $smer,
                Akreditacija: $akreditacija,
                Sifra: $sifra
                })
                RETURN newId AS id
                ";

                var cursor = await tx.RunAsync(query, new
                {
                    brIndeksa = student.BrIndeksa,
                    ime = student.Ime,
                    godina = student.Godina,
                    smer = student.Smer,
                    akreditacija = student.Akreditacija,
                    sifra = student.Sifra
                });

                var record = await cursor.SingleAsync();
                return record["id"].As<int>();
            });
        }
        
        public async Task<Student?> LoginStudentAsync(string brIndeksa, string sifra)
        {
            await using var session = _driver.AsyncSession();
            var cursor = await session.RunAsync(@"
            MATCH (s:Student {BrIndeksa: $brIndeksa, Sifra: $sifra})
            RETURN s
            LIMIT 1
            ", new { brIndeksa, sifra });

            var record = await cursor.SingleOrDefaultAsync();
            if (record == null) return null;

            var node = record["s"].As<INode>();

            return new Student
            {
                Id = node.Properties.TryGetValue("Id", out var idVal) ? Convert.ToInt32(idVal) : 0,
                Ime = node.Properties.TryGetValue("Ime", out var imeVal) ? imeVal?.ToString() ?? "" : "",
                BrIndeksa = node.Properties.TryGetValue("BrIndeksa", out var brVal) ? brVal?.ToString() ?? "" : "",
                Sifra = node.Properties.TryGetValue("Sifra", out var sifVal) ? sifVal?.ToString() ?? "" : "",
                Godina = node.Properties.TryGetValue("Godina", out var godVal) ? Convert.ToInt32(godVal) : 0,
                Smer = node.Properties.TryGetValue("Smer", out var smerVal) ? smerVal?.ToString() ?? "" : "",
                Akreditacija = node.Properties.TryGetValue("Akreditacija", out var akrVal) ? akrVal?.ToString() ?? "" : ""
            };
        }
    
        public async Task<List<dynamic>> VratiPolozeneIspite(int studentId)
        {
            await using var session = _driver.AsyncSession();
            const string query = @"
                MATCH (s:Student {Id: $studentId})-[r:IZASAO_NA]->(i:Ispit)-[:ISPIT_IZ]->(p:Predmet)
                WHERE r.ocena > 5
                RETURN p.Ime AS Predmet, r.ocena AS Ocena, i.Rok AS Rok, p.Espb AS Espb, r.datum AS Datum
                ORDER BY r.datum DESC";

            return await session.ExecuteReadAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId });
                return (await cursor.ToListAsync()).Select(record => new {
                    Predmet = record["Predmet"].As<string>(),
                    Espb = record["Espb"].As<int>(),
                    Ocena = record["Ocena"].As<int>(),
                    Rok = record["Rok"].As<string>(),
                    Datum = record["Datum"].As<string>()
                }).Cast<dynamic>().ToList();
            });
        }

        public async Task<List<dynamic>> VratiPredmeteKojeSlusa(int studentId)
        {
            await using var session = _driver.AsyncSession();
            const string query = @"
                MATCH (s:Student {Id: $studentId})-[:UPISAN_NA]->(p:Predmet)
                RETURN p.Id AS Id, p.Ime AS Ime, p.Semestar AS Semestar, p.Espb AS Espb";

            return await session.ExecuteReadAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId });
                return (await cursor.ToListAsync()).Select(record => new {
                    Id = record["Id"].As<int>(),
                    Ime = record["Ime"].As<string>(),
                    Semestar = record["Semestar"].As<int>(),
                    Espb = record["Espb"].As<int>()
                }).Cast<dynamic>().ToList();
            });
        }

        public async Task<List<dynamic>> VratiIstorijuIzlazaka(int studentId)
        {
            await using var session = _driver.AsyncSession();
            const string query = @"
                MATCH (s:Student {Id: $studentId})-[r:IZASAO_NA]->(i:Ispit)-[:ISPIT_IZ]->(p:Predmet)
                RETURN p.Ime AS Predmet, i.Rok AS Rok, r.ocena AS Ocena, r.datum AS Datum
                ORDER BY r.datum DESC";

            return await session.ExecuteReadAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId });
                return (await cursor.ToListAsync()).Select(record => new {
                    Predmet = record["Predmet"].As<string>(),
                    Rok = record["Rok"].As<string>(),
                    Ocena = record["Ocena"].As<int>(),
                    Datum = record["Datum"].As<string>()
                }).Cast<dynamic>().ToList();
            });
        }

        public async Task<List<dynamic>> VratiRezultatePredispitnih(int studentId) //ovde moze da se zameni da vraca samo predispitne za predmete koje jos student nije polozio
        {
            await using var session = _driver.AsyncSession();
            const string query = @"
                MATCH (s:Student {Id: $studentId})-[r:ISPUNIO]->(po:PredispitneObaveze)-[:OBAVEZE_ZA]->(p:Predmet)
                RETURN p.Ime AS Predmet, po.Tip AS Obaveza, r.poeni AS Osvojeno, po.MaxBodova AS Maksimalno
                ORDER BY p.Ime ASC";
/*
                MATCH (s:Student {Id: $studentId})
                OPTIONAL MATCH (s)-[r:IZASAO_NA]->(i:Ispit)-[:ISPIT_IZ]->(polozeni:Predmet)
                WHERE r.ocena > 5
                WITH collect(DISTINCT polozeni.Id) AS polozeniIds
                MATCH (s:Student {Id: $studentId})-[r:OSTVARIO_POENE]->(po:PredispitnaObaveza)<-[:IMA_OP]-(p:Predmet)
                RETURN p.Ime AS Predmet, po.Naziv AS Obaveza, r.poeni AS Osvojeno, po.MaxBodovi AS Maksimalno
                ORDER BY p.Ime ASC

*/               
            return await session.ExecuteReadAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId });
                return (await cursor.ToListAsync()).Select(record => new { 
                    Predmet = record["Predmet"].As<string>() ?? "Nepoznato",
                    Obaveza = record["Obaveza"].As<string>() ?? "Obaveza",
                    // Ako je null u bazi, stavi 0.0 umesto da pukne
                    Osvojeno = record["Osvojeno"].As<double?>() ?? 0.0, 
                    Maksimalno = record["Maksimalno"].As<double?>() ?? 0.0
        }).Cast<dynamic>().ToList();
        
                });
        }

    }
}