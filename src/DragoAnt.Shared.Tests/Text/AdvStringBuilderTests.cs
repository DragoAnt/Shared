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
    [InlineData("de-DE")]
    [InlineData("sv-SE")]
    [InlineData("tr-TR")]
    public void AppendUsesInvariantCulture(string culture)
    {
        using var _ = new CurrentCulture(culture);

        Text(b => b.Append(-1.5)).Should().Be("-1.5");
        Text(b => b.Append(-1.5f)).Should().Be("-1.5");
        Text(b => b.Append(-1.5m)).Should().Be("-1.5");
        Text(b => b.Append((sbyte)-1)).Should().Be("-1");
        Text(b => b.Append((short)-1)).Should().Be("-1");
        Text(b => b.Append(-1)).Should().Be("-1");
        Text(b => b.Append(-1L)).Should().Be("-1");
        Text(b => b.Append((object)-1.5)).Should().Be("-1.5");
        Text(b => b.Append(new DateTime(2026, 12, 31))).Should().Be("12/31/2026 00:00:00");
        Text(b => b.Append((object?)null)).Should().BeEmpty();
    }

    [Theory]
    [InlineData("de-DE")]
    [InlineData("sv-SE")]
    [InlineData("tr-TR")]
    public void AppendJoinUsesInvariantCulture(string culture)
    {
        using var _ = new CurrentCulture(culture);

        Text(b => b.AppendJoin(';', 1.5, null, -1)).Should().Be("1.5;;-1");
        Text(b => b.AppendJoin("; ", 1.5, null, -1)).Should().Be("1.5; ; -1");
        Text(b => b.AppendJoin(';', new List<double> { 1.5, -1 })).Should().Be("1.5;-1");
        Text(b => b.AppendJoin("; ", new List<double> { 1.5, -1 })).Should().Be("1.5; -1");
    }

    [Theory]
    [InlineData("de-DE")]
    [InlineData("sv-SE")]
    [InlineData("tr-TR")]
    public void InsertUsesInvariantCulture(string culture)
    {
        using var _ = new CurrentCulture(culture);

        Text(b => b.Insert(0, -1.5)).Should().Be("-1.5");
        Text(b => b.Insert(0, -1.5f)).Should().Be("-1.5");
        Text(b => b.Insert(0, -1.5m)).Should().Be("-1.5");
        Text(b => b.Insert(0, (sbyte)-1)).Should().Be("-1");
        Text(b => b.Insert(0, (short)-1)).Should().Be("-1");
        Text(b => b.Insert(0, -1)).Should().Be("-1");
        Text(b => b.Insert(0, -1L)).Should().Be("-1");
        Text(b => b.Insert(0, (object)-1.5)).Should().Be("-1.5");
        Text(b => b.Insert(0, (object?)null)).Should().BeEmpty();
    }

    [Fact]
    public void AppendFormatKeepsTheGivenProvider()
    {
        Text(b => b.AppendFormat(CultureInfo.GetCultureInfo("de-DE"), "{0}", 1.5)).Should().Be("1,5");
    }

    private static string Text(Action<AdvStringBuilder> write)
    {
        var builder = new AdvStringBuilder();
        write(builder);
        return builder.ToString();
    }

    private sealed class CurrentCulture : IDisposable
    {
        private readonly CultureInfo _original = CultureInfo.CurrentCulture;

        public CurrentCulture(string name) => CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(name);

        public void Dispose() => CultureInfo.CurrentCulture = _original;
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