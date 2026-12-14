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
        if (string.IsNullOrWhiteSpace(imie))
            throw new ArgumentException($"Pole '{nameof(Imie)}' nie może być puste.", nameof(Imie));

        if (string.IsNullOrWhiteSpace(nazwisko))
            throw new ArgumentException($"Pole '{nameof(Nazwisko)}' nie może być puste.", nameof(Nazwisko));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException($"Pole '{nameof(Email)}' nie może być puste.", nameof(Email));

        if (string.IsNullOrWhiteSpace(telefon))
            throw new ArgumentException($"Pole '{nameof(Telefon)}' nie może być puste.", nameof(Telefon));

        this.Imie = imie;
        this.Nazwisko = nazwisko;
        this.Email = email;
        this.Telefon = telefon;
        return this;


    }

}
