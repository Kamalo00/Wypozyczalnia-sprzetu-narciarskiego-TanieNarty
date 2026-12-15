namespace Wypozyczalnia;

/// <summary>
/// Stan końcowy: Rezerwacja została zakończona, sprzęt został zwrócony.
/// </summary>
internal class Zakonczona : IStanRezerwacji
{
    public string Nazwa => "ZAKOŃCZONA";

    private static BladBiznesowyException Blad() => new("Rezerwacja jest zakończona.");

    public void WydajSprzet(Rezerwacja r) => throw Blad();
    public void Anuluj(Rezerwacja r) => throw Blad();
    public void ZarejestrujZwrot(Rezerwacja r, DateTime dataZwrotu) => throw Blad();
    public void WeryfikujTermin(Rezerwacja r, DateTime aktualnaData) { }
}