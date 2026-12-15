namespace Wypozyczalnia;

/// <summary>Pozycja sprzętu narciarskiego dostępna w wypożyczalni (np. narty, snowboard, kask).</summary>
public class Sprzet
{
    public int Id { get; }
    public string Nazwa { get; }
    public string Marka { get; }
    public string Rozmiar { get; }
    public string Typ { get; }
    public decimal CenaZaDobe { get; }
    public bool Dostepny { get; set; } = true;

    /// <summary>Tworzy nową pozycję sprzętu, domyślnie oznaczoną jako dostępną.</summary>
    /// <param name="id">Unikalny identyfikator sprzętu.</param>
    /// <param name="nazwa">Nazwa sprzętu.</param>
    /// <param name="marka">Marka sprzętu.</param>
    /// <param name="rozmiar">Rozmiar sprzętu.</param>
    /// <param name="typ">Typ sprzętu.</param>
    /// <param name="cenaZaDobe">Cena za dobę wypożyczenia.</param>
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