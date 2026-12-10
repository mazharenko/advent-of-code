using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text;
using MoreLinq;

namespace Common;

public class M<T>(T[,] map) : IEquatable<M<T>>
{
	public int Height { get; } = map.GetLength(0);
	public int Width { get; } = map.GetLength(1);

	public IEnumerable<(V<int> point, T element)> ToEnumerable()
	{
		for (var i = 0; i < Height; i++)
		for (var j = 0; j < Width; j++)
			yield return (V.Create(i, j), map[i, j]);
	}

	public IEnumerable<V<int>> Positions(Func<T, bool> elementCondition)
	{
		for (var i = 0; i < Height; i++)
		for (var j = 0; j < Width; j++)
			if (elementCondition(map[i, j]))
				yield return V.Create(i, j);
	}
	
	public IEnumerable<V<int>> Positions(T element)
	{
		return Positions(i => Equals(element, i));
	}

	public T this[V<int> p]
	{
		get => map[p.X, p.Y];
		set => map[p.X, p.Y] = value;
	}

	public T this[int x, int y]
	{
		get => map[x, y];
		set => map[x, y] = value;
	}

	public M<T> this[Range xRange, Range yRange]
	{
		get
		{
			var (xStart, xLength) = GetSafeRange(xRange, Height);
			var (yStart, yLength) = GetSafeRange(yRange, Width);
			
			if (xLength == 0 || yLength == 0)
				return new M<T>(new T[0, 0]);
			
			var slice = new T[xLength, yLength];
			for (var i = 0; i < xLength; i++)
				for (var j = 0; j < yLength; j++)
					slice[i, j] = map[xStart + i, yStart + j];
			return new M<T>(slice);
		}
	}

	private static (int start, int length) GetSafeRange(Range range, int dimension)
	{
		var start = range.Start.GetOffset(dimension);
		var end = range.End.GetOffset(dimension);
		
		var clampedStart = Math.Max(start, 0);
		var clampedEnd = Math.Min(end, dimension);
		
		var length = Math.Max(clampedEnd - clampedStart, 0);
		return (clampedStart, length);
	}

	public T[] this[Range xRange, int y]
	{
		get
		{
			if (y < 0 || y >= Width)
				return [];
			
			var (xStart, xLength) = GetSafeRange(xRange, Height);
			
			if (xLength == 0)
				return [];
			
			var slice = new T[xLength];
			for (var i = 0; i < xLength; i++)
				slice[i] = this[xStart + i, y];
			return slice;
		}
	}

	public T[] this[int x, Range yRange]
	{
		get {
			if (x < 0 || x >= Height)
				return [];
			
			var (yStart, yLength) = GetSafeRange(yRange, Width);
			
			if (yLength == 0)
				return [];
			
			var slice = new T[yLength];
			for (var i = 0; i < yLength; i++)
				slice[i] = this[x, yStart + i];
			return slice;
		}
	}

	public M<T> Transpose()
	{
		return M.Init(Width, Height, (i, j) => this[j, i]);
	}

	public Maybe<T> TryAt(V<int> point)
	{
		if (TryAt(point, out var result))
			return result;
		return Maybe.None;
	}

	public bool TryAt(V<int> point, [MaybeNullWhen(false)] out T element)
	{
		if (point.X < 0 || point.X >= Height
		                || point.Y < 0 || point.Y >= Width)
		{
			element = default;
			return false;
		}

		element = this[point.X, point.Y];
		return true;
	}

	public bool Equals(M<T>? other)
	{
		if (other is null) return false;
		if (ReferenceEquals(this, other)) return true;
		if (Height != other.Height || Width != other.Width) return false;

		for (var i = 0; i < Height; i++)
		for (var j = 0; j < Width; j++)
		{
			if (!EqualityComparer<T>.Default.Equals(this[i, j], other[i, j]))
				return false;
		}

		return true;
	}

	public override bool Equals(object? obj) => Equals(obj as M<T>);

	public override int GetHashCode()
	{
		var hash = new HashCode();
		hash.Add(Height);
		hash.Add(Width);
		for (var i = 0; i < Height; i++)
		for (var j = 0; j < Width; j++)
			hash.Add(this[i, j]);
		return hash.ToHashCode();
	}

