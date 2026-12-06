using System.Buffers.Binary;
using Tyke.Net.Data;

namespace UnitTests;

public sealed class DataBufferCompareWithBufferTests
{
    [Fact]
    public void CompareWithBuffer_EqualBuffers_ReturnsZero()
    {
        var buffer = new DataBuffer(10);

        buffer.Insert("ABCDE", 0, 5);

        var source = new[]
        {
            (byte)'A',
            (byte)'B',
            (byte)'C',
            (byte)'D',
            (byte)'E'
        };

        var result = buffer.CompareWithBuffer(
            source,
            0,
            0,
            5);

        Assert.Equal(0, result);
    }

    [Fact]
    public void CompareWithBuffer_SourceLessThanDestination_ReturnsNegative()
    {
        var buffer = new DataBuffer(10);

        buffer.Insert("BBCDE", 0, 5);

        var source = new byte[]
        {
            (byte)'A',
            (byte)'B',
            (byte)'C',
            (byte)'D',
            (byte)'E'
        };

        var result = buffer.CompareWithBuffer(
            source,
            0,
            0,
            5);

        Assert.True(result < 0);
    }

    [Fact]
    public void CompareWithBuffer_SourceGreaterThanDestination_ReturnsPositive()
    {
        var buffer = new DataBuffer(10);

        buffer.Insert("ABCDE", 0, 5);

        var source = new[]
        {
            (byte)'B',
            (byte)'B',
            (byte)'C',
            (byte)'D',
            (byte)'E'
        };

        var result = buffer.CompareWithBuffer(
            source,
            0,
            0,
            5);

        Assert.True(result > 0);
    }

    [Fact]
    public void CompareWithBuffer_DifferenceAfterFirstByte_IsDetected()
    {
        var buffer = new DataBuffer(10);

        buffer.Insert("ABXDE", 0, 5);

        var source = new byte[]
        {
            (byte)'A',
            (byte)'B',
            (byte)'C',
            (byte)'D',
            (byte)'E'
        };

        var result = buffer.CompareWithBuffer(
            source,
            0,
            0,
            5);

        Assert.True(result < 0);
    }

    [Fact]
    public void CompareWithBuffer_SourceOffset_IsUsedCorrectly()
    {
        var buffer = new DataBuffer(10);

        buffer.Insert("ABCDE", 0, 5);

        var source = new byte[]
        {
            (byte)'X',
            (byte)'Y',
            (byte)'A',
            (byte)'B',
            (byte)'C',
            (byte)'D',
            (byte)'E'
        };

        var result = buffer.CompareWithBuffer(
            source,
            2,
            0,
            5);

        Assert.Equal(0, result);
    }

    [Fact]
    public void CompareWithBuffer_DestinationOffset_IsUsedCorrectly()
    {
        var buffer = new DataBuffer(20);

        buffer.Insert("XXXXXABCDE", 0, 10);

        var source = new byte[]
        {
            (byte)'A',
            (byte)'B',
            (byte)'C',
            (byte)'D',
            (byte)'E'
        };

        var result = buffer.CompareWithBuffer(
            source,
            0,
            5,
            5);

        Assert.Equal(0, result);
    }

    [Fact]
    public void CompareWithBuffer_OnlySpecifiedLengthIsCompared()
    {
        var buffer = new DataBuffer(10);

        buffer.Insert("ABCDE", 0, 5);

        var source = new byte[]
        {
            (byte)'A',
            (byte)'B',
            (byte)'C',
            (byte)'X',
            (byte)'Y'
        };

        var result = buffer.CompareWithBuffer(
            source,
            0,
            0,
            3);

        Assert.Equal(0, result);
    }

    [Fact]
    public void CompareWithBuffer_ZeroLength_ReturnsZero()
    {
        var buffer = new DataBuffer(10);

        var source = Array.Empty<byte>();

        var result = buffer.CompareWithBuffer(
            source,
            0,
            0,
            0);

        Assert.Equal(0, result);
    }

    [Fact]
    public void CompareWithBuffer_SourceByteSmallerAtFinalPosition_ReturnsNegative()
    {
        var buffer = new DataBuffer(10);

        buffer.Insert("ABCDE", 0, 5);

        var source = new byte[]
        {
            (byte)'A',
            (byte)'B',
            (byte)'C',
            (byte)'D',
            (byte)'C'
        };

        var result = buffer.CompareWithBuffer(
            source,
            0,
            0,
            5);

        Assert.True(result < 0);
    }

    [Fact]
    public void CompareWithBuffer_SourceByteGreaterAtFinalPosition_ReturnsPositive()
    {
        var buffer = new DataBuffer(10);

        buffer.Insert("ABCDE", 0, 5); 

        var source = new byte[]
        {
            (byte)'A',
            (byte)'B',
            (byte)'C',
            (byte)'D',
            (byte)'F'
        };

        var result = buffer.CompareWithBuffer(
            source,
            0,
            0,
            5);

        Assert.True(result > 0);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(20, 30)]
    [InlineData(30, 20)]
    public void CompareWithBuffer_BinaryCompares(int x, int y)
    {
        var buffer1 = new DataBuffer(10);
        var buffer2 = new byte[10];
        buffer1.Insert((uint)x, 0);
        buffer2.AsSpan().Fill((byte)' ');

        BinaryPrimitives.WriteUInt32LittleEndian(
            buffer2.AsSpan(0),
            (uint)y);
        
        var result = buffer1.CompareWithBuffer(buffer2, 0, 0, 10);

        Assert.Equal(y - x, result);
    }
}