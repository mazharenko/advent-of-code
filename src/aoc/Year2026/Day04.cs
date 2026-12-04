//using MoreLinq;

namespace aoc.Year2026;

internal partial class Day04
{
	
	public char[][] Parse(string input)
	{
		return Character.AnyChar.Many().Lines().Parse(input);
	}

	private bool AllMatch(char[][] patterns)
	{
		return patterns.SelectMany(p => p.Index())
			.Where(x => x.Item is not '?')
			.GroupBy(x => x.Index, x => x.Item)
			.All(x => x.Distinct().Count() == 1);
	}

	private int FindMinInstruction(char[] barcode)
	{
		return Enumerable.Range(1, barcode.Length)
			.First(len => AllMatch([.. barcode.Chunk(len)]));
	}
	
	internal partial class Part1
	{
		private readonly Example example = new(
			"""
			rgbrgbrgbr
			?rv
			o??v???y
			??bg?v??
			??b?????
			???
			""", 16);

		public int Solve(char[][] input)
		{
			return input.Sum(FindMinInstruction);
		}
	}

	internal partial class Part2
	{
		private readonly Example example = new(
			"""
			rro??
			?g
			?g???
			??r?????
			??g?
			??
			yy?v?o
			???v
			b?g??
			?y??v?or
			????r?o
			??
			?????
			?r??v?r
			""", 16);

		public int Solve(char[][] input)
		{
			return FindMinInstruction(input.SelectMany(line => line).ToArray());
		}
	}
}
