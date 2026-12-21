using Discord;
using Discord.WebSocket;
using System;
using System.Threading.Tasks;

class Program
{
    private static DiscordSocketClient? client;

    static async Task Main()
    {
        var config = new DiscordSocketConfig
        {
            GatewayIntents =
                GatewayIntents.Guilds |
                GatewayIntents.GuildVoiceStates
        };

        client = new DiscordSocketClient(config);

        client.Log += Log;

        string? token = Environment.GetEnvironmentVariable("GRANDLINE_BOT_TOKEN");

        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("Bot token not found!");
            return;
        }

        await client.LoginAsync(TokenType.Bot, token);
        await client.StartAsync();

        Console.WriteLine("GrandLine is online!");

        await Task.Delay(-1);
    }

    private static Task Log(LogMessage message)
    {
        Console.WriteLine(message);
        return Task.CompletedTask;
    }
}