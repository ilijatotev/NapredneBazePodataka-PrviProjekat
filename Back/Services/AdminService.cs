using Neo4j.Driver;
using Back.Models;
using System.Collections;
using Back.DTOs;
using System.ComponentModel.Design.Serialization;

namespace Back.Services
{
    public class AdminService
    {
        private readonly IDriver _driver;
        public AdminService(IDriver driver)
        {
            _driver = driver;
        }

        public async Task<long> UpisiStudentaNaPredmet(int studentId, int predmetId, string godina)
        {
            const string query = @"
                MATCH (s:Student {Id: $studentId}), (p:Predmet {Id: $predmetId})
                MERGE (s)-[r:UPISAN_NA]->(p)
                SET r.skolskaGodina = $godina, r.datumUpisa = date()
                RETURN count(r) AS updated";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId, predmetId, godina });
                var record = await cursor.SingleAsync();
                return record["updated"].As<long>();
            });
        }

        public async Task<long> PonistiUpisNaPredmetAsync(int studentId, int predmetId)
        {
            const string query = @"
                MATCH (s:Student {Id: $studentId})-[r:UPISAN_NA]->(p:Predmet {Id: $predmetId})
                DELETE r
                RETURN count(r) AS deleted";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId, predmetId });
                var record = await cursor.SingleAsync();
                return record["deleted"].As<long>();
            });
        }
        
        public async Task<long> EvidentirajRezultat(int studentId, int ispitId, int bodovi, int ocena)
        {
            bool isPolozio = ocena > 5;
            const string query = @"
                MATCH (s:Student {Id: $studentId}), (i:Ispit {Id: $ispitId})
                MERGE (s)-[r:IZASAO_NA]->(i)
                SET r.bodovi = $bodovi, 
                    r.ocena = $ocena, 
                    r.polozeno = $isPolozio,
                    r.datumUnosa = date()
                RETURN count(r) AS updated";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId, ispitId, bodovi, ocena, isPolozio });
                var record = await cursor.SingleAsync();
                return record["updated"].As<long>();
            });
        }

        public async Task<long> ObrisiOcenuAsync(int studentId, int ispitId)
        {
            const string query = @"
                MATCH (s:Student {Id: $studentId})-[r:IZASAO_NA]->(i:Ispit {Id: $ispitId})
                DELETE r
                RETURN count(r) AS deleted";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId, ispitId });
                var record = await cursor.SingleAsync();
                return record["deleted"].As<long>();
            });
        }
        
        public async Task<long> UnesiBodovePO(int studentId, int poId, int bodovi)
        {
            const string query = @"
                MATCH (s:Student {Id: $studentId}), (po:PredispitneObaveze {Id: $poId})
                MERGE (s)-[r:ISPUNIO]->(po)
                SET r.osvojeniBodovi = $bodovi, r.datum = date()
                RETURN count(r) AS updated";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId, poId, bodovi });
                var record = await cursor.SingleAsync();
                return record["updated"].As<long>();
            });
        }

        public async Task<long> ObrisiBodovePOAsync(int studentId, int poId)
        {
            const string query = @"
                MATCH (s:Student {Id: $studentId})-[r:ISPUNIO]->(po:PredispitneObaveze {Id: $poId})
                DELETE r
                RETURN count(r) AS deleted";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId, poId });
                var record = await cursor.SingleAsync();
                return record["deleted"].As<long>();
            });
        }

        public async Task<long> BaviSeAsync(int studentId, int oblastId, double ocenainteresovanje, double ocenarazumevanje, DateTime datum)
        {
            const string query = @"
                MATCH (s:Student {Id: $studentId}), (o:Oblast {Id: $oblastId})
                CREATE (s)-[r:BAVISE {
                    ocenainteresovanje: $ocenainteresovanje, 
                    ocenarazumevanje: $ocenarazumevanje, 
                    datum: date($datum)
                }]->(o)
                RETURN count(r) AS updated";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { 
                    studentId, 
                    oblastId, 
                    ocenainteresovanje, 
                    ocenarazumevanje, 
                    datum = datum.ToString("yyyy-MM-dd") 
                });
                var record = await cursor.SingleAsync();
                return record["updated"].As<long>();
            });
        }

        public async Task<long> ObrisiBaviSeAsync(int studentId, int oblastId)
        {
            const string query = @"
                MATCH (s:Student {Id: $studentId})-[r:BAVISE]->(o:Oblast {Id: $oblastId})
                DELETE r
                RETURN count(r) AS deleted";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId, oblastId });
                var record = await cursor.SingleAsync();
                return record["deleted"].As<long>();
            });
        }
        
        public async Task<long> PokrivaAsync(int predmetId, int oblastId, int weight, bool required, double dubina)
        {
            const string query = @"
                MATCH (p:Predmet {Id: $predmetId}), (o:Oblast {Id: $oblastId})
                CREATE (p)-[r:POKRIVA {
                    weight: $weight, 
                    required: $required, 
                    dubina: $dubina
                }]->(o)
                RETURN count(r) AS updated";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { 
                    predmetId, oblastId, weight, required, dubina 
                });
                var record = await cursor.SingleAsync();
                return record["updated"].As<long>();
            });
        }

        public async Task<long> ObrisiPokrivaAsync(int predmetId, int oblastId)
        {
            const string query = @"
                MATCH (p:Predmet {Id: $predmetId})-[r:POKRIVA]->(o:Oblast {Id: $oblastId})
                DELETE r
                RETURN count(r) AS deleted";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { predmetId, oblastId });
                var record = await cursor.SingleAsync();
                return record["deleted"].As<long>();
            });
        }
       
        public async Task<long> SadrziAsync(int predmetId, int materijalId, bool zvanican, double importance, int godina, string akreditacija)
        {
            const string query = @"
                MATCH (p:Predmet {Id: $predmetId}), (m:Materijal {Id: $materijalId})
                CREATE (p)-[r:SADRZI {
                    zvanican: $zvanican, 
                    importance: $importance, 
                    godina: $godina, 
                    akreditacija: $akreditacija
                }]->(m)
                RETURN count(r) AS updated";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { 
                    predmetId, materijalId, zvanican, importance, godina, akreditacija 
                });
                var record = await cursor.SingleAsync();
                return record["updated"].As<long>();
            });
        }
      
        public async Task<long> ObrisiSadrziAsync(int predmetId, int materijalId)
        {
            const string query = @"
                MATCH (p:Predmet {Id: $predmetId})-[r:SADRZI]->(m:Materijal {Id: $materijalId})
                DELETE r
                RETURN count(r) AS deleted";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { predmetId, materijalId });
                var record = await cursor.SingleAsync();
                return record["deleted"].As<long>();
            });
        }
        
        public async Task<long> NadovezujeSeAsync(int idSledeci, int idPrethodni, bool mandatory, bool obnavlja)
        {
            const string query = @"
                MATCH (p1:Predmet {Id: $idSledeci}), (p2:Predmet {Id: $idPrethodni})
                MERGE (p1)-[rel:NADOVEZUJE_SE]->(p2)
                SET rel.mandatory = $mandatory,
                    rel.ponavlja = $obnavlja
                RETURN count(rel) AS updated";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { 
                    idSledeci, idPrethodni, mandatory, obnavlja 
                });
                var record = await cursor.SingleAsync();
                return record["updated"].As<long>();
            });
        }
        
        public async Task<long> ObrisiNadovezujeSeAsync(int idSledeci, int idPrethodni)
        {
            const string query = @"
                MATCH (p1:Predmet {Id: $idSledeci})-[r:NADOVEZUJE_SE]->(p2:Predmet {Id: $idPrethodni})
                DELETE r
                RETURN count(r) AS deleted";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { idSledeci, idPrethodni });
                var record = await cursor.SingleAsync();
                return record["deleted"].As<long>();
            });
        }
        
        public async Task<long> ObradjujeAsync(int materijalId, int oblastId, double dubina, int coverage)
        {
            const string query = @"
                MATCH (m:Materijal {Id: $materijalId}), (o:Oblast {Id: $oblastId})
                CREATE (m)-[r:OBRADJUJE {
                    dubina: $dubina, 
                    coverage: $coverage
                }]->(o)
                RETURN count(r) AS updated";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { 
                    materijalId, 
                    oblastId, 
                    dubina, 
                    coverage 
                });
                
                var record = await cursor.SingleAsync();
                return record["updated"].As<long>();
            });
        }

        public async Task<long> ObrisiObradjujeAsync(int materijalId, int oblastId)
        {
            const string query = @"
                MATCH (m:Materijal {Id: $materijalId})-[r:OBRADJUJE]->(o:Oblast {Id: $oblastId})
                DELETE r
                RETURN count(r) AS deleted";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { materijalId, oblastId });
                var record = await cursor.SingleAsync();
                return record["deleted"].As<long>();
            });
        }
    
        public async Task<long> PoveziIspitSaPredmetom(int ispitId, int predmetId)
        {
            const string query = @"
                MATCH (i:Ispit {Id: $ispitId}), (p:Predmet {Id: $predmetId})
                MERGE (i)-[r:ISPIT_IZ]->(p)
                RETURN count(r) AS updated";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { ispitId, predmetId });
                var record = await cursor.SingleAsync();
                return record["updated"].As<long>();
            });
        }

        public async Task<long> ObrisiVezuIspitPredmetAsync(int ispitId, int predmetId)
        {
            const string query = @"
                MATCH (i:Ispit {Id: $ispitId})-[r:ISPIT_IZ]->(p:Predmet {Id: $predmetId})
                DELETE r
                RETURN count(r) AS deleted";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { ispitId, predmetId });
                var record = await cursor.SingleAsync();
                return record["deleted"].As<long>();
            });
        }

        public async Task<long> PoveziPredmetIObavezuAsync(int predmetId, int obavezaId)
        {
            const string query = @"
                MATCH (p:Predmet {Id: $predmetId}), (po:PredispitnaObaveza {Id: $obavezaId})
                MERGE (p)-[r:IMA_PO]->(po)
                RETURN count(r) AS created";

            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { predmetId, obavezaId });
                var record = await cursor.SingleAsync();
                return record["created"].As<long>();
            });
        }
        
        public async Task<long> ObrisiVezuPredmetObavezaAsync(int predmetId, int obavezaId)
        {
            const string query = @"
                MATCH (p:Predmet {Id: $predmetId})-[r:IMA_PO]->(po:PredispitnaObaveza {Id:$obavezaId})
                DELETE r
                RETURN count(r) AS deleted";
            await using var session = _driver.AsyncSession();
            return await session.ExecuteWriteAsync(async tx=>
            {
               var cursor = await tx.RunAsync(query, new {predmetId, obavezaId});
               var record = await cursor.SingleAsync();
               return record["deleted"].As<long>(); 
            });
        }
        
