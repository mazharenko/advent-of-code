using Common.Search;
using mazharenko.AoCAgent.Generator;

namespace aoc.Year2026;

internal partial class Day06
{
	public (int, int[])[] Parse(string input)
	{
		return
			Template.Matching<int, int[]>($"{Numerics.IntegerInt32}-{Numerics.IntegerInt32.ManyDelimitedBy(Character.EqualTo(','))}")
				.Lines().Parse(input);
	}

	internal partial class Part1
	{
		private readonly Example example = new(
			"""
			7-8
			6-9,8
			1-4,6
			5-7,6,2
			9-2,4
			3-1
			8-3
			""", 6);

		public int Solve((int, int[])[] input)
		{
			var map = new Dictionary<int, HashSet<int>>();
			foreach (var (x, links) in input)
			foreach (var y in links)
			{
				if (map.TryGetValue(x, out var xlinks))
					xlinks.Add(y);
				else
					map[x] = [y];

				if (map.TryGetValue(y, out var ylinks))
					ylinks.Add(x);
				else
					map[y] = [x];
			}

			var corners = map.Keys.Where(x => map[x].Count == 2);

			return Search.StartWithMany(corners)
				.WithAdjacency(x => map[x])
				.Last()
				.HeadItem;
		}
	}

	[BypassNoExamples]
	internal partial class Part2
	{
		public string Solve((int p, int[] links)[] input)
		{
			var map = new Dictionary<int, HashSet<int>>();

			foreach (var (x, links) in input)
			foreach (var y in links)
			{
				if (map.TryGetValue(x, out var xlinks))
					xlinks.Add(y);
				else
					map[x] = [y];

				if (map.TryGetValue(y, out var ylinks))
					ylinks.Add(x);
				else
					map[y] = [x];
			}

			var randomCorner = map.Keys.FirstOrDefault(x => map[x].Count == 2);

			var anotherCornerPath =
				Search.StartWith(randomCorner)
					.WithAdjacency(x => map[x].Where(y => map[y].Count is 2 or 3))
					.FindTarget(x => map[x].Count == 2 && x != randomCorner)
					.PathList.Select(p => (id: p.Item, coordinate: V.Create(0, p.Len)))
					.ToList();

			var coords = Search.StartWithMany([.. anotherCornerPath])
				.WithKey(x => x.id)
				.WithAdjacency(x => map[x.id].Select(y => (y, x.coordinate + Directions.Down)))
				.ToDictionary(x => x.HeadItem.id, x => x.HeadItem.coordinate);

			var light1ToAdjust = V.Create(47, 30);
			var light2ToAdjust = V.Create(29, 59);
			var light3ToAdjust = V.Create(56, 35);

			var adjustTransform =
				VTransform.All
					.First(t =>
						(coords[1] - coords[2]) * t == light1ToAdjust - light2ToAdjust
						&& (coords[2] - coords[3]) * t == light2ToAdjust - light3ToAdjust
						&& (coords[3] - coords[1]) * t == light3ToAdjust - light1ToAdjust
					);

			var adjustShift = light1ToAdjust - coords[1] * adjustTransform;

			var adjusted2026 = coords[2026] * adjustTransform + adjustShift;
			return $"{adjusted2026.X},{adjusted2026.Y}";
		}
	}
}