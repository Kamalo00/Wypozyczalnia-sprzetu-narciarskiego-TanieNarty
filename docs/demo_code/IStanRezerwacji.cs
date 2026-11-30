namespace Wypozyczalnia;

public interface IStanRezerwacji
{
    void WydajSprzet(Rezerwacja rezerwacja);
    void Anuluj(Rezerwacja rezerwacja);
    void ZarejestrujZwrot(Rezerwacja rezerwacja, DateTime dataZwrotu);
    void WeryfikujTermin(Rezerwacja rezerwacja, DateTime aktualnaData);
    string Nazwa { get; }
}