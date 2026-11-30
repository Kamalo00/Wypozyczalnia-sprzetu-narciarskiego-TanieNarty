Wzorzec State (Stan).

Jest on dobrze dopasowany do projektu wypożyczalni sprzętu narciarskiego, ponieważ system obsługuje różne etapy życia rezerwacji i wypożyczenia: 
od utworzenia rezerwacji, przez wydanie sprzętu, aż po jego zwrot, anulowanie lub naliczenie kary.

Problem, który rozwiązuje wzorzec: logika systemu zależy od aktualnego statusu rezerwacji. Zamiast umieszczać wiele instrukcji if/else w klasie rezerwacji, 
można wydzielić osobne klasy reprezentujące poszczególne stany i określić, jakie operacje są w nich dozwolone.
