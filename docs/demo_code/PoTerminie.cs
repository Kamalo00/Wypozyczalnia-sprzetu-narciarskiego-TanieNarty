namespace Wypozyczalnia;
/// <summary>
/// Stan końcowy: Oddano sprzęt po terminie.
/// </summary>
internal class PoTerminie : IStanRezerwacji
{
    private readonly KalkulatorKary _kalkulator = new();

    public string Nazwa => "PO TERMINIE";

    public void WydajSprzet(Rezerwacja r) =>
        throw new BladBiznesowyException("Sprzęt został już wydany.");

    public void Anuluj(Rezerwacja r) =>
        throw new BladBiznesowyException("Nie można anulować rezerwacji po wydaniu sprzętu.");

    public void ZarejestrujZwrot(Rezerwacja r, DateTime dataZwrotu)
    {
        decimal kara = _kalkulator.ObliczKare(r, dataZwrotu);
        r.UstawKare(kara);
        r.UstawDateZwrotu(dataZwrotu);
        r.Sprzet.Dostepny = true;
        r.UstawStan(new Zakonczona());
    }

    public void WeryfikujTermin(Rezerwacja r, DateTime aktualnaData)
    {
        // już po terminie - bez zmian
    }
}