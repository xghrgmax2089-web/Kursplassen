Christian_Perez_Wang     
# Kursplassen API 11.12.2026

REST API for kurs og påmeldinger, laget som individuell eksamen i Emne 3 – Avansert backend-programmering.

Deltakere kan registrere seg, se åpne kurs, melde seg på og avbestille egne påmeldinger. 
Instruktører kan opprette, endre og slette kurs de selv eier. 
Hvert kurs har en kapasitet som ikke kan overskrides, heller ikke ved samtidige påmeldinger.

## Teknologi

| Område | Valg |
|---|---|
| Rammeverk | ASP.NET Core Web API (.NET 10) med controllere |
| Database | MySQL |
| ORM | Entity Framework Core 10 med `MySql.EntityFrameworkCore` |
| Autentisering | JWT Bearer |
| Passord | `PasswordHasher<User>` (hash med salt) |
| Dokumentasjon | Swagger UI (kun i Development) |
| Tester | xUnit, EF Core InMemory, `WebApplicationFactory` |

## Forutsetninger

- .NET 10 SDK
- MySQL 8.4 eller nyere, kjørende på localhost:3306
- `dotnet-ef` 10 er bare nødvendig hvis du vil lage nye migreringer

## Kom i gang

**1. Opprett databasebruker.** Logg inn i MySQL som root og kjør:

```sql
CREATE USER 'kursplassen_app'@'localhost' IDENTIFIED BY 'Kursplassen_dev_123';
GRANT ALL PRIVILEGES ON kursplassen.* TO 'kursplassen_app'@'localhost';
GRANT ALL PRIVILEGES ON kursplassen_test.* TO 'kursplassen_app'@'localhost';
```

API-et bruker en egen bruker med tilgang kun til sine egne databaser, ikke root. Selve databasene opprettes automatisk.

**2. Start API-et** fra rotmappa:

```bash
dotnet run --project Kursplassen.Api
```

Ved oppstart kjøres migreringene, og testdata legges inn hvis databasen er tom.

**3. Åpne Swagger** på http://localhost:5113/swagger . Står det en annen port i konsollen, bruk den.

### Konfigurasjon

Connection string og JWT-innstillinger ligger i Kursplassen.Api/appsettings.json , slik at løsningen kan kjøres uten ekstra oppsett. 
Databasepassordet og JWT-nøkkelen (merket `DEV-ONLY`) er kun for lokal utvikling. 
I produksjon settes de som miljøvariabler, for eksempel `ConnectionStrings__DefaultConnection` og `Jwt__Key`.

## Database og migreringer

Prosjektet er laget **code-first**. Entitetene i `Entities/` og konfigurasjonsklassene i `Data/Configurations/` definerer databasen, 
og EF Core lager tabellene ut fra dem. Konfigurasjonen sørger for at tabeller, kolonnenavn (snake_case), datatyper og relasjoner 
følger ER-diagrammet i oppgaven.

Jeg valgte code-first fordi datamodellen allerede var gitt av ER-diagrammet, og fordi hele databasen da er beskrevet i koden. 
Endringer i databasen blir versjonert sammen med resten av prosjektet gjennom migreringer, og databasen kan bygges likt på hvilken som helst maskin

| Tabell | Innhold |
|---|----------------------------------------------|
| | users  | Brukere med rollen Participant eller Instructor |
| courses | Kurs med eier, tidspunkt, sted, kapasitet og status (Draft, Published, Cancelled) |
| registrations | Påmeldinger som kobler én bruker til ett kurs |

En instruktør kan eie mange kurs, en bruker kan ha mange påmeldinger, og et kurs kan ha mange påmeldinger.

Valg i datamodellen:

- Avbestilling sletter ikke raden. `cancelled_at_utc` settes, så historikken beholdes.
- active_participant_user_id har en unik indeks sammen med `course_id`. Feltet er bare satt på aktive påmeldinger, 
så databasen selv hindrer at samme deltaker har to aktive påmeldinger på samme kurs.
- E-post er unik, siden innlogging må identifisere én bruker.
- Alle tidspunkter lagres i UTC.
- En bruker som eier kurs eller har påmeldinger kan ikke slettes (`RESTRICT`). Et kurs uten aktive påmeldinger slettes sammen med sine avbestilte påmeldinger (`CASCADE`).

Migreringer ligger i `Kursplassen.Api/Data/Migrations`:

- `InitialCreate` lager tabeller, relasjoner og indekser.
- `AddCourseConcurrencyToken` gjør `updated_at_utc` til concurrency token (ingen skjemaendring).

