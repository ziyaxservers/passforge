using System.Text;

namespace PassForge;

public record StrengthReport(int Length, double EntropyBits, int Score, string Rating,
                             string CrackTime, List<string> Notes);

/// <summary>Entropy + pattern-based password strength estimation.</summary>
public static class Strength
{
    private static readonly HashSet<string> Common = new(StringComparer.OrdinalIgnoreCase)
    {
        "password","123456","123456789","qwerty","12345678","111111","1234567890",
        "password1","admin","letmein","welcome","monkey","abc123","iloveyou",
        "dragon","sunshine","qwerty123","passw0rd","master","hello","trustno1",
    };
    private static readonly string[] KeyboardRows = { "qwertyuiop", "asdfghjkl", "zxcvbnm", "1234567890" };

    private static int CharsetSize(string pw)
    {
        int size = 0;
        if (pw.Any(char.IsLower)) size += 26;
        if (pw.Any(char.IsUpper)) size += 26;
        if (pw.Any(char.IsDigit)) size += 10;
        if (pw.Any(c => !char.IsLetterOrDigit(c))) size += 33;
        return Math.Max(size, 1);
    }

    public static double EntropyBits(string pw) => pw.Length * Math.Log2(CharsetSize(pw));

    private static bool HasKeyboardRun(string pw, int run = 4)
    {
        var low = pw.ToLowerInvariant();
        foreach (var row in KeyboardRows)
            for (int i = 0; i + run <= row.Length; i++)
            {
                var seq = row.Substring(i, run);
                var rev = new string(seq.Reverse().ToArray());
                if (low.Contains(seq) || low.Contains(rev)) return true;
            }
        return false;
    }

    private static bool HasSequence(string pw, int run = 4)
    {
        for (int i = 0; i + run <= pw.Length; i++)
        {
            bool up = true, down = true;
            for (int j = i; j < i + run - 1; j++)
            {
                if (pw[j + 1] - pw[j] != 1) up = false;
                if (pw[j + 1] - pw[j] != -1) down = false;
            }
            if (up || down) return true;
        }
        return false;
    }

    private static string CrackTime(double bits)
    {
        double guesses = Math.Pow(2, bits) / 2;
        double secs = guesses / 1e10; // offline fast-hash attacker
        (string unit, double size)[] units =
            { ("seconds", 60), ("minutes", 60), ("hours", 24), ("days", 365),
              ("years", 1000), ("millennia", double.PositiveInfinity) };
        foreach (var (unit, size) in units)
        {
            if (secs < size) return $"{secs:F1} {unit}";
            secs /= size;
        }
        return "ages";
    }

    public static StrengthReport Evaluate(string pw)
    {
        var notes = new List<string>();
        double bits = EntropyBits(pw);
        double score = Math.Min(100, bits * 1.4);

        if (Common.Contains(pw)) { notes.Add("matches a very common password"); score = Math.Min(score, 10); }
        else foreach (var w in Common)
            if (w.Length >= 4 && pw.ToLowerInvariant().Contains(w))
            { notes.Add($"contains the common word '{w}'"); score = Math.Min(score, 35); break; }

        if (pw.Length < 8) { notes.Add("shorter than 8 characters"); score -= 20; }
        else if (pw.Length < 12) notes.Add("12+ characters recommended");
        if (pw.Length > 0 && pw.Distinct().Count() <= Math.Max(1, pw.Length / 3))
        { notes.Add("too many repeated characters"); score -= 15; }
        if (HasKeyboardRun(pw)) { notes.Add("contains a keyboard pattern"); score -= 15; }
        if (HasSequence(pw)) { notes.Add("contains a sequential run (abcd/1234)"); score -= 15; }
        if (pw.All(char.IsDigit) && pw.Length > 0) { notes.Add("digits only"); score -= 15; }
        if (CharsetSize(pw) <= 26) notes.Add("uses only one character type");

        int final = Math.Clamp((int)Math.Round(score), 0, 100);
        string rating = final switch
        {
            >= 80 => "very strong", >= 60 => "strong", >= 40 => "moderate",
            >= 20 => "weak", _ => "very weak",
        };
        return new StrengthReport(pw.Length, Math.Round(bits, 1), final, rating, CrackTime(bits), notes);
    }
}
