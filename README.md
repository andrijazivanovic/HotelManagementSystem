# HotelManagementSystem

Projekat iz predmeta Napredne .NET tehnologije na Fakultetu organizacionih nauka.

Sistem predstavlja Web API za upravljanje sobama, tipovima soba, gostima i rezervacijama hotela. Istraživačka tema 8 je **Paralelne izmene istog podatka – optimistic concurrency**.

## Tehnologije

* C# i .NET 10, ASP.NET Core Web API
* Entity Framework Core (Code First), SQL Server LocalDB
* Repository i Unit of Work
* CQRS, MediatR i FluentValidation
* ASP.NET Core Identity i JWT autentifikacija i autorizacija

## Struktura projekta

|Projekat|Namena|
|-|-|
|`Hotel.Domen`|Domenski entiteti i enumeracije|
|`Hotel.Application`|Komande, upiti, DTO objekti, validacija i interfejsi repozitorijuma|
|`Hotel.Infrastructure`|Pristup bazi, migracije, repozitorijumi, Unit of Work, JWT servis i početni podaci|
|`Hotel.Api`|REST kontroleri, autentifikacija, autorizacija i obrada grešaka|
|`Hotel.Eksperiment`|Konzolna aplikacija za testiranje paralelnih izmena|

Model obuhvata veze 1:N između tipa sobe i sobe, gosta i rezervacije, kao i zaposlenog i rezervacije. Sistem evidentira zaposlenog koji je kreirao rezervaciju. Veza M:N između rezervacije i sobe realizovana je preko entiteta `RezervacijaSoba`, koji čuva cenu noćenja u trenutku rezervacije.

## Pokretanje aplikacije

Potrebni su Visual Studio sa podrškom za .NET 10, .NET 10 SDK i SQL Server LocalDB.

1. Klonirati repozitorijum:

```bash
   git clone https://github.com/andrijazivanovic/HotelManagementSystem.git
   ```

2. Otvoriti `Hotel/Hotel.slnx` u Visual Studio-u.
3. Postaviti `Hotel.Api` kao startup projekat i izabrati profil `https`.
4. Pokrenuti aplikaciju pomoću `Ctrl + F5`.

Pri pokretanju se primenjuju migracije i unose početni podaci. Koristi se baza `HotelDb` na lokalnoj SQL Server LocalDB instanci. Podešavanja baze i JWT-a nalaze se u konfiguraciji aplikacije.

API je dostupan na adresi `https://localhost:7080`.

## Testni korisnici

|Korisničko ime|Lozinka|Uloga|
|-|-|-|
|`menadzer`|`menadzer123`|Menadzer|
|`recepcioner`|`recepcioner123`|Recepcioner|

Nalozi su namenjeni isključivo lokalnom testiranju.

## Testiranje API-ja

Otvoriti `Hotel/Hotel.Api/Hotel.Api.http` i koristiti opciju **Send Request**. Nakon prijave kopirati dobijene JWT tokene u promenljive `@tokenM` i `@tokenR` na početku fajla.

|Metoda i ruta|Namena|
|-|-|
|`POST /api/auth/login`|Prijava korisnika|
|`GET /api/sobe`|Pregled i filtriranje soba|
|`GET /api/sobe/{id}`|Pregled pojedinačne sobe|
|`PUT /api/sobe/{id}`|Izmena sobe|
|`GET /api/tipovi-soba`|Pregled tipova soba|
|`GET /api/gosti`|Pregled gostiju|
|`GET /api/rezervacije`|Pregled rezervacija|
|`POST /api/rezervacije`|Kreiranje rezervacije|
|`POST /api/rezervacije/{id}/otkazi`|Otkazivanje rezervacije|

## Tema 8 – Optimistic concurrency

Problem nastaje kada menadžer i recepcioner pročitaju iste podatke o sobi, a zatim jedan promeni cenu, dok drugi promeni status. Bez zaštite, drugi zahtev može da pregazi prethodno sačuvanu izmenu.

Zaštita je realizovana pomoću svojstva `RowVersion`, konfigurisanog kao concurrency token u EF Core-u. Klijent uz zahtev za izmenu šalje verziju koju je prethodno pročitao. Ako je podatak u međuvremenu promenjen, obrađuje se `DbUpdateConcurrencyException` i API vraća `409 Conflict`. Klijent tada treba ponovo da učita podatke pre nove izmene.

Za ručnu proveru kopirati trenutni `rowVersion` sobe u promenljivu `@verzija` i poslati oba PUT zahteva sa istom verzijom, prvo zahtev menadžera, zatim recepcionera. Ako prvi zahtev promeni podatke, očekivani odgovori su `204 No Content` i `409 Conflict`.

## Automatski eksperiment

1. Pokrenuti `Hotel.Api` i ostaviti ga aktivnim.
2. Desnim klikom na `Hotel.Eksperiment` izabrati **Debug → Start Without Debugging**.

Eksperiment šalje 10 parova PUT zahteva kroz tri ponavljanja po scenariju. Oba korisnika polaze od istog pročitanog stanja sobe 101. Program prati HTTP statuse, izgubljene izmene i konačno stanje sobe.

Varijanta se prepoznaje na osnovu prisustva `rowVersion` u odgovoru API-ja. Za poređenje je potrebno pokrenuti eksperiment nad verzijom bez zaštite i verzijom sa zaštitom, uz odgovarajuću lokalnu bazu za svaku verziju i iste uslove testiranja.

Rezultati se čuvaju u CSV fajlovima u folderu `Hotel/Rezultati`:

* `rezultati\_bez-zastite.csv`
* `rezultati\_sa-zastitom.csv`

Eksperiment menja podatke testne sobe, pa ga treba pokretati samo nad lokalnom testnom bazom.

## Članovi tima

* Andrija Živanović
* Balša Đurović