Migreringene kjøres automatisk ved oppstart, men kan også kjøres manuelt:

```bash
dotnet ef database update --project Kursplassen.Api
```

## Testdata

Testdataene følger Vedlegg 1 og ligger i `Kursplassen.Api/Data/SeedData.cs`. Alle brukerne har passordet `Passord123!`.

| Navn | E-post | Rolle |
|---|---|---|
| Ida Hansen | ida@example.com | Instruktør |
| Omar Ali | omar@example.com | Instruktør |
| Nora Berg | nora@example.com | Deltaker |
| Emil Olsen | emil@example.com | Deltaker |
| Sara Nilsen | sara@example.com | Deltaker |
| Jonas Lund | jonas@example.com | Deltaker |

| Kurs | Eier | Kapasitet | Status |
|---|---|---|---|
| Grunnleggende Python | Ida | 12 | Publisert |
| Introduksjon til SQL | Omar | 2 (fullt) | Publisert |
| REST API med ASP.NET Core | Ida | 10 | Utkast |
| Git og GitHub | Omar | 8 | Avlyst |
| Docker for utviklere | Omar | 10 | Publisert, har startet |
| Sikkerhet i webapplikasjoner | Ida | 6 | Publisert |

Datoene regnes ut fra dagen databasen opprettes, i stedet for de faste datoene i vedlegget.
Med faste datoer ville alle kursene etter hvert ha startet, og scenarioene i vedlegget (fullt kurs, påmelding, startet kurs) ville sluttet å fungere.

For å tilbakestille testdataene, tøm tabellene og start API-et på nytt:

```bash
mysql -u kursplassen_app -p kursplassen -e "DELETE FROM registrations; DELETE FROM courses; DELETE FROM users;"
```

## Endepunkter

| Metode | Rute | Tilgang | Beskrivelse |
|---|---|---|---|
| POST | `/api/auth/register` | Alle | Oppretter deltakerkonto |
| POST | `/api/auth/login` | Alle | Logger inn og returnerer JWT |
| GET | `/api/courses` | Alle | Publiserte kurs som ikke har startet |
| GET | `/api/courses/{courseId}` | Alle | Kursdetaljer med ledige plasser |
| POST | `/api/courses` | Instruktør | Oppretter kurs med innlogget instruktør som eier |
| PUT | `/api/courses/{courseId}` | Eier av kurset | Oppdaterer kurset |
| DELETE | `/api/courses/{courseId}` | Eier av kurset | Sletter kurs uten aktive påmeldinger |
| POST | `/api/courses/{courseId}/registrations` | Deltaker | Melder deltakeren på kurset |
| GET | `/api/registrations/mine` | Deltaker | Egne påmeldinger med kursinformasjon |
| DELETE | `/api/registrations/{registrationId}` | Eier av påmeldingen | Avbestiller og frigjør plassen |
| GET | `/health` | Alle | Helsestatus for API og database |

## Regler i systemet

Reglene ligger i tjenestelaget (`CourseService` og `RegistrationService`):

- Kurslisten viser bare publiserte kurs som ikke har startet. Utkast og avlyste kurs er bare synlige for eieren.
- En instruktør kan bare endre og slette sine egne kurs (`403` ellers).
- Kapasiteten kan ikke settes lavere enn antall aktive påmeldinger (`409`).
- Et kurs med aktive påmeldinger kan ikke slettes (`409`).
- Påmelding krever at kurset er publisert (`404` ellers), 
ikke har startet, ikke er fullt, og at deltakeren ikke allerede er påmeldt (`409` ellers).
- En deltaker kan bare se og avbestille sine egne påmeldinger (`403` ellers). Avbestilling frigjør plassen, og deltakeren kan melde seg på igjen.
- Alle tidspunkter som sendes inn, lagres som UTC.

Statuskoder: `200` OK, `201` opprettet, `204` slettet eller avbestilt, `400` valideringsfeil, `401` ikke innlogget, `403` ikke tilgang, `404` finnes ikke, `409` konflikt (e-post i bruk, fullt kurs, startet kurs, allerede påmeldt, kurs med aktive påmeldinger), `429` for mange forsøk.

## Eksempelkall

Alle eksempelkall ligger i `Kursplassen.Api/Kursplassen.Api.http` og kan kjøres i Rider eller Visual Studio. Filen logger inn og lagrer tokens og id-er automatisk, så kallene kan kjøres ovenfra og ned. Den dekker:

