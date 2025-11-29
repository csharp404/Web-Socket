using Fleck;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using WebApplication14.Hub;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton(new JwtService("test secret key, it must be in appsettings"));
builder.Services.AddSingleton<IMessages, Messages>();
builder.Services.AddScoped<TokenService>();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Key"]))
        };
    });
var app = builder.Build();

var jwtService = app.Services.GetRequiredService<JwtService>();
var messagesService = app.Services.GetRequiredService<IMessages>();

var server = new WebSocketServer("ws://0.0.0.0:8181");

server.Start(socket =>
{
    string? userId = null;

    socket.OnOpen = () =>
    {
        var path = socket.ConnectionInfo.Path;
        string? token = null;

        if (path.Contains("?"))
        {
            var query = path.Split('?')[1];

            var parts = query.Split('=');
            if (parts.Length == 2 && parts[0] == "token")
                token = parts[1];
        }

        if (string.IsNullOrEmpty(token))
        {
            socket.Close();
            return;
        }

        var claims = jwtService.ValidateToken(token);
        if (claims == null)
        {
            socket.Close();
            return;
        }

        userId = claims.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userId == null)
        {
            socket.Close();
            return;
        }

        WebSocketUsers.Clients[userId] = socket;

        Console.WriteLine($"{userId} connected");
    };

    socket.OnClose = () =>
    {
        if (userId != null)
        {
            WebSocketUsers.Clients.Remove(userId);
            Console.WriteLine($"{userId} disconnected");
        }
    };

    socket.OnMessage = message =>
    {
        var msg = System.Text.Json.JsonSerializer.Deserialize<ChatMessage>(message);
        if (msg == null || msg.Receiver == null)
            return;

        msg.Sender = userId;
        messagesService.HandleMessage(msg);
        if (WebSocketUsers.Clients.TryGetValue(msg.Receiver, out var receiverSocket))
        {
            receiverSocket.Send($"{msg.Sender}: {msg.Message}");
        }
    };
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseAuthentication();
app.UseAuthorization();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();