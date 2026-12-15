using System.Security.Cryptography;
using System.Text;

namespace PassForge;

/// <summary>Cryptographically secure password / passphrase generation.</summary>
public static class Generator
{
    public const string Lower = "abcdefghijkmnopqrstuvwxyz";      // no l
    public const string Upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";       // no I, O
    public const string Digits = "23456789";                     // no 0, 1
    public const string Symbols = "!@#$%^&*-_=+?";

    private static readonly string[] Syllables =
    {
        "ba","be","bi","bo","bu","da","de","di","do","du","ka","ke","ki","ko","ku",
        "la","le","li","lo","lu","ma","me","mi","mo","mu","na","ne","ni","no","nu",
        "pa","pe","pi","po","pu","ra","re","ri","ro","ru","sa","se","si","so","su",
        "ta","te","ti","to","tu","va","ve","vi","vo","vu","za","ze","zi","zo","zu",
    };

    /// <summary>Unbiased random int in [0, max) using rejection sampling.</summary>
    private static int NextInt(int max)
    {
        if (max <= 0) throw new ArgumentOutOfRangeException(nameof(max));
        Span<byte> buf = stackalloc byte[4];
        uint limit = (uint)(uint.MaxValue - (uint.MaxValue % (uint)max));
        while (true)
        {
            RandomNumberGenerator.Fill(buf);
            uint v = BitConverter.ToUInt32(buf);
            if (v < limit) return (int)(v % (uint)max);
        }
    }

    private static char Pick(string set) => set[NextInt(set.Length)];

    /// <summary>Random password from the selected character classes, guaranteeing one of each.</summary>
    public static string Random(int length, bool lower, bool upper, bool digits, bool symbols)
    {
        var classes = new List<string>();
        if (lower) classes.Add(Lower);
        if (upper) classes.Add(Upper);
        if (digits) classes.Add(Digits);
        if (symbols) classes.Add(Symbols);
        if (classes.Count == 0) throw new ArgumentException("at least one character class required");
        if (length < classes.Count) throw new ArgumentException($"length must be >= {classes.Count}");

        string pool = string.Concat(classes);
        var chars = new List<char>(length);
        foreach (var c in classes) chars.Add(Pick(c));          // one from each class
        while (chars.Count < length) chars.Add(Pick(pool));
        return Shuffle(chars);
    }

    /// <summary>Pronounceable password from random syllables, with digits/symbols appended.</summary>
    public static string Pronounceable(int syllableCount, bool capitalise, bool withDigits)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < syllableCount; i++)
        {
            var s = Syllables[NextInt(Syllables.Length)];
            if (capitalise && i == 0) s = char.ToUpperInvariant(s[0]) + s[1..];
            sb.Append(s);
        }
        if (withDigits) { sb.Append(Pick(Digits)); sb.Append(Pick(Digits)); sb.Append(Pick(Symbols)); }
        return sb.ToString();
    }

    private static string Shuffle(List<char> items)
    {
        for (int i = items.Count - 1; i > 0; i--)
        {
            int j = NextInt(i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
        return new string(items.ToArray());
    }
}
