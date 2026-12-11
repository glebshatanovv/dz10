using System.Collections;

namespace BankAccountLibrary;

public class BankAccountFactory
{
    
    
        private Hashtable _accounts = new Hashtable();

        public int CreateAccount()
        {
            BankAccount account = new BankAccount();
            _accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        public int CreateAccount(double balance, AccountType type)
        {
            BankAccount account = new BankAccount(balance, type);
            _accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        public void CloseAccount(int accountNumber)
        {
            _accounts.Remove(accountNumber);
        }
    
}