using System.Text.Json;

namespace LocalApiNet.Services;

public class TicketCounter(IHostEnvironment env)
{
    private readonly string _path = Path.Combine(env.ContentRootPath, "data", "ticket-counter.json");
    private readonly Lock _lock = new();

    public int Next()
    {
        lock (_lock)
        {
        var last = File.Exists(_path)
            ? JsonSerializer.Deserialize<CounterState>(File.ReadAllText(_path))!.LastTicketNumber
            : 8147623;
            var next = last + 1;

            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.WriteAllText(_path + ".tmp", JsonSerializer.Serialize(new CounterState(next)));
            File.Move(_path + ".tmp", _path, overwrite: true);
            return next;
        }
    }

    private record CounterState(int LastTicketNumber);
}