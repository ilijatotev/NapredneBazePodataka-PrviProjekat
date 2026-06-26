using Back.DTOs;
using Neo4j.Driver;

namespace Back.Services
{

    public class PreporukaService //prvih 5 preporuka su za predmete, druge 3 za materijale
    {
        private readonly IDriver _driver;
        public PreporukaService(IDriver driver) => _driver = driver;

        public async Task<List<PreporukaDto>> PreporukaPoInteresovanju(int studentId, int semestar)
        {
            await using var session = _driver.AsyncSession();
            const string query = @"
                MATCH (s:Student {Id: $studentId})
                OPTIONAL MATCH (s)-[r:IZASAO_NA]->(i:Ispit)-[:ISPIT_IZ]->(polozeni:Predmet)
                WHERE r.ocena > 5
                WITH s, collect(DISTINCT polozeni.Id) AS polozeniIds
                
                MATCH (s)-[b:BAVISE]->(o:Oblast)<-[p:POKRIVA]-(pred:Predmet {Semestar: $semestar, Tip: 'Izborni'})
                WHERE NOT pred.Id IN polozeniIds
                RETURN pred.Id AS Id, pred.Ime AS Ime, 
                    sum(b.ocenainteresovanje * p.weight) AS Score
                ORDER BY Score DESC";

            return await session.ExecuteReadAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId, semestar });
                var result = await cursor.ToListAsync();
                return result.Select(record => new PreporukaDto {
                    Id = record["Id"].As<int>(),
                    Ime = record["Ime"].As<string>(),
                    Vrednost = record["Score"].As<double>()
                }).ToList();
            });
        }

        public async Task<List<PreporukaDto>> PreporukaPoProlaznosti(int studentId, int semestar)
        {
            await using var session = _driver.AsyncSession();
            const string query = @"
                MATCH (s:Student {Id: $studentId})
                OPTIONAL MATCH (s)-[r:IZASAO_NA]->(i:Ispit)-[:ISPIT_IZ]->(polozeni:Predmet)
                WHERE r.ocena > 5
                WITH collect(DISTINCT polozeni.Id) AS polozeniIds

                MATCH (pred:Predmet {Semestar: $semestar, Tip: 'Izborni'})
                WHERE NOT pred.Id IN polozeniIds
                OPTIONAL MATCH (pred)<-[:ISPIT_IZ]-(ispit:Ispit)<-[rez:IZASAO_NA]-()
                WITH pred, count(rez) AS izaslo, sum(CASE WHEN rez.ocena > 5 THEN 1 ELSE 0 END) AS polozilo
                WITH pred, CASE WHEN izaslo > 0 THEN (toFloat(polozilo)/izaslo)*100 ELSE 0 END AS Prolaznost
                RETURN pred.Id AS Id, pred.Ime AS Ime, Prolaznost
                ORDER BY Prolaznost DESC";

            return await session.ExecuteReadAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId, semestar });
                var result = await cursor.ToListAsync();
                return result.Select(record => new PreporukaDto {
                    Id = record["Id"].As<int>(),
                    Ime = record["Ime"].As<string>(),
                    Vrednost = Math.Round(record["Prolaznost"].As<double>(), 2)
                }).ToList();
            });
        }


        public async Task<List<PreporukaDto>> PreporukaPoProsecnojOceni(int studentId, int semestar)
        {
            await using var session = _driver.AsyncSession();
            const string query = @"
                MATCH (s:Student {Id: $studentId})
                OPTIONAL MATCH (s)-[r:IZASAO_NA]->(i:Ispit)-[:ISPIT_IZ]->(polozeni:Predmet)
                WHERE r.ocena > 5
                WITH collect(DISTINCT polozeni.Id) AS polozeniIds

                MATCH (pred:Predmet {Semestar: $semestar, Tip: 'Izborni'})
                WHERE NOT pred.Id IN polozeniIds
                OPTIONAL MATCH (pred)<-[:ISPIT_IZ]-(i:Ispit)<-[rez:IZASAO_NA]-()
                WHERE rez.ocena > 5
                WITH pred, avg(rez.ocena) AS ProsecnaOcena
                RETURN pred.Id AS Id, pred.Ime AS Ime, coalesce(ProsecnaOcena, 0) AS Ocena
                ORDER BY Ocena DESC";

            return await session.ExecuteReadAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId, semestar });
                var result = await cursor.ToListAsync();
                return result.Select(record => new PreporukaDto {
                    Id = record["Id"].As<int>(),
                    Ime = record["Ime"].As<string>(),
                    Vrednost = Math.Round(record["Ocena"].As<double>(), 2)
                }).ToList();
            });
        }

        public async Task<List<PreporukaDto>> PreporukaPoPredispitnim(int studentId, int semestar)
        {
            await using var session = _driver.AsyncSession();
            const string query = @"
                MATCH (s:Student {Id: $studentId})
                OPTIONAL MATCH (s)-[r:IZASAO_NA]->(i:Ispit)-[:ISPIT_IZ]->(polozeni:Predmet)
                WHERE r.ocena > 5
                WITH collect(DISTINCT polozeni.Id) AS polozeniIds

                MATCH (pred:Predmet {Semestar: $semestar, Tip: 'Izborni'})
                WHERE NOT pred.Id IN polozeniIds
                OPTIONAL MATCH (pred)-[:IMA_OBAVEZU]->(po:PredispitneObaveze)
                WITH pred, sum(po.MaxBodovi) AS UkupnoPO
                RETURN pred.Id AS Id, pred.Ime AS Ime, coalesce(UkupnoPO, 0) AS Poeni
                ORDER BY Poeni DESC";

            return await session.ExecuteReadAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId, semestar });
                var result = await cursor.ToListAsync();
                return result.Select(record => new PreporukaDto {
                    Id = record["Id"].As<int>(),
                    Ime = record["Ime"].As<string>(),
                    Vrednost = record["Poeni"].As<double>()
                }).ToList();
            });
        }

        public async Task<List<PreporukaDto>> PreporukaPoMaterijalima(int studentId, int semestar)
        {
            await using var session = _driver.AsyncSession();
            const string query = @"
                MATCH (s:Student {Id: $studentId})
                OPTIONAL MATCH (s)-[r:IZASAO_NA]->(i:Ispit)-[:ISPIT_IZ]->(polozeni:Predmet)
                WHERE r.ocena > 5
                WITH collect(DISTINCT polozeni.Id) AS polozeniIds

                MATCH (pred:Predmet {Semestar: $semestar, Tip: 'Izborni'})
                WHERE NOT pred.Id IN polozeniIds
                OPTIONAL MATCH (pred)-[rel:SADRZI]->(m:Materijal)
                WITH pred, count(m) AS BrojMaterijala, max(rel.godina) AS Najnovije
                RETURN pred.Id AS Id, pred.Ime AS Ime, 
                    (BrojMaterijala * 10 + coalesce(Najnovije - 2000, 0)) AS Score
                ORDER BY Score DESC";

            return await session.ExecuteReadAsync(async tx => {
                var cursor = await tx.RunAsync(query, new { studentId, semestar });
                var result = await cursor.ToListAsync();
                return result.Select(record => new PreporukaDto {
                    Id = record["Id"].As<int>(),
                    Ime = record["Ime"].As<string>(),
                    Vrednost = record["Score"].As<double>()
                }).ToList();
            });
        }

        public async Task<List<MaterijalPreporukaDto>> PreporuciMaterijalPoPokrivenosti(int predmetId)
        {
            await using var session = _driver.AsyncSession();

            const string query = @"
                MATCH (p:Predmet {Id: $predmetId})-[:POKRIVA]->(o:Oblast)
                WITH collect(o) AS oblastiPredmeta

                MATCH (m:Materijal)-[:OBRADJUJE]->(om:Oblast)
                WHERE om IN oblastiPredmeta

                WITH m, count(om) AS brojPreklapanja, collect(om.Ime) AS nazivi
                RETURN m.Id AS Id, 
                    m.Ime AS Ime, 
                    m.Tip AS Tip, 
                    brojPreklapanja, 
                    nazivi
                ORDER BY brojPreklapanja DESC";

            return await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { predmetId });
                var lista = new List<MaterijalPreporukaDto>();

                while (await cursor.FetchAsync())
                {
                    var record = cursor.Current;
                    lista.Add(new MaterijalPreporukaDto
                    {
                        Id = record["Id"].As<int>(),
                        Ime = record["Ime"].As<string>(),
                        Tip = record["Tip"].As<string>(),
                        BrojZajednickihOblasti = record["brojPreklapanja"].As<int>(),
                        NaziviOblasti = record["nazivi"].As<List<string>>()
                    });
                }
                return lista;
            });
        }

        public async Task<List<MaterijalPreporukaJednostavnaDto>> PreporuciMaterijalePoGodini(int predmetId)
        {
            await using var session = _driver.AsyncSession();

            const string query = @"
                MATCH (p:Predmet {Id: $predmetId})-[rel:SADRZI]->(m:Materijal)
                RETURN m.Id AS Id, 
                    m.Ime AS Ime, 
                    m.Tip AS Tip, 
                    rel.godina AS Godina
                ORDER BY Godina DESC";

            return await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { predmetId });
                var lista = new List<MaterijalPreporukaJednostavnaDto>();

                while (await cursor.FetchAsync())
                {
                    var record = cursor.Current;
                    lista.Add(new MaterijalPreporukaJednostavnaDto
                    {
                        Id = record["Id"].As<int>(),
                        Ime = record["Ime"].As<string>(),
                        Tip = record["Tip"].As<string>(),
                        Vrednost = record["Godina"].As<int>()
                    });
                }
                return lista;
            });
        }

        public async Task<List<MaterijalPreporukaJednostavnaDto>> PreporuciMaterijalePoVaznosti(int predmetId)
        {
            await using var session = _driver.AsyncSession();

            const string query = @"
                MATCH (p:Predmet {Id: $predmetId})-[rel:SADRZI]->(m:Materijal)
                RETURN m.Id AS Id, 
                    m.Ime AS Ime, 
                    m.Tip AS Tip, 
                    rel.importance AS Vaznost
                ORDER BY Vaznost DESC";

            return await session.ExecuteReadAsync(async tx =>
            {
                var cursor = await tx.RunAsync(query, new { predmetId });
                var lista = new List<MaterijalPreporukaJednostavnaDto>();

                while (await cursor.FetchAsync())
                {
                    var record = cursor.Current;
                    lista.Add(new MaterijalPreporukaJednostavnaDto
                    {
                        Id = record["Id"].As<int>(),
                        Ime = record["Ime"].As<string>(),
                        Tip = record["Tip"].As<string>(),
                        Vrednost = record["Vaznost"].As<double>()
                    });
                }
                return lista;
            });
        }

