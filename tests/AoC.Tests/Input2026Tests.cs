using System.Collections;
using mazharenko.AoCAgent.Generator;

namespace AoC.Tests;

[TestFixture]
[GenerateInputTests(2026, nameof(TestCases))]
internal partial class Input2026Tests
{
	public static IEnumerable TestCases()
	{
		yield return new PartInputCaseData(1, 1, "147517440");
		yield return new PartInputCaseData(1, 2, "333520242");
		yield return new PartInputCaseData(2, 1, "3415");
		yield return new PartInputCaseData(2, 2, "5467");
		yield return new PartInputCaseData(3, 1, "361");
		yield return new PartInputCaseData(3, 2, "1880");
		yield return new PartInputCaseData(4, 1, "7823");
		yield return new PartInputCaseData(4, 2, "1803");
		yield return new PartInputCaseData(5, 1, "24948");
		yield return new PartInputCaseData(5, 2, "37933554");
		yield return new PartInputCaseData(6, 1, "603");
		yield return new PartInputCaseData(6, 2, "27,45");
		yield return new PartInputCaseData(7, 1, "11342,15364");
		yield return new PartInputCaseData(7, 2, "11005,11361");
		yield return new PartInputCaseData(8, 1, "ckscvtksgnvtkwks");
		yield return new PartInputCaseData(8, 2, "kwcgnvvcsgnvtkwc");
		yield return new PartInputCaseData(10, 1, "40848261120");
		yield return new PartInputCaseData(10, 2, "762720000");
	}
}
