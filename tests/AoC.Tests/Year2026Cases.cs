using System.Collections;

namespace AoC.Tests;

public class Year2026Cases : IEnumerable
{
	public IEnumerator GetEnumerator()
	{
		yield return new PartInputCaseData(1, 1, "147517440");
		yield return new PartInputCaseData(1, 2, "333520242");
	}
}
