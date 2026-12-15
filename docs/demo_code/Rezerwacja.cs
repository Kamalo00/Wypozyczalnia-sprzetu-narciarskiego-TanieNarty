namespace Wypozyczalnia;

/// <summary>
/// Rezerwacja (wypożyczenie) sprzętu przez klienta. Klasa pełni rolę kontekstu we wzorcu Stan:
/// operacje biznesowe są delegowane do aktualnego stanu (<see cref="IStanRezerwacji"/>).
/// </summary>
public class Rezerwacja
{
    private IStanRezerwacji _stan;

    public int Id { get; }
    public Sprzet Sprzet { get; }
    public Klient Klient { get; }
    public DateTime DataWypozyczenia { get; }
    public DateTime TerminZwrotu { get; }
    public DateTime? DataZwrotu { get; private set; }
    public decimal Kara { get; private set; }

    public string NazwaStanu => _stan.Nazwa;

    /// <summary>
    /// Tworzy nową rezerwację w stanie oczekującym na wydanie.
    /// </summary>
    /// <param name="id">Unikalny identyfikator rezerwacji.</param>
    /// <param name="sprzet">Sprzęt objęty rezerwacją.</param>
    /// <param name="klient">Klient dokonujący rezerwacji.</param>
    /// <param name="dataWypozyczenia">Data wypożyczenia sprzętu.</param>
    /// <param name="terminZwrotu">Termin zwrotu wypożyczonego sprzętu.</param>
    public Rezerwacja(int id, Sprzet sprzet, Klient klient,
                      DateTime dataWypozyczenia, DateTime terminZwrotu)
    {
        Id = id;
        Sprzet = sprzet;
        Klient = klient;
        DataWypozyczenia = dataWypozyczenia;
        TerminZwrotu = terminZwrotu;
        _stan = new OczekujacaNaWydanie();
    }

    // delegacja do aktualnego stanu
    /// <summary>
    ///  Funkcja wydania sprzętu klientowi.
    ///  W zależności od aktualnego stanu rezerwacji może zakończyć się powodzeniem lub wyjątkiem.
    /// </summary>
    public void WydajSprzet() => _stan.WydajSprzet(this);
    /// <summary>
    ///  Funkcja anulowania rezerwacji.
    ///  W zależności od aktualnego stanu rezerwacji może zakończyć się powodzeniem lub wyjątkiem.
    /// </summary>
    public void Anuluj() => _stan.Anuluj(this);
    /// <summary>
    /// Funkcja rejestracji zwrotu sprzętu.
    /// </summary>
    /// <param name="dataZwrotu">Data zarejestrowania zwrotu.</param>
    public void ZarejestrujZwrot(DateTime dataZwrotu) => _stan.ZarejestrujZwrot(this, dataZwrotu);
    /// <summary>
    /// sprawdza, czy termin zwrotu minął, i ewentualnie przenosi rezerwację do stanu „po terminie”.    
    /// 
    /// </summary>
    public void WeryfikujTermin(DateTime aktualnaData) => _stan.WeryfikujTermin(this, aktualnaData);

    // internal = odpowiednik metody pakietowej (~) z diagramu
    internal void UstawStan(IStanRezerwacji nowyStan) => _stan = nowyStan;
    internal void UstawDateZwrotu(DateTime data) => DataZwrotu = data;
    internal void UstawKare(decimal kara) => Kara = kara;
}