namespace Wypozyczalnia;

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
    public void WydajSprzet() => _stan.WydajSprzet(this);
    public void Anuluj() => _stan.Anuluj(this);
    public void ZarejestrujZwrot(DateTime dataZwrotu) => _stan.ZarejestrujZwrot(this, dataZwrotu);
    public void WeryfikujTermin(DateTime aktualnaData) => _stan.WeryfikujTermin(this, aktualnaData);

    // internal = odpowiednik metody pakietowej (~) z diagramu
    internal void UstawStan(IStanRezerwacji nowyStan) => _stan = nowyStan;
    internal void UstawDateZwrotu(DateTime data) => DataZwrotu = data;
    internal void UstawKare(decimal kara) => Kara = kara;
}