	public override string ToString()
	{
		if (Height == 0 || Width == 0)
			return $"M<{typeof(T).Name}>[{Height}x{Width}]";

		var cellWidths = new int[Width];
		for (var j = 0; j < Width; j++)
		{
			var max = 0;
			for (var i = 0; i < Height; i++)
				max = Math.Max(max, (this[i, j]?.ToString() ?? "").Length);
			cellWidths[j] = max;
		}

		var sb = new StringBuilder();
		sb.AppendLine($"M<{typeof(T).Name}>[{Height}x{Width}]");
		for (var i = 0; i < Height; i++)
		{
			sb.Append("  ");
			for (var j = 0; j < Width; j++)
			{
				var s = this[i, j]?.ToString() ?? "";
				sb.Append(j == 0 ? s.PadRight(cellWidths[j]) : " ".PadRight(cellWidths[j] - s.Length + 1) + s);
			}

			if (i < Height - 1) sb.AppendLine();
		}

		return sb.ToString();
	}
}

public static class M
{
	public static M<T> Create<T>(T[,] map) => new(map);

	public static M<T> Init<T>(int height, int width, Func<int, int, T> initializer)
	{
		var map = new T[height, width];

		for (var i = 0; i < height; i++)
		for (var j = 0; j < width; j++)
			map[i, j] = initializer(i, j);

		return Create(map);
	}

	public static M<T> Init<T>(int height, int width, Func<V<int>, T> initializer) 
		=> Init(height, width, (i, j) => initializer(V.Create(i, j)));

	public static M<T> FromJagged<T>(T[][] jagged)
	{
		if (jagged.Length == 0)
			return Create(new T[0, 0]);
		var map = new T[jagged.Length, jagged[0].Length];
		for (var i = 0; i < map.GetLength(0); i++)
		for (var j = 0; j < map.GetLength(1); j++)
			map[i, j] = jagged[i][j];
		return Create(map);
	}

	public static M<U> Map<U, T>(this M<T> source, Func<V<int>, T, U> mapper)
	{
		return Init(source.Height, source.Width, p => mapper(p, source[p]));
	}

	public static void Iter<T>(this M<T> source, Action<V<int>, T> action)
	{
		source.ToEnumerable().ForEach(x => action(x.point, x.element));
	}
	
	public static bool TrySet<T>(this M<T> source, V<int> point, T value)
	{
		if (source.Inside(point))
		{
			source[point.X, point.Y] = value;
			return true;
		}
		return false;
	}
	
	public static bool Inside<T>(this M<T> source, V<int> point) => source.TryAt(point, out _);


	public static bool CompareFromSafe<T>(this M<T> source, int iFrom, int jFrom, M<T> map2, Func<T, T, bool> comparator)
	{
		for (var i = 0; i < map2.Height; i++)
		for (var j = 0; j < map2.Width; j++)
		{
			if (source.Height <= i + iFrom) return false;
			if (source.Width <= j + jFrom) return false;

			if (!comparator(source[i + iFrom, j + jFrom], map2[i, j]))
				return false;
		}

		return true;
	}

	public static M<T> RotateCw<T>(this M<T> source)
		=> Init(source.Width, source.Height, p => source[source.Height - p.Y - 1, p.X]);

	public static M<T> RotateCcw<T>(this M<T> source)
		=> Init(source.Width, source.Height, p => source[p.Y, source.Width - p.X - 1]);

	public static M<T> Transform<T>(this M<T> source, M<int> matrix)
	{
		var corners = new[]
		{
			V.Create(0, 0),
			V.Create(source.Height - 1, 0),
			V.Create(0, source.Width - 1),
			V.Create(source.Height - 1, source.Width - 1),
		}.Select(c => c * matrix).ToArray();

		var minX = corners.Min(p => p.X);
		var minY = corners.Min(p => p.Y);
		var maxX = corners.Max(p => p.X);
		var maxY = corners.Max(p => p.Y);
		var shift = V.Create(minX, minY);

		var result = new M<T>(new T[maxX - minX + 1, maxY - minY + 1]);
		for (var x = 0; x < source.Height; x++)
		for (var y = 0; y < source.Width; y++)
		{
			var target = V.Create(x, y) * matrix - shift;
			result[target.X, target.Y] = source[x, y];
		}

		return result;
	}

	extension<T>(M<T> m) where T : INumber<T>
	{
		public static M<T> operator *(M<T> a, M<T> b)
		{
			if (a.Width != b.Height)
				throw new ArgumentException($"Cannot multiply matrices: left has {a.Width} columns but right has {b.Height} rows.", nameof(b));

			var result = new T[a.Height, b.Width];
			for (var i = 0; i < a.Height; i++)
			for (var j = 0; j < b.Width; j++)
			{
				var sum = T.Zero;
				for (var k = 0; k < a.Width; k++)
					sum += a[i, k] * b[k, j];
				result[i, j] = sum;
			}
			return new M<T>(result);
		}
	}
}