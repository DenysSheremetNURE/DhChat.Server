using DhChat.Server;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();

var app = builder.Build();
app.MapHub<ChatHub>("/chat");

app.Urls.Add("http://0.0.0.0:5000");
app.Run();