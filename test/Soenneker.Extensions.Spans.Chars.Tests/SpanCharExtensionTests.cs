using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Spans.Chars.Tests;

public sealed class SpanCharExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task WriteInt64PreservesZeroPairsAndSurroundingChars()
    {
        foreach (long value in new[] { long.MinValue, -10001, -10, 0, 1, 99, 100, 1000, 100001, long.MaxValue })
        {
            string expected = value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            char[] buffer = new string('!', expected.Length + 2).ToCharArray();
            new System.Span<char>(buffer, 1, expected.Length).WriteInt64(value, expected.Length);
            await Assert.That(new string(buffer)).IsEqualTo("!" + expected + "!");
        }
    }
}
