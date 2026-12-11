using System.Collections;

namespace BankAccountLibrary;

public class BankAccountFactory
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