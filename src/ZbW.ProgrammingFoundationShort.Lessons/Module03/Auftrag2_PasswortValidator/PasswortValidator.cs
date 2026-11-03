namespace ZbW.ProgrammingFoundationShort.Lessons.Module03.Auftrag2_PasswortValidator;

// ============================================================
// AUFTRAG 2 – PasswortValidator (⭐⭐ Mittel | ~30 Min.)
//
// Validiert ein Passwort und fordert erneute Eingabe per do-while.
//
// Anforderungen:
//   - do-while-Schleife: solange Passwort ungültig
//   - gültig: mindestens 8 Zeichen UND mindestens eine Ziffer
//   - Ziffer mit foreach über die Zeichen + char.IsDigit(...) suchen
//   - Fehlermeldung: was fehlt
// ============================================================

public static class PasswortValidator
{
  public static void Start()
  {
    // TODO 1: string passwort; bool gueltig;
    //         do { ... } while (!gueltig);
    bool accepted = false;

    do
    {


      // TODO 2: In der Schleife Passwort einlesen (Console.ReadLine() ?? "")
      Console.WriteLine("Bitte Passwort eingeben");
      string password = (Console.ReadLine() ?? "");
      // TODO 3: bool hatZiffer = false;
      //         foreach (char zeichen in passwort) → char.IsDigit(zeichen) prüfen
      bool withLetter = false;
      foreach (char zeichen in password)
      {
        if (char.IsDigit(zeichen))
        {
          withLetter = true;
          break;
        }
      }

      accepted = password.Length >= 8 && withLetter;

      if (!accepted)
      {
        if (password.Length < 8)
        {
          Console.WriteLine("zu kurz");
        }
        if (!withLetter)
        {
          Console.WriteLine("ohne Ziffer");
        }
      }
      // TODO 4: gueltig berechnen und konkrete Fehlermeldung ausgeben

      // TODO 5: Nach der Schleife Erfolgsmeldung ausgeben
    } while (!accepted);
    Console.WriteLine("Gültig");
    
  }
}
