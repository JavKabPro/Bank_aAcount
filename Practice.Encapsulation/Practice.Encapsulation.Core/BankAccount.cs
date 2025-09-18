namespace Practice.Encapsulation.Core;

public class BankAccount
{
    private string _naccount;
    private decimal _balance;
    private string _older;


    public BankAccount(string naccount = "0000", decimal balance = 0, string older = "Desconocido")
    {
        _naccount = naccount;
        _balance = balance;
        _older = older;
    }

    public string NAccount 
    {
        get => _naccount; 
        set => _naccount = ValidAccountNumber(value); 
    }
    public decimal Balance 
    {
        get => _balance;
        set 
        {
            if (value < 0)
            {
                throw new ArgumentException("El saldo no puede ser negativo.");
            }
            _balance = value;
        }
    }
    public string Older 
    {
        get  => _older;
        set 
        {
            if (string.IsNullOrWhiteSpace(value)|| value.Length < 3)
            
                throw new ArgumentException("El nombre del titular no puede estar vacío o es muy corto.");
                _older = value;
        }
    }
    public decimal Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("El monto a depositar debe ser mayor que cero.");
        }
        _balance += amount;
        return _balance;
    }
    public decimal Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("El monto a retirar debe ser mayor que cero.");
        if (amount > _balance)
            throw new InvalidOperationException("Fondos insuficientes.");
        _balance -= amount;
        return _balance;
    }
    public string ShowAccountSummary()
    {    
        return ToString();
    }
    public override string ToString()
    {
        return $"{"Número de cuenta:",-20}{_naccount,15}\n" +
               $"{"Saldo:",-20}{_balance,15:C}\n" +
               $"{"Titular:",-20}{_older,15}";
    }
    private string	ValidAccountNumber(string naccount)
    {
        if (naccount.Length != 5)
            throw new ArgumentException("El número de cuenta debe tener 5 caracteres.");
        return naccount;
    }
    protected decimal CalculateMonthlyInterest(decimal balance)
        {
        decimal interestRate = 0.01m; // 1% de interés mensual
        return balance * interestRate;
    }
    protected decimal RecordTransaction(decimal balance)
    {
        return balance;
    }
}
public class SavingsAccount : BankAccount
{
    private decimal _interestRate;
    public SavingsAccount(string naccount, decimal balance, string older, decimal interestRate)
        : base(naccount, balance, older)
    {
        _interestRate = interestRate;
    }

    public decimal InterestRate
    {
        get { return _interestRate; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("La tasa de interés debe ser positiva.");
            _interestRate = value;
        }
    }

    public void ApplyMonthlyInterest()
    {
        decimal interest = CalculateMonthlyInterest(Balance);
        Balance += interest;
        RecordTransaction(Balance);
    }
}
