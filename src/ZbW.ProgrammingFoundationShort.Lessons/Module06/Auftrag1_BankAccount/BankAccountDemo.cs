namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag1_BankAccount;

// ============================================================
// AUFTRAG 1 – BankAccount (⭐ Einfach | ~15 Min.)
//
// Erstelle eine BankAccount-Klasse und teste sie.
//
// Anforderungen:
//   - BankAccount.cs: Owner, Balance, Deposit, Withdraw, ToString
//   - Konstruktor mit optionalem initialBalance = 0
//   - 2 Objekte erstellen, Methoden aufrufen
//   - Kontostand nach Transaktionen anzeigen
// ============================================================

public static class BankAccountDemo
{
  public static void Start()
  {
    Console.WriteLine("=== Bank-Demo ===\n");

    Console.WriteLine("Was ist der Anfangskontostand von Anna?");
    var Anfangsstand1Eingabe = decimal.Parse(Console.ReadLine() ?? "0");

    Console.WriteLine("Was ist der Anfangskontostand von Bob?");
    var Anfangsstand2Eingabe = decimal.Parse(Console.ReadLine() ?? "0");

    var konto1 = new BankAccountLoesung("Anna", Anfangsstand1Eingabe);
    var konto2 = new BankAccountLoesung("Bob", Anfangsstand2Eingabe);

    Console.WriteLine($"Anfangsstand: {konto1}");
    Console.WriteLine($"Anfangsstand: {konto2}");

    Console.WriteLine("Wie viel willst du auf Annas Konto einzahlen?");
    var Deposit1Eingabe = decimal.Parse(Console.ReadLine() ?? "0");

    Console.WriteLine("Wie viel willst du auf Bobs Konto einzahlen?");
    var Deposit2Eingabe = decimal.Parse(Console.ReadLine() ?? "0");

    konto1.Deposit(Deposit1Eingabe);
    konto2.Deposit(Deposit2Eingabe);
    Console.WriteLine($"Nach Einzahlung {Deposit1Eingabe}: {konto1}");
    Console.WriteLine($"Nach Einzahlung {Deposit2Eingabe}: {konto2}");




    bool erfolg1 = konto1.Withdraw(300m);
    Console.WriteLine($"Abhebung 300 ({(erfolg1 ? "OK" : "Fehlgeschlagen")}): {konto1}");

    bool erfolg2 = konto2.Withdraw(600m);
    Console.WriteLine($"Abhebung 600 ({(erfolg2 ? "OK" : "Fehlgeschlagen – kein Guthaben")}): {konto2}");
  }
}
