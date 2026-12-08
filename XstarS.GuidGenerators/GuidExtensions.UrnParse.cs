using System;
using System.Diagnostics.CodeAnalysis;
#if NET10_0_OR_GREATER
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
}
