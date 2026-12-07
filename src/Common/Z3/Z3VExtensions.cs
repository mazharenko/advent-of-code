using System.Runtime.CompilerServices;
using Common;

// ReSharper disable once CheckNamespace
namespace Microsoft.Z3;

public static class Z3VExtensions
{
	private static readonly ConditionalWeakTable<Context, TupleSort> Sorts = new();

	extension(Context ctx)
	{
		public TupleSort MkVSort() =>
			Sorts.GetValue(ctx, c => c.MkTupleSort(
				c.MkSymbol("V"),
				[c.MkSymbol("x"), c.MkSymbol("y")],
				[c.RealSort, c.RealSort]
			));

		public VExpr MkVConst(string name) =>
			new(ctx, (DatatypeExpr)ctx.MkConst(name, ctx.MkVSort()));

		public VExpr MkV(ArithExpr x, ArithExpr y) =>
			new(ctx, (DatatypeExpr)ctx.MkVSort().MkDecl.Apply(x, y));

		public VExpr MkV(V<int> v) => MkV(ctx, v.X, v.Y);
		public VExpr MkV(int x, int y) =>
			ctx.MkV(ctx.MkInt(x), ctx.MkInt(y));
	}
}