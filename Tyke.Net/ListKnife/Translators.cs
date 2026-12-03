using System;
using System.IO;
using System.IO.MemoryMappedFiles;

namespace Tyke.Net.ListKnife;

internal class Translators
{
    private readonly long _maxPermUrn;

    internal Translators(string transPathname, string directory)
    {
        TransPathname = transPathname;
        Directory = directory;
    }

    private string TransPathname { get; }
    private string Directory { get; }

    internal void CreateTemp2Perm()
    {
        var pathname = Path.Combine(Directory, "TempPerm.dat");

        try
        {
            using var ostream = new FileStream(
                pathname,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None);

            // Because urns are 1 based and offsets are 0 based,
            // we need to write a 0 at the beginning of the file
            // - other than that this method is just file copy
            ostream.Write(BitConverter.GetBytes(0));

            using var istream = new FileStream(
                TransPathname,
                FileMode.Open,
                FileAccess.Read,
                FileShare.None);

            istream.CopyTo(ostream);
        }
        catch (Exception e)
        {
            throw new ApplicationException(
                "Error creating Temp to Perm file",
                e);
        }
    }

    //internal void CreatePerm2TempOld()
    //{
    //    var pathname = Path.Combine(Directory, "PermTemp.dat");

    //    try
    //    {
    //        using FileStream istream = new(TransPathname, FileMode.Open, FileAccess.Read, FileShare.None),
    //                         ostream = new(pathname, FileMode.CreateNew, FileAccess.Write, FileShare.None);
    //        using var reader = new BinaryReader(istream);
    //        using var writer = new BinaryWriter(ostream);

    //        int max = 0;
    //        int urn = 0;
    //        int read = 0;

    //        // translate
    //        var count = reader.BaseStream.Length / sizeof(int);

    //        for (long i = 0; i < count; i++)
    //        {
    //            var temp = reader.ReadInt32();

    //            ++read;

    //            // A test
    //            if (temp > max)
    //                max = temp;

    //            // so it can handle 64 bit seeks - rest of code really should do the same
    //            // because the translators won't work otherwise - the urns should be stored
    //            // as 64 bit not 32 - will take up room though
    //            var seekPos = (long)temp * (long)sizeof(int);
    //            var seek = writer.BaseStream.Seek(seekPos, SeekOrigin.Begin);
    //            //long seek = writer.Seek(temp * sizeof(Int32), SeekOrigin.Begin);
    //            Debug.Assert(seek == seekPos);
    //            writer.Write(++urn);
    //        }

    //        //Debug.Assert(max == MaxPermUrn);
    //        Debug.Assert(read == reader.BaseStream.Length / sizeof(int));
    //    }
    //    catch (Exception e)
    //    {
    //        throw new ApplicationException("Error creating Perm to Temp file: " + e.Message);
    //    }
    //}

    internal void CreatePerm2Temp()
    {
        var pathname = Path.Combine(Directory, "PermTemp.dat");

        try
        {
            //TODO: should be able to pass in the maxTempUrn from lkdatabase
            //
            // First pass - determine maximum temp URN so
            // we know how large the output file needs to be.
            //
            int maxTemp = 0;

            using (var stream = new FileStream(
                TransPathname,
                FileMode.Open,
                FileAccess.Read,
                FileShare.None))
            using (var reader = new BinaryReader(stream))
            {
                var count = stream.Length / sizeof(int);

                for (long i = 0; i < count; i++)
                {
                    var temp = reader.ReadInt32();

                    if (temp > maxTemp)
                        maxTemp = temp;
                }
            }

            var fileLength = ((long)maxTemp + 1) * sizeof(int);

            //
            // Create the output file at its final size.
            //
            using var outputStream = new FileStream(
                pathname,
                FileMode.CreateNew,
                FileAccess.ReadWrite,
                FileShare.None);

            outputStream.SetLength(fileLength);

            using var mappedFile = MemoryMappedFile.CreateFromFile(
                outputStream,
                null,
                fileLength,
                MemoryMappedFileAccess.ReadWrite, // ReadWrite required to create file
                HandleInheritability.None,
                false);

            using var accessor = mappedFile.CreateViewAccessor(
                0,
                fileLength,
                MemoryMappedFileAccess.Write);

            //
            // Second pass - build the translator.
            //
            using var inputStream = new FileStream(
                TransPathname,
                FileMode.Open,
                FileAccess.Read,
                FileShare.None);

            using var inputReader = new BinaryReader(inputStream);

            var entries = inputStream.Length / sizeof(int);

            int urn = 0;

            for (long i = 0; i < entries; i++)
            {
                var temp = inputReader.ReadInt32();

                var offset = (long)temp * sizeof(int);

                accessor.Write(offset, ++urn);
            }
        }
        catch (Exception e)
        {
            throw new ApplicationException(
                $"Error creating Perm to Temp file: {e.Message}",
                e);
        }
    }
}