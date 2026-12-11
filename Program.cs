using System;
using BankAccountLibrary;

class Program
{
    static void Main()
    {
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(5000, AccountType.Сберегательный);
        factory.CloseAccount(accountNumber);
    }
}
