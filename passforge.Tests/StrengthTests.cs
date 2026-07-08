using PassForge;
using Xunit;

namespace PassForge.Tests;

public class StrengthTests
{
    [Fact]
    public void CharsetSizeTiers()
    {
        Assert.Equal(26, Strength.CharsetSize("abc"));
        Assert.Equal(52, Strength.CharsetSize("abcA"));
        Assert.Equal(62, Strength.CharsetSize("abcA1"));
        Assert.Equal(95, Strength.CharsetSize("abcA1!"));
        Assert.Equal(1, Strength.CharsetSize(""));
    }

    [Fact]
    public void EntropyGrowsWithLength() =>
        Assert.True(Strength.EntropyBits("aaaa") < Strength.EntropyBits("aaaaaaaa"));

    [Fact]
    public void CommonPasswordIsVeryWeak()
    {
        var r = Strength.Evaluate("password");
        Assert.Equal("very weak", r.Rating);
        Assert.True(r.Score <= 10);
        Assert.Contains(r.Notes, n => n.Contains("common password"));
    }

    [Fact]
    public void StrongPasswordRatesHigh()
    {
        var r = Strength.Evaluate("G8!kz2#Lq9vTdWpX");
        Assert.True(r.Score >= 80);
        Assert.Contains(r.Rating, new[] { "strong", "very strong" });
    }

    [Fact]
    public void DigitsOnlyIsNoted()
    {
        var r = Strength.Evaluate("19473826");
        Assert.Contains(r.Notes, n => n.Contains("digits only"));
    }

    [Fact]
    public void GeneratedRandomPasswordIsStrong()
    {
        var pw = Generator.Random(20, true, true, true, true);
        Assert.True(Strength.Evaluate(pw).Score >= 80);
    }
}
