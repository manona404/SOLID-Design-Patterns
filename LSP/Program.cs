using LSP.After;
using LSP.Befor;
namespace LSP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Befor.FixedDepositAccount fixedDepositAccount = new Befor.FixedDepositAccount("menna",20_000);
            fixedDepositAccount.Withdraw(5_0000); // it will not throw exception in the compile time only will throw exception in the rum time

            After.FixedDepositAccount fixedDepositAccount1 = new After.FixedDepositAccount("menna",6_000);
            //fixedDepositAccount1.Withdraw(); // can't use this methos right now
        }
    }
}
