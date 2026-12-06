using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;

namespace Tyke.Net.ListKnife;

internal class LkToken
{
    private readonly Sections.SectionLkDatabase _database;
    private LkBuffer _buffer;
    private int _tally;
    private long _offset;

    private const int Tmpbufscale = 3;
    private int _bufferTally;

    private readonly List<long> _offsets = [];

    internal LkToken(Sections.SectionLkDatabase database)
    {
        _database = database;
    }

    internal int Tally => _tally;

    internal int BufferTally => _bufferTally;

    internal long StartOffset => _offset;

    internal void AddPerson()
    {
        if (_buffer == null)
        {
            _buffer = new LkBuffer(_database.TempUrn, _database.BitmapLength);
        }
        else
        {
            if (_buffer.Overflow(_database.TempUrn))
            {
                DumpBuffer();
                _buffer.Clear(_database.TempUrn);
            }
        }

        if (_buffer.AddUrn(_database.TempUrn))
            ++_tally;
    }

    internal void AppendData(BinaryReader reader, BinaryWriter writer)
    {
        // move to end of data file
        _offset = writer.Seek(0, SeekOrigin.End);

        foreach (var offset in _offsets)
        {
            reader.BaseStream.Seek(offset, SeekOrigin.Begin);

            // read header
            var valueId = reader.ReadInt32();
            var length = reader.ReadInt32();
            var urnStart = reader.ReadInt32();
            var urnEnd = reader.ReadInt32();
            var uncompressedLength = reader.ReadInt32();

            // write header 
            writer.Write(valueId);
            writer.Write(length);
            writer.Write(urnStart);
            writer.Write(urnEnd);
            writer.Write(uncompressedLength);
            writer.Flush();

            // new
            var buffer = ArrayPool<byte>.Shared.Rent(length);

            try
            {
                var bytesRead = reader.Read(buffer, 0, length);

                if (bytesRead != length)
                    throw new ApplicationException("Bad read appending data");

                writer.Write(buffer, 0, length);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
            // end new

            // Buffer
            // old
            //var buffer = reader.ReadBytes(length);
            //if (buffer.Length != length)
            //    throw new ApplicationException("Bad read appending data");
            //writer.Write(buffer);
            // end old
        }
    }

    //private void DumpBuffer()
    //{
    //    // move to end of temp file, get the offset and store it
    //    long offset = _database.TempWriter.Seek(0, SeekOrigin.End);
    //    _offsets.Add(offset);

    //    int writeLength = 0;

    //    // compression
    //    //byte[] tempBuffer = new byte[_database.BitmapLength * Tmpbufscale];
    //    var tempBuffer = ArrayPool<byte>.Shared.Rent(_database.BitmapLength * Tmpbufscale);

    //    try
    //    {
    //        int compressionLength = CompressIt(_buffer.Buffer, tempBuffer);

    //        // how did it compress? Which are we using
    //        byte[] buffer;
    //        if (compressionLength <= _database.BitmapLength - 50)
    //        {
    //            writeLength = compressionLength;
    //            buffer = tempBuffer;
    //        }
    //        else
    //        {
    //            writeLength = _database.BitmapLength;
    //            buffer = _buffer.Buffer;
    //        }

    //        // bitmap header
    //        _database.TempWriter.Write((int)1);
    //        _database.TempWriter.Write((int)writeLength);
    //        _database.TempWriter.Write((int)_buffer.StartUrn);
    //        _database.TempWriter.Write((int)_buffer.EndUrn);
    //        _database.TempWriter.Write((int)_database.BitmapLength);

    //        _database.TempWriter.Write(buffer, 0, writeLength);
    //    }
    //    finally
    //    {
    //        ArrayPool<byte>.Shared.Return(tempBuffer);
    //    }
    //}

    internal void ForceDump()
    {
        if (_buffer != null)
            DumpBuffer();
    }

    internal bool IsOrphaned(int tempUrn)
    {
        return _buffer != null && _buffer.Overflow(tempUrn);
    }

    internal void RemoveOrphan()
    {
        ForceDump();
        _buffer = null;
    }

    private void DumpBuffer()
    {
        long offset = _database.TempWriter.Seek(0, SeekOrigin.End);
        _offsets.Add(offset);

        int writeLength = 0;

        var tempBuffer =
            ArrayPool<byte>.Shared.Rent(_database.BitmapLength * Tmpbufscale);

        try
        {
            int compressionLength =
                BitmapCompressor.Compress(
                    _buffer.Buffer,
                    _database.BitmapLength,
                    tempBuffer);

            byte[] buffer;

            if (compressionLength <= _database.BitmapLength - 50)
            {
                writeLength = compressionLength;
                buffer = tempBuffer;
            }
            else
            {
                writeLength = _database.BitmapLength;
                buffer = _buffer.Buffer;
            }

            _database.TempWriter.Write(1);
            _database.TempWriter.Write(writeLength);
            _database.TempWriter.Write(_buffer.StartUrn);
            _database.TempWriter.Write(_buffer.EndUrn);
            _database.TempWriter.Write(_database.BitmapLength);

            _database.TempWriter.Write(buffer, 0, writeLength);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(tempBuffer);
        }
    }

    //private int CompressIt(byte[] pin, byte[] pout)
    //{
    //    var sequence = 0;

    //    // get used length
    //    int i = pin.Length - 1;
    //    int usedLength = _database.BitmapLength;

    //    while (i >= 0)
    //    {
    //        if (pin[i] != 0)
    //            break;

    //        --usedLength;
    //        --i;
    //    }

    //    // Compress away
    //    i = 0;
    //    int o = 0;
    //    while(i < usedLength)
    //    {
    //        if (i < usedLength && pin[i] == 255)
    //        {
    //            sequence = 0;
    //            while (i < usedLength && pin[i] == 255)
    //            {
    //                ++i;
    //                if (++sequence == 255)
    //                    break;
    //            }
    //            pout[o++] = 255;
    //            pout[o++] = Convert.ToByte(sequence);
    //        }

    //        if (i < usedLength && pin[i] == 0)
    //        {
    //            sequence = 0;
    //            while (i < usedLength && pin[i] == 0)
    //            {
    //                ++i;
    //                if (++sequence == 255)
    //                    break;
    //            }
    //            pout[o++] = 0;
    //            pout[o++] = Convert.ToByte(sequence);
    //        }

    //        if (i < usedLength && pin[i] != 0 && pin[i] != 255)
    //        {
    //            pout[o++] = pin[i++];
    //        }
    //    }

    //    return o;
    //}
}