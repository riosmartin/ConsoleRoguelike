using ConsoleRoguelike.Multiplayer.Saves;
using ConsoleRoguelike.Server;
using ConsoleRoguelike.Shared.Logging;
using System.Collections.Concurrent;
using System.Net.Sockets;

// The dedicated server: a game with no window and no player of its own. Commands are read from the console.
if (!ServerOptions.TryParse(args, out ServerOptions options, out string error))
{
    Console.Error.WriteLine(error);
    Console.WriteLine(ServerOptions.Usage);
    return 1;
}
if (options.ShowHelp)
{
    Console.WriteLine(ServerOptions.Usage);
    return 0;
}

// The logs and saves are found as the game finds them: <project>/logs and <project>/saves while developing, next to the server otherwise.
string logsDirectory = LogSystem.FindLogsDirectory(AppContext.BaseDirectory);
LogSystem logSystem = LogSystem.StartSession(logsDirectory);
options = options with { SavesDirectory = options.SavesDirectory ?? Path.Combine(Path.GetDirectoryName(logsDirectory), "saves") };

await using DedicatedServer server = new DedicatedServer(options, logSystem.Logger, Console.Out);
try
{
    await server.StartAsync();
}
catch (Exception exception) when (exception is SaveGameException or SocketException)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}
Console.WriteLine("Write help for the commands.");

// Commands are read on their own thread and run on this one, with everything else the server writes.
ConcurrentQueue<string> commands = new ConcurrentQueue<string>();
bool stopping = false;
Console.CancelKeyPress += (sender, eventArgs) =>
{
    eventArgs.Cancel = true;
    commands.Enqueue("stop");
};
_ = Task.Run(() =>
{
    //Without a console to read (the input closed) the server keeps running until it is stopped.
    for (string line = Console.ReadLine(); line is not null; line = Console.ReadLine())
    {
        commands.Enqueue(line);
    }
});

while (!stopping)
{
    server.Update();
    while (commands.TryDequeue(out string command))
    {
        if (!await server.ExecuteAsync(command))
        {
            stopping = true;
            break;
        }
    }
    await Task.Delay(200);
}

Console.WriteLine("Stopping the server...");
return 0;
