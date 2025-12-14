namespace Transaction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount samanBankAccount=new BankAccount();
            samanBankAccount.Deposit(65452.225);
            samanBankAccount.Deposit(46500000);
            samanBankAccount.Withdraw(10000);
            samanBankAccount.ShowBalance();
        }
    }
}
