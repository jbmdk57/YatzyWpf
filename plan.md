# Implementeringsplan: Yatzy til WPF

Planen følger kravene i `spec.md`. Den aktuelle projektmappe indeholder endnu ikke et WPF-projekt, så implementeringen begynder med projektets grundstruktur. Ingen C#- eller XAML-implementering påbegyndes, før brugeren har godkendt det.

## Fase 1: Projektgrundlag

1. Opret et WPF-projekt i projektroden målrettet `net8.0-windows`, så `dotnet build` og `dotnet run` virker fra roden.
2. Etabler applikationens startpunkt og et dansk hovedvindue.
3. Hold projektet frit for unødvendige eksterne afhængigheder.

## Fase 2: Spil- og regellogik

1. Opret selvstændige modeller for spiller, terning, scorekategori, tur og spiltilstand.
2. Implementer validering af spillerantal og navne.
3. Implementer kastforløb med fem terninger, maksimum tre kast, hold-status og omslag én gang pr. tur.
4. Implementer scoreberegning for samtlige 15 kategorier, øvre bonus og totaler.
5. Implementer scoring i ledige kategorier, mulighed for nul, beskyttelse mod overskrivning, turrotation, afslutning og vinder/uafgjort.
6. Sørg for, at tilfældige terningekast kan erstattes af kontrollerede værdier i tests.

## Fase 3: WPF-brugerflade

1. Byg dansk opsætningsvisning for 1–4 navngivne spillere.
2. Byg spilvisning med aktuel spiller, status, kasttæller og relevante handlingsknapper.
3. Vis de fem terninger i en lodret række med 3×3-priklayout til øjnene og en `Hold`-afkrydsningsboks pr. terning.
4. Vis ledige kategorier med beregnede point, valg af kategori/0 og handling til at gemme turen.
5. Tilføj tydelig omslagshandling, som kun er tilgængelig når reglerne tillader det.
6. Vis alle spilleres scorekort med øvre/nedre sektioner, bonus, delsummer og samlet point.
7. Vis slutresultat og vinder/uafgjort på dansk.
8. Bind kontroller til spiltilstanden, og vis danske validerings- og statusbeskeder.

## Fase 4: Verifikation

1. Tilføj tests for alle pointkategorier, herunder højeste par, to par, fuldt hus, sekvenser og Yatzy.
2. Test bonusgrænsen ved 62 og 63 øvre point samt beregning af total.
3. Test kastgrænse, holdte terninger, scoring før tredje kast, omslag og omslagsgrænse.
4. Test spiller-/navnevalidering, nulscoring, beskyttelse mod overskrivning, turrotation, afslutning og uafgjort.
5. Byg projektet med `dotnet build`, kør tests med den valgte testopsætning, og start WPF-applikationen med `dotnet run` på Windows.
6. Gennemgå brugerfladen for dansk tekst og korrekt lodret terningvisning.

## Fase 5: Aflevering

1. Ret eventuelle fejl fundet under tests og build.
2. Giv en kort oversigt over implementeringen og resultaterne af verifikationen.
