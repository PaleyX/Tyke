using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Tyke.Net.ListKnife;

namespace PerformanceTests;

[MemoryDiagnoser]
[RankColumn]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class BitmapCompressorBenchmarks
{
    private byte[] _sparseInput = null!;
    private byte[] _denseInput = null!;
    private byte[] _randomInput = null!;
    private byte[] _alternatingInput = null!;

    private byte[] _output = null!;

    [Params(
        1_000,
        100_000,
        1_000_000)]
    public int Length;

    [GlobalSetup]
    public void Setup()
    {
        _output = new byte[Length * 2];

        _sparseInput = CreateSparseBitmap(Length);
        _denseInput = CreateDenseBitmap(Length);
        _randomInput = CreateRandomBitmap(Length);
        _alternatingInput = CreateAlternatingBitmap(Length);
    }

    [Benchmark]
    public int SparseBitmap()
    {
        return BitmapCompressor.Compress(
            _sparseInput,
            _sparseInput.Length,
            _output);
    }

    [Benchmark]
    public int DenseBitmap()
    {
        return BitmapCompressor.Compress(
            _denseInput,
            _denseInput.Length,
            _output);
    }

    [Benchmark]
    public int RandomBitmap()
    {
        return BitmapCompressor.Compress(
            _randomInput,
            _randomInput.Length,
            _output);
    }

    [Benchmark]
    public int AlternatingBitmap()
    {
        return BitmapCompressor.Compress(
            _alternatingInput,
            _alternatingInput.Length,
            _output);
    }

    private static byte[] CreateSparseBitmap(int length)
    {
        byte[] result = new byte[length];

        for (int i = 0; i < length; i++)
        {
            result[i] = i % 100 == 0
                ? (byte)255
                : (byte)0;
        }

        return result;
    }

    private static byte[] CreateDenseBitmap(int length)
    {
        byte[] result = new byte[length];

        for (int i = 0; i < length; i++)
        {
            result[i] = i % 100 == 0
                ? (byte)0
                : (byte)255;
        }

        return result;
    }

    private static byte[] CreateRandomBitmap(int length)
    {
        byte[] result = new byte[length];

        Random.Shared.NextBytes(result);

        return result;
    }

    private static byte[] CreateAlternatingBitmap(int length)
    {
        byte[] result = new byte[length];

        for (int i = 0; i < length; i++)
        {
            result[i] = (i & 1) == 0
                ? (byte)0
                : (byte)255;
        }

        return result;
    }
}