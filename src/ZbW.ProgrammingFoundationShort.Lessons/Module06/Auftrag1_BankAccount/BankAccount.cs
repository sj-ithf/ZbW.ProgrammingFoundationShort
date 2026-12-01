namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag1_BankAccount;

// ============================================================
// HILFSKLASSE: BankAccount
// ============================================================

public class BankAccount
{
  // TODO: Owner (string), Balance (decimal, private setter)
  // TODO: Konstruktor(string owner, decimal initialBalance = 0)
  // TODO: void Deposit(decimal amount) – Betrag > 0 prüfen
  // TODO: bool Withdraw(decimal amount) – false wenn nicht genug Guthaben
  // TODO: override ToString(): $"[{Owner}] Saldo: {Balance:F2} CHF"

  public string Owner { get; private set; } = "";
  public decimal Balance { get; private set; }

  public BankAccount(string owner, decimal initialBalance = 0)
  {
    // TODO: Owner und Balance setzen (initialBalance >= 0 prüfen)
    if (string.IsNullOrEmpty(owner))
    {
      throw new NotImplementedException("Eigentümer muss ausgefüllt sein");
    }
    if (initialBalance < 0)
    {
      throw new NotImplementedException("Wert darf nicht unter 0 sein");
    }
    Owner = owner;
    Balance = initialBalance;
  }

  public void Deposit(decimal amount)
  {
    // TODO: Betrag > 0 prüfen, Balance erhöhen
    if (amount <= 0)
    {
      throw new NotImplementedException("Betrag muss gröser als 0 sein");
    }
    Balance += amount;
  }

  public bool Withdraw(decimal amount)
  {
    // TODO: Betrag > 0 und <= Balance prüfen, Balance reduzieren, true/false zurückgeben
    if (amount <= 0)
    {
      throw new NotImplementedException("Betrag muss gröser als 0 sein");
    }
    if (Balance < amount)
    {
      return false;
    }
    Balance -= amount;
    return true;
  }

  public override string ToString()
  {
    // TODO: $"[{Owner}] Saldo: {Balance:F2} CHF"
    return $"[{Owner}] Saldo: {Balance:F2} CHF";
  }
}
