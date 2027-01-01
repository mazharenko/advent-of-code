namespace Common.Tests.Parsing;

public class TemplateTests
{
	[Test]
	public void Should_Parse_Tuple1()
	{
		var parser = Template.Matching<int, int>(
			$"p={Numerics.IntegerInt32},{Numerics.IntegerInt32};"
		);

		var result = parser.AtEnd().TryParse("p=3434,8787;");
		result.HasValue.ShouldBeTrue();
		result.Value.ShouldBe((3434, 8787));
	}

	[Test]
	public void Should_Parse_Tuple2()
	{
		var parser = Template.Matching<(int, int)>(
			$"p={Numerics.IntegerInt32},{Numerics.IntegerInt32};"
		);

		var result = parser.AtEnd().TryParse("p=3434,8787;");
		result.HasValue.ShouldBeTrue();
		result.Value.ShouldBe((3434, 8787));
	}

	[Test]
	public void Should_Parse_SingleValue()
	{
		var parser = Template.Matching<int>(
			$"p={Numerics.IntegerInt32};"
		);

		var result = parser.AtEnd().TryParse("p=3434;");
		result.HasValue.ShouldBeTrue();
		result.Value.ShouldBe(3434);
	}

	[Test]
	public void Should_Return_Remainder()
	{
		var parser = Template.Matching<int>(
			$"p={Numerics.IntegerInt32};"
		);

		var result = parser.TryParse("p=3434;v=9898");
		result.HasValue.ShouldBeTrue();
		result.Value.ShouldBe(3434);
		result.Remainder.ToStringValue().ShouldBe("v=9898");
	}

	[Test]
	public void Should_Skip_Literal()
	{
		var parser = Template.Matching<string, string>(
			$"{Character.AnyChar.Many().Text()}separator{Character.AnyChar.Many().Text()}"
		);
		var result = parser.AtEnd().TryParse("separatoseparatorseparato");
		result.HasValue.ShouldBeTrue();
		result.Value.ShouldBe(("separato", "separato"));
	}
	
	[Test]
	public void Should_Skip_Literal_FormattedValues_OneByOne()
	{
		var parser = Template.Matching<int, string>(
			$"{Numerics.IntegerInt32}{Character.Letter.Many().Text()}literal"
		);
		var result = parser.AtEnd().TryParse("9245jlkakjsdfliteral");
		result.HasValue.ShouldBeTrue();
		result.Value.ShouldBe((9245, "jlkakjsdf"));
	}
}