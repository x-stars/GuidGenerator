using System;
using System.Diagnostics.CodeAnalysis;
#if NET10_0_OR_GREATER
using System.Runtime.CompilerServices;
#endif

namespace XNetEx.Guids;

static partial class Uuid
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
        return GuidExtensions.ParseUrn(input);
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
        return GuidExtensions.ParseUrn(input);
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
        return GuidExtensions.ParseUrn(utf8Text);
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
        return GuidExtensions.TryParseUrn(input, out result);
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
        return GuidExtensions.TryParseUrn(input, out result);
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
        return GuidExtensions.TryParseUrn(utf8Text, out result);
    }
#endif

    /// <summary>
    /// Returns a URN string representation
    /// of the value of this <see cref="Guid"/> instance.
    /// </summary>
    /// <param name="value">The <see cref="Guid"/> to convert.</param>
    /// <returns>The value of this <see cref="Guid"/>, represented as a series
    /// of lowercase hexadecimal digits in the URN format.</returns>
    public static string ToUrnString(Guid value)
    {
        return GuidExtensions.ToUrnString(value);
    }

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
    /// <summary>
    /// Tries to write the <see cref="Guid"/> instance
    /// into the provided character span in the URN format.
    /// </summary>
    /// <param name="value">The <see cref="Guid"/> to write.</param>
    /// <param name="destination">The span in which
    /// to write the <see cref="Guid"/> as a span of characters.</param>
    /// <param name="charsWritten">When this method returns <see langword="true"/>,
    /// contains the number of characters written into the span.</param>
    /// <returns><see langword="true"/> if the formatting operation was successful;
    /// otherwise, <see langword="false"/>.</returns>
    public static bool TryFormatUrn(
        Guid value, Span<char> destination, out int charsWritten)
    {
        return GuidExtensions.TryFormatUrn(value, destination, out charsWritten);
    }
#endif

#if NET8_0_OR_GREATER
    /// <summary>
    /// Tries to write the <see cref="Guid"/> instance as UTF-8
    /// into the provided byte span in the URN format.
    /// </summary>
    /// <param name="value">The <see cref="Guid"/> to write.</param>
    /// <param name="utf8Destination">The span in which
    /// to write the <see cref="Guid"/> as a span of UTF-8 bytes.</param>
    /// <param name="bytesWritten">When this method returns <see langword="true"/>,
    /// contains the number of bytes written into the span.</param>
    /// <returns><see langword="true"/> if the formatting operation was successful;
    /// otherwise, <see langword="false"/>.</returns>
    public static bool TryFormatUrn(
        Guid value, Span<byte> utf8Destination, out int bytesWritten)
    {
        return GuidExtensions.TryFormatUrn(value, utf8Destination, out bytesWritten);
    }
#endif
}
