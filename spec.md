# Specifikation: Yatzy til WPF

## Formål

Et komplet, lokalt Yatzy-spil for 1–4 spillere, implementeret som en dansk WPF-desktopapplikation i C#. Projektet skal kunne bygges og startes på Windows med `dotnet build` og `dotnet run` fra projektmappen.

## Teknisk ramme

- C# og WPF på .NET; projektet målrettes `net8.0-windows` med WPF slået til.
- Applikationen kører lokalt og kræver hverken netværksforbindelse, database eller ekstern tjeneste.
- Spil- og pointlogik holdes adskilt fra WPF-vinduet, så regler kan testes uden brugerfladen.
- Brugerfladens synlige tekst, herunder validering, status, knapper og resultater, er på dansk.

## Spillere og spilforløb

1. Før spillet starter, indtaster brugeren 1–4 spillernavne.
2. Navne trimmes for mellemrum og må ikke være tomme. Ugyldigt input afvises med en forståelig fejlmeddelelse på dansk.
3. Spillerne skiftes i den angivne rækkefølge. En tur består af ét kastforløb og afsluttes ved at skrive resultatet i én ledig kategori.
4. Hver spiller har 15 kategorier. Spillet slutter, når samtlige kategorier er udfyldt for alle spillere.
5. Efter sidste tur vises hver spillers samlede point og en dansk vinderbesked. Ved delt højeste score vises alle vindere, og resultatet omtales som uafgjort.

## Kast, terninger og omslag

- Hver tur begynder med fem terninger med værdier fra 1 til 6.
- Der må foretages højst tre kast pr. tur. Et kast slår alle terninger, der ikke er markeret til at blive holdt.
- Efter første og andet kast kan spilleren markere terninger, der skal holdes, og kaste de øvrige. Spilleren kan også vælge en kategori og afslutte turen tidligere.
- Efter tredje kast skal spilleren vælge en ledig kategori for turens resultat.
- Terninger vises i en lodret række. Hver terning tegnes grafisk med et tydeligt antal øjne fra 1 til 6 i et 3×3-prikmønster. En dansk `CheckBox` med teksten `Hold` står ud for hver terning.
- **Omslag:** Spilleren kan én gang pr. tur vælge `Brug omslag` før turen er scoret. Omslaget annullerer turens hidtidige kast og hold-markeringer og starter turen forfra med fem nye terninger og tre nye kast. Omslaget giver ikke point, udfylder ikke en kategori og afslutter ikke turen. Det kan ikke bruges igen samme tur.
- Kast, omslag, hold-markeringer og scoring skal være deaktiveret eller afvist, når spillets tilstand ikke tillader handlingen.

## Scorekort og pointregler

Hvert scorekort viser øvre og nedre sektion, eventuel bonus, sektionssummer og samlet point. Alle spillere vises i en overskuelig dansk scorekortvisning.

### Øvre sektion

For hver kategori lægges terningernes øjne med den angivne værdi sammen:

- `1'ere`
- `2'ere`
- `3'ere`
- `4'ere`
- `5'ere`
- `6'ere`

Summen af de seks øvre kategorier vises før bonus. Er summen mindst 63, tildeles 50 bonuspoint; ellers tildeles ingen bonuspoint. Bonus vises særskilt og medregnes i samlet point.

### Nedre sektion

- `Et par`: summen af det højeste par; 0 hvis intet par findes.
- `To par`: summen af de to højeste par med forskellige værdier; 0 hvis to sådanne par ikke findes.
- `Tre ens`: summen af de tre ens terninger med højeste værdi; 0 hvis der ikke findes mindst tre ens.
- `Fire ens`: summen af de fire ens terninger; 0 hvis der ikke findes mindst fire ens.
- `Lav`: 15 point præcis for terningerne `[1, 2, 3, 4, 5]`; ellers 0.
- `Høj`: 20 point præcis for terningerne `[2, 3, 4, 5, 6]`; ellers 0.
- `Fuldt hus`: summen af alle fem terninger, når kastet indeholder ét par og tre ens med forskellige værdier; ellers 0.
- `Chance`: summen af alle fem terninger.
- `Yatzy`: 50 point, når alle fem terninger viser samme værdi; ellers 0.

Hver kategori kan kun udfyldes én gang pr. spiller. Spilleren kan altid vælge 0 point i en ledig kategori, også hvis kastet normalt giver point i den. Et udfyldt felt kan aldrig overskrives. Kategorivælgeren viser kun spillerens ledige kategorier og højst én beregnet pointværdi pr. kategori for det aktuelle kast.

## Brugerflade

### Opsætning

- Dansk overskrift og input til spillernavne.
- Kontroller til at tilføje/fjerne spillere, begrænset til 1–4.
- En tydelig dansk knap til at starte spillet.
- Danske, konkrete fejlmeddelelser ved manglende navne eller ugyldigt spillerantal.

### Spilvisning

- Aktuel spiller og rundens status, herunder antal brugte kast og resterende kast.
- Fem grafiske terninger i lodret layout med en `Hold`-afkrydsningsboks ud for hver.
- Dansk kast-knap, der slår alle ikke-holdte terninger, samt en synlig indikation af, hvornår flere kast ikke er mulige.
- Ledige kategorier for det aktuelle kast med den beregnede score, mulighed for at vælge 0 og en dansk knap til at gemme resultatet for turen.
- En tydelig `Brug omslag`-handling, når den er tilgængelig.
- Scorekort for alle 1–4 spillere med danske kategorinavne, udfyldte værdier, øvre sum, bonus, nedre sum og samlet point.
- Statusbeskeder på dansk, eksempelvis hvem der skal spille, at turen er gemt, eller at spillet er afsluttet.

### Afslutning

- Vis alle spilleres samlede point.
- Vis vinder eller alle delte vindere med en naturlig dansk sluttekst.

## Kvalitets- og valideringskrav

- Pointberegning og håndtering af spiltilstand må ikke afhænge af WPF-kontroller.
- Input, kastgrænser, omslagsgrænse og kategori-tilstand valideres i spil-/regellogikken, ikke kun ved at deaktivere knapper.
- Terninge- og kategoriresultater skal være deterministisk testbare med kontrollerede terningeværdier.
- Programmet må ikke kunne gemme en allerede udfyldt kategori eller fortsætte efter spillets afslutning.
- En ren kloning/åbning på Windows med en passende .NET SDK skal understøtte `dotnet build` og `dotnet run` fra projektmappen.

## Acceptkriterier

- Man kan starte et spil med 1, 2, 3 eller 4 gyldige spillernavne; tomme navne og ugyldigt antal afvises på dansk.
- Hver tur understøtter op til tre kast, hold af valgte terninger og scoring før tredje kast.
- Terningerne vises lodret med korrekt antal synlige øjne og individuel `Hold`-afkrydsning.
- Omslag nulstiller turens kast og hold-markering præcis én gang og giver ikke direkte point.
- Alle 15 kategorier giver de specificerede point, og 50 bonuspoint gives ved mindst 63 i øvre sektion.
- Kun ledige kategorier vises til scoring; 0 kan vælges; udfyldte felter kan ikke overskrives.
- Spillet afsluttes først, når alle spillere har udfyldt alle kategorier, og vinder/uafgjort vises korrekt.
- Al synlig brugerfladetekst er på dansk, og applikationen kan bygges og køres med `dotnet build` / `dotnet run` på Windows.
