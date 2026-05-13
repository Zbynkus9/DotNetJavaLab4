# Aplikacja webowa ASP.NET Core (Blazor, ML.NET, EF)

Projekt zrealizowany w ramach laboratorium z przedmiotu Platformy Programistyczne .NET i Java.

## Opis projektu
1. **Moduł pogodowy (Blazor Server):** Dynamiczna tabela prezentująca prognozę pogody, wykorzystująca zapytania LINQ do filtrowania i wyszukiwania danych w czasie rzeczywistym.
2. **Analiza nastroju (ML.NET):** Podstrona wykorzystująca lokalnie wytrenowany model uczenia maszynowego (AutoML) do klasyfikacji sentymentu wprowadzonego tekstu wraz z określeniem pewności predykcji.
3. **Baza filmów (Entity Framework Core):** System autoryzowany z operacjami CRUD (tworzenie, odczyt, edycja, usuwanie), pozwalający na przeglądanie, sortowanie tabeli oraz bezpieczne przeliczanie średniej ocen filmów w bazie danych SQL.

## 🏗 Struktura Projektu i Kluczowe Klasy

<img width="352" height="875" alt="image" src="https://github.com/user-attachments/assets/49378491-6da2-4983-99c8-7937b1ccd5f7" />


### Moduł pogodowy (`Weather.razor`)
* **`OnInitializedAsync`**: Metoda cyklu życia komponentu – generuje wstępne dane i zlicza ilość ciepłych dni przy użyciu LINQ.
* **`WarmDaysFilter`**: Odświeża tabelę, wykorzystując `Where` do odfiltrowania dni o temperaturze powyżej 15°C.
* **`Input`**: Funkcja podpięta pod zdarzenie wprowadzania tekstu, dynamicznie filtrująca wyniki za pomocą metody `Contains`.

### Moduł uczenia maszynowego (`Sentiment.razor`)
* **`PredictionEnginePool`**: Skonfigurowana globalnie (w `Program.cs`) usługa wstrzykiwana do komponentu, zapewniająca wydajne, wielowątkowe przewidywanie bez ponownego ładowania pliku `.zip` z modelem.
* **`AnalyzeSentiment`**: Główna metoda logiki. Tworzy obiekt wejściowy `ModelInput` i odbiera z modelu obiekt `ModelOutput` zawierający wynik klasyfikacji.

### Moduł bazodanowy (`Movie`, Strony CRUD)
* **`Movie`**: Klasa modelu (encji) przechowująca informacje o tytule, dacie wydania, linku do obrazka (`ImageUrl`), ocenach (`Rate`) oraz liczbie oddanych głosów (`RatingCount`).
* **`Index.razor -> Sort`**: Obsługa kliknięć w nagłówki tabeli – interaktywne zmienianie kierunku sortowania listy (`OrderBy` / `OrderByDescending`).
* **`Details.razor -> AddRate`**: Zabezpieczony autoryzacją algorytm aktualizujący średnią ocenę wybranego filmu.

## Kluczowe fragmenty kodu

1. Zad 1 (Filtrowanie kolekcji z użyciem LINQ w komponencie Blazor)

```cs
private void WarmDaysFilter()
{
    if (allForecasts != null)
    {
        // Wybranie tylko tych dni, w których temperatura jest wyższa niż 15
        forecasts = allForecasts.Where(f => f.TemperatureC > 15).ToArray();
    }
}

private void Input(ChangeEventArgs arg)
{
    string? search = arg.Value?.ToString(); 
    
    if (string.IsNullOrWhiteSpace(search))
    {
        Restore(); // Przywraca pełną tablicę jeśli pole jest puste
    }
    else if (allForecasts != null)
    {
        // Ignoruje wielkość liter i wyszukuje dopasowanie w podsumowaniu
        forecasts = allForecasts.Where(f => f.Summary != null && 
            f.Summary.Contains(search, StringComparison.OrdinalIgnoreCase)).ToArray();
    }
}
```

2. Zad 2 (Zbudowanie obiektu i wywołanie predykcji ML.NET)

```cs
private void AnalyzeSentiment()
{
    if (!string.IsNullOrWhiteSpace(userInput))
    {
        // Przekazanie tekstu z pola tekstowego UI do modelu wejściowego
        var input = new ModelInput { Text = userInput };
        
        // Wykonanie przewidywania przy użyciu wstrzykniętej puli
        prediction = PredictionPool.Predict(input);
        
        // Zmienna 'prediction' posłuży w kodzie HTML do wyświetlenia:
        // @prediction.Prediction oraz pewności @prediction.Score.Max()
    }
}
```

3. Zad 3 (Przeliczanie średniej oceny i zapis za pomocą Entity Framework)

```cs
private async Task AddRate()
{
    // Sprawdzenie czy encja filmu istnieje i walidacja oceny w zakresie 1-5
    if (movie != null && newRate >= 1 && newRate <= 5)
    {
        // 1. Odtworzenie sumy wszystkich dotychczasowych punktów
        float currentTotal = (movie.Rate ?? 0) * movie.RatingCount;
        
        // 2. Zwiększenie całkowitej liczby głosów
        movie.RatingCount++;
        
        // 3. Wyliczenie nowej średniej
        movie.Rate = (currentTotal + newRate) / movie.RatingCount;

        // Oznaczenie encji jako zmodyfikowanej i asynchroniczny zapis do bazy
        DB.Attach(movie).State = EntityState.Modified;
        await DB.SaveChangesAsync();
    }
}
```
