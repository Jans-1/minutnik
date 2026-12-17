# Co miał robić minutnik

Specyfikacja spisana po fakcie na podstawie uruchomionej aplikacji i pamięci (bez zaglądania do treści lekcji z budowy 1).

## Co robi

1. Program pokazuje aktualny czas pozostały do końca bieżącej fazy w formacie `mm:ss`.
2. Program pokazuje nazwę aktualnej fazy odliczania („Praca” albo „Przerwa”).
3. Program pokazuje licznik skończonych cykli obok zegara.
4. Program pozwala uruchomić, zatrzymać i wznowić odliczanie jednym przyciskiem („Start” / „Pauza” / „Wznów”).
5. Program pozwala przerwać odliczanie przyciskiem „Reset” i wrócić do początku fazy pracy.
6. Program pozwala wpisać w oknie własną długość pracy i długość przerwy w minutach (domyślnie 25 i 5).
7. Program pokazuje komunikat o błędzie pod polami, gdy wpisana długość nie jest poprawną liczbą dodatnią.
8. Program pozwala przejść do przerwy bez klikania — po skończeniu czasu pracy przerwa startuje automatycznie.
9. Program pokazuje listę skończonych cykli z godziną ich zakończenia.
10. Program pokazuje cały interfejs po polsku.

## Czego nie robi

- Nie zapisuje licznika ani historii cykli do pliku — po zamknięciu okna dane znikają.
- Nie odtwarza dźwięku ani powiadomienia systemowego po zakończeniu pracy lub przerwy.
- Nie uruchamia automatycznie kolejnego cyklu pracy po zakończeniu przerwy.
- Nie ma dłuższej przerwy po kilku cyklach ani gotowych profili czasowych.
- Nie pozwala wyzerować licznika cykli ani wyczyścić listy historii z poziomu okna.
- Nie obsługuje skrótów klawiszowych ani minimalizacji do zasobnika systemowego.

## Po czym poznam

1. Kiedy uruchomię program, to widzę fazę „Praca”, zegar `25:00`, licznik `Skończone cykle: 0` oraz pola długości z wartościami `25` i `5`.
2. Kiedy kliknę „Start”, a po kilku sekundach „Pauza”, to odliczanie zatrzymuje się na bieżącej sekundzie, a przycisk zmienia napis na „Wznów”.
3. Kiedy przed startem wpiszę w pole pracy `10`, to zegar od razu zmienia się na `10:00`, a kiedy wpiszę `0` albo `abc`, to pod polami pojawia się komunikat „Wpisz poprawną liczbę dodatnią.”.
4. Kiedy skończy się 25 minut pracy, to licznik cykli rośnie o 1, na liście pojawia się wpis z godziną, a przerwa zaczyna się bez klikania.
5. Kiedy skończy się 5 minut przerwy, to zegar zatrzymuje się na fazie „Praca” z pełnym czasem pracy i czeka na kliknięcie „Start”.

## Do ustalenia

- Co ma się stać z licznikiem cykli (i wpisem w historii), kiedy nacisnę „Reset” w środku przerwy — czy cykl ma zostać policzony, czy cofnięty?
- Czy cykl powinien liczyć się od razu po skończeniu pracy, czy dopiero po skończeniu pracy i przerwy razem?
- Czy pola długości powinny przyjmować tylko pełne minuty, czy też ułamki (i czy kropka powinna działać tak samo jak przecinek)?
- Co ma się dziać po zmianie długości pracy lub przerwy w trakcie odliczania albo na pauzie — czy nowy czas ma wchodzić od razu, czy dopiero od następnej fazy?
- Czy po zakończeniu przerwy następna praca ma czekać na „Start”, czy ruszać automatycznie?
- Czy historia i licznik cykli powinny przetrwać zamknięcie programu, czy celowo zaczynać się od zera?

## Porównanie z siedmioma zasadami z lekcji

Po zajrzeniu do lekcji o minutniku i porównaniu powyższego opisu z siedmioma zasadami z pierwszej wiadomości:

### Ile udało się odtworzyć

Udało się odtworzyć **5 z 7 zasad w pełni**, **1 częściowo** i **1 pominąłem całkowicie**:

1. **Praca 25 minut, przerwa 5 minut, obie wartości do zmiany w oknie** — odtworzone (punkt 6).
2. **Jeden przycisk start i pauza, drugi reset** — odtworzone (punkty 4 i 5).
3. **Widoczny licznik skończonych cykli** — odtworzone (punkt 3).
4. **Po skończonej pracy przerwa startuje sama** — odtworzone (punkt 8).
5. **Czas pokazywany jako `mm:ss`** — odtworzone (punkt 1).
6. **Interfejs po polsku, nazwy w kodzie po angielsku** — odtworzone tylko w połowie (punkt 10). Z uruchomionego okna pamiętałem polski interfejs, ale całkowicie pominąłem drugą część o angielskich nazwach w kodzie, bo w samej aplikacji tego nie widać.
7. **Żadnych dodatkowych bibliotek** — nieodtworzone. Nie przyszło mi do głowy przy spisywaniu z pamięci i z ekranu, bo to ograniczenie techniczne, którego nie widać podczas klikania programu.

Dodatkowo w części „Co robi” wpisałem listę historii skończonych cykli (punkt 9), której nie było w siedmiu zasadach — została dopisana później własną ręką i teraz jest od razu widoczna w oknie.

### Co program robi w sytuacjach, o których żadna z siedmiu zasad nie mówiła

Siedem zasad zostawiało sporo luk, które w trakcie budowy wypełnił model:

- **Reset w trakcie przerwy (i ogólnie przycisk Reset):** zatrzymuje zegar, wraca do fazy „Praca” z pełnym czasem pracy i napisem „Start”, ale zostawia licznik `_completedCycles` oraz listę historii bez zmian.
- **Moment naliczenia cyklu:** licznik rośnie od razu po zakończeniu samej fazy pracy (w chwili przejścia do przerwy), a nie dopiero po pełnym cyklu „praca + przerwa”.
- **Koniec przerwy:** zegar zatrzymuje się, wraca do fazy „Praca” z pełnym czasem pracy i czeka na ponowne kliknięcie „Start” (praca nie rusza sama, w przeciwieństwie do przerwy).
- **Etykieta przycisku po pauzie:** po wstrzymaniu odliczania napis zmienia się na „Wznów”, a na „Start” wraca dopiero po resecie albo po końcu przerwy.
- **Błędne wartości i ułamki w polach czasu:** program parsuje pola przez `double.TryParse` w kulturze systemu (`pl-PL`), więc przyjmuje ułamki z przecinkiem (`25,5` → `25:30`), odrzuca kropkę (`25.5`), a przy błędnym wpisie pokazuje czerwony komunikat „Wpisz poprawną liczbę dodatnią.” i zachowuje ostatnią poprawną wartość.
- **Zmiana długości w trakcie odliczania albo na pauzie:** nie przelicza bieżącego czasu — nowa długość wchodzi w życie dopiero przy następnej fazie albo po resecie.
- **Wygląd i czasy powyżej 59 minut:** program używa ciemnego motywu, okna 460×480 i wyświetla łączną liczbę minut jako `mm:ss` (np. 90 minut to `90:00`, nie `01:30:00`).

