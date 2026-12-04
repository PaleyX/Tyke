using Tyke.Net.ListKnife;

namespace UnitTests;

public sealed class TranslatorsTests : IDisposable
{
    private readonly string _directory;

    public TranslatorsTests()
    {
        _directory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(_directory);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, true);
    }

    [Fact]
    public void CreateTemp2Perm_PrependsZero()
    {
        var transFile = CreateTranslatorFile(4, 2, 5, 1, 3);

        var translators = new Translators(transFile, _directory, 5);
        translators.CreateTemp2Perm();

        var result = ReadInts(Path.Combine(_directory, "TempPerm.dat"));

        Assert.Equal(
            new[] { 0, 4, 2, 5, 1, 3 },
            result);
    }

    [Fact]
    public void CreatePerm2Temp_InvertsTranslator()
    {
        var transFile = CreateTranslatorFile(2, 3, 4, 5, 1);

        var translators = new Translators(transFile, _directory, 5);
        translators.CreatePerm2Temp();

        var result = ReadInts(
            Path.Combine(_directory, "PermTemp.dat"));

        Assert.Equal(
            new[] { 0, 5, 1, 2, 3, 4 },
            result);
    }

    [Fact]
    public void TempAndPermTranslators_ArePerfectInverses()
    {
        int[] tempToPerm =
        [
            7, 2, 5, 1, 6, 4, 3
        ];

        var transFile = CreateTranslatorFile(tempToPerm);
        var translators = new Translators(transFile, _directory, tempToPerm.Max());

        translators.CreateTemp2Perm();
        translators.CreatePerm2Temp();

        var tempPerm =
            ReadInts(Path.Combine(
                _directory,
                "TempPerm.dat"));

        var permTemp =
            ReadInts(Path.Combine(
                _directory,
                "PermTemp.dat"));

        for (var temp = 1; temp < tempPerm.Length; temp++)
        {
            var perm = tempPerm[temp];

            Assert.Equal(
                temp,
                permTemp[perm]);
        }
    }

    [Fact]
    public void CreatePerm2Temp_SingleEntry()
    {
        var transFile = CreateTranslatorFile(1);

        var translators = new Translators(transFile, _directory, 1);
        translators.CreatePerm2Temp();

        var result = ReadInts(
            Path.Combine(_directory, "PermTemp.dat"));

        Assert.Equal(
            new[] { 0, 1 },
            result);
    }

    [Fact]
    public void CreatePerm2Temp_LargePermutation()
    {
        const int count = 1_000_000;

        var values =
            Enumerable.Range(1, count).ToArray();

        var rng = new Random(12345);

        for (var i = count - 1; i > 0; i--)
        {
            var swap = rng.Next(i + 1);

            (values[i], values[swap]) = (values[swap], values[i]);
        }

        var transFile = CreateTranslatorFile(values);
        var translators = new Translators(transFile, _directory, values.Max());

        translators.CreatePerm2Temp();

        var permTemp = ReadInts(
            Path.Combine(_directory, "PermTemp.dat"));

        Assert.Equal(0, permTemp[0]);

        for (var temp = 1; temp <= count; temp++)
        {
            var perm = values[temp - 1];

            Assert.Equal(
                temp,
                permTemp[perm]);
        }
    }

    [Fact]
    public void CreatePerm2Temp_HandlesSparsePermUrnSpace()
    {
        const int maxPerm = 5_000_000;

        int[] tempToPerm =
        [
            maxPerm,
            3,
            17,
            2,
            9,
            25,
            1
        ];

        var transFile = CreateTranslatorFile(tempToPerm);

        var translators = new Translators(transFile, _directory, tempToPerm.Max());
        translators.CreatePerm2Temp();

        var pathname = Path.Combine(_directory, "PermTemp.dat");

        using var stream = File.OpenRead(pathname);

        Assert.True(
            stream.Length >=
            ((long)maxPerm + 1) * sizeof(int));

        var values = ReadInts(pathname);

        Assert.Equal(7, values[1]);
        Assert.Equal(4, values[2]);
        Assert.Equal(2, values[3]);
        Assert.Equal(5, values[9]);
        Assert.Equal(3, values[17]);
        Assert.Equal(6, values[25]);
        Assert.Equal(1, values[maxPerm]);
    }

    private string CreateTranslatorFile(params int[] values)
    {
        var pathname = Path.Combine(_directory, "Trans.dat");

        using var stream = File.Create(pathname);
        using var writer = new BinaryWriter(stream);

        foreach (var value in values)
        {
            writer.Write(value);
        }

        return pathname;
    }

    private static int[] ReadInts(string pathname)
    {
        using var stream = File.OpenRead(pathname);
        using var reader = new BinaryReader(stream);

        var count = (int)(stream.Length / sizeof(int));

        var result = new int[count];

        for (var i = 0; i < count; i++)
        {
            result[i] = reader.ReadInt32();
        }

        return result;
    }
}