using System;


public class WithdrawalEventArgs: EventArgs
{
    public decimal Amount { get; }
    public decimal OldBalance { get; }
    public decimal NewBalance { get; }
    public WithdrawalEventArgs(decimal amount, decimal balance)
    {
        Amount = amount;
        OldBalance = balance;
        NewBalance = balance - amount;
    }
}

public class BankAccount
{
    public event EventHandler<WithdrawalEventArgs> WithdrawalMade;
    private decimal _balance;
    public BankAccount(decimal initialBalance)
    {
        _balance = initialBalance;
    }
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Log($"REJECTED : Deposit Negative {amount.ToString("C")} with balance {_balance.ToString("C")}");
            return;
        }
        if (amount > _balance)
        {
            Log($"REJECTED : INSUFFICIENT BALANCE {amount.ToString("C")} > {_balance.ToString("C")} ");
            return;
        }

        var oldBalance = _balance;
        _balance -= amount;
        if (WithdrawalMade != null)
        {
            WithdrawalMade(this, new WithdrawalEventArgs(amount, oldBalance));
        }
       
       // OnWithdrawalMade(new WithdrawalEventArgs(amount, oldBalance)); //Second Way to raise the event
       
    }
    protected virtual void OnWithdrawalMade(WithdrawalEventArgs e)
    {
        WithdrawalMade?.Invoke(this, e);
    }
    private void Log(string message)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd hh-mm");
        Console.WriteLine($"[{timestamp}] {message}");
        Console.WriteLine($"[{timestamp}] BankInfo :_balance :'{_balance.ToString("C")}'");

    }
}
public class AccountDisplay
{
    public void Subscribe(BankAccount account)
    {
        account.WithdrawalMade += HandleWithdrawalMade;
    }

    public void Unsubscribe(BankAccount account)
    {
        account.WithdrawalMade -= HandleWithdrawalMade;
    }
    private void HandleWithdrawalMade(object sender, WithdrawalEventArgs e)
    {
        Console.WriteLine($"Withdrawal of {e.Amount.ToString("C")} made. Old balance: {e.OldBalance.ToString("C")}, New balance: {e.NewBalance.ToString("C")}");
    }
}
public class SecurityMonitor
{
    public void Subscribe(BankAccount account)
    {
        account.WithdrawalMade += HandleWithdrawalMade;
    }

    public void Unsubscribe(BankAccount account)
    {
        account.WithdrawalMade -= HandleWithdrawalMade;
    }

    private void HandleWithdrawalMade(object sender, WithdrawalEventArgs e)
    {
        if (e.Amount > 500m)
        {
            Console.WriteLine($"Security warning: withdrawal of {e.Amount:C}");
        }
    }
}
public class Program
{
    public static void Main()
    {
        var account = new BankAccount(1000m);
        var display = new AccountDisplay();
        var security = new SecurityMonitor();

        display.Subscribe(account);
        security.Subscribe(account);
        display.Unsubscribe(account);
        account.Withdraw(200m); // Balance: 800; display runs.
        account.Withdraw(600m); // Balance: 200; both handlers run.
        account.Withdraw(500m); // Rejected; neither handler runs.
    }
}