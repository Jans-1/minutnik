# Minutnik (Zadanie 3.1)

Aplikacja minutnika w Avalonia (.NET) zbudowana krok po kroku z agentem oraz z historią cykli dopisaną własną ręką (`ListBox` + `List<string>` w `MainWindow.axaml.cs`).

## Pomiary z lekcji (stan na 2026-11-22)

### Liczba tokenów pierwszej wiadomości

Sprawdzone w narzędziu **The Tokenizer Playground** (https://huggingface.co/spaces/Xenova/the-tokenizer-playground), tokenizer **GPT-4o (`o200k_base`)**, data sprawdzenia: **2026-11-22**.

Pierwsza wiadomość po polsku (461 znaków):
> Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.

- Liczba tokenów po polsku: **146 tokenów**

Tłumaczenie tej samej wiadomości na angielski (497 znaków):
> Build a timer in this Avalonia project. It should count down 25 minutes of work, then 5 minutes of break, and count completed cycles. Both durations should be editable in the window. One start/pause button, a second reset button. Time displayed as mm:ss, cycle counter visible next to it. After work finishes, the break should start automatically. UI in Polish, code identifiers in English, no additional libraries. All logic directly in MainWindow.axaml.cs, without separate intermediate classes.

- Liczba tokenów po angielsku: **102 tokeny**

Mimo że tekst po angielsku ma trochę więcej znaków, po polsku rozpada się na wyraźnie więcej tokenów (146 vs 102).

### Limity modelu

Narzędzie: **Antigravity**, model: **Gemini 3.6 Flash** (rodzina Gemini 3), data sprawdzenia: **2026-11-22**.

- Okno kontekstu: **1 000 000 tokenów (1M)**
- Maksymalna długość odpowiedzi: **64 000 tokenów (64k)**
- Źródło: https://ai.google.dev/gemini-api/docs/gemini-3 (oraz https://ai.google.dev/gemini-api/docs/models)

## Próba pól długości: `25,5` i `25.5`

Test wykonany w polu „Praca (min)” na Windowsie z polskimi ustawieniami regionalnymi (`pl-PL`):

- **`25,5`** — zostało przyjęte bez błędu. Ponieważ kod parsuje tekst przez `double.TryParse` w domyślnej kulturze systemu (`pl-PL`), przecinek zadziałał jako separator dziesiętny i zegar od razu pokazał `25:30` (25 minut i 30 sekund).
- **`25.5`** — nie zostało przyjęte. `double.TryParse` zwróciło `false` (w polskiej kulturze kropka nie jest separatorem dziesiętnym), pod polami pojawił się komunikat „Wpisz poprawną liczbę dodatnią.”, a zegar zachował poprzednią poprawną wartość.

## Własną ręką: historia cykli

Dopisanie listy historii zajęło ok. 14 minut (razem z testem na 1-minutowym cyklu). Najwięcej czasu zajęło znalezienie dokładnego miejsca zwiększania `_completedCycles` i sprawdzenie, dlaczego `List<string>` wymagało dopisania `using System.Collections.Generic;` na górze pliku.
