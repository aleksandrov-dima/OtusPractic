public enum CommandType
{
    Set,
    Get,
    Delete,
    Statistics
}

public class Command
{
    private CommandType _comandType;

    public CommandType ComandType => _comandType;
    public string Key { get; set; }
    public string Value { get; set; }

    public Command(CommandType type, string Key, string Value)
    {
        _comandType = type;
        this.Key = Key;
        this.Value = Value;
    }
}

public class CommandContext 
{
    public Command ParsedCommand { get; set; }
    public TaskCompletionSource<byte[]> ResponseTcs { get; set; }
}
