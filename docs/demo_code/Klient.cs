namespace Wypozyczalnia;

/// <summary>Klient wypożyczalni sprzętu narciarskiego wraz z danymi kontaktowymi.</summary>
public class Klient
{
    /// <summary>Unikalny identyfikator klienta.</summary>
    public int Id { get; set; }
    /// <summary>Imię klienta.</summary>
    public string Imie { get; set; }
    /// <summary>Nazwisko klienta.</summary>
    public string Nazwisko { get; set; }
    /// <summary>Adres e-mail klienta.</summary>
    public string Email { get; set; }
    /// <summary>Numer telefonu klienta.</summary>
    public string Telefon { get; set; }


    /// <summary>Tworzy nowego klienta.</summary>
    /// <param name="id">Unikalny identyfikator klienta.</param>
    /// <param name="imie">Imię klienta.</param>
    /// <param name="nazwisko">Nazwisko klienta.</param>
    /// <param name="email">Adres e-mail klienta.</param>
    /// <param name="telefon">Numer telefonu klienta.</param>
    public Klient(int id, string imie, string nazwisko, string email, string telefon)
    {
        Id = id;
        Imie = imie;
        Nazwisko = nazwisko;
        Email = email;
        Telefon = telefon;
    }


    /// <summary>Aktualizuje dane kontaktowe klienta po sprawdzeniu, że żadne z pól nie jest puste.</summary>
    /// <param name="imie">Nowe imię klienta.</param>
    /// <param name="nazwisko">Nowe nazwisko klienta.</param>
    /// <param name="email">Nowy adres e-mail klienta.</param>
    /// <param name="telefon">Nowy numer telefonu klienta.</param>
    /// <returns>Ten sam obiekt klienta ze zaktualizowanymi danymi.</returns>
    /// <exception cref="ArgumentException">Któreś z pól jest puste lub składa się z białych znaków.</exception>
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