- registrering og innlogging
- kursflyt: liste, detaljer, opprette, oppdatere og slette
- påmelding, fullt kurs, dobbel påmelding, avbestilling og ny påmelding
- påmelding til utkast, avlyst og startet kurs
- autorisasjonsfeil (`401` uten token, `403` med feil rolle eller som ikke-eier)
- valideringsfeil (`400`)

## Tester

```bash
dotnet test
```

MySQL må kjøre, og `kursplassen_app` må ha tilgang til `kursplassen_test`.

**Enhetstester** (`Kursplassen.Tests/Unit`) bruker EF Core InMemory og en stubbet logger (`NullLogger`):

| Test | Hva den sjekker |
|---|---|
| `Validate_EndBeforeStart_ReturnsError` | Sluttid før starttid gir valideringsfeil |
| `Validate_EndAfterStart_ReturnsNoErrors` | Gyldige tider gir ingen feil |
| `RegisterAsync_CourseIsFull_ThrowsConflictException` | Fullt kurs avviser ny påmelding |
| `RegisterAsync_AlreadyRegistered_ThrowsConflictException` | Samme deltaker kan ikke melde seg på to ganger |

**Integrasjonstester** (`Kursplassen.Tests/Integration`) starter hele API-et med `WebApplicationFactory` mot en egen testdatabase, 
`kursplassen_test`, som slettes og bygges på nytt ved hver kjøring. Produksjonsdatabasen brukes aldri.

| Test | Hva den sjekker |
|---|---|
| `Participant_CanRegisterLoginAndSeeOwnRegistration` | Registrering, token, påmelding og egne påmeldinger gjennom HTTP |
| `CreateCourse_WithoutToken_Returns401` | Beskyttet endepunkt avviser forespørsel uten token |

## Arkitektur

```
HTTP → Controller → Service → DbContext → MySQL
```

| Mappe | Ansvar |
|---|---|
| `Controllers/` | Tar imot HTTP-forespørsler og returnerer statuskoder. Ingen forretningsregler |
| `Services/` | Reglene for kurs, eierskap og påmeldinger. Brukes gjennom interfaces |
| `Data/` | DbContext, konfigurasjon, migreringer og testdata |
| `Entities/` | Databasemodellen |
| `DTOs/` | Egne request- og response-klasser, så entitetene aldri eksponeres direkte |
| `Exceptions/` | Egne feiltyper for 404, 403 og 409 |
| `Middleware/` | Global feilhåndtering |
| `Extensions/` | Henter bruker-id fra tokenet |

Tjenestene registreres med dependency injection, og alle databasekall er asynkrone.

## Sikkerhet

- Passord lagres kun som hash.
- JWT signeres med HMAC-SHA256 og valideres på utsteder, mottaker, signatur og levetid (60 minutter).
- Bruker-id og rolle hentes alltid fra tokenet, aldri fra request-body. `RegisterRequest` har ikke noe rollefelt, og `CourseRequest` har ikke eier-id.
- Roller sjekkes med `[Authorize(Roles = ...)]`. Eierskap til kurs og påmeldinger sjekkes i tjenestelaget.
- Feil passord og ukjent e-post gir samme svar, så ingen kan finne ut hvilke e-poster som er registrert.
- Utkast og avlyste kurs gir `404` for andre enn eieren.
- Kursdetaljer viser instruktørens navn, men ingen e-post eller andre personopplysninger.

## Validering, feilhåndtering og logging

Validering skjer med attributter på request-DTO-ene ([Required], [EmailAddress], [StringLength], [Range]). Regelen om at sluttid må være etter starttid sammenligner to felt og ligger derfor i `Validate`-metoden. 
Ugyldige data gir `400` med feil per felt.

Tjenestene kaster egne feiltyper, og en global feilhåndterer gjør dem om til riktig statuskode i ProblemDetails-format. Uventede feil gir `500` med en generell melding, så stack trace og intern informasjon aldri sendes til klienten.

Loggingen er strukturert med `ILogger<T>`, for eksempel `User {UserId} registered for course {CourseId}`. Passord og tokens logges aldri.

## Health check og rate limiting

`GET /health` sjekker at både API-et og databasen svarer. Den gir `200 Healthy`, eller `503 Unhealthy` hvis databasen ikke er tilgjengelig.

Rate limiting gjelder bare `/api/auth/register` og `/api/auth/login`, fordi det er der passordgjetting og masseregistrering av falske kontoer skjer. 
Grensen er 5 forespørsler per minutt per IP-adresse. En vanlig bruker som skriver feil passord et par ganger merker det ikke, men passordgjetting blir svært tregt. 
Hver IP har sin egen teller, så en angriper stenger ikke ute andre. Forespørsel nummer seks får 429 Too Many Requests.

