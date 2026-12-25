# EducationalSystem

Proiect pentru ASSE: un sistem de învățământ cu cursuri, semestre, studenți, examene și costuri.

## Structura

| Strat | Proiect | Conținut |
| --- | --- | --- |
| Domain Model | `sources/DomainLayer/DomainModel/DomainModel` | entități, reguli, validatori FluentValidation |
| Service Layer | `sources/DomainLayer/ServiceLayer/ServiceLayer` | servicii care validează și orchestrează apelurile |
| Data Layer | `sources/DataLayer/DataAccesLibrary` | Data Mapper cu Entity Framework Core, repository-uri, migrări |
| Consolă | `sources/UserInterfaces/Console/MyApplication` | scenariu demonstrativ pe baza de date reală |

Testele sunt în `TestDomainModel` și `TestServiceLayer` (NUnit). Testele de servicii folosesc Moq, deci nu au
nevoie de bază de date. Logging-ul (log4net) este configurat doar în aplicația de consolă, așa că testele nu scriu log-uri.

## Rulare

Este nevoie de .NET 8 SDK. Aplicația de consolă are nevoie și de SQL Server LocalDB, instalat odată cu Visual Studio.

```
dotnet test
dotnet run --project sources/UserInterfaces/Console/MyApplication
```

La prima rulare, aplicația creează baza de date `EducationalSystem` și adaugă date de exemplu. Conexiunea se schimbă
în `appsettings.json` sau prin variabila de mediu `EDUCATIONALSYSTEM_CONNECTION`.

Acoperirea codului, pentru Domain Model și Service Layer:

```
dotnet test --settings coverage.runsettings --collect "XPlat Code Coverage"
```

## Cum au fost interpretate regulile

- **Prezentări la examen (k):** 3, configurabil în `appsettings.json`.
- **Returnarea de 50%:** se face o singură dată, după ce studentul a picat și ultima prezentare. Se calculează din costul
  redus.
- **Reduceri:** o combinație se aplică pentru cursuri alese în același semestru. Dacă un curs intră în mai multe
  combinații, se aplică doar reducerea cea mai mare. Dacă o combinație se completează mai târziu în semestru, reducerea
  se acordă și cursurilor alese anterior, cu excepția celor pentru care s-au returnat deja bani.
- **Creditele minime ale semestrului:** se verifică la alegerea cursurilor (credite alese) și la promovare (credite
  obținute).
- **Prerequisites:** cursul cerut trebuie promovat într-un semestru anterior, cu nota minimă cerută.
- **Moneda:** RON pentru toate cursurile, configurabilă.
- **CNP:** se verifică lungimea, data nașterii și cifra de control.
