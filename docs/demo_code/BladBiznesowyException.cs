namespace Wypozyczalnia;

public class BladBiznesowyException : Exception
{
    public BladBiznesowyException(string komunikat) : base(komunikat) { }
}