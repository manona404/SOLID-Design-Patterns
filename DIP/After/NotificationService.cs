namespace DIP.After
{
    internal class NotificationService
    {
        private List<IMessageServive> _messages = new List<IMessageServive>();

        public NotificationService(List<IMessageServive> messageServives)
        {
            _messages = messageServives;
        }

        public void Notify()
        {
            foreach(var messageServive in _messages)
            {
                messageServive.Send();
            }

        }

    }

    internal class NotificationService1
    {
        // Property Injection
        public List<IMessageServive> Services { get; private set; } = new();



        public void Notify()
        {

            foreach (var service in Services)
            {
                service.Send();
            }
        }
        public void SetServices(List<IMessageServive> services)
        {
            this.Services = services;
        }
    }

    internal class NotificationService2
    {

        public void Notify(List<IMessageServive> services)
        {

            foreach (var service in services)
            {
                service.Send();
            }
        }
    }
}
