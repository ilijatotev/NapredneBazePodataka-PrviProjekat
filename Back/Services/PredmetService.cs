using Neo4j.Driver;
using Back.Models;
using Back.DTOs;

namespace Back.Services
{
    public class PredmetService //CRUD + vratiSve sto se ne koristi + VratiDetaljePredmeta
    {
        private readonly IDriver _driver;
        public PredmetService(IDriver driver)
        {
            _driver = driver;
        }

        public async Task<List<Predmet>> VratiSvePredmete()
        {
            const string query = @"
            MATCH (p:Predmet)
            RETURN p
            ORDER BY p.ID
            ";

            var predmeti = new List<Predmet>();

            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Read));
            var cursor = await session.RunAsync(query);

            await cursor.ForEachAsync(record =>
            {
                var node = record["p"].As<INode>();

                predmeti.Add(new Predmet
                {
                    Id = node.Properties.TryGetValue("Id", out var idVal) ? Convert.ToInt32(idVal) : 0,
                    Ime = node.Properties.TryGetValue("Ime", out var imeVal) ? imeVal?.ToString() ?? "" : "",
                    Semestar = node.Properties.TryGetValue("Semestar", out var semVal) ? Convert.ToInt32(semVal) : 0,
                    Tip = node.Properties.TryGetValue("Tip", out var tipVal) ? tipVal?.ToString() ?? "" : "",
                    Godina = node.Properties.TryGetValue("Godina", out var godVal) ? Convert.ToInt32(godVal) : 0,
                    Espb = node.Properties.TryGetValue("Espb", out var espbVal) ? Convert.ToInt32(espbVal) : 0,
                    Difficulty = node.Properties.TryGetValue("Difficulty", out var difVal) ? Convert.ToDouble(difVal) : 0
                });
            });
            return predmeti;
        }

        public async Task<Predmet?> VratiPredmetPoId(int id)
        {
            const string query = @"
                MATCH (p:Predmet {Id: $id})
                RETURN p
                LIMIT 1
            ";

            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Read));
            var cursor = await session.RunAsync(query, new { id });

            var record = await cursor.SingleOrDefaultAsync();
            if (record == null) return null;

            var node = record["p"].As<INode>();

            return new Predmet
            {
                Id = node.Properties.TryGetValue("Id", out var idVal) ? Convert.ToInt32(idVal) : 0,
                Ime = node.Properties.TryGetValue("Ime", out var imeVal) ? imeVal?.ToString() ?? "" : "",
                Semestar = node.Properties.TryGetValue("Semestar", out var semVal) ? Convert.ToInt32(semVal) : 0,
                Tip = node.Properties.TryGetValue("Tip", out var tipVal) ? tipVal?.ToString() ?? "" : "",
                Godina = node.Properties.TryGetValue("Godina", out var godVal) ? Convert.ToInt32(godVal) : 0,
                Espb = node.Properties.TryGetValue("Espb", out var espbVal) ? Convert.ToInt32(espbVal) : 0,
                Difficulty = node.Properties.TryGetValue("Difficulty", out var difVal) ? Convert.ToDouble(difVal) : 0
            };
        }

        public async Task<List<Predmet>> VratiPredmetePoSemestru(int semestar)
        {
            await using var session = _driver.AsyncSession();

            var query = @"
            MATCH (p:Predmet)
            WHERE p.Semestar = $semestar
            RETURN p
            ORDER BY p.Id
            ";

            var result = await session.RunAsync(query, new { semestar });

            var predmeti = await result.ToListAsync(r =>
            {
                var node = r["p"].As<INode>();
                return new Predmet
                {
                    Id = Convert.ToInt32(node.Properties["Id"]),
                    Ime = node.Properties["Ime"].ToString(),
                    Semestar = Convert.ToInt32(node.Properties["Semestar"]),
                    Tip = node.Properties["Tip"].ToString(),
                    Godina = Convert.ToInt32(node.Properties["Godina"]),
                    Espb = Convert.ToInt32(node.Properties["Espb"]),
                    Difficulty = Convert.ToDouble(node.Properties["Difficulty"])
                };
            });

            return predmeti;
        }

        public async Task<List<Predmet>> VratiPredmetePoGodini(int godina)
        {
            await using var session = _driver.AsyncSession();

            var query = @"
            MATCH (p:Predmet)
            WHERE p.Godina = $godina
            RETURN p
            ORDER BY p.Id
            ";

            var result = await session.RunAsync(query, new { godina });

            var predmeti = await result.ToListAsync(r =>
            {
                var node = r["p"].As<INode>();
                return new Predmet
                {
                    Id = Convert.ToInt32(node.Properties["Id"]),
                    Ime = node.Properties["Ime"].ToString(),
                    Semestar = Convert.ToInt32(node.Properties["Semestar"]),
                    Tip = node.Properties["Tip"].ToString(),
                    Godina = Convert.ToInt32(node.Properties["Godina"]),
                    Espb = Convert.ToInt32(node.Properties["Espb"]),
                    Difficulty = Convert.ToDouble(node.Properties["Difficulty"])
                };
            });

            return predmeti;
        }

        public async Task<long> UpdatePredmet(Predmet predmet)
        {
            const string query = @"
                MATCH (p:Predmet {Id: $id})
                SET p.Ime = $ime,
                    p.Semestar = $semestar,
                    p.Tip = $tip,
                    p.Godina = $godina,
                    p.Espb = $espb,
                    p.Difficulty = $difficulty
                RETURN count(p) AS updated
            ";

            await using var session = _driver.AsyncSession(o => o
            .WithDefaultAccessMode(AccessMode.Write)
            .WithDatabase("neo4j"));

            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new
                {
                    id = predmet.Id,
                    ime = predmet.Ime,
                    semestar = predmet.Semestar,
                    tip = predmet.Tip,
                    godina = predmet.Godina,
                    espb = predmet.Espb,
                    difficulty = predmet.Difficulty
            });

            var record = await cursor.SingleAsync();
            return record["updated"].As<long>();
            });
        }

        public async Task<long> ObrisiPredmet(int id)
        {
            const string query = @"
            MATCH (p:Predmet {Id: $id})
            WITH p, count(p) AS found
            DETACH DELETE p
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

        public async Task<int> DodajPredmet(Predmet predmet)
        {
            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Write));

            return await session.ExecuteWriteAsync(async tx =>
            {
                var query = @"
                MATCH (p:Predmet)
                WITH coalesce(max(p.Id), 0) + 1 AS newId
                CREATE (pr:Predmet {
                    Id: newId,
                    Ime : $ime,
                    Semestar : $semestar,
                    Tip : $tip,
                    Godina : $godina,
                    Espb : $espb,
                    Difficulty : $difficulty
                })
                RETURN newId AS id
                ";

                var cursor = await tx.RunAsync(query, new
                {
                    ime = predmet.Ime,
                    semestar = predmet.Semestar,
                    tip = predmet.Tip,
                    godina = predmet.Godina,
                    espb = predmet.Espb,
                    difficulty = predmet.Difficulty
                });

                var record = await cursor.SingleAsync();
                return record["id"].As<int>();
            });
        }

        public async Task<PredmetDetaljiDto> VratiDetaljePredmeta(int predmetId)
        {
            await using var session = _driver.AsyncSession();

            const string query = @"
                MATCH (p:Predmet {Id: $predmetId})
                OPTIONAL MATCH (p)-[r1:POKRIVA]->(o:Oblast)
                OPTIONAL MATCH (p)-[r2:SADRZI]->(m:Materijal)
                RETURN p, 
                    [x IN collect(DISTINCT { 
                        id: o.Id, 
                        ime: o.Ime, 
                        weight: r1.weight 
                    }) WHERE x.id IS NOT NULL] AS oblasti,
                    
                    [x IN collect(DISTINCT { 
                        id: m.Id, 
                        ime: m.Ime, 
                        tip: m.Tip,
                        zvanican: r2.zvanican 
                    }) WHERE x.id IS NOT NULL] AS materijali";

            return await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { predmetId });
                
                if (!await cursor.FetchAsync()) 
                    return null;

                var record = cursor.Current;
                var node = record["p"].As<INode>();

                return new PredmetDetaljiDto
                {
                    Id = node.Properties["Id"].As<int>(),
                    Ime = node.Properties["Ime"].As<string>(),
                    Espb = node.Properties.TryGetValue("Espb", out var e) ? Convert.ToInt32(e) : 0,
                    Semestar = node.Properties.TryGetValue("Semestar", out var s) ? Convert.ToInt32(s) : 0,
                    Tip = node.Properties.TryGetValue("Tip", out var t) ? t.ToString() : "",
                    
                    Oblasti = record["oblasti"].As<List<object>>(),
                    Materijali = record["materijali"].As<List<object>>()
                };
            });
        }

        public async Task<List<PredispitneObaveze>> VratiPredispitneObaveze(int predmetId)
        {
            await using var session = _driver.AsyncSession();
            return await session.ExecuteReadAsync(async tx => {
                var query = @"
                    MATCH (po:PredispitneObaveze)-[:OBAVEZE_ZA]->(p:Predmet {Id: $predmetId})
                    RETURN po";
                
                var res = await tx.RunAsync(query, new { predmetId });
                var lista = new List<PredispitneObaveze>();

                while (await res.FetchAsync())
                {
                    var node = res.Current["po"].As<INode>();
                    lista.Add(new PredispitneObaveze
                    {
                        Id = node.Properties["Id"].As<int>(),
                        Tip = node.Properties["Tip"].As<string>(),
                        MaxBodova = node.Properties["MaxBodova"].As<int>(),
                        Obavezna = node.Properties["Obavezna"].As<bool>()
                    });
                }
                return lista;
            });
        }

    }
}