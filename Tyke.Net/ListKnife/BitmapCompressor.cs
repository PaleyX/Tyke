namespace Tyke.Net.ListKnife;

internal static class BitmapCompressor
{
    internal static int Compress(byte[] input, int bitmapLength, byte[] output)
    {
        // get used length
        var i = input.Length - 1;
        var usedLength = bitmapLength;

        while (i >= 0)
        {
            if (input[i] != 0)
                break;

            --usedLength;
            --i;
        }

        // Run Length Encoding on 0 and 255 values,
        // copying other values to the output array as-is.
        i = 0;
        var o = 0;

        while (i < usedLength)
        {
            var value = input[i];

            if (value is not (0 or 0xff))
            {
                output[o++] = value;
                i++;
                continue;
            }

            var sequence = 0;

            while (i < usedLength && input[i] == value)
            {
                i++;

                if (++sequence == 0xff)
                    break;
            }

            output[o++] = value;
            output[o++] = (byte)sequence;
        }

        return o;
    }
}