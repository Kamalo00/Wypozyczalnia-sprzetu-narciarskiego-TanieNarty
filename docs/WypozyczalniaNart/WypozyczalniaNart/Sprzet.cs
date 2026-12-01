namespace Wypozyczalnia;

public class Sprzet
{
    public int Id { get; }
    public string Nazwa { get; }
    public string Marka { get; }
    public string Rozmiar { get; }
    public string Typ { get; }
    public decimal CenaZaDobe { get; }
    public bool Dostepny { get; set; } = true;

    public Sprzet(int id, string nazwa, string marka, string rozmiar,
                  string typ, decimal cenaZaDobe)
    {
        Id = id;
        Nazwa = nazwa;
        Marka = marka;
        Rozmiar = rozmiar;
        Typ = typ;
        CenaZaDobe = cenaZaDobe;
    }
}