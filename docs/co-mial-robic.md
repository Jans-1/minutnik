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
