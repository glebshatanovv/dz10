namespace BankAccountLibrary;

public enum AccountType
{
    Текущий,
    Сберегательный
}
public class BankAccount
{
    private static int _lastNumber = 1000;
    private int _accountNumber;
    private double _balance;
    private AccountType _type;

    // Генерация уникального номера
    private static int GenerateNumber()
    {
        _lastNumber++;
        return _lastNumber;
    }

    // Конструктор
    internal BankAccount()
    {
        _accountNumber = GenerateNumber();
        _balance = 0;
        _type = AccountType.Текущий;
    }

    internal BankAccount(double balance, AccountType type)
    {
        _accountNumber = GenerateNumber();
        if (balance >= 0)
            this._balance = balance;
        else
            this._balance = 0;
        this._type = type;
    }
    public int AccountNumber
    {
        get { return _accountNumber; }
    }

    public double Balance
    {
        get { return _balance; }
    }

    public AccountType Type
    {
        get { return _type; }
        set { _type = value; }
    }

    // Заполнение данных
    public void SetData(double sum, AccountType accountType)
    {
        if (sum >= 0)
        {
            _balance = sum;
            _type = accountType;
        }
    }

    // Чтение данных
    public void PrintInfo()
    {
        Console.WriteLine($"Номер счета: {_accountNumber}");
        Console.WriteLine($"Баланс: {_balance}");
        Console.WriteLine($"Тип счета: {_type}");
    }

    // Положить деньги
    public void Deposit(double sum)
    {
        if (sum > 0)
        {
            _balance += sum;
            Console.WriteLine($"Пополнение на {sum} рублей выполнено.");
        }
        else
            Console.WriteLine("Некорректная сумма.");
    }

    // Снять деньги
    public void Withdraw(double sum)
    {
        if (sum > 0 && sum <= _balance)
        {
            _balance -= sum;
            Console.WriteLine($"Снято {sum} рублей.");
        }
        else
            Console.WriteLine("Недостаточно средств или некорректная сумма.");
    }
}