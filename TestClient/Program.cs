using SwitchChatNet;

string token = Environment.GetEnvironmentVariable("TOKEN") ?? "";

Client client = new Client(token, new Uri("wss://chat.reconnected.cc/v2/"));

await client.ConnectAsync();

client.OnReady += (sender, e) =>
{
    Console.WriteLine("Ready! Owner is {0}", client.Owner);
};

client.OnIngameChatMessage += (sender, e) => { Console.WriteLine($"[{e.User.Name}] {e.Text}"); };

await client.RunAsync();