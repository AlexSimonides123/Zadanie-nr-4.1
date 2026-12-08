# Stoper — zadanie 4.1

## Uruchomienie

W systemie Windows uruchom aplikację poleceniem:

```powershell
dotnet run
```

## Rozbiór promptu z pokazu

Poniższy rozbiór odtwarza, z pamięci, kierunki promptu użytego do zbudowania aplikacji
pokazanej w lekcji:

1. „Stwórz aplikację okienkową.” — **co**
2. „Użyj języka C# i Windows Forms.” — **jak**
3. „Dodaj przycisk Start.” — **co**
4. „Dodaj przycisk Stop.” — **co**
5. „Wyświetlaj upływający czas.” — **co**
6. „Umieść kod w jednym projekcie.” — **jak**
7. „Aplikacja ma przejść `dotnet build` bez błędów.” — **po czym poznać, że skończone**

Liczby:

- **4** linie mówią, co ma powstać.
- **2** linie opisują sposób wykonania.
- **1** linia mówi, po czym poznać ukończenie.

## Wniosek o największym braku

Najmniej jest linii określających kryterium ukończenia; opis wykonywania i celu nie mówi
jednoznacznie, co ma się stać we wszystkich sytuacjach brzegowych.

## Reset licznika cykli w trakcie przerwy

Bieżąca aplikacja nie ma przerwy ani licznika cykli i nie ma przycisku Reset. To oznacza,
że w tej wersji nie zaimplementowano reguły na tę sytuację. Decyzja o takim ograniczeniu
należała do modelu, który zbudował aplikację jako stoper, a nie minutnik Pomodoro.
