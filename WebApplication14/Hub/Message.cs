namespace WebApplication14.Hub
{
    public interface IMessages
    {
        void HandleMessage(string rawMessage);

        void HandleMessage(ChatMessage msg);
    }

    public class Messages : IMessages
    {
        public void HandleMessage(string rawMessage)
        {
            Console.WriteLine("Raw message received: " + rawMessage);
        }

        public void HandleMessage(ChatMessage msg)
        {
            Console.WriteLine($"Message received:");
            Console.WriteLine($"  Sender: {msg.Sender}");
            Console.WriteLine($"  Receiver: {msg.Receiver}");
            Console.WriteLine($"  Message: {msg.Message}");
        }
    }
}