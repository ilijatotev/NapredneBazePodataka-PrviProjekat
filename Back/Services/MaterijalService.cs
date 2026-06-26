using Neo4j.Driver;
using Back.Models;
using Neo4j.Driver.Mapping;
namespace Back.Services
{
    public class MaterijalService //SAMO CRUD + vratiSve sto se ne koristi
    {
        private readonly IDriver _driver;
        public MaterijalService(IDriver driver)
        {
            _driver = driver;
        }

        public async Task<List<Materijal>> VratiSveMaterijale()
        {
            const string query = @"
            MATCH (m:Materijal)
            RETURN m
            ORDER BY m.Id";

            var materijali = new List<Materijal>();

            await using var session = _driver.AsyncSession(o=>o.WithDefaultAccessMode(AccessMode.Read));
            var cursor = await session.RunAsync(query);

            await cursor.ForEachAsync(record=>
            {
               var node = record["m"].As<INode>();

               materijali.Add(new Materijal
               {
                    Id = node.Properties.TryGetValue("Id", out var idVal) ? Convert.ToInt32(idVal) : 0,
                    Ime = node.Properties.TryGetValue("Ime", out var imeVal) ? imeVal?.ToString() ?? "" : "",
                    Tip = node.Properties.TryGetValue("Tip", out var tipVal) ? tipVal?.ToString() ?? "" : "",
                    Godina = node.Properties.TryGetValue("Godina", out var godVal) ? Convert.ToInt32(godVal) : 0,
                    Difficulty = node.Properties.TryGetValue("Difficulty", out var diffVal) ? Convert.ToDouble(diffVal) : 0.0,
                    Url = node.Properties.TryGetValue("Url", out var urlVal) ? urlVal?.ToString() : null,
                    BrojStrana = node.Properties.TryGetValue("BrojStrana", out var strVal) ? Convert.ToInt32(strVal) : null,
                    Trajanje = node.Properties.TryGetValue("Trajanje", out var trajVal) ? Convert.ToInt32(trajVal) : null
               });
            });
            return materijali;
        }

        public async Task<Materijal?> VratiMaterijalPoId(int id)
        {
            const string query = @"
                MATCH (m:Materijal {Id: $id})
                RETURN m
                LIMIT 1";

            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Read));
            var cursor = await session.RunAsync(query, new { id });

            var record = await cursor.SingleOrDefaultAsync();
            if (record == null) return null;

            var node = record["m"].As<INode>();

