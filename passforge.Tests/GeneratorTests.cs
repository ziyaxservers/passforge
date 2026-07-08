using PassForge;
using Xunit;

namespace PassForge.Tests;

public class GeneratorTests
{
    [Fact]
    public void RandomHasRequestedLength()
    {
        for (int i = 0; i < 20; i++)
            Assert.Equal(20, Generator.Random(20, true, true, true, true).Length);
    }

    [Fact]
    public void RandomGuaranteesEachSelectedClass()
    {
        for (int i = 0; i < 50; i++)
        {
            var pw = Generator.Random(8, lower: true, upper: true, digits: true, symbols: true);
            Assert.Contains(pw, char.IsLower);
            Assert.Contains(pw, char.IsUpper);
            Assert.Contains(pw, char.IsDigit);
            Assert.Contains(pw, c => Generator.Symbols.Contains(c));
        }
    }

    [Fact]
    public void RandomUsesOnlyPoolCharacters()
    {
        var pw = Generator.Random(40, lower: true, upper: false, digits: true, symbols: false);
        Assert.All(pw, c => Assert.True(Generator.Lower.Contains(c) || Generator.Digits.Contains(c)));
    }

    [Fact]
    public void RandomThrowsWithNoClasses() =>
        Assert.Throws<ArgumentException>(() => Generator.Random(10, false, false, false, false));

    [Fact]
    public void RandomThrowsWhenLengthTooShort() =>
        Assert.Throws<ArgumentException>(() => Generator.Random(2, true, true, true, true));

    [Fact]
    public void PronounceableIsNonEmptyAndAppendsExtras()
    {
        var pw = Generator.Pronounceable(4, capitalise: true, withDigits: true);
        Assert.True(pw.Length >= 8);
        Assert.Contains(pw, char.IsDigit);
        Assert.True(char.IsUpper(pw[0]));
    }
}
