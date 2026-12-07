using mazharenko.AoCAgent.Generator;
using Microsoft.Z3;
using Status = Microsoft.Z3.Status;

namespace aoc.Year2026;

internal partial class Day07
{
	public record At(V<int> Location);
	public record From(V<int> D, string FromId);
	public record Between(string AId, string BId);
	public union Instruction(At, From, Between);
	
	
	public (string id, Instruction)[] Parse(string input)
	{
		var id = Span.WithAll(char.IsLetter).Text();
		var at = Template.Matching<(string id, int x, int y)>(
			$"{id} is at {Numerics.IntegerInt32},{Numerics.IntegerInt32}"
		).Select(t => (t.id, new Instruction(new At(V.Create(t.x, t.y)))));
		var from = Template.Matching<(string id, int dx, int dy, string fromId)>(
			$"{id} is {Numerics.IntegerInt32},{Numerics.IntegerInt32} from {id}"
		).Select(t => (t.id, new Instruction(new From(V.Create(t.dx, t.dy), t.fromId))));
		var between = Template.Matching<(string id, string aId, string bId)>(
			$"{id} is between {id} and {id}"
		).Select(t => (t.id, new Instruction(new Between(t.aId, t.bId))));
			 
		var instruction = at.Try().Or(from.Try()).Or(between);

		return instruction.Lines().Parse(input);
	}

	private V<int> Solve((string id, Instruction)[] input, string targetId)
	{
		using var ctx = new Context();
		using var solver = ctx.MkSolver();

		foreach (var (id, instruction) in input)
		{
			var assert = ctx.MkVConst(id) == instruction! switch
			{
				At (var location) => ctx.MkV(location),
				From (var d, var fromId) => ctx.MkVConst(fromId) + d,
				Between (var aId, var bId) => (ctx.MkVConst(aId) + ctx.MkVConst(bId)) / 2,
			};
			solver.Assert(assert);
		}
		
		if (solver.Check() != Status.SATISFIABLE)
			throw new Exception("unsatisfiable");

		var target = (VExpr)solver.Model.Eval(ctx.MkVConst(targetId))!;
		return target.V;
	}

	internal partial class Part1
	{
		private readonly Example example = new(
			"""
			A is at 10606,13707
			B is +17,-161 from A
			C is -91,+60 from D
			E is at 10379,13888
			G is +0,-0 from H
			SHOVEL is between F and C
			F is at 9960,13817
			D is between E and B
			""", "10185,13797");

		public string Solve((string id, Instruction)[] input)
		{
			var shovel = Solve(input, "SHOVEL");
			return $"{shovel.X},{shovel.Y}";
		}
	}

	[BypassNoExamples]
	internal partial class Part2
	{
		public string Solve((string id, Instruction)[] input)
		{
			var shovel = Solve(input, "X");
			return $"{shovel.X},{shovel.Y}";
		}
	}
}
