using System;
using System.Collections;
    
enum AccountType
{
    Текущий,
    Сберегательный
}

class BankAccountFactory
{
    private Hashtable accounts = new Hashtable();

    public int CreateAccount()
    {
        BankAccount account = new BankAccount();
        accounts.Add(account.AccountNumber, account);
        return account.AccountNumber;
    }

    public int CreateAccount(double balance, AccountType type)
    {
        BankAccount account = new BankAccount(balance, type);
        accounts.Add(account.AccountNumber, account);
        return account.AccountNumber;
    }

    public void CloseAccount(int accountNumber)
    {
        accounts.Remove(accountNumber);
    }
}
class BankAccount
{
    private static int lastNumber = 1000;
    static void Main()
    {
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(5000, AccountType.Сберегательный);
        factory.CloseAccount(accountNumber);
      
    }
    private int accountNumber;
    private double balance;
    private AccountType type;

    // Генерация уникального номера
    private static int GenerateNumber()
    {
        lastNumber++;
        return lastNumber;
    }

    // Конструктор
    internal BankAccount()
    {
        accountNumber = GenerateNumber();
        balance = 0;
        type = AccountType.Текущий;
    }

    internal BankAccount(double balance, AccountType type)
    {
        accountNumber = GenerateNumber();
        if (balance >= 0)
            this.balance = balance;
        else
            this.balance = 0;
        this.type = type;
    }
    public int AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
    }

    public AccountType Type
    {
        get { return type; }
        set { type = value; }
    }

    // Заполнение данных
    public void SetData(double sum, AccountType accountType)
    {
        if (sum >= 0)
        {
            balance = sum;
            type = accountType;
        }
    }

    // Чтение данных
    public void PrintInfo()
    {
        Console.WriteLine($"Номер счета: {accountNumber}");
        Console.WriteLine($"Баланс: {balance}");
        Console.WriteLine($"Тип счета: {type}");
    }

    // Положить деньги
    public void Deposit(double sum)
    {
        if (sum > 0)
        {
            balance += sum;
            Console.WriteLine($"Пополнение на {sum} рублей выполнено.");
        }
        else
            Console.WriteLine("Некорректная сумма.");
    }

    // Снять деньги
    public void Withdraw(double sum)
    {
        if (sum > 0 && sum <= balance)
        {
            balance -= sum;
            Console.WriteLine($"Снято {sum} рублей.");
        }
        else
            Console.WriteLine("Недостаточно средств или некорректная сумма.");
    }
}