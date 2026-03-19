# Vaihe 2: Tietokanta — Teoriakysymykset

Vastaa alla oleviin kysymyksiin omin sanoin. Kirjoita vastauksesi kysymysten alle.

> **Vinkki:** Jos jokin kysymys tuntuu vaikealta, palaa lukemaan [Entity Framework Core](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/WebAPI/Entity-Framework.md) -teoriamateriaalin.

---

## Osa 1: ORM ja EF Core

### Kysymys 1: Mikä on ORM?

Selitä omin sanoin mitä ORM tarkoittaa ja miksi se helpottaa kehittäjän työtä. Mitä joutuisit tekemään ilman ORM:ia?

**Vastaus:**


---

### Kysymys 2: DbContext

Mikä on `DbContext`:n rooli EF Core -sovelluksessa? Mitä tapahtuu jos unohdat rekisteröidä sen `Program.cs`:ssä?

**Vastaus:**


---

### Kysymys 3: appsettings.json ja konfiguraatio

Mihin `appsettings.json`-tiedostoa käytetään ASP.NET Core -sovelluksessa? Selitä mitä seuraava rivi tekee `Program.cs`:ssä:

```csharp
builder.Configuration.GetConnectionString("DefaultConnection")
```

Miksi connection string määritellään `appsettings.json`-tiedostossa eikä kirjoiteta suoraan C#-koodiin?

**Vastaus:**


---

### Kysymys 4: DbSet

Mitä `DbSet<Product> Products` tarkoittaa `AppDbContext`-luokassa? Miten se liittyy tietokantatauluun?

**Vastaus:**


---

## Osa 2: Migraatiot

### Kysymys 5: Migraation tarkoitus

Selitä migraatioiden tarkoitus. Mitä tapahtuu jos lisäät uuden kentän `Product`-luokkaan mutta et luo uutta migraatiota?

**Vastaus:**


---

### Kysymys 6: Migraatiokomennot

Selitä mitä seuraavat komennot tekevät:

- `dotnet ef migrations add InitialCreate`:
- `dotnet ef database update`:
- `dotnet ef migrations remove`:

---

### Kysymys 7: Migraatioiden järjestys

Sinulla on jo `InitialCreate`-migraatio ajettuna. Lisäät nyt `Category`-entiteetin. Mitä vaiheita tarvitset tietokannan päivittämiseen?

**Vastaus:**


---

## Osa 3: DTO:t ja Request-luokat

### Kysymys 8: Over-posting

Selitä mitä "over-posting" tarkoittaa. Miten DTO:n käyttö estää sen? Anna konkreettinen esimerkki mitä voisi tapahtua ilman DTO:ta.

**Vastaus:**


---

### Kysymys 9: Request vs. Response DTO

Tässä harjoituksessa luotiin erikseen `CreateProductRequest`, `UpdateProductRequest` ja `ProductResponse`. Miksi nämä ovat erillisiä luokkia eikä yksi yhteinen `ProductDto`?

**Vastaus:**


---

### Kysymys 10: Entiteetti vs. DTO

Mikä ero on `Product`-entiteetillä ja `ProductResponse`-DTO:lla? Missä tilanteessa ne alkaisivat erota toisistaan enemmän?

**Vastaus:**


---

## Osa 4: Extension methodit ja mapping

### Kysymys 11: Miksi muunnokset yhteen paikkaan?

Controllerissa muunnetaan DTO → entiteetti ja entiteetti → DTO. Miksi nämä muunnokset siirrettiin erilliseen `ProductMappings`-luokkaan sen sijaan, että ne tehtäisiin jokaisessa controller-metodissa erikseen?

**Vastaus:**


---

### Kysymys 12: Extension method

Selitä mitä `this`-avainsana tekee seuraavassa metodissa ja miten se vaikuttaa metodin kutsutapaan:

```csharp
public static ProductResponse ToResponse(this Product product)
```

Miten tätä metodia kutsutaan koodissa? Miltä kutsu näyttäisi ilman `this`-avainsanaa?

**Vastaus:**


---

### Kysymys 13: UpdateEntity-metodi

`UpdateEntity`-metodi ei palauta uutta oliota vaan muuttaa olemassa olevaa:

```csharp
public static void UpdateEntity(this UpdateProductRequest request, Product product)
```

Miksi tämä tehdään näin `Update`-endpointissa, vaikka `Create`-endpointissa luodaan kokonaan uusi `Product`-olio `ToEntity()`-metodilla?

**Vastaus:**


---
