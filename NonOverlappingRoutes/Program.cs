using System;
using System.Collections.Generic;
using System.Linq;

namespace NonOverlappingRoutes
{
    class Program
    {
        static void Main()
        {
            var routes = new List<(int start, int end)>
            {
                (1, 3),
                (2, 5),
                (4, 6),
                (6, 7),
                (5, 8),
                (8, 9)
            };
            int result = GetMaxNonOverlappingRoutes(routes);
            Console.WriteLine($"Max non-overlapping routes: {result}"); // 4

            // test case 2
            var emptyRoutes = new List<(int start, int end)>();
            result = GetMaxNonOverlappingRoutes(emptyRoutes);
            Console.WriteLine($"Max non-overlapping routes of empty list: {result}"); // 0

            // test case 3
            var NonOverlappingRoutesOnlyOne = new List<(int start, int end)> {
                (1, 10), (2, 8), (3, 6), (4, 5)
            };
            result = GetMaxNonOverlappingRoutes(NonOverlappingRoutesOnlyOne);
            Console.WriteLine($"Max non-overlapping routes of overlapping routes: {result}"); // 1

            // test case 4
            var adjacentRoutes = new List<(int start, int end)>
            {
                (1, 2), (2, 3), (4, 5), (5, 9)
            };
            result = GetMaxNonOverlappingRoutes(adjacentRoutes);
            Console.WriteLine($"Max non-overlapping routes of adjacent routes: {result}"); // 4

            // test case 5
            var incorrectRoutes = new List<(int start, int end)>
            {
                (1, 2), (3, 2), (4, 5), (5, 9)
            };
            result = GetMaxNonOverlappingRoutes(incorrectRoutes);
            Console.WriteLine($"Max non-overlapping routes of inccorect routes: {result}"); // -1
        }

        public static int GetMaxNonOverlappingRoutes(List<(int start, int end)> routes)
        {
            if (routes == null || !routes.Any()) return 0;

            if (Validate(routes)) return -1;

            var sorted = routes.OrderBy(x => x.end).ToList();

            var lastRouteEnd = sorted[0].end;

            int maxRoutesCount = 1;

            for (int i = 1; i < routes.Count; i++)
            {
                var currentRoute = routes[i];

                if (currentRoute.start >= lastRouteEnd)
                {
                    maxRoutesCount++;
                    lastRouteEnd = currentRoute.end;
                }
            }

            return maxRoutesCount;
        }

        // Validate inputs
        public static bool Validate(List<(int start, int end)> routes)
        {
            var invalid = false;
            foreach (var route in routes)
            {
                if (route.start > route.end)
                {
                    Console.WriteLine("Routes have incorrect order of start and end");
                    invalid = true;
                }
            }

            return invalid;
        }
    }
}
