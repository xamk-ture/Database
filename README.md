# Vaihe 2: Tietokanta — Entity Framework Core

Tervetuloa toiseen vaiheeseen. Tässä harjoituksessa korvaat edellisessä vaiheessa käyttämäsi staattisen listan **oikealla SQLite-tietokannalla** käyttäen Entity Framework Corea.

Sovellus toimii täysin samoin kuin ennen — samat endpointit, sama data — mutta nyt tieto säilyy levyllä sovelluksen käynnistysten välillä.

---

## Lisämateriaali

**Teoriamateriaalit:**
- [Entity Framework Core](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/WebAPI/Entity-Framework.md) - ORM, DbContext, migraatiot, async-metodit
- [Async/Await](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Concurrency/Async-Await.md) - Asynkronisen ohjelmoinnin perusteet

**Ulkoiset linkit:**
- [Microsoft: EF Core Getting Started](https://learn.microsoft.com/en-us/ef/core/get-started/overview/first-app)
- [Microsoft: EF Core with ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/data/ef-mvc/intro)
- [EF Core: Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)

---

## Mitä tarvitset?

- Aloituskoodi on starterCode kansiossa repossa
- .NET 10 SDK asennettuna
- EF Core Tools asennettuna (asennetaan alla)

---

## Mitä rakennamme?

Sama `ProductApi` kuin edellisessä tehtävässä, mutta:

| Ennen | Nyt |
|-------|-----|
| `private static List<Product> _products` | SQLite-tietokanta tiedostossa |
| Data häviää sovelluksen käynnistyessä | Data säilyy levyllä pysyvästi |
| Synkroniset metodit | Asynkroniset metodit (`async/await`) |
| ID asetetaan manuaalisesti | Tietokanta asettaa ID:n automaattisesti |
| Entiteetti suoraan API:n rajapinnalla | DTO:t erottavat API-rajapinnan tietokannasta |
| Jokaisella entiteetillä oma Id/CreatedAt | `BaseEntity` tarjoaa yhteiset kentät kaikille tauluille |

---

# Ohjattu osio

## Vaihe 1: EF Core Tools ja NuGet-paketit

### Miksi tämä vaihe?

EF Core koostuu useasta paketista. Tarvitaan itse ORM-kirjasto, SQLite-provider ja Tools-työkalu migraatioiden hallintaan.

### Mitä tehdään?

**1. Asenna EF Core Tools** (kerran koko koneelle):

**Komentorivillä:**
```bash
dotnet tool install --global dotnet-ef
```

**Visual Studiolla:** EF Core Tools tulee automaattisesti NuGet-pakettien mukana — erillistä asennusta ei tarvita Swaggerin kautta, mutta Package Manager Console käyttää `dotnet-ef`-komennon sijaan `Add-Migration`-komentoja (katso alla).

**2. Lisää NuGet-paketit projektiisi:**

**Komentorivillä** (projektin juuressa):
```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
```

**Visual Studiolla:** Tools → NuGet Package Manager → Manage NuGet Packages for Solution → hae ja asenna:
- `Microsoft.EntityFrameworkCore.Sqlite`
- `Microsoft.EntityFrameworkCore.Design`

### Tarkista asennus

```bash
dotnet ef --version
```

Jos saat versionumeron, olet valmis.

---

## Vaihe 2: DbContext — yhteyden luominen tietokantaan

### Miksi tämä vaihe?

`AppDbContext` on "portti" tietokantaan. Se kertoo EF Corelle mitä tauluja tietokannassa on ja hallinnoi yhteyttä.

### Mitä tehdään?

**1. Luo `Data`-kansio** projektin juureen:

**Komentorivillä:**
```bash
mkdir Data
```

**Visual Studiolla:** Solution Explorerissa klikkaa projektia oikealla → Add → New Folder → `Data`.

**2. Luo tiedosto `Data/AppDbContext.cs`:**

**Visual Studiolla:** Klikkaa `Data`-kansiota oikealla → Add → Class → `AppDbContext`.

```csharp
using Microsoft.EntityFrameworkCore;
using ProductApi.Models;

namespace ProductApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
}
```

### Mitä tässä tapahtuu?

- `AppDbContext : DbContext` — periytyy EF Coren `DbContext`-luokasta
- Konstruktori ottaa `options`-parametrin — se sisältää tietokantayhteyden asetukset, jotka tulevat `Program.cs`:stä
- `DbSet<Product> Products` — kertoo EF Corelle, että `Product`-luokalle luodaan `Products`-taulu tietokantaan

---

## Vaihe 3: BaseEntity — yhteiset kentät kaikille tauluille

### Miksi tämä vaihe?

Kun sovelluksessa on useampi kuin yksi taulu, huomaat nopeasti, että jokaisella entiteetillä on samat peruskentät:

- `Id` — yksilöivä tunniste
- `CreatedAt` — milloin rivi luotiin
- `UpdatedAt` — milloin riviä viimeksi muutettiin

Sen sijaan että kirjoittaisit nämä kentät **jokaiseen luokkaan uudelleen**, voit luoda yhden **kantaluokan** (`BaseEntity`), josta kaikki entiteetit perivät nämä kentät automaattisesti.

**Miksi `CreatedAt` ja `UpdatedAt` ovat tärkeitä?**

Nämä kentät ovat hyödyllisiä lähes aina:
- `CreatedAt` kertoo milloin data luotiin — hyödyllinen lajitteluun ("uusimmat ensin") ja auditointiin
- `UpdatedAt` kertoo milloin data viimeksi muuttui — hyödyllinen välimuistituksen kanssa ja muutoshistorian seuraamiseen
- Molemmat auttavat debuggaamisessa: "koska tämä rivi tuli tietokantaan?"

Ilman näitä tietoja et pysty jälkikäteen selvittämään milloin data on syntynyt tai muuttunut.

### Mitä tehdään?

**Luo `Models/BaseEntity.cs`:**

**Visual Studiolla:** Klikkaa `Models`-kansiota oikealla → Add → Class → `BaseEntity`.

```csharp
namespace ProductApi.Models;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
```

### Mitä tässä tapahtuu?

- `abstract` — luokasta ei voi luoda olioita suoraan; sen tarkoitus on vain toimia kantaluokkana
- `Id` — jokainen entiteetti saa automaattisesti tämän kentän, eikä sitä tarvitse kirjoittaa uudelleen
- `CreatedAt` — asetetaan kun olio luodaan tietokantaan (hoidetaan automaattisesti — katso alla)
- `UpdatedAt` — asetetaan aina kun riviä muutetaan; `?` tarkoittaa, että arvo voi olla `null` (aluksi rivi ei ole vielä muuttunut)

> **Huomio: `protected set` vs. `public set`**
>
> Edistyneemmässä koodissa saatat nähdä `public int Id { get; protected set; }`.
> `protected set` tarkoittaa, että arvon voi asettaa vain tämä luokka itse tai sen perijät — ei kukaan ulkopuolinen.
> Tämä estää vahingollisen muuttamisen, mutta on monimutkaisempi oppia. Aloittelevana kehittäjänä `public set` riittää hyvin.

> **Huomio: `int Id` vs. `Guid Id`**
>
> Tässä käytämme `int Id`:tä yksinkertaisuuden vuoksi. Oikeissa projekteissa `Guid` (esim. `Guid Id = Guid.NewGuid()`) on usein parempi valinta, koska:
> - Se on maailmanlaajuisesti yksilöllinen — ei riipu tietokannan laskurista
> - Helpottaa datan siirtämistä tietokantojen välillä
>
> `Guid` on edistynyt aihe; palataan siihen myöhemmin.

**Päivitä `Models/Product.cs` perimään `BaseEntity`:**

```csharp
namespace ProductApi.Models;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
}
```

Huomaa mitä poistui: `Id` on nyt `BaseEntity`:ssä — `Product` perii sen automaattisesti.

**Päivitä `Data/AppDbContext.cs` asettamaan `CreatedAt` ja `UpdatedAt` automaattisesti:**

```csharp
using Microsoft.EntityFrameworkCore;
using ProductApi.Models;

namespace ProductApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = now;

            if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = now;
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
```

### Mitä `SaveChangesAsync`-ylikirjoitus tekee?

Aina kun EF Core tallentaa muutoksia tietokantaan, tämä metodi ajetaan ensin:

- `ChangeTracker.Entries<BaseEntity>()` — käy läpi kaikki tallennettavat `BaseEntity`-perijät
- `EntityState.Added` — rivi on uusi: aseta `CreatedAt`
- `EntityState.Modified` — rivi on muuttunut: aseta `UpdatedAt`
- `DateTime.UtcNow` — UTC-aika on suositeltavaa, koska se on aikavyöhykkeestä riippumaton

Tämän ansiosta sinun **ei tarvitse koskaan muistaa asettaa** näitä kenttiä controllereissa tai missään muuallakaan — ne asettuvat automaattisesti aina yhdessä paikassa.

### Projektin kansiorakenne nyt

```
Models/
├── BaseEntity.cs         ← Yhteiset kentät kaikille entiteeteille
├── Product.cs            ← Perii BaseEntity:ltä
└── Dtos/
```

Kun lisäät myöhemmin uusia entiteettejä (`Category`, `Order`...), ne perivät samoin `BaseEntity`:ltä ja saavat `Id`, `CreatedAt` ja `UpdatedAt` automaattisesti.

---

## Vaihe 4: Rekisteröinti Program.cs:ssä

### Miksi tämä vaihe?

ASP.NET Core:n DI-kontti täytyy konfiguroida tietämään mistä `AppDbContext` löytyy ja mitä tietokantaa käytetään.

### Mitä tehdään?

**1. Lisää connection string `appsettings.json`-tiedostoon:**

`appsettings.json` on ASP.NET Core -projektin **keskitetty asetustiedosto**. Sinne tallennetaan kaikki sovelluksen asetukset, jotka voivat vaihdella ympäristöittäin tai jotka halutaan pitää erillään koodista — esimerkiksi:

- **Tietokantayhteyden tiedot** (connection string)
- **Kolmannen osapuolen palveluiden osoitteet** (API URL:t)
- **Lokituksen tasot** (mitä lokitetaan ja kuinka tarkasti)
- **Sovelluksen omat asetukset** (esim. sivutuksen oletuskoko, token-asetusten konfiguraatio)

Tärkeintä on, että **asetuksia ei kovakoodata** suoraan C#-koodiin. Jos esimerkiksi tietokanta vaihtuu, riittää muuttaa yksi rivi `appsettings.json`:ssa — koodia ei tarvitse koskea lainkaan. ASP.NET Core lukee tämän tiedoston automaattisesti käynnistyessään, ja kaikki arvot ovat käytettävissä `builder.Configuration`-olion kautta `Program.cs`:ssä.

Lisää `appsettings.json`-tiedostoon `ConnectionStrings`-osio:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=productapi.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

`Data Source=productapi.db` kertoo SQLitelle, että tietokanta tallennetaan tiedostoon `productapi.db` projektin juureen.

**2. Rekisteröi `AppDbContext` `Program.cs`:ssä:**

Lisää seuraava rivi ennen `builder.Services.AddControllers()`:

```csharp
using ProductApi.Data;

// ...

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
```

**Mitä tässä rivissä tapahtuu, osa kerrallaan?**

1. `builder.Services.AddDbContext<AppDbContext>(...)` — rekisteröi `AppDbContext`-luokan ASP.NET Coren DI-konttiin (dependency injection). Tämän jälkeen kuka tahansa (esim. controller) voi pyytää `AppDbContext`-olion konstruktorissaan, ja framework luo sen automaattisesti.

2. `options => options.UseSqlite(...)` — lambda-funktio, joka kertoo EF Corelle **mitä tietokantamoottoria** käytetään. Tässä valitaan SQLite.

3. `builder.Configuration.GetConnectionString("DefaultConnection")` — tämä on avainrivi. Se käy hakemassa `appsettings.json`-tiedostosta `ConnectionStrings`-osion alta arvon, jonka nimi on `"DefaultConnection"`. Eli se palauttaa merkkijonon `"Data Source=productapi.db"`, jonka juuri määrittelimme. Tämä on käytännössä sama kuin kirjoittaisi suoraan `options.UseSqlite("Data Source=productapi.db")`, mutta `GetConnectionString` pitää asetuksen erillään koodista — jos tietokanta vaihtuu, muutat vain `appsettings.json`-tiedostoa.

Yhteenvetona: tämä yksi rivi siis **rekisteröi tietokantayhteyden**, **valitsee SQLiten** ja **hakee yhteystiedot asetustiedostosta** — kaikki kerralla.

Koko `Program.cs` näyttää nyt tältä:

```csharp
using ProductApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

---

## Vaihe 5: Migraatioiden luominen

### Miksi tämä vaihe?

EF Core täytyy kertoa, että haluamme luoda tietokantataulun `Product`-entiteetille. Tämä tehdään migraatiolla.

### Mitä tehdään?

**Komentorivillä** (projektin juuressa):
```bash
dotnet ef migrations add InitialCreate
```

**Visual Studiolla** (Tools → NuGet Package Manager → Package Manager Console):
```powershell
Add-Migration InitialCreate
```

Komento luo automaattisesti `Migrations/`-kansion projektin juureen. Tutki syntyneitä tiedostoja — näet miten EF Core on muuntanut `Product`-luokan SQL:ksi.

**Aja migraatio** (luo tietokantatiedoston):

**Komentorivillä:**
```bash
dotnet ef database update
```

**Visual Studiolla (Package Manager Console):**
```powershell
Update-Database
```

Projektin juureen pitäisi ilmestyä tiedosto `productapi.db`. Tämä on SQLite-tietokanta.

---

## Vaihe 6: DTO:t ja Request-luokat

### Miksi tämä vaihe?

Tähän asti controller on ottanut vastaan ja palauttanut suoraan `Product`-entiteetin — **saman luokan, joka edustaa tietokantataulua**. Tämä tarkoittaa, että sama luokka hoitaa kahta eri tehtävää: se kuvaa sekä tietokannan rakennetta että API:n rajapintaa. Tämä aiheuttaa käytännössä kaksi vakavaa ongelmaa.

---

**Ongelma 1: Over-posting — client voi muokata kenttiä, joita sen ei kuuluisi**

Katsotaan miltä controller näyttää **ilman DTO:ita** — tämä on huono tapa:

```csharp
// ❌ HUONO TAPA — entiteetti suoraan parametrina
[HttpPost]
public async Task<IActionResult> Create(Product product)
{
    _context.Products.Add(product);
    await _context.SaveChangesAsync();
    return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
}
```

Tässä controller ottaa vastaan suoraan `Product`-olion. Koska `Product` sisältää **kaikki** kentät (`Id`, `CreatedAt`, `UpdatedAt`, `Name`, `Price`, `Description`), client voi lähettää bodyssa mitä tahansa:

```json
{
  "id": 999,
  "name": "Ilmainen tuote",
  "price": 0.00,
  "createdAt": "2020-01-01T00:00:00"
}
```

Nyt client on asettanut `Id`:n ja `CreatedAt`:n — kentät, joiden pitäisi olla **täysin palvelimen hallinnassa**. EF Core saattaa kohdella tätä olemassa olevan rivin päivityksenä (koska `Id = 999` on asetettu), tai client saa väärennetyn luontiajan. Tätä kutsutaan **over-posting**-hyökkäykseksi: client lähettää kenttiä, joita sen ei pitäisi pystyä kontrolloimaan.

---

**Ongelma 2: API-rakenne on sidottu suoraan tietokantaan**

Kun palautat `Product`-entiteetin suoraan clientille, API:n rakenne on **identtinen** tietokantataulun rakenteen kanssa:

```csharp
// ❌ HUONO TAPA — entiteetti palautetaan suoraan
[HttpGet]
public async Task<IActionResult> GetAll()
{
    var products = await _context.Products.ToListAsync();
    return Ok(products);  // Palauttaa Product-entiteetin sellaisenaan
}
```

Tämä vaikuttaa harmittomalta, mutta aiheuttaa ongelman heti kun tietokanta muuttuu. Esimerkiksi jos lisäät `Product`-luokkaan sisäisen kentän `InternalNotes` (jota ei pitäisi näyttää clienteille), se näkyy silti automaattisesti API:n vastauksessa:

```csharp
public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public string? InternalNotes { get; set; }  // ← Näkyy nyt clientille!
}
```

Ilman DTO:ita **jokainen tietokannan muutos vuotaa automaattisesti API:n rajapintaan**. Clientit (esim. mobiilisovellus tai frontti) voivat hajota, koska API:n vastaus muuttuu yllättäen.

---

### Mikä on DTO?

**DTO** (Data Transfer Object) on yksinkertainen luokka, joka kuvaa **mitä data API:n rajapinnalla näyttää** — ei mitä se on tietokannassa. DTO toimii "suodattimena" entiteetin ja API:n rajapinnan välillä:

```
Client            API (DTO)          Tietokanta (Entiteetti)
──────────────    ──────────────     ──────────────────────
CreateRequest  →  Product-olio    →  Products-taulu
                  ProductResponse ←  Products-taulu
