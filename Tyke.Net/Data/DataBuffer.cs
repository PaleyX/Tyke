using System;
using System.Buffers.Binary;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Tyke.Net.Data;

internal sealed class DataBuffer
{
    private readonly int _areaLength;
    private readonly byte[] _buffer;

    static DataBuffer()
    {
        Encoding.RegisterProvider(
            CodePagesEncodingProvider.Instance);

        AlphaEncoding = Encoding.GetEncoding(1252);
    }

    internal DataBuffer(int length)
    {
        Debug.Assert(length > 0);

        _areaLength = length;

        _buffer = new byte[length];
        CurrentBuffer = this;

        FillArea();
    }

    // most recently set buffer
    internal static DataBuffer CurrentBuffer { get; private set; }

    internal bool IsValidArea() => _areaLength > 0;

    internal int AreaLength => _areaLength;

    // So £ and € etc. works
    private static readonly Encoding AlphaEncoding;

    internal void FillArea(byte value = 32)
    {
        Array.Fill(_buffer, value);
    }

    internal void Insert(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        var copyLength = Math.Min(source.Length, destination.Length);

        source[..copyLength].CopyTo(destination);

        if (destination.Length > copyLength)
        {
            destination[copyLength..].Fill((byte)' ');
        }
    }

    internal void Insert(string text, int offset, int length)
    {
        ArgumentNullException.ThrowIfNull(text);

        // these should never fire - offsets and lengths are
        // checked at compile time
        Debug.Assert(offset >= 0);
        Debug.Assert(length >= 0);
        Debug.Assert(offset + length <= _buffer.Length);

        var field = _buffer.AsSpan(offset, length);

        // Initialise field to spaces.
        field.Fill((byte)' ');

        // Truncate source text to field size.
        var source = text.AsSpan();
        if (source.Length > field.Length)
        {
            source = source[..field.Length];
        }

        AlphaEncoding.GetBytes(source, field);
    }
    
    internal void Insert(ushort value, int offset)
    {
        //Original
        //var bytes = BitConverter.GetBytes(value);
        //Buffer.BlockCopy(bytes, 0, _buffer, offset, 2);

        // Fastest
        //Unsafe.WriteUnaligned(
        //    ref _buffer[offset],
        //    value);

        // Not quite as fast as the Unsafe one but more readable
        BinaryPrimitives.WriteUInt16LittleEndian(
            _buffer.AsSpan(offset),
            value);
    }

    internal void Insert(uint value, int offset)
    {
        BinaryPrimitives.WriteUInt32LittleEndian(
            _buffer.AsSpan(offset),
            value);
    }

    internal ushort GetBinaryU2(int offset)
    {
        return BinaryPrimitives.ReadUInt16LittleEndian(_buffer.AsSpan(offset));
    }

    internal uint GetBinaryU4(int offset)
    {
        return BinaryPrimitives.ReadUInt32LittleEndian(_buffer.AsSpan(offset));
    }

    internal string GetString(int offset, int length)
    {
        return AlphaEncoding.GetString(_buffer, offset, length).TrimEnd();
    }

    // only used in tests - doesn't trim the end of the string
    internal string GetStringExact(int offset, int length)
    {
        return AlphaEncoding.GetString(_buffer, offset, length);
    }

    internal void Write(Stream stream)
    {
        stream.Write(_buffer); 
    }

    internal void Write(StreamWriter stream)
    {
        stream.WriteLine(GetString(0, AreaLength));
    }

    internal void Read(StreamReader stream)
    {
        FillArea();

        var text = stream.ReadLine();
        if (text == null)
        {
            Expressions.Indicators.IsEof = true;
        }
        else
        {
            Expressions.Indicators.IsEof = false;
            Insert(text, 0, text.Length);
        }
    }

    internal void CopyToBuffer(byte[] objectBuffer, int objectOffset, int sourceOffset, int sourceLength)
    {
        Buffer.BlockCopy(_buffer, sourceOffset, objectBuffer, objectOffset, sourceLength);
    }

    public Span<byte> AsSpan(int offset, int length)
        => _buffer.AsSpan(offset, length);

    public ReadOnlySpan<byte> AsReadOnlySpan(int offset, int length)
        => _buffer.AsSpan(offset, length);

    internal int CompareWithBuffer(byte[] sourceBuffer, int sourceOffset, int offset, int length)
    {
        //BUG: offset is not being incremented in the loop below,
        //     so it will always compare to the same byte in the destination
        //     buffer. This is commented out and replaced with a more
        //     efficient implementation using Span<T>.
        //     -- after more testing the Span<T> implementation is correct
        //     and the commented out code is not needed.
        //for(var i = sourceOffset; i < length; ++i)
        //{
        //    if (sourceBuffer[i] < _buffer[offset])
        //        return -1;

        //    if (sourceBuffer[i] > _buffer[offset])
        //        return 1;

        //    ++offset;
        //}

        //return 0;

        var source = sourceBuffer.AsSpan(sourceOffset, length);
        var destination = _buffer.AsSpan(offset, length);

        return source.SequenceCompareTo(destination);
    }

    internal void Increment<T>(int offset) where T : unmanaged, IUnsignedNumber<T>
    {
        ref var value = ref Unsafe.As<byte, T>(ref _buffer[offset]);
        value++;
    }
}