using System;
using System.Collections.Generic;
using System.Linq;

namespace TopologicalSort;

public static class TopologicalSortExtension
{
    private static bool None<T>(this IEnumerable<T> source) => !source.Any();

    public static IEnumerable<IEnumerable<T>> TopologicalSort<T>(this IEnumerable<T> set, Func<T, IEnumerable<T>> dependencies)
    {
        var unprocessed = new HashSet<T>(set);

        while (true)
        {
            // find all unprocessed items that have no dependencies to other unprocessed items
            var nodependencies = unprocessed.Where(x => unprocessed.Intersect(dependencies(x)).None()).ToList();
            // none found? -> we are done
            if (nodependencies.None()) break;
            // remove the found items from the unprocessed set and return them as a batch
            unprocessed.ExceptWith(nodependencies);
            yield return nodependencies;
        }

        if (unprocessed.Any()) throw new Exception($"Cyclic dependency");
    }
}
