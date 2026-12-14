using Wypozyczalnia;
using Xunit;

public class TestyJednostkowe
{
    private static readonly DateTime Start = new(2027, 1, 10);
    private static readonly DateTime Termin = new(2027, 1, 12);

    private static Sprzet Narty() => new(1, "Narty", "Atomic", "170", "narty", 80m);

    private static Rezerwacja NowaRezerwacja(Sprzet sprzet) =>
        new(1, sprzet, new Klient(1, "Jan", "Kowalski", "jan@mail.pl", "123456789"), Start, Termin);

    [Fact]
    public void WydajSprzet_DostepnySprzet_ZmieniaStanIBlokujeSprzet()
    {
        // Arrange
        var sprzet = Narty();
        var rezerwacja = NowaRezerwacja(sprzet);

        // Act
        rezerwacja.WydajSprzet();

        // Assert
        Assert.Equal("WYPOŻYCZONA", rezerwacja.NazwaStanu);
        Assert.False(sprzet.Dostepny);
    }

    [Fact]
    public void WydajSprzet_NiedostepnySprzet_RzucaWyjatek()
    {
        // Arrange
        var sprzet = Narty();
        sprzet.Dostepny = false;
        var rezerwacja = NowaRezerwacja(sprzet);

        // Act
        Action akcja = () => rezerwacja.WydajSprzet();

        // Assert
        Assert.Throws<BladBiznesowyException>(akcja);
    }

    [Fact]
    public void Anuluj_PrzedWydaniem_UstawiaStanAnulowana()
    {
        // Arrange
        var rezerwacja = NowaRezerwacja(Narty());

        // Act
        rezerwacja.Anuluj();

        // Assert
        Assert.Equal("ANULOWANA", rezerwacja.NazwaStanu);
    }

    [Fact]
    public void Anuluj_PoWydaniu_RzucaWyjatek()
    {
        // Arrange
        var rezerwacja = NowaRezerwacja(Narty());
        rezerwacja.WydajSprzet();

        // Act
        Action akcja = () => rezerwacja.Anuluj();

        // Assert
        Assert.Throws<BladBiznesowyException>(akcja);
    }

    [Fact]
    public void ZarejestrujZwrot_SprzetNiewydany_RzucaWyjatek()
    {
        // Arrange
        var rezerwacja = NowaRezerwacja(Narty());

        // Act
        Action akcja = () => rezerwacja.ZarejestrujZwrot(Termin);

        // Assert
        Assert.Throws<BladBiznesowyException>(akcja);
    }

    [Fact]
    public void ZarejestrujZwrot_WDniuTerminu_KonczyBezKary()
    {
        // Arrange
        var sprzet = Narty();
        var rezerwacja = NowaRezerwacja(sprzet);
        rezerwacja.WydajSprzet();

        // Act
        rezerwacja.ZarejestrujZwrot(Termin);

        // Assert
        Assert.Equal("ZAKOŃCZONA", rezerwacja.NazwaStanu);
        Assert.Equal(0m, rezerwacja.Kara);
        Assert.True(sprzet.Dostepny);
    }

    [Fact]
    public void ZarejestrujZwrot_DwaDniPoTerminie_NaliczaKare()
    {
        // Arrange
        var rezerwacja = NowaRezerwacja(Narty());
        rezerwacja.WydajSprzet();

        // Act
        rezerwacja.ZarejestrujZwrot(Termin.AddDays(2));

        // Assert
        Assert.Equal(240m, rezerwacja.Kara);
    }

    [Fact]
    public void WeryfikujTermin_DzienPoTerminie_UstawiaStanPoTerminie()
    {
        // Arrange
        var rezerwacja = NowaRezerwacja(Narty());
        rezerwacja.WydajSprzet();

        // Act
        rezerwacja.WeryfikujTermin(Termin.AddDays(1));

        // Assert
        Assert.Equal("PO TERMINIE", rezerwacja.NazwaStanu);
    }
}
