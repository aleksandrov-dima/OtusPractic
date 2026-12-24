using System.Text;
using System.Threading.Channels;
using AdvancedOtusHome;

public class Worker
{
    private readonly ChannelReader<CommandContext> _commandChannelReader;
    private readonly CacheStore _cacheStore;

    public Worker(ChannelReader<CommandContext> commandChannelReader, CacheStore cacheStore)
    {
        _commandChannelReader = commandChannelReader;
        _cacheStore = cacheStore;
    }

    public async Task ProcessCommandsAsync(CancellationToken cancellationToken)
    {
        await foreach (var commandContext in _commandChannelReader.ReadAllAsync(cancellationToken))
        {
            switch (commandContext.ParsedCommand.ComandType)
            {
                case CommandType.Get:
                {
                    var result = _cacheStore.Get(commandContext.ParsedCommand.Key);
                    Console.WriteLine($"{commandContext.ParsedCommand.Key}: {result}");
                    break;
                }
                case CommandType.Set:
                {
                    _cacheStore.Set(commandContext.ParsedCommand.Key, commandContext.ParsedCommand.Value);
                    break;
                }
                case CommandType.Delete:
                {
                    _cacheStore.Delete(commandContext.ParsedCommand.Key);   
                    break;
                } 
                case CommandType.Statistics:
                {
                    _cacheStore.GetStatistics();
                    break;
                }
            }
            
            commandContext.ResponseTcs.SetResult( "OK\r\n"u8.ToArray());
        }
    }
}