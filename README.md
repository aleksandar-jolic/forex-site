# FXProBot – ASP.NET Core (Razor Pages)

Jednostavan moderan sajt za prodaju forex robota.

## Pokretanje

1. Instaliraj .NET 8 SDK.
2. U terminalu pokreni:

```
dotnet build
dotnet run --urls http://localhost:5173
```

Otvori u pregledaču: `http://localhost:5173`.

## Struktura
- `Program.cs` — konfiguracija aplikacije
- `Pages/` — Razor stranice (`Index.cshtml` landing)
- `Pages/Shared/_Layout.cshtml` — glavni layout
- `wwwroot/css/site.css` — stilovi
- `wwwroot/js/site.js` — interakcije (mobilna navigacija)

## Podešavanje
- Promeni naziv brenda u `Pages/Shared/_Layout.cshtml` (`siteTitle`).
- Tekstove i cene izmeni u `Pages/Index.cshtml`.
- Dodaj analitiku ili kontakt forme po potrebi.

Srećno! 📈