```

**DTO:lla ratkaistaan molemmat ongelmat:**

- **Over-posting estetään**: `CreateProductRequest` ei sisällä `Id`- tai `CreatedAt`-kenttää lainkaan — client ei voi edes yrittää lähettää niitä
- **API ja tietokanta erotetaan**: `ProductResponse` määrittää tarkasti mitä clientille palautetaan — vaikka tietokantaan lisätään `InternalNotes`, se ei näy vastauksessa ellei sitä erikseen lisätä `ProductResponse`-luokkaan

### Mitä tehdään?

**Luo `Models/Dtos`-kansio:**

**Komentorivillä:**
```bash
mkdir Models/Dtos
```

**Visual Studiolla:** Klikkaa `Models`-kansiota oikealla → Add → New Folder → `Dtos`.

**Luo `Models/Dtos/CreateProductRequest.cs`** — mitä client lähettää kun luo tuotteen:

```csharp
namespace ProductApi.Models.Dtos;

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
}
```

Huomaa mitä tässä **ei ole**: ei `Id`-kenttää (tietokanta asettaa sen), ei `CreatedAt`-kenttää (palvelin asettaa sen). Client saa lähettää vain ne kentät, jotka ovat tässä luokassa.

**Luo `Models/Dtos/UpdateProductRequest.cs`** — mitä client lähettää kun päivittää tuotteen:

```csharp
namespace ProductApi.Models.Dtos;

