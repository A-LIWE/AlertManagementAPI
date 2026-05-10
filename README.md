# Alert management API - Kodprov

Ett .Net 8 API byggt i C#

##
Klona projektet, gå till rotmappen och kör dotnet run i terminalen. Swagger UI finns tillagt.

## Struktur 

Models/ -- Här hittar du modellen för vad Alert-klassen samt AlertStatus-enum innehåller

DTOs/ -- Här finner du vad API:et tar emot och skickar ut.

Services/ -- Här ligger all logik samt regler, exempelvis att två aktiva alerts inte får ha samma "Area" i publicerat läge.

Endpoints/ -- Http-routes som kopplar requests till services. Exempelvis får du en bad request om du försöker publicera samma "Area" två gånger

## Vad som medvetet valts bort

- Ingen databas - datan lagras i minnet och försvinner när appen stängs ned
- Ingen autetisering
- Ingen validering av tom sträng för Message och Area

