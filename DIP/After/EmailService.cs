namespace DIP.After
{
    internal class EmailService : IMessageServive
    {
        public string EmailAddress { get; set; }


        public void Send()
        {
            Console.WriteLine($"e-mail is sent to {EmailAddress}");
        }
    }

    
}
