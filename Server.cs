using System.Buffers;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Channels;
using AdvancedOtusHome;

public class Server
{
    private readonly IPEndPoint _endPoint;
    private readonly int _maxWorkerCount;
    private readonly bool _isShuttingDown = false;
    private Channel<CommandContext> _commandChannel;
    private Worker _worker;
    private readonly CacheStore _cacheStore;

    public Server(int port, int maxWorkerCount)
    {
        _endPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), port);
        _maxWorkerCount = maxWorkerCount;
        _commandChannel = Channel.CreateUnbounded<CommandContext>();

        _cacheStore = new CacheStore();
        _worker = new Worker(_commandChannel.Reader, _cacheStore);
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        Task.Run(() => _worker.ProcessCommandsAsync(cancellationToken));
        
        var tcpListener = new TcpListener(_endPoint);
        tcpListener.Start();

        while (!_isShuttingDown)
        {
            try
            {
                var client = await tcpListener.AcceptTcpClientAsync();
                await HandleConnectionAsync(client);
            }
            catch (SocketException)
            {
                // Server stopped
                break;
            }
        }
    }

    private async Task HandleConnectionAsync(TcpClient client)
    {
        var buffer = ArrayPool<byte>.Shared.Rent(1024);

        var stream = client.GetStream();
        
        var context = await ParseCommand(stream, buffer);

        try
        {
            var response = await context.ResponseTcs.Task;
            await stream.WriteAsync(response, 0, response.Length);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }

    private async Task<CommandContext> ParseCommand(NetworkStream stream, byte[] buffer)
    {
        var bytes = await stream.ReadAsync(buffer, 0, 1024);
        var command = GetCommandType(buffer.AsSpan(0, bytes));
        
        CommandContext context = new CommandContext();
        context.ParsedCommand = command;
        context.ResponseTcs = new TaskCompletionSource<byte[]>();
        await _commandChannel.Writer.WriteAsync(context);

        return context;
    }

    private static Command GetCommandType(ReadOnlySpan<byte> commandLine)
    {
        var commandType = CommandParser.Parse(commandLine);
        var comandStr = Encoding.UTF8.GetString(commandType.Command.Slice(3));
        switch (comandStr.Trim())
        {
            case "GET":
            {
                return new Command(CommandType.Get, Encoding.UTF8.GetString(commandType.Key), null);
            }
            case "SET":
            {
                return new Command(CommandType.Set, Encoding.UTF8.GetString(commandType.Key), Encoding.UTF8.GetString(commandType.Value));
            }
            case "DEL":
            {
                return new Command(CommandType.Delete, Encoding.UTF8.GetString(commandType.Key), null);
            }
            case "STA":
            {
                return new Command(CommandType.Statistics, null, null);
            }
        }

        return null;
    }
}