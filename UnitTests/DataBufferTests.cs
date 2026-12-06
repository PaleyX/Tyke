using Tyke.Net.Data;

namespace UnitTests;

[Collection("Non-Parallel Collection")]
public class DataBufferTests
{
    [Fact]
    public void Insert_String_Longer_Than_Field_Size_Truncates()
    {
        const string data = "Hello there, how are you";

        var buffer = new DataBuffer(1024);
        buffer.Insert(data, 0, 10);

        var inserted = buffer.GetString(0, 10);

        Assert.Equal(data[..10], inserted);
    }

    [Fact]
    public void Buffer_Insert_SameLength()
    {
        var source = CreateBuffer("ABCDE");
        var destination = CreateBuffer("     ");

        //destination.Insert(source, 0, 5, 0, 5);
        destination.Insert(source.AsReadOnlySpan(0, 5), destination.AsSpan(0, 5));

        Assert.Equal("ABCDE", destination.GetStringExact(0, 5));
    }

    [Fact]
    public void Buffer_Insert_SourceShorterThanDestination()
    {
        var source = CreateBuffer("ABC");
        var destination = CreateBuffer("XXXXXXXX");

        //destination.Insert(source, 0, 3, 0, 8);
        destination.Insert(source.AsReadOnlySpan(0, 3), destination.AsSpan(0, 8));

        Assert.Equal("ABC     ", destination.GetStringExact(0, 8));
    }

    [Fact]
    public void Buffer_Insert_SourceLongerThanDestination()
    {
        var source = CreateBuffer("ABCDEFG");
        var destination = CreateBuffer("XXX");

        //destination.Insert(source, 0, 7, 0, 3);
        destination.Insert(source.AsReadOnlySpan(0, 7), destination.AsSpan(0, 3));

        Assert.Equal("ABC", destination.GetStringExact(0, 3));
    }

    [Fact]
    public void Buffer_Insert_SameBuffer_NoOverlap()
    {
        var buffer = CreateBuffer("ABCDEFGHIJ");

        //buffer.Insert(buffer, 0, 3, 6, 3);
        buffer.Insert(buffer.AsReadOnlySpan(0, 3), buffer.AsSpan(6, 3));

        Assert.Equal("ABCDEFABCJ", buffer.GetStringExact(0, 10));
    }

    [Fact]
    public void Buffer_Insert_SameBuffer_OverlapForward()
    {
        var buffer = CreateBuffer("ABCDEFGHIJ");

        //buffer.Insert(buffer, 0, 5, 2, 5);
        buffer.Insert(buffer.AsReadOnlySpan(0, 5), buffer.AsSpan(2, 5));

        Assert.Equal("ABABCDEHIJ", buffer.GetStringExact(0, 10));
    }

    [Fact]
    public void Buffer_Insert_SameBuffer_OverlapBackward()
    {
        var buffer = CreateBuffer("ABCDEFGHIJ");

        //buffer.Insert(buffer, 2, 5, 0, 5);
        buffer.Insert(buffer.AsReadOnlySpan(2, 5), buffer.AsSpan(0, 5));

        Assert.Equal("CDEFGFGHIJ", buffer.GetString(0, 10));
    }

    [Fact]
    public void Buffer_Insert_SameBuffer_OverlapAndPad()
    {
        var buffer = CreateBuffer("ABCDEFGHIJ");

        //buffer.Insert(buffer, 0, 3, 2, 6);
        buffer.Insert(buffer.AsReadOnlySpan(0, 3), buffer.AsSpan(2, 6));

        Assert.Equal("ABABC   IJ", buffer.GetStringExact(0, 10));
    }

    [Fact]
    public void Buffer_Insert_ToSelf()
    {
        var buffer = CreateBuffer("ABCDEFGHIJ");

        //buffer.Insert(buffer, 2, 5, 2, 5);
        buffer.Insert(buffer.AsReadOnlySpan(2, 5), buffer.AsSpan(2, 5));
        
        Assert.Equal("ABCDEFGHIJ", buffer.GetStringExact(0, 10));
    }

    [Fact]
    public void Buffer_Insert_PadsDestinationWithSpaces()
    {
        var buffer = CreateBuffer("ABCDEFGHIJ");

        //buffer.Insert(buffer, 0, 3, 5, 6);
        buffer.Insert(buffer.AsReadOnlySpan(0, 3), buffer.AsSpan(5, 6));

        Assert.Equal("ABCDEABC   ", buffer.GetStringExact(0, 11));
    }

    [Fact]
    public void InsertAndRead_PoundSign()
    {
        var buffer = new DataBuffer(20);

        buffer.Insert("£100", 0, 20);

        Assert.Equal("£100", buffer.GetString(0, 20));
    }

    [Theory]
    [InlineData("£")]
    [InlineData("€")]
    [InlineData("é")]
    [InlineData("ö")]
    [InlineData("ü")]
    [InlineData("ñ")]
    public void InsertAndRead_ExtendedCharacters(string value)
    {
        var buffer = new DataBuffer(20);

        buffer.Insert(value, 0, 20);

        Assert.Equal(value, buffer.GetString(0, 20));
    }

    private static DataBuffer CreateBuffer(string text, int size = 50)
    {
        var buffer = new DataBuffer(size);
        buffer.Insert(text, 0, text.Length);
        return buffer;
    }
}
