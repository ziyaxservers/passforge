using PassForge;

// passforge - secure password generator + strength auditor (.NET 8 console).

if (args.Length == 0 || args[0] is "-h" or "--help") { Usage(); return args.Length == 0 ? 2 : 0; }

try
{
    switch (args[0])
    {
        case "gen": return Gen(args[1..]);
        case "check": return Check(args[1..]);
        default:
            Console.Error.WriteLine($"[!] unknown command '{args[0]}'");
            Usage();
            return 2;
    }
}
catch (Exception e)
{
    Console.Error.WriteLine($"[!] {e.Message}");
    return 2;
}

int Gen(string[] a)
{
    int length = 16, count = 1, syllables = 4;
    bool lower = true, upper = true, digits = true, symbols = true, pron = false, cap = true;
    for (int i = 0; i < a.Length; i++)
    {
        switch (a[i])
        {
            case "-l" or "--length": length = int.Parse(a[++i]); break;
            case "-n" or "--count": count = int.Parse(a[++i]); break;
            case "--no-symbols": symbols = false; break;
            case "--no-digits": digits = false; break;
            case "--no-upper": upper = false; break;
            case "--no-lower": lower = false; break;
            case "-p" or "--pronounceable": pron = true; break;
            case "-s" or "--syllables": syllables = int.Parse(a[++i]); break;
            default: Console.Error.WriteLine($"[!] unknown option {a[i]}"); return 2;
        }
    }
    for (int i = 0; i < count; i++)
    {
        var pw = pron
            ? Generator.Pronounceable(syllables, cap, digits)
            : Generator.Random(length, lower, upper, digits, symbols);
        var r = Strength.Evaluate(pw);
        Console.WriteLine($"{pw}\t[{r.Rating}, {r.EntropyBits} bits]");
    }
    return 0;
}

int Check(string[] a)
{
    int minScore = 60;
    string? pw = null;
    for (int i = 0; i < a.Length; i++)
    {
        if (a[i] is "--min-score") minScore = int.Parse(a[++i]);
        else if (!a[i].StartsWith('-') && pw is null) pw = a[i];
        else { Console.Error.WriteLine($"[!] unknown option {a[i]}"); return 2; }
    }
    pw ??= ReadHidden("password: ");
    var r = Strength.Evaluate(pw);
    int filled = r.Score / 5;
    string bar = new string('#', filled) + new string('-', 20 - filled);
    Console.WriteLine($"strength : {r.Rating} ({r.Score}/100)");
    Console.WriteLine($"           [{bar}]");
    Console.WriteLine($"entropy  : {r.EntropyBits} bits");
    Console.WriteLine($"crack    : ~{r.CrackTime} (offline fast hash)");
    if (r.Notes.Count > 0)
    {
        Console.WriteLine("notes    :");
        foreach (var n in r.Notes) Console.WriteLine($"  - {n}");
    }
    return r.Score >= minScore ? 0 : 1;
}

static string ReadHidden(string prompt)
{
    Console.Error.Write(prompt);
    var sb = new System.Text.StringBuilder();
    if (Console.IsInputRedirected) return Console.ReadLine() ?? "";
    ConsoleKeyInfo k;
    while ((k = Console.ReadKey(intercept: true)).Key != ConsoleKey.Enter)
    {
        if (k.Key == ConsoleKey.Backspace) { if (sb.Length > 0) sb.Length--; }
        else if (!char.IsControl(k.KeyChar)) sb.Append(k.KeyChar);
    }
    Console.Error.WriteLine();
    return sb.ToString();
}

void Usage() => Console.WriteLine(
@"passforge - secure password generator + strength auditor

Usage:
  passforge gen   [options]     generate password(s)
  passforge check [password] [--min-score <n>]
                                audit a password's strength (prompts if omitted;
                                exits non-zero below --min-score, default 60)

gen options:
  -l, --length <n>        length for random passwords (default 16)
  -n, --count <n>         how many to generate (default 1)
  -p, --pronounceable     generate pronounceable passwords
  -s, --syllables <n>     syllables when pronounceable (default 4)
      --no-symbols/--no-digits/--no-upper/--no-lower

Uses a cryptographically secure RNG.");
