namespace Common.Search;

public class SearchBuilder<T, TKey>(IEnumerable<T> start, Func<T, TKey> keyFunction) where T : notnull where TKey : notnull
{
	public SearchBuilder<T, TNewKey> WithKey<TNewKey>(Func<T, TNewKey> key) where TNewKey : notnull
	{
		return new SearchBuilder<T, TNewKey>(start, key);
	}
	
	public Search<T, TKey> WithAdjacency(Func<T, IEnumerable<(T newState, int weight)>> adjacency)
		=> WithAdjacency(new AdhocAdjacency<T>(adjacency));

	public Search<T, TKey> WithAdjacency(Func<T, IEnumerable<T>> adjacency)
		=> WithAdjacency(new AdhocAdjacency<T>(state => adjacency(state).Select(newState => (newState, 1))));

	public Search<T, TKey> WithAdjacency(IAdjacency<T> adjacency)
		=> new(start, adjacency, keyFunction);
	
}

public static class SearchBuilderMapExtensions
{
	public static Search<V<int>, TKey> WithAdjacency<TElement, TKey>(this SearchBuilder<V<int>, TKey> builder, M<TElement> map,
		Func<TElement, bool> condition) where TKey : notnull
	{
		return builder.WithAdjacency(state => state.Area4().Where(p => condition(map[p])));
	}
}