//u teoriji naredne 4 metode pripadaju PreporukaServisu / sluze da daju preporuke za najbolji rok, najaktuelnije materijale, 
        public async Task<ProlaznostPoRokuDto?> VratiNajboljiRokZaPredmet(int predmetId)
        {
            await using var session = _driver.AsyncSession();

            const string query = @"
                MATCH (p:Predmet {Id: $predmetId})<-[:ISPIT_IZ]-(i:Ispit)<-[r:IZASAO_NA]-(s:Student)
                WITH i.Rok AS nazivRoka, 
                    count(r) AS ukupnoIzaslo,
                    sum(CASE WHEN r.ocena > 5 THEN 1 ELSE 0 END) AS brojPolozilo
                RETURN nazivRoka AS Rok, 
                    ukupnoIzaslo AS UkupnoIzaslo, 
                    brojPolozilo AS UkupnoPolozilo,
                    (toFloat(brojPolozilo) / ukupnoIzaslo) * 100 AS ProcenatProlaznosti
                ORDER BY ProcenatProlaznosti DESC
                LIMIT 1";

            return await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { predmetId });
                
                if (await cursor.FetchAsync())
                {
                    var record = cursor.Current;
                    return new ProlaznostPoRokuDto
                    {
                        Rok = record["Rok"].As<string>(),
                        UkupnoIzaslo = record["UkupnoIzaslo"].As<int>(),
                        UkupnoPolozilo = record["UkupnoPolozilo"].As<int>(),
                        ProcenatProlaznosti = Math.Round(record["ProcenatProlaznosti"].As<double>(), 2)
                    };
                }
                
                return null;
            });
        }

        public async Task<List<SrodniPredmetDto>> VratiPredmeteSaIstomOblascu(int predmetId)
        {
            await using var session = _driver.AsyncSession();

            const string query = @"
                MATCH (p:Predmet {Id: $predmetId})-[:POKRIVA]->(o:Oblast)<-[:POKRIVA]-(srodni:Predmet)
                WHERE srodni.Id <> $predmetId
                RETURN DISTINCT srodni.Id AS Id, 
                                srodni.Ime AS Ime, 
                                o.Ime AS ZajednickaOblast
                LIMIT 5";

            return await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { predmetId });
                var lista = new List<SrodniPredmetDto>();

                while (await cursor.FetchAsync())
                {
                    var record = cursor.Current;
                    lista.Add(new SrodniPredmetDto
                    {
                        Id = record["Id"].As<int>(),
                        Ime = record["Ime"].As<string>(),
                        ZajednickaOblast = record["ZajednickaOblast"].As<string>()
                    });
                }
                return lista;
            });
        }

        public async Task<List<SrodniPredmetDto>> VratiSledecePredmete(int predmetId)
        {
            await using var session = _driver.AsyncSession();

            const string query = @"
                MATCH (p:Predmet {Id: $predmetId})<-[r:NADOVEZUJE_SE]-(sledeci:Predmet)
                RETURN sledeci.Id AS Id, 
                    sledeci.Ime AS Ime, 
                    r.mandatory AS IsMandatory
                ORDER BY r.mandatory DESC";

            return await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { predmetId });
                var lista = new List<SrodniPredmetDto>();

                while (await cursor.FetchAsync())
                {
                    var record = cursor.Current;
                    lista.Add(new SrodniPredmetDto
                    {
                        Id = record["Id"].As<int>(),
                        Ime = record["Ime"].As<string>(),
                        IsMandatory = record["IsMandatory"].As<bool>()
                    });
                }
                return lista;
            });
        }
    }
}