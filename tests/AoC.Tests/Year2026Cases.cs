using System.Collections;

namespace AoC.Tests;

public class Year2026Cases : IEnumerable
{
	public IEnumerator GetEnumerator()
	{
		yield return new PartInputCaseData(1, 1, "147517440");
		yield return new PartInputCaseData(1, 2, "333520242");
		yield return new PartInputCaseData(2, 1, "3415");
		yield return new PartInputCaseData(2, 2, "5467");
		yield return new PartInputCaseData(3, 1, "361");
		yield return new PartInputCaseData(3, 2, "1880");
	}
}