public class UpdateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
}
```

Tässäkään ei ole `Id`-kenttää — päivitettävän tuotteen Id tulee URL:sta (`PUT /api/products/5`), ei bodystä.

**Luo `Models/Dtos/ProductResponse.cs`** — mitä API palauttaa:

```csharp
namespace ProductApi.Models.Dtos;

public class ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
```

`ProductResponse` sisältää `CreatedAt` ja `UpdatedAt` — nämä ovat hyödyllistä tietoa clientille (esim. "näytä milloin tuote lisättiin"). Huomaa, että **niitä ei ole `CreateProductRequest`- tai `UpdateProductRequest`-luokissa** — client ei saa asettaa näitä arvoja, ne asettuvat automaattisesti palvelimella.

**Vertaa: sama endpoint ilman DTO:ita vs. DTO:illa:**

```csharp
// ❌ ILMAN DTO:ita — client voi lähettää Id:n ja CreatedAt:n
[HttpPost]
public async Task<IActionResult> Create(Product product)
{
    _context.Products.Add(product);
    await _context.SaveChangesAsync();
    return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
}

// ✅ DTO:illa — client voi lähettää VAIN Name, Price ja Description
[HttpPost]
public async Task<IActionResult> Create(CreateProductRequest request)
{
    var product = new Product
    {
        Name = request.Name,
        Price = request.Price,
        Description = request.Description
    };

    _context.Products.Add(product);
    await _context.SaveChangesAsync();

    var response = new ProductResponse
    {
        Id = product.Id,
        Name = product.Name,
        Price = product.Price,
        Description = product.Description,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt
    };

    return CreatedAtAction(nameof(GetById), new { id = product.Id }, response);
}
```

DTO-versiossa on enemmän koodia, mutta se on **turvallisempi** ja **hallitumpi**: sinä päätät tarkasti mitä sisään tulee ja mitä ulos lähtee.

> **Projektin kansiorakenne nyt:**
> ```
> Models/
> ├── Product.cs            ← Tietokantaentiteetti
> └── Dtos/
>     ├── CreateProductRequest.cs
>     ├── UpdateProductRequest.cs
>     └── ProductResponse.cs
> ```

---

## Vaihe 7: Controllerin päivittäminen

### Miksi tämä vaihe?

Nyt korvataan staattinen lista tietokantakutsuilla ja otetaan DTO:t käyttöön. Controller injektoi `AppDbContext`:n konstruktorilla, käyttää EF Coren metodeja ja muuntaa entiteetit DTO:iksi.

### Mitä tehdään?

Korvaa koko `Controllers/ProductsController.cs` sisältö seuraavalla:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductApi.Data;
using ProductApi.Models;
using ProductApi.Models.Dtos;

namespace ProductApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _context.Products.ToListAsync();

        // Muunnetaan entiteetit DTO:iksi ennen palautusta
        var response = products.Select(p => new ProductResponse
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Description = p.Description,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        });

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
            return NotFound();

        var response = new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Description = product.Description,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductRequest request)
    {
        // Muunnetaan request-DTO entiteetiksi tallennusta varten
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            Description = request.Description
            // Id:tä ei aseteta — tietokanta hoitaa sen
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync(); // SaveChangesAsync asettaa CreatedAt automaattisesti

        var response = new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Description = product.Description,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateProductRequest request)
    {
        var existing = await _context.Products.FindAsync(id);

        if (existing == null)
            return NotFound();

        // Päivitetään vain ne kentät jotka request sisältää
        existing.Name = request.Name;
        existing.Price = request.Price;
        existing.Description = request.Description;

        await _context.SaveChangesAsync(); // SaveChangesAsync asettaa UpdatedAt automaattisesti

        var response = new ProductResponse
        {
            Id = existing.Id,
            Name = existing.Name,
            Price = existing.Price,
            Description = existing.Description,
            CreatedAt = existing.CreatedAt,
            UpdatedAt = existing.UpdatedAt
        };

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
            return NotFound();

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
```

