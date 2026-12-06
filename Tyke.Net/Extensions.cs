using System;
using System.Runtime.CompilerServices;

namespace Tyke.Net;

public static class Extensions
{
    extension(byte b)
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte ToUpperInvariant()
        {
            return (b >= 'a' && b <= 'z')
                ? (byte)(b & ~0x20)
                : b;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsDigit()
            => b >= '0' && b <= '9';

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsLetter()
            => (b >= 'A' && b <= 'Z') ||
               (b >= 'a' && b <= 'z');

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsSpace() => b == ' ';
    }

    extension(ReadOnlySpan<byte> span)
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsSpaces()
        {
            foreach (var b in span)
            {
                if (!b.IsSpace())
                    return false;
            }
            return true;
        }
    }
}