            return new Materijal
            {
                Id = node.Properties.TryGetValue("Id", out var idVal) ? Convert.ToInt32(idVal) : 0,
                Ime = node.Properties.TryGetValue("Ime", out var imeVal) ? imeVal?.ToString() ?? "" : "",
                Tip = node.Properties.TryGetValue("Tip", out var tipVal) ? tipVal?.ToString() ?? "" : "",
                Godina = node.Properties.TryGetValue("Godina", out var godVal) ? Convert.ToInt32(godVal) : 0,
                Difficulty = node.Properties.TryGetValue("Difficulty", out var diffVal) ? Convert.ToDouble(diffVal) : 0.0,
                Url = node.Properties.TryGetValue("Url", out var urlVal) ? urlVal?.ToString() : null,
                BrojStrana = node.Properties.TryGetValue("BrojStrana", out var strVal) ? Convert.ToInt32(strVal) : null,
                Trajanje = node.Properties.TryGetValue("Trajanje", out var trajVal) ? Convert.ToInt32(trajVal) : null
            };
        }

        public async Task<List<Materijal>> VratiMaterijalePoTipu(string tip)
        {
            await using var session = _driver.AsyncSession();

            var query = @"
            MATCH (m:Materijal)
            WHERE m.Tip = $tip
            RETURN m
            ORDER BY m.Id
            ";

            var result = await session.RunAsync(query, new { tip });

            var materijali = await result.ToListAsync(r =>
            {
                var node = r["m"].As<INode>();
                return new Materijal
                {
                    Id = Convert.ToInt32(node.Properties["Id"]),
                    Ime = node.Properties["Ime"].ToString(),
                    Tip = node.Properties["Tip"].ToString(),
                    Godina = Convert.ToInt32(node.Properties["Godina"]),
                    Difficulty = Convert.ToDouble(node.Properties["Difficulty"]),
                    Url = node.Properties["Url"].ToString(),
                    BrojStrana = Convert.ToInt32(node.Properties["BrojStrana"]),
                    Trajanje = Convert.ToInt32(node.Properties["Trajanje"])
                };
            });

            return materijali;
        }

        public async Task<List<Materijal>> VratiMaterijalePoGodini(int godina)
        {
            await using var session = _driver.AsyncSession();

            var query = @"
            MATCH (m:Materijal)
            WHERE m.Godina = $godina
            RETURN m
            ORDER BY m.Id
            ";

            var result = await session.RunAsync(query, new { godina });

            var materijali = await result.ToListAsync(r =>
            {
                var node = r["m"].As<INode>();
                return new Materijal
                {
                    Id = Convert.ToInt32(node.Properties["Id"]),
                    Ime = node.Properties["Ime"].ToString(),
                    Tip = node.Properties["Tip"].ToString(),
                    Godina = Convert.ToInt32(node.Properties["Godina"]),
                    Difficulty = Convert.ToDouble(node.Properties["Difficulty"]),
                    Url = node.Properties["Url"].ToString(),
                    BrojStrana = Convert.ToInt32(node.Properties["BrojStrana"]),
                    Trajanje = Convert.ToInt32(node.Properties["Trajanje"])
                };
            });

            return materijali;
        }

        public async Task<List<Materijal>> VratiMaterijalePoTezini(double difficulty)
        {
            await using var session = _driver.AsyncSession();

            var query = @"
            MATCH (m:Materijal)
            WHERE m.Difficulty = $difficulty
            RETURN m
            ORDER BY m.Id
            ";

            var result = await session.RunAsync(query, new { difficulty });

            var materijali = await result.ToListAsync(r =>
            {
                var node = r["m"].As<INode>();
                return new Materijal
                {
                    Id = Convert.ToInt32(node.Properties["Id"]),
                    Ime = node.Properties["Ime"].ToString(),
                    Tip = node.Properties["Tip"].ToString(),
                    Godina = Convert.ToInt32(node.Properties["Godina"]),
                    Difficulty = Convert.ToDouble(node.Properties["Difficulty"]),
                    Url = node.Properties["Url"].ToString(),
                    BrojStrana = Convert.ToInt32(node.Properties["BrojStrana"]),
                    Trajanje = Convert.ToInt32(node.Properties["Trajanje"])
                };
            });

            return materijali;
        }

        public async Task<List<Materijal>> VratiMaterijalePoBrojuStrana(int brojStrana)
        {
            await using var session = _driver.AsyncSession();

            var query = @"
            MATCH (m:Materijal)
            WHERE m.BrojStrana <= $brojStrana
            RETURN m
            ORDER BY m.Id
            ";

            var result = await session.RunAsync(query, new { brojStrana });

            var materijali = await result.ToListAsync(r =>
            {
                var node = r["m"].As<INode>();
                return new Materijal
                {
                    Id = Convert.ToInt32(node.Properties["Id"]),
                    Ime = node.Properties["Ime"].ToString(),
                    Tip = node.Properties["Tip"].ToString(),
                    Godina = Convert.ToInt32(node.Properties["Godina"]),
                    Difficulty = Convert.ToDouble(node.Properties["Difficulty"]),
                    Url = node.Properties["Url"].ToString(),
                    BrojStrana = Convert.ToInt32(node.Properties["BrojStrana"]),
                    Trajanje = Convert.ToInt32(node.Properties["Trajanje"])
                };
            });

            return materijali;
        }

        public async Task<List<Materijal>> VratiMaterijalePoTrajanju(int trajanje)
        {
            await using var session = _driver.AsyncSession();

            var query = @"
            MATCH (m:Materijal)
            WHERE m.Trajanje <= $trajanje
            RETURN m
            ORDER BY m.Id
            ";

            var result = await session.RunAsync(query, new { trajanje });

            var materijali = await result.ToListAsync(r =>
            {
                var node = r["m"].As<INode>();
                return new Materijal
                {
                    Id = Convert.ToInt32(node.Properties["Id"]),
                    Ime = node.Properties["Ime"].ToString(),
                    Tip = node.Properties["Tip"].ToString(),
                    Godina = Convert.ToInt32(node.Properties["Godina"]),
                    Difficulty = Convert.ToDouble(node.Properties["Difficulty"]),
                    Url = node.Properties["Url"].ToString(),
                    BrojStrana = Convert.ToInt32(node.Properties["BrojStrana"]),
                    Trajanje = Convert.ToInt32(node.Properties["Trajanje"])
                };
            });

            return materijali;
        }

        public async Task<int> DodajMaterijal(Materijal materijal)
        {

            int? brojStrana = materijal.BrojStrana;
            int? trajanje = materijal.Trajanje;

            if (brojStrana <= 0 && trajanje <= 0)
                throw new Exception("Mora se uneti ili broj strana ili trajanje.");

            if (brojStrana > 0)
                trajanje = 0;
            else if (trajanje > 0)
                brojStrana = 0;

            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Write));

            return await session.ExecuteWriteAsync(async tx =>
            {
                const string query = @"
                    MATCH (m:Materijal)
                    WITH coalesce(max(m.Id), 0) + 1 AS newId
                    CREATE (ma:Materijal {
                        Id: newId,
                        Ime: $ime,
                        Tip: $tip,
                        Godina: $godina,
                        Difficulty: $difficulty,
                        Url: $url,
                        BrojStrana: $brojStrana,
                        Trajanje: $trajanje
                    })
                    RETURN newId AS id";

                var cursor = await tx.RunAsync(query, new
                {
                    ime = materijal.Ime,
                    tip = materijal.Tip,
                    godina = materijal.Godina,
                    difficulty = materijal.Difficulty,
                    //url = (object?)materijal.Url ?? DBNull.Value,
                    url = materijal.Url,
                    brojStrana = brojStrana,
                    trajanje = trajanje
                });

                var record = await cursor.SingleAsync();
                return record["id"].As<int>();
            });
        }

        public async Task<long> UpdateMaterijala(Materijal materijal)
        {
            const string query = @"
                MATCH (m:Materijal {Id: $id})
                SET m.Ime = $ime,
                    m.Tip = $tip,
                    m.Godina = $godina,
                    m.Difficulty = $difficulty,
                    m.Url = $url,
                    m.BrojStrana = $brojStrana,
                    m.Trajanje = $trajanje
                RETURN count(m) AS updated";

            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Write));

            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new
                {
                    id = materijal.Id,
                    ime = materijal.Ime,
                    tip = materijal.Tip,
                    godina = materijal.Godina,
                    difficulty = materijal.Difficulty,
                    url = materijal.Url,
                    brojStrana = materijal.BrojStrana,
                    trajanje = materijal.Trajanje
                });

                var record = await cursor.SingleAsync();
                return record["updated"].As<long>();
            });
        }

        public async Task<long> ObrisiMaterijal(int id)
        {
            const string query = @"
                MATCH (m:Materijal {Id: $id})
                WITH m, count(m) AS found
                DETACH DELETE m
                RETURN found AS deleted";

            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Write));

            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { id });
                var record = await cursor.SingleAsync();
                return record["deleted"].As<long>();
            });
        }

    }


}