namespace DIP.After
{
    internal class SMSService : IMessageServive
    {
        public string MobileNo { get; set; }

        public void Send()
        {
            Console.WriteLine($"SMS is sent to {MobileNo}");
        }
    }

    
}
