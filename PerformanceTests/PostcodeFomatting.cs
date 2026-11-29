using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Engines;
using Tyke.Net.Data;
using Tyke.Net.Tools;

/*
 | Method            | Postcode | Mean       | Error     | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
   |------------------ |--------- |-----------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
   | SortableSpan      | E1W 9JJ  | 13.4960 ns | 0.2654 ns | 0.4854 ns | 1.001 |    0.05 |      - |         - |          NA |
   | SortableString    | E1W 9JJ  | 63.6283 ns | 1.2696 ns | 3.3669 ns | 4.720 |    0.30 | 0.0236 |     296 B |          NA |
   | DatafieldToString | E1W 9JJ  |  0.0162 ns | 0.0003 ns | 0.0006 ns | 0.001 |    0.00 | 0.0000 |         - |          NA |
   |                   |          |            |           |           |       |         |        |           |             |
   | SortableSpan      | HD6 2ES  | 12.3762 ns | 0.2423 ns | 0.6874 ns | 1.003 |    0.08 |      - |         - |          NA |
   | SortableString    | HD6 2ES  | 58.4555 ns | 1.1272 ns | 2.3776 ns | 4.738 |    0.34 | 0.0242 |     304 B |          NA |
   | DatafieldToString | HD6 2ES  |  0.0155 ns | 0.0003 ns | 0.0003 ns | 0.001 |    0.00 | 0.0000 |         - |          NA |
   |                   |          |            |           |           |       |         |        |           |             |
   | SortableSpan      | LS28 8PW | 10.5178 ns | 0.1724 ns | 0.1844 ns | 1.000 |    0.02 |      - |         - |          NA |
   | SortableString    | LS28 8PW | 48.0273 ns | 0.2884 ns | 0.2251 ns | 4.568 |    0.08 | 0.0190 |     240 B |          NA |
   | DatafieldToString | LS28 8PW |  0.0106 ns | 0.0003 ns | 0.0009 ns | 0.001 |    0.00 | 0.0000 |         - |          NA |
 */

[MemoryDiagnoser]
public class PostcodeFormatting
{
    private const int Operations = 1000;

    private DataBuffer _buffer = null!;
    private DatafieldAlpha _postcode = null!;
    private DatafieldAlpha _sorted = null!;
    private Consumer _consumer = null!;

    [Params("LS28 8PW", "E1W 9JJ", "HD6 2ES")]
    public string Postcode = string.Empty;

    [GlobalSetup]
    public void Setup()
    {
        _buffer = new DataBuffer(1024);

        _postcode = new DatafieldAlpha(_buffer, "a", "1", "8");
        _sorted = new DatafieldAlpha(_buffer, "b", "100", "8");

        _consumer = new Consumer();

        _postcode.Set(Postcode);
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Operations)]
    public void SortableSpan()
    {
        for (int i = 0; i < Operations; i++)
        {
            Postcodes.ToSortablePostcode(
                _postcode.AsReadOnlySpan(),
                _sorted.AsSpan());
        }

        _consumer.Consume(_sorted);
    }

    [Benchmark(OperationsPerInvoke = Operations)]
    public void SortableString()
    {
        for (int i = 0; i < Operations; i++)
        {
            var s = Postcodes.ToSortablePostcode(
                _postcode.ToString());

            _consumer.Consume(s);
        }
    }

    [Benchmark(OperationsPerInvoke = Operations)]
    public void DatafieldToString()
    {
        _consumer.Consume(_postcode.ToString());
    }
}