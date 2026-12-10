using System.Collections.Immutable;
using Common.Search;
using mazharenko.AoCAgent.Generator;

namespace aoc.Year2026;

internal partial class Day10
{
	private readonly Example example = new(
		"""
		###################
		#@#...#@....#@....#
		#.#.#.#.###.#.#####
		#...#.#.#.#.#.#...#
		#.#####.#.#.#.#.#.#
		#....S#...#S#...#S#
		###################
		""");
		
	private readonly Example example2 = new(
		"""
		#########################
		#@..#.#@....#@..#.#@....#
		#.###.#.#####.#.#.#####.#
		#.....#.#...#.#.#.#.#...#
		#####.#.#.###.###.#.#.###
		#....S#....S#....S#....S#
		#########################
		""");
	
	private readonly Example example3 = new(
		"""
		#########################
		#@..#...#@....#.#@......#
		#.#.#.#.#.#####.#.#.#####
		#.#...#.#.#.....#.#.....#
		#.#######.#.###.#.#####.#
		#...#...#.#...#.#.#...#.#
		#.#.#.###.###.#.#.###.#.#
		#.#....S#.....#S#...#..S#
		#########################
		""");
	
	public M<char>[] Parse(string input)
	{
		return Character.AnyChar.Map().Blocks().Parse(input);
	}
			
	internal partial class Part1
	{
		public Part1()
		{
			Expect(example, 28);
			Expect(example2, 36);
			Expect(example3, 48);
		}

		public long Solve(M<char>[] input) => input.Select(Solve).Aggregate((a, b) => a * b);

		private static long Solve(M<char> input)
		{
			var robots = input.Positions('@');

			var k = V.Create(0L, 0L);
			var kk = k.Area4();

			return robots.Select(robot =>
				Search.StartWith(robot)
					.WithAdjacency(input, p => p is not '#')
					.FindTarget(p => input[p] == 'S')
					.Len
			).Sum();
		}
	}

	internal partial class Part2
	{
		public Part2()
		{
			Expect(example, 21);
			Expect(example2, 16);
			Expect(example3, 34);
		}
		
		public long Solve(M<char>[] input) => input.Select(Solve).Aggregate((a, b) => a * b);

		private static long Solve(M<char> input)
		{
			var robots = input.Positions('@');
			var shelters = input.Positions('S');

			var toShelter = Search.StartWithMany(shelters)
				.WithAdjacency(input, p => p is not '#')
				.ToDictionary(p => p.HeadItem, p => p.Len);

			return Search.StartWith(L.Create([.. robots]))
				.WithAdjacency(state =>
					Directions.All4().Select(d =>
						L.Create([.. state.Select(p => input[p + d] is not '#' ? p + d : p)])
					)
				)
				.WithHeuristic(state => state.Max(p => toShelter[p]))
				.FindTarget(p => p.All(pp => input[pp] == 'S'))
				.Len;
		}
	}
}
