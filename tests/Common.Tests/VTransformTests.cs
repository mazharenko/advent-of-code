namespace Common.Tests;

public class VTransformTests
{
	[Test]
	public void RotateVector_Cw()
	{
		var input = V.Create(2, 3);
		var result = input * VTransform.RotateCw;
		result.Should().Be(V.Create(3, -2));
	}

	[Test]
	public void RotateVector_Ccw()
	{
		var input = V.Create(2, 3);
		var result = input * VTransform.RotateCcw;
		result.Should().Be(V.Create(-3, 2));
	}

	[Test]
	public void RotateVector_180()
	{
		var input = V.Create(2, 3);
		var result = input * VTransform.Rotate180;
		result.Should().Be(V.Create(-2, -3));
	}

	[Test]
	public void FlipVector_X()
	{
		var input = V.Create(2, 3);
		var result = input * VTransform.FlipX;
		result.Should().Be(V.Create(-2, 3));
	}

	[Test]
	public void FlipVector_Y()
	{
		var input = V.Create(2, 3);
		var result = input * VTransform.FlipY;
		result.Should().Be(V.Create(2, -3));
	}

	[Test]
	public void ReflectVector_Diagonal()
	{
		var input = V.Create(2, 3);
		var result = input * VTransform.ReflectDiagonal;
		result.Should().Be(V.Create(3, 2));
	}

	[Test]
	public void ReflectVector_AntiDiagonal()
	{
		var input = V.Create(2, 3);
		var result = input * VTransform.ReflectAntiDiagonal;
		result.Should().Be(V.Create(-3, -2));
	}

	[Test]
	public void RotateMap_Cw()
	{
		var source = M.Create(new[,]
		{
			{ 0, 1, 2 },
			{ 3, 4, 5 },
		});
		var result = source.Transform(VTransform.RotateCw);
		result.Should().Be(M.Create(new[,]
		{
			{ 3, 0 },
			{ 4, 1 },
			{ 5, 2 },
		}));
	}

	[Test]
	public void RotateMap_Ccw()
	{
		var source = M.Create(new[,]
		{
			{ 0, 1, 2 },
			{ 3, 4, 5 },
		});
		var result = source.Transform(VTransform.RotateCcw);
		result.Should().Be(M.Create(new[,]
		{
			{ 2, 5 },
			{ 1, 4 },
			{ 0, 3 },
		}));
	}

	[Test]
	public void RotateMap_180()
	{
		var source = M.Create(new[,]
		{
			{ 0, 1, 2 },
			{ 3, 4, 5 },
		});
		var result = source.Transform(VTransform.Rotate180);
		result.Should().Be(M.Create(new[,]
		{
			{ 5, 4, 3 },
			{ 2, 1, 0 },
		}));
	}

	[Test]
	public void RotateMap_Identity_IsUnchanged()
	{
		var source = M.Create(new[,]
		{
			{ 0, 1, 2 },
			{ 3, 4, 5 },
		});
		var result = source.Transform(VTransform.Identity);
		result.Should().Be(M.Create(new[,]
		{
			{ 0, 1, 2 },
			{ 3, 4, 5 },
		}));
	}

	[Test]
	public void FlipMap_X()
	{
		var source = M.Create(new[,]
		{
			{ 0, 1, 2 },
			{ 3, 4, 5 },
		});
		var result = source.Transform(VTransform.FlipX);
		result.Should().Be(M.Create(new[,]
		{
			{ 3, 4, 5 },
			{ 0, 1, 2 },
		}));
	}

	[Test]
	public void FlipMap_Y()
	{
		var source = M.Create(new[,]
		{
			{ 0, 1, 2 },
			{ 3, 4, 5 },
		});
		var result = source.Transform(VTransform.FlipY);
		result.Should().Be(M.Create(new[,]
		{
			{ 2, 1, 0 },
			{ 5, 4, 3 },
		}));
	}

	[Test]
	public void ReflectMap_Diagonal()
	{
		var source = M.Create(new[,]
		{
			{ 0, 1, 2 },
			{ 3, 4, 5 },
		});
		var result = source.Transform(VTransform.ReflectDiagonal);
		result.Should().Be(M.Create(new[,]
		{
			{ 0, 3 },
			{ 1, 4 },
			{ 2, 5 },
		}));
	}

	[Test]
	public void ReflectMap_AntiDiagonal()
	{
		var source = M.Create(new[,]
		{
			{ 0, 1, 2 },
			{ 3, 4, 5 },
		});
		var result = source.Transform(VTransform.ReflectAntiDiagonal);
		result.Should().Be(M.Create(new[,]
		{
			{ 5, 2 },
			{ 4, 1 },
			{ 3, 0 },
		}));
	}
}
