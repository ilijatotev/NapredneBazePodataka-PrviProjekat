using Back.Models;
using Neo4j.Driver;

namespace Back.Services
{
    public class IspitService //SAMO CRUD
    {
        private readonly IDriver _driver;

        public IspitService(IDriver driver)
        {
            _driver = driver;
        }

        public async Task CreateIspit(Ispit ispit, int predmetId)
        {
            await using var session = _driver.AsyncSession();
            await session.ExecuteWriteAsync(async tx => {
                var query = @"
                    MATCH (p:Predmet {Id: $predmetId})
                    CREATE (i:Ispit {
                        Id: $id, 
                        Rok: $rok, 
                        Godina: $godina,
                        Datum: date($datum), 
                        MaxBodova: $maxBodova
                    })
                    MERGE (i)-[:ISPIT_IZ]->(p)";
                
                await tx.RunAsync(query, new { 
                    id = ispit.Id,
                    rok = ispit.Rok,
                    godina = ispit.Godina,
                    datum = ispit.Datum.ToString("yyyy-MM-dd"),
                    maxBodova = ispit.MaxBodova,
                    predmetId
                });
            });
        }

        public async Task UpdateIspit(Ispit ispit)
        {
            await using var session = _driver.AsyncSession();
            await session.ExecuteWriteAsync(async tx => {
                var query = @"
                    MATCH (i:Ispit {Id: $id})
                    SET i.Rok = $rok,
                        i.Godina = $godina,
                        i.Datum = date($datum),
                        i.MaxBodova = $maxBodova";
                
                await tx.RunAsync(query, new { 
                    id = ispit.Id,
                    rok = ispit.Rok,
                    godina = ispit.Godina,
                    datum = ispit.Datum.ToString("yyyy-MM-dd"),
                    maxBodova = ispit.MaxBodova
                });
            });
        }

        public async Task DeleteIspit(int ispitId)
        {
            await using var session = _driver.AsyncSession();
            await session.ExecuteWriteAsync(async tx => {
                var query = "MATCH (i:Ispit {Id: $ispitId}) DETACH DELETE i";
                await tx.RunAsync(query, new { ispitId });
            });
        }

        public async Task<Ispit> GetIspitById(int ispitId)
        {
            await using var session = _driver.AsyncSession();
            return await session.ExecuteReadAsync(async tx => {
                var query = "MATCH (i:Ispit {Id: $ispitId}) RETURN i";
                var res = await tx.RunAsync(query, new { ispitId });
                
                if (await res.FetchAsync())
                {
                    var node = res.Current["i"].As<INode>();
                    return new Ispit {
                        Id = node.Properties["Id"].As<int>(),
                        Rok = node.Properties["Rok"].As<string>(),
                        Godina = node.Properties["Godina"].As<int>(),
                        Datum = DateTime.Parse(node.Properties["Datum"].As<string>()),
                        MaxBodova = node.Properties["MaxBodova"].As<int>()
                    };
                }
                return null;
            });
        }
    
        public async Task<List<Ispit>> VratiSveIspite()
        {
            const string query = @"
                MATCH (i:Ispit)
                RETURN i
                ORDER BY i.ID
            ";

            var ispiti = new List<Ispit>();

            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Read));
            var cursor = await session.RunAsync(query);

            await cursor.ForEachAsync(record =>
            {
                var node = record["i"].As<INode>();

                ispiti.Add(new Ispit
                {
                    Id = node.Properties.TryGetValue("Id", out var idVal) ? Convert.ToInt32(idVal) : 0,
                    Rok = node.Properties.TryGetValue("Rok", out var rokVal) ? rokVal?.ToString() ?? "" : "",
                    Godina = node.Properties.TryGetValue("Godina", out var godVal) ? Convert.ToInt32(godVal) : 0,
                    Datum = node.Properties.TryGetValue("Datum", out var datumVal)
                        ? DateTime.Parse(datumVal.ToString())
                        : default,
                    MaxBodova = node.Properties.TryGetValue("MaxBodova", out var maxBodVal) ? Convert.ToInt32(maxBodVal) : 0
                });
            });

            return ispiti;
        }
    }
}