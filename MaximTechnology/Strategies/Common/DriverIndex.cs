using MaximTechnology.Entity;

namespace MaximTechnology.Strategies.Common;

public enum State
{
    Updated,
    Added,
    Block
}

public class DriverIndex(Map map)
{
    public const int NearestCount = 5;
    private readonly Dictionary<Guid, Driver> _drivers = [];
    private readonly Driver?[,] _grid = new Driver?[map.X, map.Y];
    private readonly object _lock = new();


    internal Map Map { get; } = map;

    internal int Count
    {
        get
        {
            lock (_lock)
            {
                return _drivers.Count;
            }
        }
    }

    internal Dictionary<Guid, Driver>.ValueCollection Drivers => _drivers.Values;


    public State Upsert(Driver driver)
    {
        lock (_lock)
        {
            var occupant = _grid[driver.X, driver.Y];
            if (occupant is not null && occupant.Id != driver.Id) return State.Block;

            var removed = false;
            if (_drivers.TryGetValue(driver.Id, out var old))
            {
                _grid[old.X, old.Y] = null;
                removed = true;
            }

            _grid[driver.X, driver.Y] = driver;
            _drivers[driver.Id] = driver;
            return removed ? State.Updated : State.Added;
        }
    }


    public bool Remove(Guid driverId)
    {
        lock (_lock)
        {
            if (!_drivers.Remove(driverId, out var driver)) return false;

            _grid[driver.X, driver.Y] = null;
            return true;
        }
    }

    // стратегии читают Drivers и DriverAt напрямую, поэтому весь поиск должен идти под тем же локом, что Upsert/Remove
    internal List<Driver> Read(Func<List<Driver>> read)
    {
        lock (_lock)
        {
            return read();
        }
    }

    internal Driver? DriverAt(int x, int y)
    {
        return _grid[x, y];
    }
}