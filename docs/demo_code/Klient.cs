namespace Wypozyczalnia;

public class Klient
{
    public int Id { get; set; }
    public string Imie { get; set; }
    public string Nazwisko { get; set; }
    public string Email { get; set; }
    public string Telefon { get; set; }

    public Klient(int id, string imie, string nazwisko, string email, string telefon)
    {
        Id = id;
        Imie = imie;
        Nazwisko = nazwisko;
        Email = email;
        Telefon = telefon;
    }

    public Klient EdytujKlienta(string imie, string nazwisko, string email, string telefon)
    {
        this.Imie = imie;
        this.Nazwisko = nazwisko;
        this.Email = email;
        this.Telefon = telefon;
        return this;
    }

}
