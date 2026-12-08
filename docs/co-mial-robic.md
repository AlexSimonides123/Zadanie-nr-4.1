# Co miał robić minutnik

## Co robi

1. Program pozwala uruchomić pomiar czasu.
2. Program pokazuje upływający czas na ekranie.
3. Program pozwala zatrzymać pomiar czasu.
4. Program pozwala wznowić pomiar po zatrzymaniu.
5. Program wyświetla czas w minutach, sekundach i setnych części sekundy.
6. Program automatycznie rozpoczyna nową przerwę po zakończeniu pracy.
7. Program liczy wykonane cykle pracy i przerw.

## Czego nie robi

1. Nie zapisuje historii pomiarów.
2. Nie odtwarza dźwięku ani alarmu.
3. Nie synchronizuje czasu z innymi urządzeniami.
4. Nie pozwala zmieniać długości pracy i przerw.
5. Nie działa w tle ani po zamknięciu okna.

## Po czym poznam

1. Kiedy naciśnę Start, to licznik zaczyna się zwiększać.
2. Kiedy naciśnę Stop, to licznik zatrzymuje się i pokazuje ten sam wynik.
3. Kiedy ukończy się dwadzieścia pięć minut pracy, to rozpocznie się przerwa bez klikania.
4. Kiedy skończy się przerwa, to pojawi się gotowość do rozpoczęcia kolejnego cyklu.
5. Kiedy naciśnę Reset w trakcie przerwy, to licznik cykli przyjmie jednoznaczną wartość początkową.

## Do ustalenia

1. Czy długości sesji pracy i przerwy mają być stałe.
2. Czy przerwa ma być długa czy krótka i ile ma trwać.
3. Czy Reset ma działać w dowolnym stanie, czy tylko po zatrzymaniu.
4. Co ma się stać z licznikiem cykli po Reset w trakcie przerwy.
5. Czy pomiar ma być zachowywany po zamknięciu aplikacji.

## Porównanie z siedmioma zasadami

Z siedmiu zasad udało się odtworzyć sześć: uruchamianie pomiaru, zatrzymywanie pomiaru,
wznowienie pomiaru, pokaz czasu, format czasu oraz brak zapisu historii. Nie udało się
potwierdzić zasady automatycznego rozpoczynania przerwy i liczenia cykli, ponieważ bieżąca
aplikacja jest stoperem, nie minutnikiem Pomodoro.

W sytuacji, o której żadna z siedmiu zasad nie mówiła, bieżący stoper zachowuje wynik
po zatrzymaniu i pozwala ponownie uruchomić pomiar od tego wyniku. Reset podczas przerwy
nie istnieje, więc decyzję o jego działaniu podjął model — nie zaimplementował resetu ani
licznika cykli.
