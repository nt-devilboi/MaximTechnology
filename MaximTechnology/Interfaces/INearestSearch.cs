using MaximTechnology.Entity;
using MaximTechnology.Strategies.Common;

namespace MaximTechnology.Interfaces;

public interface INearestSearch
{
    List<Driver> Find(OrderLocation orderLocation, int count = DriverIndex.NearestCount);
}
