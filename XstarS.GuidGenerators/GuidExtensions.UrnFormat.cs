using System;
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
using System.Diagnostics;
using System.Runtime.CompilerServices;
#endif

namespace XNetEx.Guids;

static partial class GuidExtensions
{
    /// <summary>
    /// Returns a URN string representation
    /// of the value of this <see cref="Guid"/> instance.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <returns>The value of this <see cref="Guid"/>, represented as a series
    /// of lowercase hexadecimal digits in the URN format.</returns>
    public static string ToUrnString(this Guid guid)
    {
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        const int urnFormatLength = 9 + 36;
        return string.Create(urnFormatLength, guid, GuidExtensions.FormatUrnCore);
#else
        return "urn:uuid:" + guid.ToString("D");
#endif
    }

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
    /// <summary>
    /// Tries to write the <see cref="Guid"/> instance
    /// into the provided character span in the URN format.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <param name="destination">The span in which
    /// to write the <see cref="Guid"/> as a span of characters.</param>
    /// <param name="charsWritten">When this method returns <see langword="true"/>,
    /// contains the number of characters written into the span.</param>
    /// <returns><see langword="true"/> if the formatting operation was successful;
    /// otherwise, <see langword="false"/>.</returns>
    public static bool TryFormatUrn(
        this Guid guid, Span<char> destination, out int charsWritten)
    {
        const int urnFormatLength = 9 + 36;
        if (destination.Length < urnFormatLength)
        {
            charsWritten = 0;
            return false;
        }

        GuidExtensions.FormatUrnCore(destination, guid);
        charsWritten = urnFormatLength;
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void FormatUrnCore(Span<char> destination, Guid value)
    {
        const int urnFormatLength = 9 + 36;
        Debug.Assert(destination.Length >= urnFormatLength);
        ((ReadOnlySpan<char>)"urn:uuid:").CopyTo(destination);
        var guidBuffer = destination[9..urnFormatLength];
        var result = value.TryFormat(guidBuffer, out var guidCharsWritten, "D");
        Debug.Assert(result && (guidCharsWritten == 36));
    }
#endif

#if NET8_0_OR_GREATER
    /// <summary>
    /// Tries to write the <see cref="Guid"/> instance as UTF-8
    /// into the provided byte span in the URN format.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <param name="utf8Destination">The span in which
    /// to write the <see cref="Guid"/> as a span of UTF-8 bytes.</param>
    /// <param name="bytesWritten">When this method returns <see langword="true"/>,
    /// contains the number of bytes written into the span.</param>
    /// <returns><see langword="true"/> if the formatting operation was successful;
    /// otherwise, <see langword="false"/>.</returns>
    public static bool TryFormatUrn(
        this Guid guid, Span<byte> utf8Destination, out int bytesWritten)
    {
        const int urnFormatLength = 9 + 36;
        if (utf8Destination.Length < urnFormatLength)
        {
            bytesWritten = 0;
            return false;
        }

        "urn:uuid:"u8.CopyTo(utf8Destination);
        var guidBuffer = utf8Destination[9..urnFormatLength];
        var result = guid.TryFormat(guidBuffer, out var guidBytesWritten, "D");
        Debug.Assert(result && (guidBytesWritten == 36));
        bytesWritten = urnFormatLength;
        return true;
    }
#endif
}
