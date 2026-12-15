namespace Wypozyczalnia;

/// <summary>
/// Interfejs stanu rezerwacji (wzorzec projektowy Stan). Każdy stan określa, jak rezerwacja
/// reaguje na operacje wydania, anulowania, zwrotu i weryfikacji terminu. Niedozwolone
/// operacje kończą się wyjątkiem <see cref="BladBiznesowyException"/>.
/// </summary>
public interface IStanRezerwacji
{
    /// <summary>Wydaje klientowi sprzęt objęty rezerwacją.</summary>
    /// <param name="rezerwacja">Rezerwacja, której stan jest zmieniany.</param>
    /// <exception cref="BladBiznesowyException">Operacja niedozwolona w bieżącym stanie lub sprzęt niedostępny.</exception>
    void WydajSprzet(Rezerwacja rezerwacja);

    /// <summary>Anuluje rezerwację.</summary>
    /// <param name="rezerwacja">Rezerwacja, której stan jest zmieniany.</param>
    /// <exception cref="BladBiznesowyException">Operacja niedozwolona w bieżącym stanie.</exception>
    void Anuluj(Rezerwacja rezerwacja);

    /// <summary>Rejestruje zwrot sprzętu i w razie potrzeby nalicza karę za przetrzymanie.</summary>
    /// <param name="rezerwacja">Rezerwacja, której stan jest zmieniany.</param>
    /// <param name="dataZwrotu">Faktyczna data zwrotu sprzętu.</param>
    /// <exception cref="BladBiznesowyException">Operacja niedozwolona w bieżącym stanie.</exception>
    void ZarejestrujZwrot(Rezerwacja rezerwacja, DateTime dataZwrotu);

    /// <summary>Sprawdza, czy termin zwrotu minął, i ewentualnie przenosi rezerwację do stanu „po terminie”.</summary>
    /// <param name="rezerwacja">Weryfikowana rezerwacja.</param>
    /// <param name="aktualnaData">Bieżąca data porównywana z terminem zwrotu.</param>
    void WeryfikujTermin(Rezerwacja rezerwacja, DateTime aktualnaData);
    
    /// <summary>Czytelna nazwa stanu, np. „WYPOŻYCZONA”.</summary>
    string Nazwa { get; }
}