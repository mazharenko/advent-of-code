using System.Numerics;

namespace Common;

public static class VTransform<T> where T : INumber<T>
{
	public static M<T> Identity =>
		M.FromJagged(
		[
			[T.One, T.Zero],
			[T.Zero, T.One],
		]);

	public static M<T> RotateCw =>
		M.FromJagged(
		[
			[T.Zero, -T.One],
			[T.One, T.Zero],
		]);

	public static M<T> Rotate180 => RotateCw * RotateCw;
	public static M<T> RotateCcw => Rotate180 * RotateCw;

	public static M<T> FlipX =>
		M.FromJagged(
		[
			[-T.One, T.Zero],
			[T.Zero, T.One],
		]);

	public static M<T> FlipY => FlipX * Rotate180;
	public static M<T> ReflectDiagonal => FlipX * RotateCw;
	public static M<T> ReflectAntiDiagonal => FlipX * RotateCcw;

	public static M<T>[] All =>
		[Identity, RotateCw, Rotate180, RotateCcw, FlipX, FlipY, ReflectDiagonal, ReflectAntiDiagonal];
}

public static class VTransform
{
	public static M<int> Identity => VTransform<int>.Identity;
	public static M<int> RotateCw => VTransform<int>.RotateCw;
	public static M<int> Rotate180 => VTransform<int>.Rotate180;
	public static M<int> RotateCcw => VTransform<int>.RotateCcw;

	public static M<int> FlipX => VTransform<int>.FlipX;
	public static M<int> FlipY => VTransform<int>.FlipY;
	public static M<int> ReflectDiagonal => VTransform<int>.ReflectDiagonal;
	public static M<int> ReflectAntiDiagonal => VTransform<int>.ReflectAntiDiagonal;

	public static M<int>[] All => VTransform<int>.All;
}
