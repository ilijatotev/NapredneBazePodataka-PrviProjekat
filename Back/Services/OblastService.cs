using Neo4j.Driver;
using Back.Models;

namespace Back.Services
{
    public class OblastService //SAMO CRUD + vratiSve sto se ne koristi
    {
        private readonly IDriver _driver;
        public OblastService(IDriver driver)
        {
            _driver = driver;
        }

        public async Task<List<Oblast>> VratiSveOblasti()
        {
            const string query = @"
                MATCH (o:Oblast)
                RETURN o
                ORDER BY o.Id
            ";

            var oblasti = new List<Oblast>();

            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Read));
            var cursor = await session.RunAsync(query);

            await cursor.ForEachAsync(record =>
            {
                var node = record["o"].As<INode>();

                oblasti.Add(new Oblast
                {
                    Id = node.Properties.TryGetValue("Id", out var idVal) ? Convert.ToInt32(idVal) : 0,
                    Ime = node.Properties.TryGetValue("Ime", out var imeVal) ? imeVal?.ToString() ?? "" : "",
                    Opis = node.Properties.TryGetValue("Opis", out var opisVal) ? opisVal?.ToString() ?? "" : "",
                    Difficulty = node.Properties.TryGetValue("Difficulty", out var difVal) ? Convert.ToDouble(difVal) : 0,
                    Importance = node.Properties.TryGetValue("Importance", out var impVal) ? Convert.ToDouble(impVal) : 0
                });
            });

            return oblasti;
        }

        public async Task<Oblast?> VratiOblastPoId(int id)
        {
            const string query = @"
                MATCH (o:Oblast {Id: $id})
                RETURN o
                LIMIT 1
            ";

            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Read));
            var cursor = await session.RunAsync(query, new { id });

            var record = await cursor.SingleOrDefaultAsync();
            if (record == null) return null;

            var node = record["o"].As<INode>();

            return new Oblast
            {
                Id = node.Properties.TryGetValue("Id", out var idVal) ? Convert.ToInt32(idVal) : 0,
                Ime = node.Properties.TryGetValue("Ime", out var imeVal) ? imeVal?.ToString() ?? "" : "",
                Opis = node.Properties.TryGetValue("Opis", out var opisVal) ? opisVal?.ToString() ?? "" : "",
                Difficulty = node.Properties.TryGetValue("Difficulty", out var diffVal) ? Convert.ToDouble(diffVal) : 0.0,
                Importance = node.Properties.TryGetValue("Importance", out var impVal) ? Convert.ToDouble(impVal) : 0.0
            };
        }

        public async Task<long> UpdateOblast(Oblast oblast)
        {
            const string query = @"
                MATCH (o:Oblast {Id: $id})
                SET o.Ime = $ime,
                    o.Opis = $opis,
                    o.Difficulty = $difficulty,
                    o.Importance = $importance
                RETURN count(o) AS updated
            ";

            await using var session = _driver.AsyncSession(o => o
                .WithDefaultAccessMode(AccessMode.Write)
                .WithDatabase("neo4j"));

            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new
                {
                    id = oblast.Id,
                    ime = oblast.Ime,
                    opis = oblast.Opis,
                    difficulty = oblast.Difficulty,
                    importance = oblast.Importance
                });

                var record = await cursor.SingleAsync();
                return record["updated"].As<long>();
            });
        }

        public async Task<long> ObrisiOblast(int id)
        {
            const string query = @"
                MATCH (o:Oblast {Id: $id})
                WITH o, count(o) AS found
                DETACH DELETE o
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

        public async Task<int> DodajOblast(Oblast oblast)
        {
            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Write));

            return await session.ExecuteWriteAsync(async tx =>
            {
                const string query = @"
                    MATCH (o:Oblast)
                    WITH coalesce(max(o.Id), 0) + 1 AS newId
                    CREATE (ob:Oblast {
                        Id: newId,
                        Ime: $ime,
                        Opis: $opis,
                        Difficulty: $difficulty,
                        Importance: $importance
                    })
                    RETURN newId AS id
                ";

                var cursor = await tx.RunAsync(query, new
                {
                    ime = oblast.Ime,
                    opis = oblast.Opis,
                    difficulty = oblast.Difficulty,
                    importance = oblast.Importance
                });

                var record = await cursor.SingleAsync();
                return record["id"].As<int>();
            });
        }
    }
}