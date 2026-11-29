using System;

namespace Tyke.Net.Tools;

internal static class Postcodes
{
    internal static void ToSortablePostcode(ReadOnlySpan<byte> postcode, Span<byte> output)
    {
        if (output.Length < 8)
            throw new ArgumentException("Output span must be at least 8 bytes.");

        output.Fill((byte)' ');

        if (postcode.IsEmpty)
            return;

        // Trim leading spaces
        while (!postcode.IsEmpty && postcode[0].IsSpace())
            postcode = postcode[1..];

        // Trim trailing spaces
        while (!postcode.IsEmpty && postcode[^1].IsSpace())
            postcode = postcode[..^1];

        if (postcode.IsEmpty)
            return;

        int spacePos = postcode.IndexOf((byte)' ');

        ReadOnlySpan<byte> outward;
        ReadOnlySpan<byte> inward;

        if (spacePos >= 0)
        {
            outward = postcode[..spacePos];
            inward = postcode[(spacePos + 1)..];
        }
        else
        {
            outward = postcode;
            inward = ReadOnlySpan<byte>.Empty;

            if (postcode.Length > 3)
            {
                var candidate = postcode[^3..];

                if (candidate[0].IsDigit() &&
                    candidate[1].IsLetter() &&
                    candidate[2].IsLetter())
                {
                    outward = postcode[..^3];
                    inward = candidate;
                }
            }
        }

        int pos = 0;

        while (pos < outward.Length && outward[pos].IsLetter())
            pos++;

        int areaLength = pos;

        int districtStart = pos;

        while (pos < outward.Length && outward[pos].IsDigit())
            pos++;

        int districtLength = pos - districtStart;

        byte suffix =
            pos < outward.Length
                ? outward[pos].ToUpperInvariant()
                : (byte)' ';

        // Area occupies positions 0-1
        for (int i = 0; i < areaLength && i < 2; i++)
        {
            output[i] = outward[i].ToUpperInvariant();
        }

        // District occupies positions 2-3 and is right aligned
        int districtTargetPos = 4 - districtLength;

        for (int i = 0; i < districtLength && i < 2; i++)
        {
            output[districtTargetPos + i] =
                outward[districtStart + i];
        }

        // Outward suffix occupies position 4
        output[4] = suffix;

        // Inward code occupies positions 5-7
        for (int i = 0; i < inward.Length && i < 3; i++)
        {
            output[5 + i] = inward[i].ToUpperInvariant();
        }
    }

    internal static string ToSortablePostcode(string postcode)
    {
        if (string.IsNullOrWhiteSpace(postcode))
            return new string(' ', 8);

        postcode = postcode.Trim().ToUpperInvariant();

        string outward;
        string inward;

        int spacePos = postcode.IndexOf(' ');

        if (spacePos >= 0)
        {
            outward = postcode[..spacePos];
            inward = postcode[(spacePos + 1)..];
        }
        else
        {
            // Attempt to split full postcode without a space
            inward = "";
            outward = postcode;

            if (postcode.Length > 3)
            {
                string candidate = postcode[^3..];

                if (char.IsDigit(candidate[0]) &&
                    char.IsLetter(candidate[1]) &&
                    char.IsLetter(candidate[2]))
                {
                    outward = postcode[..^3];
                    inward = candidate;
                }
            }
        }

        int pos = 0;

        while (pos < outward.Length && char.IsLetter(outward[pos]))
            pos++;

        string area = outward[..pos];

        int districtStart = pos;

        while (pos < outward.Length && char.IsDigit(outward[pos]))
            pos++;

        string district = outward[districtStart..pos];

        char suffix = pos < outward.Length
            ? outward[pos]
            : ' ';

        string firstFour =
            area +
            district.PadLeft(4 - area.Length);

        return firstFour +
               suffix +
               inward.PadRight(3)[..3];
    }

}
