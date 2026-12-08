using System.Collections.Concurrent;
using DhCrypto;
using Microsoft.AspNetCore.SignalR;

namespace DhChat.Server;

public class ChatHub : Hub
{
    private static readonly ConcurrentDictionary<string, UserInfo> users = new();

    public DhParametersDto GetParameters()
    {
        return new DhParametersDto(
            DhParameters.DemoQ.ToString(),
            DhParameters.DemoA.ToString());
    }

    public async Task Join(string name, string publicKey)
    {
        var user = new UserInfo(Context.ConnectionId, name, publicKey);
        users[Context.ConnectionId] = user;

        Console.WriteLine($"[JOIN] {name}, Y = {publicKey}");
        await Clients.All.SendAsync("UsersUpdated", users.Values.ToList());
    }

    public async Task SendMessage(string toConnectionId, string packetBase64)
    {
        if (!users.TryGetValue(Context.ConnectionId, out UserInfo? from))
            return;

        string toName = users.TryGetValue(toConnectionId, out UserInfo? to) ? to.Name : "?";
        Console.WriteLine($"[RELAY] {from.Name} -> {toName}: {packetBase64}");

        await Clients.Client(toConnectionId)
            .SendAsync("ReceiveMessage", from.ConnectionId, packetBase64);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (users.TryRemove(Context.ConnectionId, out UserInfo? user))
        {
            Console.WriteLine($"[LEAVE] {user.Name}");
            await Clients.All.SendAsync("UsersUpdated", users.Values.ToList());
        }
        await base.OnDisconnectedAsync(exception);
    }
}