namespace WebApplication14.Hub
{
    public class ChatMessage
    {
        public string? Sender { get; set; }  // filled from JWT automatically
        public string Receiver { get; set; }
        public string Message { get; set; }
    }
}