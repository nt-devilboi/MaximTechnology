using MaximTechnology.Interfaces;

namespace MaximTechnology.Strategies.Common;

public class NearestSearchFactory(DriverIndex driverIndex)
{
    private readonly Dictionary<SearchKind, INearestSearch> _searches = new()
    {
        [SearchKind.BruteForce] = new BruteForceSearch(driverIndex),
        [SearchKind.Ring] = new RingSearch(driverIndex)
    };

    public INearestSearch Get()
    {
        return _searches[ChooseSearch()];

        SearchKind ChooseSearch()
        {
            long driverCount = driverIndex.Count;
            return driverCount * driverCount < (long)driverIndex.Map.X * driverIndex.Map.Y
                ? SearchKind.BruteForce
                : SearchKind.Ring;
        }
    }
}
