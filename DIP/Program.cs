using DIP.After;
using DIP.Before;
namespace DIP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var customers = Before.Repository.Customers;

            //foreach (var customer in customers)
            //{
            //    var notificationService = new Before.NotificationService(customer);
            //    notificationService.Notify();
            //}


            Console.WriteLine("After");

            var customers = After.Repository.Customers;
            foreach (var customer in customers)
            {
                var messageService = new List<After.IMessageServive>
                {
                    new After.EmailService {EmailAddress = customer.EmailAddress },
                    new After.SMSService {MobileNo = customer.MobileNo },

                };

                // constructor injection
                var notificationService = new After.NotificationService(messageService);
                notificationService.Notify();

                // property injection
                var notificationService1 = new After.NotificationService1();
                notificationService1.SetServices(messageService);
                //notificationService1.Notify();
                // method injection
                var notificationService2 = new After.NotificationService2();
                //notificationService2.Notify(messageService);
            }
        }
    }
}
