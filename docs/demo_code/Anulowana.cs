namespace Wypozyczalnia;

/// <summary>
/// Stan końcowy: rezerwacja została anulowana.
/// </summary>
internal class Anulowana : IStanRezerwacji
{   

    public string Nazwa => "ANULOWANA";

    private static BladBiznesowyException Blad() => new("Rezerwacja jest anulowana.");

    public void WydajSprzet(Rezerwacja r) => throw Blad();
    public void Anuluj(Rezerwacja r) => throw Blad();
    public void ZarejestrujZwrot(Rezerwacja r, DateTime dataZwrotu) => throw Blad();
    public void WeryfikujTermin(Rezerwacja r, DateTime aktualnaData) { }
}