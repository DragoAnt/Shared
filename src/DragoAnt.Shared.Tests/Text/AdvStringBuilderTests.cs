using System.Globalization;
using System.Text;
using DragoAnt.Shared.Text;

namespace DragoAnt.Shared.Tests.Text;

public class AdvStringBuilderTests
{
    [Fact]
    public void AppendFormatUsesInvariantCulture()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");

#pragma warning disable CA1305
            new AdvStringBuilder().AppendFormat("{0}", 1.5).ToString().Should().Be("1.5");
            new AdvStringBuilder().AppendFormat("{0} {1}", 1.5, 2.5).ToString().Should().Be("1.5 2.5");
            new AdvStringBuilder().AppendFormat("{0} {1} {2}", 1.5, 2.5, 3.5).ToString().Should().Be("1.5 2.5 3.5");
            new AdvStringBuilder().AppendFormat("{0} {1}", new object?[] { 1.5, 2.5 }).ToString().Should().Be("1.5 2.5");
#pragma warning restore CA1305
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Theory]
    [InlineData("  ")]
    [InlineData("\t")]
    public void CheckIdentTest(string identChunk)
    {
        var sb = new AdvStringBuilder(identChunk);
        sb.GetIdent().Should().Be(string.Empty);

        sb.AddIdent();
        sb.GetIdent().Should().Be(GetIdent(identChunk, 1));

        sb.RemoveIdent();
        sb.GetIdent().Should().Be(string.Empty);

        sb.AddIdent(3);
        sb.GetIdent().Should().Be(GetIdent(identChunk, 3));

        sb.RemoveIdent(2);
        sb.GetIdent().Should().Be(GetIdent(identChunk, 1));

        sb.RemoveIdent();
        sb.GetIdent().Should().Be(string.Empty);
    }

    private static string GetIdent(string identChunk, int ident)
    {
        var stringBuilder = new StringBuilder(identChunk.Length * ident);
        for (var i = 0; i < ident; i++)
        {
            stringBuilder.Append(identChunk);
        }

        return stringBuilder.ToString();
    }
}