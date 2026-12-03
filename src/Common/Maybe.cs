namespace Common;

public record None;

public record Some<T>(T Value)
{
	public static implicit operator Some<T>(T value) => new(value);

	public Maybe<T> Wrap() => new(this);
}

public union Maybe<T>(None, Some<T>) : IEquatable<Maybe<T>>
{
	public static implicit operator Maybe<T>(T value) => new Some<T>(value);
	public bool Equals(Maybe<T> other)
	{
		return (this, other) switch
		{
			(None, None) => true,
			(Some<T> thisSome, Some<T> otherSome) => thisSome.Equals(otherSome),
			_ => false
		};
	}

	public override bool Equals(object? obj)
	{
		return obj is Maybe<T> other && Equals(other);
	}

	public override int GetHashCode()
	{
		return Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(Maybe<T> left, Maybe<T> right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(Maybe<T> left, Maybe<T> right)
	{
		return !left.Equals(right);
	}
}

public struct Maybe
{
	public static None None { get; } = new();

	public static Some<T> Some<T>(T value) => new(value);
}