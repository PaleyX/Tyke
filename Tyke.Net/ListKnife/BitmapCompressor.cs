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

        // compress away
        i = 0;
        var o = 0;

        while (i < usedLength)
        {
            int sequence;

            switch (input[i])
            {
                case 0xff:
                {
                    sequence = 0;

                    while (i < usedLength && input[i] == 0xff)
                    {
                        ++i;

                        if (++sequence == 0xff)
                            break;
                    }

                    output[o++] = 0xff;
                    output[o++] = (byte)sequence;
                    break;
                }
                case 0:
                {
                    sequence = 0;

                    while (i < usedLength && input[i] == 0)
                    {
                        ++i;

                        if (++sequence == 0xff)
                            break;
                    }

                    output[o++] = 0;
                    output[o++] = (byte)sequence;
                    break;
                }
                default:
                {
                    //if (input[i] != 0 && input[i] != 0xff)
                    //{
                        output[o++] = input[i++];
                    //}

                    break;
                }
            }
        }

        return o;
    }
}