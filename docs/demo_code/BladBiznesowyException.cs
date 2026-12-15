namespace Wypozyczalnia;

///<summary>
/// Wyjątek zgłaszany w razie naruszenia reguł biznesowych wypożyczalni,
/// np. próby wydania sprzętu niedostępnego lub anulowania rezerwacji po wydaniu sprzętu.
///</summary>
public class BladBiznesowyException : Exception
{
    /// <summary>Tworzy nowy wyjątek biznesowy z podanym komunikatem.</summary>
    /// <param name="komunikat">Opis naruszonej reguły biznesowej.</param>
    public BladBiznesowyException(string komunikat) : base(komunikat) { }
}