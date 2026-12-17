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

---

## Zadanie 4.1 — Rozbiór promptu z pokazu

Poniżej rozbiór `prompt.txt` z pokazu w lekcji 2a („Na żywo: agent buduje aplikację”). Każda merytoryczna linia/punkt promptu (bez pustych linii i trzech nagłówków sekcji) została oznaczona jednym z trzech znaczników: **[CO]** (co ma powstać), **[JAK]** (jaki język, biblioteka, gdzie plik, jak pracować) albo **[PO CZYM POZNAĆ]** (po czym poznać, że skończone).

- **[CO]** `Build a desktop flashcard application called "Fiszki" for learning vocabulary.`

*Stack — fixed, do not change it:*
- **[JAK]** `- C# on .NET 8, WPF, Windows.`
- **[JAK]** `- Create the project in the current directory (it is already created and empty). The project name is Fiszki.`
- **[JAK]** `- No external NuGet packages unless you decide one is truly necessary. If you add one, record why in DECISIONS.md.`

*Functional requirements:*
- **[CO]** `1. The user can create decks (for example "Angielski — unit 3") and delete them. In the Polish UI a deck is called "zestaw" (plural "zestawy") — do not use the word "talia".`
- **[CO]** `2. Inside a deck the user can add, edit and delete cards. A card has a front (question) and a back (answer).`
- **[CO]** `3. Review mode: the app shows the front of a card and a text box where the user types the answer. Next to it is a "Sprawdź" button, which is disabled until the user has typed something. After "Sprawdź" the app shows the correct back and says whether the typed answer matched. How strict the comparison is (letter case, spaces, diacritics) — you decide, and record it. Then the user marks the card "Umiem" or "Nie umiem". Cards marked "Nie umiem" must come back sooner than cards marked "Umiem". How much sooner — you decide.`
- **[CO]** `4. Everything persists between runs of the application. Storage format and location — you decide.`
- **[CO]** `5. The list of decks shows, for each deck, how many cards are due for review today.`
- **[CO]** `6. On first run the app must not start empty: create three example decks, each pre-filled with a few sample cards, so there is something to try immediately. Seed them only when no saved data exists yet.`
- **[CO]** `7. The app has an "Instrukcja" button. It shows, in Polish, a short guide: how to use the app and how the review scheduling logic works (when a card comes back after "Umiem" and after "Nie umiem").`
- **[CO]** `8. All UI text is in Polish, with correct diacritics (ą ć ę ł ń ó ś ź ż), wherever Polish spelling requires them.`

*Rules:*
- **[JAK]** `- Do not ask questions. When something is unspecified, decide yourself and record the decision in DECISIONS.md in the project directory — one line per decision, each naming the alternative you rejected.`
- **[PO CZYM POZNAĆ]** ``- The task is done when `dotnet build` finishes with no errors and `dotnet run` starts the application. Verify this yourself before you finish; you may close the window afterwards.``
- **[JAK]** `- At the end, write README.md in Polish: how to run the application, and what you did not manage to do.`

### Podsumowanie rozbioru

- **Co ma powstać (`CO`):** 9
- **Jak (`JAK`):** 5
- **Po czym poznać, że skończone (`PO CZYM POZNAĆ`):** 1

Najmniej jest linii z kategorii **po czym poznać, że skończone** (tylko 1 na 15), ponieważ prompt sprawdza wyłącznie, czy projekt się buduje i uruchamia, a w ogóle nie podaje, po czym zweryfikować działanie samych fiszek, zapisu czy powtórek.

## Zadanie 4.1 — Reset w środku przerwy (licznik cykli)

- **Co program robi dzisiaj:** Po zakończeniu czasu pracy licznik `_completedCycles` rośnie od razu o 1 (w `OnTimerTick`, zanim zacznie się przerwa) i dopisuje wpis do historii. Kiedy w środku przerwy kliknę „Reset”, metoda `OnResetClick` zatrzymuje zegar, wraca do fazy „Praca”, przywraca pełny czas pracy i etykietę „Start”, ale **zostawia licznik skończonych cykli (i listę historii) bez zmian** — cykl pozostaje policzony.
- **Czyja to decyzja:** **Modelu.** W siedmiu zasadach z budowy 1 nie było ani słowa o tym, w którym momencie cykl ma być zaliczany ani czy „Reset” ma cofać lub zerować licznik. Model sam zdecydował, że resetuje tylko fazę i zegar, a ja przyjąłem ten kod bez sprawdzania tego przypadku.
- **Moja odpowiedź (co ma się stać):** Licznik cykli powinien **zostać bez zmian**. Skoro pełny czas pracy już się skończył, wcześniejsze przerwanie przerwy przyciskiem „Reset” nie powinno odbierać zaliczonego cyklu — ma jedynie przerwać przerwę i ustawić zegar na początek następnej fazy pracy. W tym jednym punkcie przypadek z kodu pokrywa się z tym, czego chcę, ale dopiero teraz jest to świadoma decyzja, a nie domysł modelu.


