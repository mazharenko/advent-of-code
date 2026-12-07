using Common;

// ReSharper disable once CheckNamespace
namespace Microsoft.Z3;

public readonly struct VExpr
{
	private DatatypeExpr Expr { get; }
	private readonly Context ctx;

	public VExpr(Context ctx, DatatypeExpr expr)
	{
		this.ctx = ctx;
		Expr = expr;
	}

	public ArithExpr X => (ArithExpr)ctx.MkVSort().FieldDecls[0].Apply(Expr);
	public ArithExpr Y => (ArithExpr)ctx.MkVSort().FieldDecls[1].Apply(Expr);

	public static implicit operator DatatypeExpr(VExpr v) => v.Expr;
	public static explicit operator VExpr(DatatypeExpr expr) => new(expr.Context, expr);
	
	public static VExpr operator +(VExpr a, VExpr b) =>
		a.ctx.MkV(a.ctx.MkAdd(a.X, b.X), a.ctx.MkAdd(a.Y, b.Y));
	public static VExpr operator +(VExpr a, V<int> b) => a + a.ctx.MkV(b);

	public static VExpr operator *(VExpr a, ArithExpr s) =>
		a.ctx.MkV(a.ctx.MkMul(a.X, s), a.ctx.MkMul(a.Y, s));
	public static VExpr operator *(VExpr a, int s) => a * a.ctx.MkInt(s);
	
	public static VExpr operator /(VExpr a, ArithExpr s) =>
		a.ctx.MkV(a.ctx.MkDiv(a.X, s), a.ctx.MkDiv(a.Y, s));
	public static VExpr operator /(VExpr a, int s) => a / a.ctx.MkInt(s);

	public static BoolExpr operator ==(VExpr a, VExpr b) => a.ctx.MkEq(a.Expr, b.Expr);
	public static BoolExpr operator ==(VExpr a, V<int> b) => a == a.ctx.MkV(b);
	public static BoolExpr operator !=(VExpr a, VExpr b) => a.ctx.MkNot(a.ctx.MkEq(a.Expr, b.Expr));
	public static BoolExpr operator !=(VExpr a, V<int> b) => a != a.ctx.MkV(b);

	public override bool Equals(object? obj) => obj is VExpr other && Expr.Equals(other.Expr);
	public override int GetHashCode() => Expr.GetHashCode();

	public V<double> VRat => Common.V.Create(((RatNum)Expr.Args[0]).Double,
		((RatNum)Expr.Args[1]).Double);

	public V<int> V 
	{
		get
		{
			var x = (RatNum)Expr.Args[0];
			var y = (RatNum)Expr.Args[1];
			if (x.Denominator.Int != 1)
				throw new InvalidOperationException($"x is {x}, cannot cast to integer");
			if (y.Denominator.Int != 1) 
				throw new InvalidOperationException($"y is {y}, cannot cast to integer");
			return Common.V.Create(x.Numerator.Int / x.Denominator.Int, y.Numerator.Int / y.Denominator.Int);
		}
	}
}