### Muutokset verrattuna edelliseen versioon

| Vanha (staattinen lista) | Uusi (EF Core + DTO:t) |
|--------------------------|------------------------|
| `private static List<Product> _products` | `private readonly AppDbContext _context` |
| `Create(Product product)` — client voi lähettää Id:n | `Create(CreateProductRequest request)` — vain sallitut kentät |
| Palautetaan `Product`-entiteetti suoraan | Palautetaan `ProductResponse`-DTO |
| Kaikki metodit synkronisia | Kaikki metodit `async Task<IActionResult>` |

---

## Vaihe 8: Testaaminen

### Mitä tehdään?

**Komentorivillä:**
```bash
dotnet run
```

**Visual Studiolla:** Paina F5.

Avaa Swagger UI ja testaa:

1. `POST /api/products` — luo muutama tuote
2. `GET /api/products` — näet kaikki tuotteet
3. **Käynnistä sovellus uudelleen** (`Ctrl+C` ja `dotnet run` tai Stop/F5)
4. `GET /api/products` uudelleen — tuotteet ovat yhä tallessa tietokannassa

Tämä on suuri ero edelliseen tehtävän staattiseen listaan: data **ei häviä** sovelluksen käynnistyksen välillä.

---

## Vaihe 9: Mapping-metodit — muunnokset yhteen paikkaan

