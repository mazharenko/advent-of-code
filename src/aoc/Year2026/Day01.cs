namespace aoc.Year2026;

internal partial class Day01
{
	private readonly Example example = new(
		"""
		57
		57
		55
		57
		76
		78
		57
		45
		43
		78
		43
		76
		43
		78
		57
		45
		57
		76
		43
		43
		76
		""");
	

	public int[] Parse(string input)
	{
		return Numerics.IntegerInt32.Lines().Parse(input);
	}
	
	internal partial class Part1
	{
		public Part1()
		{
			Expect(example, 186276);
		}

		public int Solve(int[] input)
		{
			return input.GroupBy(id => id)
				.OrderByDescending(g => g.Count())
				.Select(g => g.Key)
				.Take(3)
				.Aggregate((x, y) => x * y);
		}
	}

	internal partial class Part2
	{
		public Part2()
		{
			Expect(example, 193050);
		}

		public int Solve(int[] input)
		{
			return input.GroupBy(id => id)
				.OrderBy(g => g.Count())
				.Select(g => g.Key)
				.Take(3)
				.Aggregate((x, y) => x * y);
		}
	}
}
