using Fleck;

namespace WebApplication14.Hub
{
    public static class WebSocketUsers
    {
        public static Dictionary<string, IWebSocketConnection> Clients = new();
    }
}