/*
        public async Task<List<PreporukaPredmetaDto>> GetSviPredmeti( //recimo da ova pretraga bude sa leve strane ekrana na stranici preporuke, 
                                                                      //tako da korisnik moze da uporedjuje predmete u skladu sa tim
            int? espb = null, 
            int? semestar = null, 
            int? godina = null, 
            string? tip = null)
        {
            await using var session = _driver.AsyncSession();
            return await session.ExecuteReadAsync(async tx => {
                
                var query = @"
                    MATCH (p:Predmet)
                    WHERE 1=1 ";
                if (espb.HasValue) 
                    query += " AND p.Espb = $espb";
                if (semestar.HasValue) 
                    query += " AND p.Semestar = $semestar";
                if (godina.HasValue) 
                    query += " AND p.Godina = $godina";
                if (!string.IsNullOrEmpty(tip)) 
                    query += " AND p.tip = $tip";
                query += @"
                    RETURN p.Id AS id, 
                        p.Ime AS naziv, 
                        p.Sifra AS sifra, 
                        p.Godina AS godina, 
                        p.Espb AS espb, 
                        p.tip AS tip,
                        0.0 AS score
                    ORDER BY p.Ime ASC";
                var res = await tx.RunAsync(query, new { espb, semestar, godina, tip });
                return await MapToDto(res);
            });
        }
/*
        public async Task<List<PreporukaPredmetaDto>> PreporukaPredmetaPoOcenamaOblasti(
            int studentId, 
            int? semestar = null)
        {
            await using var session = _driver.AsyncSession();

            return await session.ExecuteReadAsync(async tx =>
            {
                var query = @"
                MATCH (s:Student {Id: $studentId})-[b:BAVISE]->(o:Oblast)
                MATCH (p:Predmet)-[pokriva:POKRIVA]->(o)
                WHERE 1=1                
                ";
                if (espb.HasValue)
                    query += " AND p.Espb = $espb";
                if (semestar.HasValue)
                    query += " AND p.Semestar = $semestar";
                if (godina.HasValue)
                    query += " AND p.Godina = $godina";
                if (!string.IsNullOrEmpty(tip))
                    query += " AND p.tip = $tip";

                query += @"
                WITH p, sum((b.ocenainteresovanje + b.ocenarazumevanje) * pokriva.weight) AS totalScore
                RETURN p.Id AS id,
                       p.Ime AS naziv,
                       p.Godina AS godina,
                       p.Semestar AS semestar,
                       p.Espb AS espb,
                       p.tip AS tip,
                       totalScore AS score
                ORDER BY score DESC
                LIMIT 10
                ";
                var res = await tx.RunAsync(query, new {studentId, espb, semestar, godina, tip});
                return await MapToDto(res);
            });
        }
*/
/*
        public async Task<List<PreporukaPredmetaDto>> PreporukaPredmetaPoStudyHours(
            int studentId, 
            int? espb = null, 
            int? semestar = null, 
            int? godina = null, 
            string? tip = null)
        {
            await using var session = _driver.AsyncSession();
            return await session.ExecuteReadAsync(async tx=>
            {
               var query = @"
               MATCH (s:Student {Id:$studentId})-[p:POLOZIO]->(predmet:Predmet)
               WITH avg(p.studytimehours) AS studentProsek

               MATCH (sviS:Student)-[r:POLOZIO]->(targetP:Predmet)
               WHERE 1=1";
               if (espb.HasValue)
                    query += " AND p.Espb = $espb";
                if (semestar.HasValue)
                    query += " AND p.Semestar = $semestar";
                if (godina.HasValue)
                    query += " AND p.Godina = $godina";
                if (!string.IsNullOrEmpty(tip))
                    query += " AND p.tip = $tip";
                query += @"
                WITH studentProsek, targetP, avg(r.studytimehours) AS predmetProsek
                WHERE predmetProsek <= studentProsek
                RETURN targetP.Id AS id,
                       targetP.Ime AS naziv,
                       targetP.Godina AS godina,
                       targetP.Semestar AS semestar,
                       targetP.Espb AS espb,
                       targetP.tip AS tip,
                       predmetProsek AS score
                ORDER BY score DESC
                LIMIT 10                
                ";
                var res = await tx.RunAsync(query, new {studentId, espb, semestar, godina, tip});
                return await MapToDto(res);
            });
        }
*/ //izbacili smo studyhours
       /* public async Task<List<PreporukaPredmetaDto>> PreporukaPredmetaPoProsOceni(int studentId, 
            int? espb = null, 
            int? semestar = null, 
            int? godina = null, 
            string? tip = null)
        {
            await using var session = _driver.AsyncSession();
            return await session.ExecuteReadAsync(async tx => {
                var query = @"
               MATCH (s:Student {Id:$studentId})-[p:POLOZIO]->(predmet:Predmet)
               WITH avg(p.ocena) AS studentProsek

               MATCH (sviS:Student)-[r:POLOZIO]->(targetP:Predmet)
               WHERE 1=1";
               if (espb.HasValue)
                    query += " AND p.Espb = $espb";
                if (semestar.HasValue)
                    query += " AND p.Semestar = $semestar";
                if (godina.HasValue)
                    query += " AND p.Godina = $godina";
                if (!string.IsNullOrEmpty(tip))
                    query += " AND p.tip = $tip";
                //moze da se napravi da moze da vrati i manje i vece prosecne ocene, sto da ne?
                query += @"
                WITH studentProsek, targetP, avg(r.ocena) AS predmetProsek
                WHERE predmetProsek >= studentProsek
                RETURN targetP.Id AS id,
                       targetP.Ime AS naziv,
                       targetP.Godina AS godina,
                       targetP.Semestar AS semestar,
                       targetP.Espb AS espb,
                       targetP.tip AS tip,
                       predmetProsek AS score
                ORDER BY score DESC
                LIMIT 10                
                ";
                var res = await tx.RunAsync(query, new {studentId, espb, semestar, godina, tip});
                return await MapToDto(res);
            });
        }

        public async Task<List<PreporukaPredmetaDto>> PreporukaPredmetaPoProlaznosti(
            string? ispitniRok = null, 
            double? pragProlaznosti = null, 
            int? espb = null, 
            int? semestar = null, 
            int? godina = null, 
            string? tip = null)
        { //ova metoda ne radi jos uvek kako treba
            await using var session = _driver.AsyncSession();
            return await session.ExecuteReadAsync(async tx => {
                var query = @"
                MATCH (p:Predmet)
                WHERE 1 = 1";
                
                if (espb.HasValue)
                    query += " AND p.Espb = $espb";
                if (semestar.HasValue)
                    query += " AND p.Semestar = $semestar";
                if (godina.HasValue)
                    query += " AND p.Godina = $godina";
                if (!string.IsNullOrEmpty(tip))
                    query += " AND p.tip = $tip";

                query += @"
                OPTIONAL MATCH (s1:Student)-[r1:POLOZIO]->(p)
                WHERE ($ispitniRok IS NULL OR r1.ispitniRok = $ispitniRok)
            
                OPTIONAL MATCH (s2:Student)-[r2:PAO]->(p)
                WHERE ($ispitniRok IS NULL OR r2.ispitniRok = $ispitniRok)
                
                WITH p, count(DISTINCT r1) AS brPolozilo, count(DISTINCT r2) AS brPalo

                WITH p, brPolozilo, brPalo,
                    CASE
                        WHEN (brPolozilo + brPalo) > 0
                        THEN (toFloat(brPolozilo) / (brPolozilo + brPalo)) * 100 
                        ELSE 0.0 
                        END AS procenat";
                if (pragProlaznosti.HasValue && pragProlaznosti.Value > 0)
                {
                    query += " WHERE procenat >= $pragProlaznosti ";
                }
                query += @"
                RETURN p.Id AS id, 
                    p.Ime AS naziv, 
                    p.Godina AS godina,
                    p.Semestar AS semestar, 
                    p.Espb AS espb, 
                    p.tip AS tip,
                    round(procenat, 2) AS score
                ORDER BY score DESC";

                var res = await tx.RunAsync(query, new { ispitniRok, pragProlaznosti, espb, semestar });
                return await MapToDto(res);
            });
        }

        public async Task<List<PreporukaPredmetaDto>> PreporukaPredmetaPoMaterijalima(
            int? espb = null, 
            int? semestar = null, 
            int? godina = null, 
            string? tip = null, 
            int? pragGodina = null)
    {
            int referentnaGodina = pragGodina ?? (DateTime.Now.Year - 5);

            await using var session = _driver.AsyncSession();
            return await session.ExecuteReadAsync(async tx => {
                var query = @"
                MATCH (p:Predmet)
                WHERE 1=1 ";

                if (espb.HasValue)
                    query += " AND p.Espb = $espb";
                if (semestar.HasValue)
                    query += " AND p.Semestar = $semestar";
                if (godina.HasValue)
                    query += " AND p.Godina = $godina";
                if (!string.IsNullOrEmpty(tip))
                    query += " AND p.tip = $tip";

                query += @"
                OPTIONAL MATCH (p)-[:SADRZI]->(m:Materijal)
                
                WITH p, 
                    count(m) AS ukupnoMaterijala,
                    count(CASE WHEN m.Godina >= $referentnaGodina THEN 1 END) AS brojNovihMaterijala
                
                WITH p, (ukupnoMaterijala * 1.0 + brojNovihMaterijala * 2.0) AS finalScore
                
                RETURN p.Id AS id, 
                    p.Ime AS naziv,  
                    p.Godina AS godina,
                    p.Semestar AS semestar, 
                    p.Espb AS espb, 
                    p.tip AS tip,
                    toFloat(finalScore) AS score
                ORDER BY score DESC";

                var res = await tx.RunAsync(query, new { espb, semestar, referentnaGodina });
                return await MapToDto(res);
            });
        }

        public async Task<List<PreporukaPredmetaDto>> PreporukaPredmetaPoPraktPoenima(
            int? espb = null, 
            int? semestar = null,
            int? godina = null,
            string? tip = null)
        {
            await using var session = _driver.AsyncSession();
            return await session.ExecuteReadAsync(async tx => {
        
            var query = @"
            MATCH (p:Predmet)
            WHERE 1=1 ";

            if (espb.HasValue) query += " AND p.Espb = $espb ";
            if (semestar.HasValue) query += " AND p.Semestar = $semestar ";
            if (godina.HasValue) query += " AND p.Godina = $godina ";
            if (!string.IsNullOrEmpty(tip)) query += " AND p.tip = $tip ";

        query += @"
            MATCH (p)-[v:POKRIVA]->(o:Oblast) //ne kapiram kako radi OPTIONAL MATCH
            
            WITH p, 
                 sum(coalesce(v.lab)) AS labPoeni,
                 sum(coalesce (v.projekat)) AS projekatPoeni
            
            WITH p, (labPoeni + projekatPoeni) AS totalScore
            
            RETURN p.Id AS id, 
                   p.Ime AS naziv, 
                   p.Godina AS godina, 
                   p.Semestar AS semestar,
                   p.Espb AS espb, 
                   p.tip AS tip,
                   toFloat(totalScore) AS score
            ORDER BY score DESC
            LIMIT 15";

        var res = await tx.RunAsync(query, new { espb, semestar, godina, tip });
        return await MapToDto(res);
    });
}
        private async Task<List<PreporukaPredmetaDto>> MapToDto(IResultCursor cursor)
        {
            var list = new List<PreporukaPredmetaDto>();
            await cursor.ForEachAsync(r => list.Add(new PreporukaPredmetaDto {
                Id = r["id"].As<int?>() ?? 0,
                Naziv = r["naziv"].As<string>() ?? "Nema naziva",
                Godina = r["godina"].As<int?>() ?? 0,
                Espb = r["espb"].As<int?>() ?? 0,
                Score = Math.Round(r["score"].As<double?>() ?? 0.0, 2),
            }));
            return list;
        }
*/
    }
}