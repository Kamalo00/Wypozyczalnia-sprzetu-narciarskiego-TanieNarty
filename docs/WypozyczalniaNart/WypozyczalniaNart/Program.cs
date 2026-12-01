using Wypozyczalnia;

var narty = new Sprzet(1, "Narty zjazdowe", "Atomic", "170", "narty", 80m);
var klient = new Klient(1, "Jan", "Kowalski", "jan@mail.pl", "123456789");

// Scenariusz 1: zwrot w terminie
var r1 = new Rezerwacja(1, narty, klient,
    new DateTime(2027, 1, 10), new DateTime(2027, 1, 12));
Console.WriteLine($"1) {r1.NazwaStanu}");
r1.WydajSprzet();
Console.WriteLine($"2) {r1.NazwaStanu}");
r1.ZarejestrujZwrot(new DateTime(2027, 1, 12));
Console.WriteLine($"3) {r1.NazwaStanu}, kara: {r1.Kara}");

// Scenariusz 2: zwrot po terminie
var r2 = new Rezerwacja(2, narty, klient,
    new DateTime(2027, 1, 20), new DateTime(2027, 1, 22));
r2.WydajSprzet();
r2.WeryfikujTermin(new DateTime(2027, 1, 23));
Console.WriteLine($"4) {r2.NazwaStanu}");
r2.ZarejestrujZwrot(new DateTime(2027, 1, 24));
Console.WriteLine($"5) {r2.NazwaStanu}, kara: {r2.Kara}");

// Scenariusz 3: niedozwolona operacja
try
{
    r2.Anuluj();
}
catch (BladBiznesowyException e)
{
    Console.WriteLine($"6) Błąd: {e.Message}");
}