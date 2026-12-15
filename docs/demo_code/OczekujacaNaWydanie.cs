namespace Wypozyczalnia;
/// <summary>
/// Stan końcowy: Oczekująca na wydanie.
/// </summary>
internal class OczekujacaNaWydanie : IStanRezerwacji
{
    public string Nazwa => "OCZEKUJĄCA NA WYDANIE";

    public void WydajSprzet(Rezerwacja r)
    {
        if (!r.Sprzet.Dostepny)
            throw new BladBiznesowyException("Sprzęt jest niedostępny.");

        r.Sprzet.Dostepny = false;
        r.UstawStan(new Wypozyczona());
    }

    public void Anuluj(Rezerwacja r) => r.UstawStan(new Anulowana());

    public void ZarejestrujZwrot(Rezerwacja r, DateTime dataZwrotu) =>
        throw new BladBiznesowyException("Nie można zwrócić sprzętu, który nie został wydany.");

    public void WeryfikujTermin(Rezerwacja r, DateTime aktualnaData)
    {
        // nic się nie dzieje - sprzęt jeszcze nie wydany
    }
}