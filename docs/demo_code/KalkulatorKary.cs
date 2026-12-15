namespace Wypozyczalnia;

/// <summary>
/// Oblicza karę za przetrzymanie sprzętu po terminie zwrotu.
/// Kara wynosi 150% ceny doby za każdy rozpoczęty dzień opóźnienia.
/// </summary>
public class KalkulatorKary
{
    private const decimal Mnoznik = 1.5m; // 150% ceny doby


    /// <summary>Oblicza karę za opóźniony zwrot sprzętu.</summary>
    /// <param name="r">Rezerwacja, dla której liczona jest kara.</param>
    /// <param name="dataZwrotu">Faktyczna data zwrotu sprzętu.</param>
    /// <returns>Kwota kary; 0, jeśli zwrot nastąpił w terminie lub wcześniej.</returns>
    public decimal ObliczKare(Rezerwacja r, DateTime dataZwrotu)
    {
        int dni = (dataZwrotu.Date - r.TerminZwrotu.Date).Days;
        if (dni <= 0) return 0m;

        return r.Sprzet.CenaZaDobe * Mnoznik * dni;
    }
}