## Samtidighet

Hvis to deltakere melder seg på den siste plassen samtidig, kan begge lese at det er én ledig plass før noen har lagret. Dette er løst med optimistisk samtidighetskontroll:

1. `updated_at_utc` på kurset er satt som concurrency token.
2. Hver påmelding oppdaterer `updated_at_utc` i samme lagring som påmeldingen.
3. EF Core lagrer bare hvis verdien er uendret siden kurset ble lest. Har noen andre kommet først, angres lagringen.
4. Tjenesten prøver på nytt (maks tre ganger) med ferske data, og den som kom sist får `409 Course is full`.

I tillegg hindrer den unike indeksen at samme deltaker får to aktive påmeldinger, også ved samtidige forespørsler.


Mulige forbedringer:

- Filtrering, sortering og paginering av kurslisten, for eksempel på dato, sted eller ledige plasser.
- Venteliste når et kurs er fullt, slik at neste person får plassen ved en avbestilling.
- En kø eller en teller med ledige plasser som oppdateres direkte i databasen, for høy samtidighet.
- Flere tester: mocking med Moq, en test med mange samtidige påmeldinger og flere integrasjonstester.
- Refresh tokens, så brukeren slipper å logge inn på nytt hvert 60. minutt.
- Hemmeligheter i miljøvariabler eller User Secrets også under utvikling.
- Docker Compose med MySQL, så løsningen kan startes med én kommando.

## Bruk av KI

Hvordan jeg brukte KI. 
Jeg har brukt KI (ChatGbt, Claude) som en veileder gjennom prosjektet. 
Jeg ba om å få ett steg om gangen, og at hvert steg ble forklart: hva det gjør og hvorfor. 
Koden skrev jeg selv i Rider for å lære nye ting og forfirske hukkommelsen fra timene.

Hva KI bidro med. 
Planlegging av arbeidet i økter, forklaringer og 
(JWT, DTO-er, dependency injection, ProblemDetails) + oppsett og struktur.

Pakker: Pomelo byttet til Oracle, riktig JwtBearer-versjon, sikkerhetsoppgradering.
Datamodell og EF Core: snake_case, enum som tekst, unike indekser, migreringer, relative datoer i testdataene.
Forklaringer og kodeforslag: JWT, DTO-er og validering, feilhåndtering, eierskap, samtidighet, health check, rate limiting.
Tester: enhetstester og integrasjonstester
Eksempelkall: .http-fila med automatiske tokens
Feilsøking: byggefeil, skrivefeil, testdata som manglet påmeldinger, overbooking
Forslag til kode og feilsøking av byggefeil og pakkeversjoner.

Ofte tok jeg utgangspunkt i noe jeg hadde lært i timene og brukte KI til å forstå det bedre, 
få hjelp til å implementere det i mitt eget prosjekt, eller se om det fantes mer avanserte alternativer.


**Hvordan det påvirket løsningen.** 
Løsningen ble mer gjennomarbeidet enn jeg ville klart alene på samme tid. 
Samtidighetskontrollen, den globale feilhåndteringen og .http-filen som lagrer tokens selv kom fra forslag jeg fikk forklart og valgte å bruke. 
Jeg brukte det vi har lært i timene som utgangspunktet, og jeg brukte KI til å finne hva jeg kunne gjøre bedre enn det.

**Hva jeg vurderte og endret selv.** 
Jeg testet alle endepunktene mot scenarioene og sjekket databasen direkte, og det var slik jeg fant de viktigste feilene. 
Jeg valgte relative datoer i testdataene så scenarioene virker uansett når løsningen kjøres. 
Ekstra tester (mocking med Moq og en samtidighetstest) droppet jeg for å rekke fristen.

**Feil og begrensninger.** 
KI-forslag var ikke alltid riktige. Den første MySQL-pakken (Pomelo) og én versjon av JwtBearer passet ikke med .NET 10. 
Noen ganger funket koden greit, men feil kom frem når jeg testet. Det er viktig å være kritisk til det KI forteller,
noen ganger kan den gi helt feil svar og retter seg dersom du merker det og er kritisk.

Lærdommen er at KI gjør at jeg lærer og jobber raskere. Som en lærer/assistent utenfor skolen. 
Det er et viktig verktøy å forstå. Man må også velge å lære og ikke la den ta over.

## Video

Videoen ligger i rotmappa i ZIP-filen: `Kursplassen_video.mp4`.
