using System;
using System.Diagnostics.CodeAnalysis;
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
using System.Diagnostics;
using System.Runtime.CompilerServices;
#endif

namespace XNetEx.Guids;

static partial class GuidExtensions
{
    extension(Guid)
    {
        /// <summary>
        /// Converts the string representation of a GUID to the equivalent
        /// <see cref="Guid"/> structure, provided that the string is in the URN format.
        /// </summary>
        /// <param name="input">The string to convert.</param>
        /// <returns>A structure that contains the value that was parsed.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="input"/> is <see langword="null"/>.</exception>
        /// <exception cref="FormatException">
        /// <paramref name="input"/> is not in the URN format.</exception>
        public static Guid ParseUrn(
            [StringSyntax(StringSyntaxAttribute.Uri)] string input)
        {
            ArgumentNullException.ThrowIfNull(input);

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            return GuidExtensions.ParseUrn((ReadOnlySpan<char>)input);
#else
            var guidUrnString = input.Trim();
            if (!guidUrnString.StartsWith("urn:uuid:", StringComparison.OrdinalIgnoreCase))
            {
                throw new FormatException("Guid URN should start with \"urn:uuid:\".");
            }

            var guidString = guidUrnString[9..];
            return Guid.ParseExact(guidString, "D");
#endif
        }

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        /// <summary>
        /// Converts the character span representation of a GUID to the equivalent
        /// <see cref="Guid"/> structure, provided that the string is in the URN format.
        /// </summary>
        /// <param name="input">A read-only span containing
        /// the characters representing the GUID to convert.</param>
        /// <returns>A structure that contains the value that was parsed.</returns>
        /// <exception cref="FormatException">
        /// <paramref name="input"/> is not in the URN format.</exception>
        public static Guid ParseUrn(
            [StringSyntax(StringSyntaxAttribute.Uri)] ReadOnlySpan<char> input)
        {
            var guidUrnString = input.Trim();
            if (!guidUrnString.StartsWith("urn:uuid:", StringComparison.OrdinalIgnoreCase))
            {
                throw new FormatException("Guid URN should start with \"urn:uuid:\".");
            }

            var guidString = guidUrnString[9..];
            return Guid.ParseExact(guidString, "D");
        }
#endif

#if NET10_0_OR_GREATER
        /// <summary>
        /// Converts the UTF-8 byte span representation of a GUID to the equivalent
        /// <see cref="Guid"/> structure, provided that the string is in the URN format.
        /// </summary>
        /// <param name="utf8Text">A read-only span containing
        /// the UTF-8 bytes representing the GUID to convert.</param>
        /// <returns>A structure that contains the value that was parsed.</returns>
        /// <exception cref="FormatException">
        /// <paramref name="utf8Text"/> is not in the URN format.</exception>
        [OverloadResolutionPriority(-1)]
        public static Guid ParseUrn(
            [StringSyntax(StringSyntaxAttribute.Uri)] ReadOnlySpan<byte> utf8Text)
        {
            const int urnFormatLength = 9 + 36;
            var guidUrnString = utf8Text.TrimUtf8();
            if (!GuidExtensions.StartsWithUrnUuid(guidUrnString))
            {
                throw new FormatException("Guid URN should start with \"urn:uuid:\".");
            }
            if ((guidUrnString.Length != urnFormatLength) || (guidUrnString[9 + 8] != (byte)'-'))
            {
                throw new FormatException(
                    "Guid should contain 32 digits with 4 dashes " +
                    "(xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx).");
            }

            var guidString = guidUrnString[9..];
            return Guid.Parse(guidString);
        }
#endif

        /// <summary>
        /// Converts the string representation of a GUID to the equivalent
        /// <see cref="Guid"/> structure, provided that the string is in the URN format.
        /// </summary>
        /// <param name="input">The string to convert.</param>
        /// <param name="result">When this method returns <see langword="true"/>,
        /// contains the parsed <see cref="Guid"/> value.</param>
        /// <returns><see langword="true"/> if the parse operation was successful;
        /// otherwise, <see langword="false"/>.</returns>
        public static bool TryParseUrn([NotNullWhen(true)]
            [StringSyntax(StringSyntaxAttribute.Uri)] string? input, out Guid result)
        {
            if (input is null)
            {
                result = default(Guid);
                return false;
            }

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            return GuidExtensions.TryParseUrn((ReadOnlySpan<char>)input, out result);
#else
            var guidUrnString = input.Trim();
            if (!guidUrnString.StartsWith("urn:uuid:", StringComparison.OrdinalIgnoreCase))
            {
                result = default(Guid);
                return false;
            }

            var guidString = guidUrnString[9..];
            return Guid.TryParseExact(guidString, "D", out result);
#endif
        }

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        /// <summary>
        /// Converts the character span representation of a GUID to the equivalent
        /// <see cref="Guid"/> structure, provided that the string is in the URN format.
        /// </summary>
        /// <param name="input">A read-only span containing
        /// the characters representing the GUID to convert.</param>
        /// <param name="result">When this method returns <see langword="true"/>,
        /// contains the parsed <see cref="Guid"/> value.</param>
        /// <returns><see langword="true"/> if the parse operation was successful;
        /// otherwise, <see langword="false"/>.</returns>
        public static bool TryParseUrn(
            [StringSyntax(StringSyntaxAttribute.Uri)] ReadOnlySpan<char> input, out Guid result)
        {
            var guidUrnString = input.Trim();
            if (!guidUrnString.StartsWith("urn:uuid:", StringComparison.OrdinalIgnoreCase))
            {
                result = default(Guid);
                return false;
            }

            var guidString = guidUrnString[9..];
            return Guid.TryParseExact(guidString, "D", out result);
        }
#endif

#if NET10_0_OR_GREATER
        /// <summary>
        /// Converts the UTF-8 byte span representation of a GUID to the equivalent
        /// <see cref="Guid"/> structure, provided that the string is in the URN format.
        /// </summary>
        /// <param name="utf8Text">A read-only span containing
        /// the UTF-8 bytes representing the GUID to convert.</param>
        /// <param name="result">When this method returns <see langword="true"/>,
        /// contains the parsed <see cref="Guid"/> value.</param>
        /// <returns><see langword="true"/> if the parse operation was successful;
        /// otherwise, <see langword="false"/>.</returns>
        [OverloadResolutionPriority(-1)]
        public static bool TryParseUrn(
            [StringSyntax(StringSyntaxAttribute.Uri)] ReadOnlySpan<byte> utf8Text, out Guid result)
        {
            const int urnFormatLength = 9 + 36;
            var guidUrnString = utf8Text.TrimUtf8();
            if (!GuidExtensions.StartsWithUrnUuid(guidUrnString))
            {
                result = default(Guid);
                return false;
            }
            if ((guidUrnString.Length != urnFormatLength) || (guidUrnString[9 + 8] != (byte)'-'))
            {
                result = default(Guid);
                return false;
            }

            var guidString = guidUrnString[9..];
            return Guid.TryParse(guidString, out result);
        }
#endif
    }

#if NET10_0_OR_GREATER
    private static bool StartsWithUrnUuid(ReadOnlySpan<byte> span) => span is
    [
        (byte)'u' or (byte)'U', (byte)'r' or (byte)'R',
        (byte)'n' or (byte)'N', (byte)':',
        (byte)'u' or (byte)'U', (byte)'u' or (byte)'U',
        (byte)'i' or (byte)'I', (byte)'d' or (byte)'D',
        (byte)':', ..
    ];
#endif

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
