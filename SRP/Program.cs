using SRP.After;
using SRP.Befor;

namespace SRP

{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Befor 

            Befor.Account account = new Befor.Account("Menna", "mennamusa@gmail.com", 20_000);
            account.MakeTransaction(5_000);

            Console.WriteLine("--------------------");

            // After 
            After.Account account02 = new After.Account("Menna", "mennamusa@gmail.com", 20_000);

            AccountService accountService = new AccountService();
            accountService.Deposite(account02,5_000);
            EmailClient emailClient = new EmailClient();
            emailClient.Send(account02, "Succefully", new DateTime());
            
        }
    }
}