### Miksi tämä vaihe?

Katsotaan mitä controllerissa tapahtuu juuri nyt. Jokaisessa endpointissa on käsin kirjoitettua muunnoskoodia:

```csharp
// Tämä sama koodi toistuu GetAll:ssa, GetById:ssä, Create:ssa ja Update:ssa
var response = new ProductResponse
{
    Id = product.Id,
    Name = product.Name,
    Price = product.Price,
    Description = product.Description,
    CreatedAt = product.CreatedAt,
    UpdatedAt = product.UpdatedAt
};
```

Tämä **`Product` → `ProductResponse` -muunnos** on kirjoitettu controllerissa **neljä kertaa**. Ja vastaavasti **`CreateProductRequest` → `Product` -muunnos** on omassaan. Tämä aiheuttaa kaksi ongelmaa:

**1. Toisteisuus (DRY-periaatteen rikkominen)**

Jos `Product`-entiteettiin lisätään uusi kenttä (esim. `Stock`), joudut etsimään **jokaisesta controllerista jokaisesta endpointista** kohdat, joissa muunnos tehdään, ja lisäämään kentän kaikkiin. On helppo unohtaa yksi paikka, jolloin osa endpointeista palauttaa puutteellista dataa.

**2. Controller paisuu**

Controllerin tehtävä on **ottaa pyyntö vastaan, kutsua tietokantaa ja palauttaa vastaus**. Kenttien kopiointi oliosta toiseen ei ole controllerin vastuulla — se on "putkityötä", joka sotkee varsinaisen logiikan.

