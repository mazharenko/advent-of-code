using MoreLinq;

namespace aoc.Year2026;

internal partial class Day03
{
	public ISet<V<int>> Parse(string input)
	{
		return Character.AnyChar.Map().Parse(input)
			.ToEnumerable()
			.Choose(x => x.element switch
			{
				'#' => Maybe.Some(x.point).Wrap(),
				_ => Maybe.None
			})
			.ToHashSet();
	}
	
	internal partial class Part1
	{
		private readonly Example example = new(
			"""
			#..#
			.##.
			.##.
			#..#
			""", 2);

		private readonly Example example2 = new(
			"""
			#.#.#
			.....
			#.#.#
			.....
			#.#.#
			""", 5);

		private readonly Example example3 = new(
			"""
			#...#..
			.......
			..#...#
			.......
			#...#..
			.......
			..#...#
			""", 2);


		public long Solve(ISet<V<int>> input)
		{
			var allTopSideCandidates =
				input.Cartesian(input, (a, b) => (a, b))
					// only these to avoid duplicates
					// A → . . . B
					.Where(x => (x.b - x.a).Dir() == Directions.Right)
					.ToList();

			return allTopSideCandidates
				.Count(x =>
					input.Contains((x.b - x.a).RotateCw() + x.a)
					&& input.Contains((x.b - x.a).RotateCw() + x.b));
		}
	}

	internal partial class Part2
	{
		private readonly Example example = new(
			"""
			#..#..#
			.......
			.......
			#..#..#
			.......
			.......
			#..#..#
			""", 6);
		
		public int Solve(ISet<V<int>> input)
		{
			var allTopSideCandidates =
				input.Cartesian(input, (a, b) => (a, b))
					// only these to avoid duplicates
					// A → . . B
					// or
					// . ↗ . . B
					// A . . . .
					.Where(x =>
					{
						var d = (x.b - x.a).Dir();
						return d == Directions.NE ||
						       d == Directions.E;
					})
					.ToList();

			return allTopSideCandidates
				.Count(x =>
					input.Contains((x.b - x.a).RotateCw() + x.a)
					&& input.Contains((x.b - x.a).RotateCw() + x.b));
		}
	}
}
