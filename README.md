Prvi projekat iz predmeta Napredne Baze Podataka, portal za preporuku predmeta studentima Elektronskog Fakulteta

Sistem za preporuku predmeta studentima zasnovan na graf bazi podataka
Aplikacija omogućava studentima da unesu predmete koje trenutno slušaju, nakon čega sistem generiše preporuke za predmete narednih godina studija. Preporuke se zasnivaju na analizi odnosa između studenata i predmeta, prolaznosti ispita i dostupnosti nastavnih materijala, pri čemu se podaci modeluju i obrađuju korišćenjem graf baze podataka Neo4j.

Studenti: 
-Danica Veličković, broj indeksa 19074 
-Ilija Totev-Jović, broj indeksa 19437

Uputstvo za pokretanje:
-backend(.NET10.0 C#) je potrebno pokrenuti kao klasičan dotnet api, najlakše preko terminala, komandom dotnet run
-frontend(vanilla javascript, html i css) je najlakše pokrenuti putem run live server ekstenzije u Visual Studio Code-u (potom otvoriti folder Front)
-bazu podataka(Neo4j) je potrebno pokrenuti putem docker-a, priložen je u projektu docker-compose.yml fajl, a nakon toga se pokreće komandom u terminalu, preporuka build, docker compose up --build
-seed baze podataka se radi rucnim unosom i runovanjem Cypher komandi u Neo4j Browseru (username neo4j, nema šifre) koji je dostupan na 
    -http://localhost:7474/browser/ 
    ili 
    -http://localhost:7687/browser/
-Cypher komande se nalaze u seed.txt fajlu u root folderu
-seed baze podataka seeduje studentske naloge sa različitim kredencijalima, preporuka je koristiti nalog sa sledećim kredencijalima za testiranje: 
    -broj_indeksa:21002, password:lozinka123
