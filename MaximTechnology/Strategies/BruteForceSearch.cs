using MaximTechnology.Entity;
using MaximTechnology.Interfaces;
using MaximTechnology.Strategies.Common;

namespace MaximTechnology.Strategies;

public class BruteForceSearch(DriverIndex index) : INearestSearch
{
    public List<Driver> Find(OrderLocation orderLocation, int count)
    {
        return index.Read(Search);

        List<Driver> Search()
        {
            var nearest = new NearestDrivers(count);

            foreach (var driver in index.Drivers)
                nearest.Offer(driver,
                    Math.Abs((long)driver.X - orderLocation.X) + Math.Abs((long)driver.Y - orderLocation.Y));

            return nearest.ToList();
        }
    }
}
