using IronCaravan.Collections;

namespace TrenOyunu.Simulation
{
    /// <summary>
    /// The route for each hour. Four routes start at 08:00 and then repeat.
    /// Each route is a linked list of stations, built once. RouteAt is O(1).
    /// </summary>
    public sealed class Timetable
    {
        public const int MostStops = 4;

        private const int FirstHour = 8;

        private readonly DoublyLinkedList<Station>[] _routes =
        {
            Route(Station.Merkez, Station.Orman, Station.Gol, Station.Sahil),
            Route(Station.Merkez, Station.Dag, Station.Sahil),
            Route(Station.Merkez, Station.Orman, Station.Liman, Station.Sahil),
            Route(Station.Merkez, Station.Dag, Station.Gol, Station.Sahil)
        };

        public DoublyLinkedList<Station> RouteAt(int hour)
        {
            // Adding a day keeps the number positive before 08:00.
            return _routes[(hour + 24 - FirstHour) % _routes.Length];
        }

        private static DoublyLinkedList<Station> Route(params Station[] stops)
        {
            var route = new DoublyLinkedList<Station>();
            foreach (Station stop in stops) route.AddLast(stop);
            return route;
        }
    }
}
