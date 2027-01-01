
namespace Common.Tests;

public class MTests
{
	private static readonly M<int> Sample = M.Create(new[,]
	{
		{ 0, 1, 2 },
		{ 3, 4, 5 },
		{ 6, 7, 8 },
	});

	[Test]
	public void Slice_2DRange_ValidRange_ReturnsCorrectSubMap()
	{
		// Arrange
		var map = Sample;

		// Act
		var slice = map[..2, 1..3];

		// Assert
		var expected = M.Create(new[,]
		{
			{ 1, 2 },
			{ 4, 5 }
		});
		slice.ShouldBe(expected);
	}

	[Test]
	public void Slice_2DRange_TopLeftCorner_ReturnsCorrectSubMap()
	{
		// Arrange
		var map = Sample;

		// Act
		var slice = map[..2, ..2];

		// Assert
		var expected = M.Create(new[,]
		{
			{ 0, 1 },
			{ 3, 4 }
		});
		slice.ShouldBe(expected);
	}

	[Test]
	public void Slice_2DRange_BottomRightCorner_ReturnsCorrectSubMap()
	{
		// Arrange
		var map = Sample;

		// Act
		var slice = map[^2.., ^2..];

		// Assert
		var expected = M.Create(new[,]
		{
			{ 4, 5 },
			{ 7, 8 }
		});
		slice.ShouldBe(expected);
	}

	[Test]
	public void Slice_2DRange_OutOfRangePositive_ClampedToBoundaries()
	{
		// Arrange
		var map = Sample;

		// Act - This should be F#-style safe and clamp to boundaries
		var slice = map[2..10, 2..10];

		// Assert - Should clamp to map boundaries
		var expected = M.Create(new[,]
		{
			{ 8 }
		});
		slice.ShouldBe(expected);
	}

	[Test]
	public void Slice_2DRange_OutOfRangeNegative_ClampedToBoundaries()
	{
		// Arrange
		var map = Sample;

		// Act - This should be F#-style safe and clamp to boundaries
		var slice = map[^10..^1, ^10..^1];

		// Assert - Should clamp to map boundaries
		var expected = M.Create(new[,]
		{
			{ 0, 1 },
			{ 3, 4 },
		});
		slice.ShouldBe(expected);
	}

	[Test]
	public void Slice_2DRange_CompletelyOutOfRange_ReturnsEmptyMap()
	{
		// Arrange
		var map = Sample;

		// Act - This should be F#-style safe and return empty map
		var slice = map[10..15, 10..15];

		// Assert - Should return empty map
		var expected = M.Create(new int[0, 0]);
		slice.ShouldBe(expected);
	}

	[Test]
	public void Slice_RowRange_ValidRange_ReturnsCorrectRowSlice()
	{
		// Arrange
		var map = Sample;

		// Act
		var rowSlice = map[1, 1..3];

		// Assert
		rowSlice.ShouldBe(new[] { 4, 5 });
	}

	[Test]
	public void Slice_RowRange_FromStartToEnd_ReturnsFullRow()
	{
		// Arrange
		var map = Sample;

		// Act
		var rowSlice = map[1, ..];

		// Assert
		rowSlice.ShouldBe(new[] { 3, 4, 5 });
	}

	[Test]
	public void Slice_RowRange_OutOfRange_ClampedToBoundaries()
	{
		// Arrange
		var map = Sample;

		// Act - This should be F#-style safe and clamp to boundaries
		var rowSlice = map[1, 2..10];

		// Assert - Should clamp to available columns
		rowSlice.ShouldBe(new[] { 5 });
	}

	[Test]
	public void Slice_RowRange_CompletelyOutOfRange_ReturnsEmptyArray()
	{
		// Arrange
		var map = Sample;

		// Act - This should be F#-style safe and return empty array
		var rowSlice = map[1, 10..15];

		// Assert
		rowSlice.ShouldBeEmpty();
	}

	[Test]
	public void Slice_ColumnRange_ValidRange_ReturnsCorrectColumnSlice()
	{
		// Arrange
		var map = Sample;

		// Act
		var columnSlice = map[1..3, 1];

		// Assert
		columnSlice.ShouldBe(new[] { 4, 7 });
	}

	[Test]
	public void Slice_ColumnRange_FromStartToEnd_ReturnsFullColumn()
	{
		// Arrange
		var map = Sample;

		// Act
		var columnSlice = map[.., 2];

		// Assert
		columnSlice.ShouldBe(new[] { 2, 5, 8 });
	}

	[Test]
	public void Slice_ColumnRange_OutOfRange_ClampedToBoundaries()
	{
		// Arrange
		var map = Sample;

		// Act - This should be F#-style safe and clamp to boundaries
		var columnSlice = map[2..10, 1];

		// Assert - Should clamp to available rows
		columnSlice.ShouldBe(new[] { 7 });
	}

	[Test]
	public void Slice_ColumnRange_CompletelyOutOfRange_ReturnsEmptyArray()
	{
		// Arrange
		var map = Sample;

		// Act - This should be F#-style safe and return empty array
		var columnSlice = map[10..15, 1];

		// Assert
		columnSlice.ShouldBeEmpty();
	}

	[Test]
	public void Transpose_RectangularMap_SwapsDimensionsAndElements()
	{
		// Arrange
		var map = M.Create(new[,]
		{
			{ 0, 1, 2, 3 },
			{ 4, 5, 6, 7 },
		});

		// Act
		var transposed = map.Transpose();

		// Assert
		var expected = M.Create(new[,]
		{
			{ 0, 4 },
			{ 1, 5 },
			{ 2, 6 },
			{ 3, 7 },
		});
		transposed.ShouldBe(expected);
	}
}