### Ratkaisu: Extension methodit

Siirrämme kaikki muunnokset **yhteen paikkaan** erillisiin extension-metodeihin. Tämän jälkeen controllerissa kirjoitat yksinkertaisesti:

```csharp
var response = product.ToResponse();       // Product → ProductResponse
var product = request.ToEntity();           // CreateProductRequest → Product
```

Yksi rivi korvaa kuuden rivin muunnosblokkin — ja muunnos on aina **sama** riippumatta siitä, missä endpointissa sitä kutsutaan.

> **Huomio: Automaattiset mapperit**
>
> Saatat törmätä kirjastoihin kuten **AutoMapper** tai **Mapster**, jotka tekevät muunnokset automaattisesti kenttien nimien perusteella. Ne ovat hyödyllisiä suurissa projekteissa, mutta:
> - Piilottavat mitä oikeasti tapahtuu — debuggaaminen on vaikeampaa
> - Vaativat oman konfiguraation opettelun
> - Tekoälytyökalujen aikana käsin kirjoitetut mapperit ovat nopeita luoda ja helpompia ymmärtää
>
> Tällä kurssilla kirjoitamme mapperit itse — se on selkeämpää ja opettavaisempaa.

### Mikä on extension method?

C#:ssa voit lisätä **olemassa olevaan luokkaan uusia metodeja** ilman, että muutat itse luokkaa. Tätä kutsutaan **extension methodiksi**.

Normaali staattinen metodi:
```csharp
// Kutsutaan näin:
var response = ProductMappings.ToResponse(product);
```

Extension method:
```csharp
// Kutsutaan näin — kuin se olisi Product-luokan oma metodi:
var response = product.ToResponse();
```

Syntaktisesti ainoa ero on `this`-avainsana parametrissa. Käytännössä extension method tekee koodista luettavampaa, koska metodi "kuuluu" siihen olioon, jota muunnetaan.

### Mitä tehdään?

**1. Luo `Mappings`-kansio** projektin juureen:

**Komentorivillä:**
```bash
mkdir Mappings
```

**Visual Studiolla:** Solution Explorerissa klikkaa projektia oikealla → Add → New Folder → `Mappings`.

**2. Luo `Mappings/ProductMappings.cs`:**

**Visual Studiolla:** Klikkaa `Mappings`-kansiota oikealla → Add → Class → `ProductMappings`.

