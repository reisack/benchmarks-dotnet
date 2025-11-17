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

        // Simulate a huge content (10 000 chars)
        for (int i = 0; i < 10_000; i++)
            _sb.Append('A');

        _sb.Append(Suffix);
    }

    // --- ToString() => Extremely slow ---
    [Benchmark]
    public bool ToStringVersion()
    {
        return _sb.ToString().EndsWith(Suffix);
    }

    // --- Manual loop => Good performance ---
    [Benchmark]
    public bool LoopEndsWith()
    {
        int suffixLength = Suffix.Length;
        int sbLength = _sb.Length;

        if (suffixLength > sbLength) return false;

        for (int i = 0; i < suffixLength; i++)
        {
            if (_sb[sbLength - suffixLength + i] != Suffix[i])
                return false;
        }

        return true;
    }

    // Faster than LoopEndsWith() because it doesn't have extra vars suffixLength and sbLength
    // Suffix.Length and _sb.Length are automatically cached by JIT
    [Benchmark]
    public bool LoopEndsWith_RetrieveSuffixLengthOnEachIteration()
    {
        if (Suffix.Length > _sb.Length) return false;

        for (int i = 0; i < Suffix.Length; i++)
        {
            if (_sb[_sb.Length - Suffix.Length + i] != Suffix[i])
                return false;
        }

        return true;
    }

    // --- Span<char> => Ultra performance ---
    [Benchmark]
    public bool SpanEndsWith()
    {
        int suffixLength = Suffix.Length;
        int sbLength = _sb.Length;

        if (suffixLength > sbLength)
            return false;

        Span<char> buffer = stackalloc char[suffixLength];
        _sb.CopyTo(sbLength - suffixLength, buffer, suffixLength);
        return buffer.SequenceEqual(Suffix);
    }

    // Faster than SpanEndsWith() because it doesn't have extra vars suffixLength and sbLength
    // Suffix.Length and _sb.Length are automatically cached by JIT
    [Benchmark]
    public bool SpanEndsWith_RetrieveStringLengthOnEachIteration()
    {
        if (Suffix.Length > _sb.Length)
            return false;

        Span<char> buffer = stackalloc char[Suffix.Length];
        _sb.CopyTo(_sb.Length - Suffix.Length, buffer, Suffix.Length);
        return buffer.SequenceEqual(Suffix);
    }
}
