using System.Collections;
using mazharenko.AoCAgent.Generator;

namespace AoC.Tests;

[TestFixture]
[GenerateInputTests(2025, nameof(TestCases))]
internal partial class Input2025Tests
{
	public static IEnumerable TestCases()
	{
		yield return new PartInputCaseData(1, 1, "1048");
		yield return new PartInputCaseData(1, 2, "6498");
		yield return new PartInputCaseData(2, 1, "38437576669");
		yield return new PartInputCaseData(2, 2, "49046150754");
		yield return new PartInputCaseData(3, 1, "17263");
		yield return new PartInputCaseData(3, 2, "170731717900423");
		yield return new PartInputCaseData(4, 1, "1502");
		yield return new PartInputCaseData(4, 2, "9083");
		yield return new PartInputCaseData(5, 1, "726");
		yield return new PartInputCaseData(5, 2, "354226555270043");
		yield return new PartInputCaseData(6, 1, "5782351442566");
		yield return new PartInputCaseData(6, 2, "10194584711842");
		yield return new PartInputCaseData(7, 1, "1602");
		yield return new PartInputCaseData(7, 2, "135656430050438");
		yield return new PartInputCaseData(8, 1, "75582");
		yield return new PartInputCaseData(8, 2, "59039696");
		yield return new PartInputCaseData(9, 1, "4758121828");
		yield return new PartInputCaseData(9, 2, "1577956170");
		yield return new PartInputCaseData(10, 1, "434");
		yield return new PartInputCaseData(10, 2, "15132");
		yield return new PartInputCaseData(11, 1, "428");
		yield return new PartInputCaseData(11, 2, "331468292364745");
		yield return new PartInputCaseData(12, 1, "555");
	}
}
