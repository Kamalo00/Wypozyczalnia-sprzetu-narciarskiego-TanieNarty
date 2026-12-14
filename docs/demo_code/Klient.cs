namespace Wypozyczalnia;

public class Klient
{
    public int Id { get; }
    public string Imie { get; }
    public string Nazwisko { get; }
    public string Email { get; }
    public string Telefon { get; }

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

    }

}