```csharp
using ProductApi.Models;
using ProductApi.Models.Dtos;

namespace ProductApi.Mappings;

public static class ProductMappings
{
    public static ProductResponse ToResponse(this Product product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Description = product.Description,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    public static Product ToEntity(this CreateProductRequest request)
    {
        return new Product
        {
            Name = request.Name,
            Price = request.Price,
            Description = request.Description
        };
    }

    public static void UpdateEntity(this UpdateProductRequest request, Product product)
    {
        product.Name = request.Name;
        product.Price = request.Price;
        product.Description = request.Description;
    }
}
```

### Mitä tässä tapahtuu?

Käydään jokainen metodi läpi:

**`ToResponse`** — muuntaa tietokantaentiteetin API-vastaukseksi:
```csharp
public static ProductResponse ToResponse(this Product product)
```
- `public static` — extension methodin **täytyy** olla staattinen metodi staattisessa luokassa
- `this Product product` — `this`-avainsana tekee tästä extension methodin. Se tarkoittaa: "tämä metodi kuuluu `Product`-tyypille". Tämän ansiosta voit kirjoittaa `product.ToResponse()` sen sijaan, että kutsuisit `ProductMappings.ToResponse(product)`
- Palauttaa uuden `ProductResponse`-olion, johon entiteetin kentät on kopioitu

**`ToEntity`** — muuntaa luontipyynnön tietokantaentiteetiksi:
```csharp
public static Product ToEntity(this CreateProductRequest request)
```
- `this CreateProductRequest request` — extension method `CreateProductRequest`-tyypille
- Huomaa: `Id`:tä ja `CreatedAt`:ia **ei aseteta** — tietokanta ja `SaveChangesAsync` hoitavat ne

**`UpdateEntity`** — päivittää olemassa olevan entiteetin päivityspyynnön tiedoilla:
```csharp
public static void UpdateEntity(this UpdateProductRequest request, Product product)
```
- Tämä **ei luo uutta oliota** vaan muuttaa olemassa olevaa `Product`-oliota. Siksi palautustyyppi on `void`
- EF Core seuraa muutoksia automaattisesti (`ChangeTracker`), joten riittää muuttaa kentät ja kutsua `SaveChangesAsync`

### 3. Päivitä controller käyttämään mapping-metodeja

Korvaa koko `Controllers/ProductsController.cs` sisältö seuraavalla:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductApi.Data;
using ProductApi.Mappings;
using ProductApi.Models.Dtos;

