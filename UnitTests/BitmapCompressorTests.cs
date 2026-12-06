using Tyke.Net.ListKnife;

namespace UnitTests;

public sealed class BitmapCompressorTests
{
    [Fact]
    public void Compress_EmptyInput_ReturnsZero()
    {
        byte[] input = [];
        byte[] output = new byte[10];

        int length = BitmapCompressor.Compress(input, 0, output);

        Assert.Equal(0, length);
    }

    [Fact]
    public void Compress_SingleValue_CopiesValue()
    {
        byte[] input = [123];
        byte[] output = new byte[10];

        int length = BitmapCompressor.Compress(input, 1, output);

        Assert.Equal(1, length);
        Assert.Equal([123], output[..length]);
    }

    [Fact]
    public void Compress_SingleZero_IsRemoved()
    {
        byte[] input = [0];
        byte[] output = new byte[10];

        int length = BitmapCompressor.Compress(input, 1, output);

        Assert.Equal(0, length);
    }

    [Fact]
    public void Compress_Single255_IsCompressed()
    {
        byte[] input = [255];
        byte[] output = new byte[10];

        int length = BitmapCompressor.Compress(input, 1, output);

        Assert.Equal(2, length);
        Assert.Equal([255, 1], output[..length]);
    }

    [Fact]
    public void Compress_NormalValues_AreCopied()
    {
        byte[] input = [1, 2, 3, 4, 5];
        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(5, length);
        Assert.Equal(input, output[..length]);
    }

    [Fact]
    public void Compress_ZeroRun_IsCompressed()
    {
        byte[] input = [0, 0, 0, 7];
        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal([0, 3, 7], output[..length]);
    }

    [Fact]
    public void Compress_255Run_IsCompressed()
    {
        byte[] input = [255, 255, 255, 255];
        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal([255, 4], output[..length]);
    }

    [Fact]
    public void Compress_MultipleZeroRuns_AreCompressed()
    {
        byte[] input = [0, 0, 1, 0, 0, 2];
        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [0, 2, 1, 0, 2, 2],
            output[..length]);
    }

    [Fact]
    public void Compress_Multiple255Runs_AreCompressed()
    {
        byte[] input = [255, 255, 1, 255, 255, 255];
        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [255, 2, 1, 255, 3],
            output[..length]);
    }

    [Fact]
    public void Compress_MixedData_CompressesExpectedOutput()
    {
        byte[] input =
        [
            0, 0,
            10,
            255, 255, 255,
            20
        ];

        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [0, 2, 10, 255, 3, 20],
            output[..length]);
    }

    [Fact]
    public void Compress_AlternatingZeroAnd255_CompressesEachValue()
    {
        byte[] input = [0, 255, 0, 255];
        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [0, 1, 255, 1, 0, 1, 255, 1],
            output[..length]);
    }

    [Fact]
    public void Compress_RemovesTrailingZeros()
    {
        byte[] input = [10, 20, 30, 0, 0, 0];
        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [10, 20, 30],
            output[..length]);
    }

    [Fact]
    public void Compress_AllZeros_ReturnsEmptyOutput()
    {
        byte[] input = [0, 0, 0, 0];
        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(0, length);
    }

    [Fact]
    public void Compress_TrailingZerosAreRemovedBeforeCompression()
    {
        byte[] input =
        [
            255, 255,
            10,
            0, 0, 0
        ];

        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [255, 2, 10],
            output[..length]);
    }

    [Fact]
    public void Compress_UsesBitmapLength()
    {
        byte[] input = [1, 2, 3, 4, 5];
        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, 3, output);

        Assert.Equal(
            [1, 2, 3],
            output[..length]);
    }

    [Fact]
    public void Compress_DoesNotModifyOutputBeyondReturnedLength()
    {
        byte[] input = [1, 2, 3];
        var output = Enumerable.Repeat((byte)99, 20).ToArray();

        var length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal([1, 2, 3], output[..length]);

        for (var i = length; i < output.Length; i++)
        {
            Assert.Equal(99, output[i]);
        }
    }

    [Fact]
    public void Compress_255RunOfLength255_CompressesToSingleRun()
    {
        var input = Enumerable.Repeat((byte)255, 255).ToArray();
        var output = new byte[20];

        var length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [255, 255],
            output[..length]);
    }

    [Fact]
    public void Compress_ZeroRunFollowedByData_CompressesRun()
    {
        byte[] input = new byte[256];

        for (int i = 0; i < 255; i++)
        {
            input[i] = 0;
        }

        input[255] = 1;

        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [0, 255, 1],
            output[..length]);
    }

    [Fact]
    public void Compress_ZeroRunLength254()
    {
        byte[] input = new byte[255];

        Array.Fill(input, (byte)0, 0, 254);
        input[254] = 1;

        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [0, 254, 1],
            output[..length]);
    }

    [Fact]
    public void Compress_ZeroRunLength255()
    {
        byte[] input = new byte[256];

        Array.Fill(input, (byte)0, 0, 255);
        input[255] = 1;

        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [0, 255, 1],
            output[..length]);
    }

    [Fact]
    public void Compress_ZeroRunLength256()
    {
        byte[] input = new byte[257];

        Array.Fill(input, (byte)0, 0, 256);
        input[256] = 1;

        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [0, 255, 0, 1, 1],
            output[..length]);
    }

    [Fact]
    public void Compress_255RunLength256()
    {
        byte[] input = new byte[257];

        Array.Fill(input, (byte)255, 0, 256);
        input[256] = 1;

        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [255, 255, 255, 1, 1],
            output[..length]);
    }

    [Fact]
    public void Compress_IgnoresDataBeyondBitmapLength()
    {
        byte[] input =
        [
            1, 2, 3,
            255, 255, 255
        ];

        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, 3, output);

        Assert.Equal(
            [1, 2, 3],
            output[..length]);
    }

    [Fact]
    public void Compress_DoesNotRemoveTrailing255Values()
    {
        byte[] input = [1, 255, 255, 255];
        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [1, 255, 3],
            output[..length]);
    }

    [Fact]
    public void Compress_AlternatingZeroAnd255_ExpandsData()
    {
        byte[] input = [0, 255, 0, 255, 0, 255];
        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.True(length > input.Length);
    }

    [Fact]
    public void Compress_ThousandZerosFollowedByValue()
    {
        byte[] input = new byte[1001];

        input[1000] = 1;

        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, input.Length, output);

        Assert.Equal(
            [0, 255, 0, 255, 0, 255, 0, 235, 1],
            output[..length]);
    }

    [Fact]
    public void Compress_DoesNotIncludeDataBeyondBitmapLength()
    {
        byte[] input =
        [
            1, 2, 3,
            255, 255, 255,
            255, 255
        ];

        byte[] output = new byte[20];

        int length = BitmapCompressor.Compress(input, 3, output);

        Assert.Equal(
            [1, 2, 3],
            output[..length]);
    }

    [Fact]
    public void Compress_RandomInput_ReturnsValidLength()
    {
        var random = new Random(12345);

        for (var test = 0; test < 10_000; test++)
        {
            var input = new byte[random.Next(0, 2048)];
            random.NextBytes(input);

            var output = new byte[input.Length * 2 + 10];

            var length = BitmapCompressor.Compress(
                input,
                input.Length,
                output);

            Assert.InRange(length, 0, output.Length);
        }
    }
}