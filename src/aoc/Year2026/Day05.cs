using Common.Search;

namespace aoc.Year2026;

internal partial class Day05
{
	public delegate int Button(int display);

	private Func<int, Button> append = a => display => display * 10 + a;
	private Func<int, Button> multiply = a => display => display * a;
	private Func<int, Button> divide = a => display => display / a;
	private Func<char, char, Button> replace = (a,b) => display => int.Parse(display.ToString().Replace(a, b));
	private Button oct = display => int.Parse(Convert.ToString(display, 8));
	private Button bksp = display => display / 10;

	private readonly Example example = new("[9] [*9] [/2] [1->9] [oct] [bksp]");
	
	public Button[] Parse(string input)
	{
		var appendParser = Numerics.IntegerInt32.Select(a => append(a));
		var multiplyParser = Template.Matching<int>($"*{Numerics.IntegerInt32}")
			.Select(x => multiply(x));
		var divideParser = Template.Matching<int>($"/{Numerics.IntegerInt32}")
			.Select(x => divide(x));
		var replaceParser = Template.Matching<char, char>($"{Character.Digit}->{Character.Digit}")
			.Select(x => replace(x.Item1, x.Item2));
		var octParser = Span.EqualTo("oct").Select(_ => oct);
		var bkspParser = Span.EqualTo("bksp").Select(_ => bksp);
		var buttonParser = replaceParser
			.Try()
			.Or(appendParser)
			.Or(multiplyParser)
			.Or(divideParser)
			.Or(octParser)
			.Or(bkspParser);

		var parser = Template.Matching<Button>($"[{buttonParser}]").ManyDelimitedBySpaces();
		return parser.Parse(input);
	}
	internal partial class Part1
	{
		public Part1()
		{
			Expect(example, 4268);
		}

		public int Solve(Button[] input)
		{
			return Dijkstra.StartWith((display: 0, pressed: 0))
				.WithAdjacency(state =>
				{
					if (state.pressed == 3)
						return [];
					return input.Select(button => (button(state.display), state.pressed + 1));
				})
				.Items()
				.Select(state => state.display)
				.Distinct()
				.Sum();
		}
	}

	internal partial class Part2
	{
		public Part2()
		{
			Expect(example, 35332647);
		}

		public int Solve(Button[] input)
		{
			return Dijkstra.StartWith(0)
				.WithAdjacency(display =>
				{
					return input.Choose(button => button(display) is var newDisplay && newDisplay <= 9999
						? Maybe.Some(newDisplay).Wrap()
						: Maybe.None);
				})
				.Items()
				.Sum();
		}
	}
}
