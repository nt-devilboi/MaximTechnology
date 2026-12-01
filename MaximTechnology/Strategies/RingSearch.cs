using MaximTechnology.Entity;
using MaximTechnology.Interfaces;
using MaximTechnology.Strategies.Common;

namespace MaximTechnology.Strategies;

public class RingSearch(DriverIndex index) : INearestSearch
{
    public List<Driver> Find(OrderLocation orderLocation, int count)
    {
        var n = index.Map.X;
        var m = index.Map.Y;
        var maxRadius = Math.Max(
            Math.Max(orderLocation.X, n - 1 - orderLocation.X),
            Math.Max(orderLocation.Y, m - 1 - orderLocation.Y));

        var nearest = new NearestDrivers(count);

        return index.Read(Search);

        List<Driver> Search()
        {
            // любая клетка кольца r не ближе r шагов, поэтому как набрали count, досматриваем кольца, пока r меньше самого дальнего из них
            for (var r = 0; r <= maxRadius && r < nearest.Bound; r++)
                VisitRing(r);

            return nearest.ToList();
        }

        void VisitRing(int r)
        {
            var left = orderLocation.X - r;
            var right = orderLocation.X + r;
            var bottom = orderLocation.Y - r;
            var top = orderLocation.Y + r;

            var fromX = Math.Max(left, 0);
            var toX = Math.Min(right, n - 1);
            if (bottom >= 0)
                for (var x = fromX; x <= toX; x++)
                    Check(x, bottom);
            if (top < m && top != bottom)
                for (var x = fromX; x <= toX; x++)
                    Check(x, top);

            var fromY = Math.Max(bottom + 1, 0);
            var toY = Math.Min(top - 1, m - 1);
            if (left >= 0)
                for (var y = fromY; y <= toY; y++)
                    Check(left, y);
            if (right < n && right != left)
                for (var y = fromY; y <= toY; y++)
                    Check(right, y);
        }

        void Check(int x, int y)
        {
            var driver = index.DriverAt(x, y);
            if (driver is null) return;

            nearest.Offer(driver, Math.Abs((long)x - orderLocation.X) + Math.Abs((long)y - orderLocation.Y));
        }
    }
}
