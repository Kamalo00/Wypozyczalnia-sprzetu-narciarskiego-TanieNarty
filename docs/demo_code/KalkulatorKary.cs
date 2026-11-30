namespace Wypozyczalnia;

public class KalkulatorKary
{
    private const decimal Mnoznik = 1.5m; // 150% ceny doby

    public decimal ObliczKare(Rezerwacja r, DateTime dataZwrotu)
    {
        int dni = (dataZwrotu.Date - r.TerminZwrotu.Date).Days;
        if (dni <= 0) return 0m;

        return r.Sprzet.CenaZaDobe * Mnoznik * dni;
    }
}