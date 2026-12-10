using System.Collections;

namespace Common.Search;

public static class Search
{
	public static SearchBuilder<T, T> StartWith<T>(T start) where T : notnull
	{
		return new SearchBuilder<T, T>([start], x => x);
	}
	public static SearchBuilder<T, T> StartWithMany<T>(IEnumerable<T> start) where T : notnull
	{
		return new SearchBuilder<T, T>(start, x => x);
	}
}

public class Search<T, TKey>(IEnumerable<T> start, IAdjacency<T> adjacency, Func<T, TKey> keyFunction)
	: IEnumerable<Path<T>> where TKey : notnull where T : notnull
{
	public IEnumerable<Path<T>> WithoutRelaxation()
	{
		var queue = new PriorityQueue<Path<T>, int>();
		foreach (var t in start) 
			queue.Enqueue(new Path<T>(L.Singleton(new PathItem<T>(t, 0))), 0);
		while (true)
		{
			if (queue.Count == 0)
				yield break;

			var currentPath = queue.Dequeue();

			yield return currentPath;

			var adjacent = adjacency.GetAdjacent(currentPath.HeadItem);
			foreach (var (next, nextDistance) in adjacent)
			{
				queue.Enqueue(new Path<T>(currentPath.PathList.Prepend(new PathItem<T>(next, currentPath.Len + nextDistance))),
					currentPath.Len + nextDistance);
			}
		}
	}

	public IEnumerable<(T node, List<Path<T>> paths)> AllShortestPaths()
	{
		var foundPaths = new Dictionary<TKey, List<Path<T>>>();
		var queue = new PriorityQueue<(T, int), int>();
		foreach (var t in start)
		{
			foundPaths[keyFunction(t)] = [new Path<T>(L.Singleton(new PathItem<T>(t, 0)))];
			queue.Enqueue((t, 0), 0);
		}

		while (true)
		{
			if (queue.Count == 0)
				yield break;

			var (current, currentDist) = queue.Dequeue();

			var currentPaths = foundPaths[keyFunction(current)];
			if (currentDist > currentPaths[0].Len)
				continue;

			yield return (currentPaths[0].HeadItem, currentPaths);

			var adjacent = adjacency.GetAdjacent(current);
			foreach (var (next, nextDistance) in adjacent)
			{
				if (foundPaths.TryGetValue(keyFunction(next), out var previouslyFoundNextPaths))
				{
					var foundLen = previouslyFoundNextPaths[0].Len;
					if (foundLen > nextDistance + currentDist)
					{
						foundPaths[keyFunction(next)] = foundPaths[keyFunction(current)].Select(currentPath =>
							new Path<T>(currentPath.PathList.Prepend(new PathItem<T>(next, nextDistance + currentDist)))).ToList();
						queue.Enqueue((next, nextDistance + currentDist), nextDistance + currentDist);
					}
					else if (foundLen == nextDistance + currentDist)
					{
						foundPaths[keyFunction(next)].AddRange(foundPaths[keyFunction(current)].Select(currentPath =>
							new Path<T>(currentPath.PathList.Prepend(new PathItem<T>(next, nextDistance + currentDist)))));
					}
				}
				else
				{
					foundPaths[keyFunction(next)] = foundPaths[keyFunction(current)].Select(currentPath =>
						new Path<T>(currentPath.PathList.Prepend(new PathItem<T>(next, nextDistance + currentDist)))).ToList();
					queue.Enqueue((next, nextDistance + currentDist), nextDistance + currentDist);
				}
			}
		}
	}

	public IEnumerable<Path<T>> WithHeuristic(Func<T, int> heuristic)
	{
		var foundPaths = new Dictionary<TKey, Path<T>>();
		var queue = new PriorityQueue<(T, int), int>();
		foreach (var t in start)
		{
			foundPaths[keyFunction(t)] = new Path<T>(L.Singleton(new PathItem<T>(t, 0)));
			queue.Enqueue((t, 0), 0);
		}

		while (true)
		{
			if (queue.Count == 0)
				yield break;

			var (current, currentDist) = queue.Dequeue();

			var currentPath = foundPaths[keyFunction(current)];
			if (currentDist > currentPath.Len)
				continue;

			yield return foundPaths[keyFunction(current)];

			var adjacent = adjacency.GetAdjacent(current);
			foreach (var (next, nextDistance) in adjacent)
			{
				if (!foundPaths.TryGetValue(keyFunction(next), out var previouslyFoundNextPath)
				    || previouslyFoundNextPath.Len > nextDistance + currentDist)
				{
					foundPaths[keyFunction(next)] =
						new Path<T>(currentPath.PathList.Prepend(new PathItem<T>(next, nextDistance + currentDist)));
					queue.Enqueue((next, nextDistance + currentDist), nextDistance + currentDist + heuristic(next));
				}
			}
		}
	}
	
	public IEnumerator<Path<T>> GetEnumerator()
	{
		var foundPaths = new Dictionary<TKey, Path<T>>();
		var queue = new PriorityQueue<(T, int), int>();
		foreach (var t in start)
		{
			foundPaths[keyFunction(t)] = new Path<T>(L.Singleton(new PathItem<T>(t, 0)));
			queue.Enqueue((t, 0), 0);
		}

		while (true)
		{
			if (queue.Count == 0)
				yield break;

			var (current, currentDist) = queue.Dequeue();

			var currentPath = foundPaths[keyFunction(current)];
			if (currentDist > currentPath.Len)
				continue;

			yield return foundPaths[keyFunction(current)];

			var adjacent = adjacency.GetAdjacent(current);
			foreach (var (next, nextDistance) in adjacent)
			{
				if (!foundPaths.TryGetValue(keyFunction(next), out var previouslyFoundNextPath)
				    || previouslyFoundNextPath.Len > nextDistance + currentDist)
				{
					foundPaths[keyFunction(next)] =
						new Path<T>(currentPath.PathList.Prepend(new PathItem<T>(next, nextDistance + currentDist)));
					queue.Enqueue((next, nextDistance + currentDist), nextDistance + currentDist);
				}
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}