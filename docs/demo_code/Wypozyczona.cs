namespace Wypozyczalnia;

/// <summary>
/// Stan końcowy: Sprzęt został wydany i jest w trakcie wypożyczenia.
/// </summary>
internal class Wypozyczona : IStanRezerwacji
{
    public string Nazwa => "WYPOŻYCZONA";

    public void WydajSprzet(Rezerwacja r) =>
        throw new BladBiznesowyException("Sprzęt został już wydany.");

    public void Anuluj(Rezerwacja r) =>
        throw new BladBiznesowyException("Nie można anulować rezerwacji po wydaniu sprzętu.");

    public void ZarejestrujZwrot(Rezerwacja r, DateTime dataZwrotu)
    {
        if (dataZwrotu.Date > r.TerminZwrotu.Date)
        {
            // zwrot po terminie, mimo że nikt nie wywołał WeryfikujTermin
            var po = new PoTerminie();
            r.UstawStan(po);
            po.ZarejestrujZwrot(r, dataZwrotu);
            return;
        }

        r.UstawDateZwrotu(dataZwrotu);
        r.Sprzet.Dostepny = true;
        r.UstawStan(new Zakonczona());
    }

    public void WeryfikujTermin(Rezerwacja r, DateTime aktualnaData)
    {
        if (aktualnaData.Date > r.TerminZwrotu.Date)
            r.UstawStan(new PoTerminie());
    }
}