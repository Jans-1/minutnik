# Dziennik weryfikacji — minutnik

## 2026-11-22 — minutnik z budowy 1 (wpis wsteczny)

- **Sprawdzone:** `dotnet build`, działanie podstawowego cyklu na skróconym czasie (1 minuta), dopisana ręcznie lista historii cykli oraz test wpisania `25,5` i `25.5` w pole „Praca (min)”.
- **Przyjęte bez sprawdzenia:** nie sprawdziłem wtedy, co robi przycisk „Reset” naciśnięty w trakcie przerwy (czy zostawia licznik cykli, czy go cofa), nie sprawdzałem pełnego 25-minutowego cyklu i przyjąłem bez zaglądania do dokumentacji `DispatcherTimer` wygenerowany przez agenta.
- **Nie wiadomo:** jak program zachowa się przy bardzo dużej liczbie wpisanej w pole minut oraz czy po zmianie długości w trakcie trwania fazy użytkownik spodziewa się natychmiastowej zmiany zegara.

## 2026-12-17 — sprawdzenie pięciu zdań „Kiedy …, to …” z `docs/co-mial-robic.md`

- **Sprawdzone:** `dotnet build` → 0 błędów, 0 ostrzeżeń (`net10.0`, Avalonia 12.1.6) oraz uruchomienie aplikacji `minutnik.exe` — okno otwiera się poprawnie ze stanem początkowym „Praca”, `25:00`, `Skończone cykle: 0` i polami `25` / `5`.
- **Sprawdzenie pięciu zdań „Kiedy …, to …”:** Z pięciu zdań „Kiedy …, to …” od razu przez uruchomienie programu dało się sprawdzić 3 (stan początkowy okna, działanie Start/Pauza/Wznów oraz zmianę długości pracy i walidację błędnych wpisów), natomiast 2 pozostałych (automatyczny start przerwy po 25 minutach pracy i zatrzymanie zegara po 5 minutach przerwy) nie dało się sprawdzić od razu przy domyślnych czasach, ponieważ wymagałyby czekania odpowiednio 25 i 5 minut (można je było zweryfikować dopiero pośrednio po skróceniu czasu w polach do ułamka minuty, np. `0,1`).
- **Nie wiadomo:** czy przy pełnym 25-minutowym odliczaniu `DispatcherTimer` z interwałem 1 s nie daje kilku sekund rozjazdu względem zegara systemowego, oraz jak aplikacja reaguje na skrajnie duże liczby w polach długości (mogące przekroczyć zakres `TimeSpan.FromMinutes`).
