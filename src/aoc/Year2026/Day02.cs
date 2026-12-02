using System.Collections.Immutable;

namespace aoc.Year2026;

internal partial class Day02
{
	public char[] Parse(string input)
	{
		return Character.Letter.Many().Parse(input);
	}

	private static readonly char[] Pattern = "roygbv".ToCharArray();
	
	private record Waypoint(int Position, char Color)
	{
		private readonly int patternPosition = Position % Pattern.Length;
		public static readonly Waypoint Initial = new(0, Pattern[0]);

		public Waypoint Travel(int distance)
		{
			return new Waypoint(Position + distance, Pattern[(Position + distance) % Pattern.Length]);
		}

		public Waypoint Travel(char command)
		{
			var commandIndex = Pattern.IndexOf(command);
			if (commandIndex > patternPosition)
				return Travel(commandIndex - patternPosition);
			return Travel(Pattern.Length + commandIndex - patternPosition);
		}
	}

	internal partial class Part1
	{
		// ReSharper disable InconsistentNaming
		private readonly Example example_roygbv = new( "roygbv", 11);
		private readonly Example example_vbgyor = new( "vbgyor", 30);
		private readonly Example example_vvvvvv = new( "vvvvvv", 35);
		// ReSharper restore InconsistentNaming

		public int Solve(char[] program)
		{
			var init = Waypoint.Initial;
			var result = program.Aggregate(init, (x, command) => x.Travel(command));
			return result.Position;
		}
	}

	internal partial class Part2
	{
		// ReSharper disable InconsistentNaming
		private readonly Example example_rybryb = new( "rybryb", 32);
		private readonly Example example_groovyyoyo = new( "groovyyoyo", 55);
		// ReSharper restore InconsistentNaming

		
		public int Solve(char[] program)
		{
			var init = Waypoint.Initial;

			var reorderedProgram =
				program.OrderByDescending(x => (Pattern.IndexOf(x) - 1).EuclideanRemainder(Pattern.Length)).ToArray();			
			
			var result = reorderedProgram.Aggregate(init, (x, command) => x.Travel(command));
			return result.Position;
			
		}
	}
}
