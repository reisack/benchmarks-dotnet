using System.Text;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class EndsWithBenchmarks
{
    private StringBuilder _sb;
    private const string Suffix = "XYZ123";

    [GlobalSetup]
    public void Setup()
    {
        _sb = new StringBuilder();

        // Simule un gros contenu (10 000 chars)
        for (int i = 0; i < 10_000; i++)
            _sb.Append('A');

        _sb.Append(Suffix);
    }

    // --- 1. Version naïve : ToString() ---
    [Benchmark]
    public bool ToStringVersion()
    {
        return _sb.ToString().EndsWith(Suffix);
    }

    // --- 2. Boucle manuelle ---
    [Benchmark]
    public bool LoopEndsWith()
    {
        return LoopEndsWith(_sb, Suffix);
    }

    private static bool LoopEndsWith(StringBuilder sb, string value)
    {
        if (value.Length > sb.Length) return false;

        for (int i = 0; i < value.Length; i++)
        {
            if (sb[sb.Length - value.Length + i] != value[i])
                return false;
        }

        return true;
    }

    // --- 3. Version Span ultra performante ---
    [Benchmark]
    public bool SpanEndsWith()
    {
        return SpanEndsWith(_sb, Suffix);
    }

    private static bool SpanEndsWith(StringBuilder sb, ReadOnlySpan<char> value)
    {
        if (value.Length > sb.Length)
            return false;

        Span<char> buffer = stackalloc char[value.Length];
        sb.CopyTo(sb.Length - value.Length, buffer, value.Length);
        return buffer.SequenceEqual(value);
    }
}
