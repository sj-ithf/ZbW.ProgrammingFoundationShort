namespace ZbW.ProgrammingFoundationShort.Lessons.Module03.Auftrag1_Zahlenraten;

// ============================================================
// AUFTRAG 1 – Zahlenraten (⭐ Einfach | ~15 Min.)
//
// Das Programm generiert eine Zufallszahl und der Benutzer
// versucht sie zu erraten.
//
// Anforderungen:
//   - Random-Zahl zwischen 1 und 100 generieren
//   - while-Schleife bis geraten
//   - Hinweise: "Zu klein" / "Zu gross"
//   - Versuchszähler und Glückwunsch am Ende
// ============================================================

public static class Zahlenraten
{
  public static void Start()
  {
    // TODO 1: Random-Objekt erstellen, Zufallszahl 1-100 generieren
    //         var random = new Random();
    //         int geheimzahl = random.Next(1, 101);
    var Random = new Random();
    int secretNumber = Random.Next(1, 101);

    // TODO 2: Variablen für Versuchszähler und geraten-Flag
    int tryCounter = 0;
    bool right = false;

    // TODO 3: while-Schleife (!geraten)
    //         - Eingabe lesen
    //         - int.TryParse prüfen
    //         - Hinweis ausgeben (zu klein / zu gross / richtig)
    //         - Versuchszähler erhöhen
    Console.WriteLine("Zahlenraten von 1-100.");
    while (!right)
    {
      Console.WriteLine("Gebe deine Zahl ein:");
      string tryNumber = (Console.ReadLine() ?? "");

      if (!int.TryParse(tryNumber, out int tipp))
      {
        Console.WriteLine("Richtige Eingabe eingeben");
      }

      tryCounter++;
      if (tipp < secretNumber)
      {
        Console.WriteLine("Dêine Zahl ist kleiner. Nächster Versuch");
      }
      else if (tipp > secretNumber)
        {
        Console.WriteLine("Dêine Zahl ist grösser. Nächster Versuch");
      }
      else
      {
        right = true;
        Console.WriteLine($"Richtig die Zahl ist {secretNumber}. Du hast nur {tryCounter} Versuche gebraucht");
      }
    }
    // TODO 4: Glückwunsch mit Anzahl Versuche ausgeben
  }
}