namespace ProductApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _context.Products.ToListAsync();
        var response = products.Select(p => p.ToResponse());
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
            return NotFound();

        return Ok(product.ToResponse());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductRequest request)
    {
        var product = request.ToEntity();

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product.ToResponse());
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateProductRequest request)
    {
        var existing = await _context.Products.FindAsync(id);

        if (existing == null)
            return NotFound();

        request.UpdateEntity(existing);
        await _context.SaveChangesAsync();

        return Ok(existing.ToResponse());
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
            return NotFound();

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
```

### Vertaa: ennen ja jälkeen

Katsotaan miten `Create`-endpoint muuttui:

```csharp
// ❌ ENNEN — muunnokset käsin controllerissa
[HttpPost]
public async Task<IActionResult> Create(CreateProductRequest request)
{
    var product = new Product
    {
        Name = request.Name,
        Price = request.Price,
        Description = request.Description
    };

    _context.Products.Add(product);
    await _context.SaveChangesAsync();

    var response = new ProductResponse
    {
        Id = product.Id,
        Name = product.Name,
        Price = product.Price,
        Description = product.Description,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt
    };

    return CreatedAtAction(nameof(GetById), new { id = product.Id }, response);
}

// ✅ JÄLKEEN — muunnokset extension methodeilla
[HttpPost]
public async Task<IActionResult> Create(CreateProductRequest request)
{
    var product = request.ToEntity();

    _context.Products.Add(product);
    await _context.SaveChangesAsync();

    return CreatedAtAction(nameof(GetById), new { id = product.Id }, product.ToResponse());
}
```

Controller on nyt **selkeästi lyhyempi** ja jokainen rivi kuvaa oikeaa toimintalogiikkaa — ei kenttien kopiointia. Jos `Product`-entiteettiin lisätään uusi kenttä, muutat muunnoksen **yhdessä paikassa** (`ProductMappings.cs`) ja kaikki endpointit päivittyvät kerralla.

### Projektin kansiorakenne nyt

```
ProductApi/
├── Controllers/
│   └── ProductsController.cs
├── Data/
│   └── AppDbContext.cs
├── Mappings/
│   └── ProductMappings.cs      ← Kaikki Product-muunnokset yhdessä paikassa
├── Models/
│   ├── BaseEntity.cs
│   ├── Product.cs
│   └── Dtos/
│       ├── CreateProductRequest.cs
│       ├── UpdateProductRequest.cs
│       └── ProductResponse.cs
└── Program.cs
```

---

## Yhteenveto — Mitä opimme?

| Käsite | Mitä opittiin |
|--------|---------------|
| ORM | Kirjasto joka muuntaa C#-luokat tietokantaoperaatioiksi automaattisesti |
| DbContext | Yhteys tietokantaan, käyttäminen DI:n kautta |
| DbSet | Taulun edustaja — `ToListAsync`, `FindAsync`, `SaveChangesAsync` |
| Migraatiot | Tietokannan rakenteen hallinta koodina |
| async/await | Tietokantakutsut eivät estä muita pyyntöjä |
| BaseEntity | Kantaluokka joka tarjoaa `Id`, `CreatedAt` ja `UpdatedAt` kaikille entiteeteille |
| SaveChangesAsync-ylikirjoitus | Asettaa `CreatedAt`/`UpdatedAt` automaattisesti — ei tarvita controllereissa |
| DTO | Erillinen luokka API:n rajapinnalle — erottaa API:n tietokannasta |
| Request-luokka | Kuvaa mitä client saa lähettää — estää over-posting-hyökkäyksen |
| Extension method | Tapa lisätä metodi olemassa olevaan tyyppiin — `product.ToResponse()` |
| Mapping-luokka | Kaikki DTO↔Entity-muunnokset yhdessä paikassa — DRY-periaate |

---

# Itsenäiset harjoitukset

## Harjoitus 1: CategoryController tietokannalla

Luo `Category`-entiteetti ja täysimittainen controller tietokantapohjaisesti — samaan tyyliin kuin ohjatussa osiossa. Muista tehdä **kaikki samat vaiheet** kuin `Product`:lle tehtiin: entiteetti, DTO:t, mapping-extension-metodit ja controller.

**1. Luo `Models/Category.cs`:**

Muista periä `BaseEntity` — saat `Id`, `CreatedAt` ja `UpdatedAt` automaattisesti.

```csharp
namespace ProductApi.Models;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
}
```

**2. Lisää `DbSet` `AppDbContext`-luokkaan:**

```csharp
public DbSet<Category> Categories { get; set; }
```

**3. Luo uusi migraatio ja päivitä tietokanta:**

```bash
dotnet ef migrations add AddCategories
dotnet ef database update
```

**4. Luo DTO:t `Models/Dtos/`-kansioon:**

Luo `CreateCategoryRequest.cs`, `UpdateCategoryRequest.cs` ja `CategoryResponse.cs`. Mieti mitä kenttiä kuhunkin kuuluu — katso mallia `Product`-DTO:ista.

**5. Luo `Mappings/CategoryMappings.cs`:**

Luo extension-metodit `Category`-entiteetille samaan tapaan kuin `ProductMappings.cs`:ssa:
- `ToResponse()` — `Category` → `CategoryResponse`
- `ToEntity()` — `CreateCategoryRequest` → `Category`
- `UpdateEntity()` — `UpdateCategoryRequest` → päivittää olemassa olevaa `Category`-oliota

**6. Luo `Controllers/CategoriesController.cs`** täydellisillä CRUD-endpointeilla. Käytä controllerissa mapping-metodeja — **älä kopioi muunnoskoodia käsin endpointteihin**.

---

## Harjoitus 2: Hakutoiminto

Lisää `ProductsController`-luokkaan endpoint, jolla voi hakea tuotteita nimen perusteella tietokannasta.

**Toteuta endpoint:**

```
GET /api/products/search?name=kahvi
```

**Vihje:** Käytä `Where` ja `Contains`-metodeja yhdistettynä `ToListAsync`:iin:

```csharp
[HttpGet("search")]
public async Task<IActionResult> Search([FromQuery] string name)
{
    // Toteuta haku tähän
}
```

Testaa:
- `GET /api/products/search?name=kahvi` → palauttaa tuotteet joiden nimessä on "kahvi"
- `GET /api/products/search?name=xyz` → palauttaa tyhjän listan

---

## Palautus

Palauta työ GitHub-repoon. Varmista, että:
- Projekti käynnistyy (`dotnet run` tai F5)
- `productapi.db`-tiedosto on .gitignore:ssa (ei commitoida tietokantaa)
- Swagger UI toimii ja kaikki endpointit vastaavat
- Ohjattu osio on tehty
- Vähintään yksi itsenäinen harjoitus on tehty
- Vastaa [teoriakysymyksiin](questions.md)
