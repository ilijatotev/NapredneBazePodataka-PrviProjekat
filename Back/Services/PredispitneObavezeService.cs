using Back.Models;
using Neo4j.Driver;

namespace Back.Services
{
    public class PredispitneObavezeService //SAMO CRUD, getbyid je u formi GetPoPredmetu jer zavisi od Predmeta
    {
        private readonly IDriver _driver;

        public PredispitneObavezeService(IDriver driver)
        {
            _driver = driver;
        }

        public async Task CreatePredispitneObaveze(PredispitneObaveze po, int predmetId)
        {
            await using var session = _driver.AsyncSession();
            await session.ExecuteWriteAsync(async tx => {
                var query = @"
                    MATCH (p:Predmet {Id: $predmetId})
                    CREATE (po:PredispitneObaveze {
                        Id: $id,
                        Tip: $tip, 
                        MaxBodova: $maxBodova, 
                        Obavezna: $obavezna
                    })
                    MERGE (po)-[:OBAVEZE_ZA]->(p)";
                    
                await tx.RunAsync(query, new { 
                    id = po.Id,
                    tip = po.Tip,
                    maxBodova = po.MaxBodova,
                    obavezna = po.Obavezna,
                    predmetId
                });
            });
        }

        public async Task UpdatePredispitneObaveze(PredispitneObaveze po)
        {
            await using var session = _driver.AsyncSession();
            await session.ExecuteWriteAsync(async tx => {
                var query = @"
                    MATCH (po:PredispitneObaveze {Id: $id})
                    SET po.Tip = $tip,
                        po.MaxBodova = $maxBodova,
                        po.Obavezna = $obavezna";

                await tx.RunAsync(query, new { 
                    id = po.Id,
                    tip = po.Tip,
                    maxBodova = po.MaxBodova,
                    obavezna = po.Obavezna
                });
            });
        }

        public async Task DeletePredispitneObaveze(int id)
        {
            await using var session = _driver.AsyncSession();
            await session.ExecuteWriteAsync(async tx => {
                var query = "MATCH (po:PredispitneObaveze {Id: $id}) DETACH DELETE po";
                await tx.RunAsync(query, new { id });
            });
        }

        public async Task<List<PredispitneObaveze>> GetPoPredmetu(int predmetId)
        {
            await using var session = _driver.AsyncSession();
            return await session.ExecuteReadAsync(async tx => {
                var query = @"
                    MATCH (p:Predmet {Id: $predmetId})<-[:OBAVEZE_ZA]-(po:PredispitneObaveze)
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
    
        public async Task<List<PredispitneObaveze>> VratiSvePredispitneObaveze()
        {
            const string query = @"
            MATCH (p:PredispitneObaveze)
            RETURN p
            ORDER BY p.ID
            ";

            var predispitneObaveze = new List<PredispitneObaveze>();

            await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Read));
            var cursor = await session.RunAsync(query);

            await cursor.ForEachAsync(record =>
            {
                var node = record["p"].As<INode>();

                predispitneObaveze.Add(new PredispitneObaveze
                {
                    Id = node.Properties.TryGetValue("Id", out var idVal) ? Convert.ToInt32(idVal) : 0,
                    Tip = node.Properties.TryGetValue("Tip", out var tipVal) ? tipVal?.ToString() ?? "" : "",
                    MaxBodova = node.Properties.TryGetValue("MaxBodova", out var maxBodVal) ? Convert.ToInt32(maxBodVal) : 0,
                    Obavezna = node.Properties.TryGetValue("Obavezna", out var obavVal) ? Convert.ToBoolean(obavVal) : false
                });
            });
            return predispitneObaveze;
        }

    }
}