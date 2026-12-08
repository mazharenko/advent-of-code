using mazharenko.AoCAgent.Generator;

namespace aoc.Year2026;

internal partial class Day08
{
	private readonly Example example = new(
		"""
		Seed: abcde
		Password start: 60
		Password length: 8
		""");
	
	public (string seed, long start, int length) Parse(string input)
	{
		return Template.Matching<string>($"Seed: {Character.Letter.Many().Text()}")
			.ThenLine(Template.Matching<long>($"Password start: {Numerics.IntegerInt64}"))
			.ThenLine(Template.Matching<int>($"Password length: {Numerics.IntegerInt32}"))
			.Select(x => { 
				var ((seed, start), length) = x;
				return (seed, start, length);
			})
			.Parse(input);
	}

	private static char GetChar(string seed, long pos)
	{
		while (pos >= seed.Length)
		{
			var posAfterSeed = pos - seed.Length;
			var round = 1L;
			var roundStart = 0L;
			// round length == round
			while (roundStart + round <= posAfterSeed) {
				roundStart += round;
				round++;
			}
			var indexWithinRound = posAfterSeed - roundStart;
			// abcd                 // seed
			// 0123                 // indexes in seed
			// 0,                   // round 1
			// 2, 1                 // round 2
			// 4, 3, 2              // round 3
			// 6, 5, 4, 3           // round 4
			// 8 ...                // etc
			// ^ The first column grows by two.
			var firstCharacterComesFrom = (round - 1) * 2;
			pos = firstCharacterComesFrom - indexWithinRound;
		}
			
		return seed[(int)pos];
	}

	internal partial class Part1
	{
		public Part1()
		{
			Expect(example, "dceacbed");
		}

		public string Solve((string seed, long start, int length) input)
		{
			var start = input.start  - 1;
			var res = "";
			for (var i = 0; i < input.length; i++) 
				res += GetChar(input.seed, start + i);

			return res;
		}
	}

	[BypassNoExamples]
	internal partial class Part2
	{
		public Part2()
		{
			Expect(example, "edebcaac");
		}
		
		public string Solve((string seed, long start, int length) input)
		{
			var start = input.start + 100000000000000L - 1;
			var res = "";
			for (var i = 0; i < input.length; i++) 
				res += GetChar(input.seed, start + i);

			return res;
		}
	}
}
