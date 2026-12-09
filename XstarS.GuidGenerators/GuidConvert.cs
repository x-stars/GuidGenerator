using System;

namespace XNetEx.Guids;

#if !UUIDREV_DISABLE
/// <summary>
/// Provides RFC 4122/9562 compliant constants and operations for <see cref="Guid"/>.
/// </summary>
#else
/// <summary>
/// Provides RFC 4122 compliant constants and operations for <see cref="Guid"/>.
/// </summary>
#endif
public static partial class Uuid
{
    /// <summary>
    /// A read-only instance of the <see cref="Guid"/> structure whose value is all ones.
    /// </summary>
#if !UUIDREV_DISABLE
    public
#else
    internal
#endif
    static readonly Guid MaxValue = new(
        // ffffffff-ffff-ffff-ffff-ffffffffffff
        0xffffffff, 0xffff, 0xffff,
        0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff);

    /// <summary>
    /// Returns a new RFC 4122 <see cref="Guid"/> instance of the specified
    /// <see cref="GuidVersion"/> with all other fields set to zero.
    /// This method is useful when building a GUID by components.
    /// </summary>
    /// <param name="version">The version of the new <see cref="Guid"/> instance.</param>
    /// <returns>A new RFC 4122 <see cref="Guid"/> instance of
    /// <paramref name="version"/> with all other fields set to zero.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="version"/> is not a valid <see cref="GuidVersion"/> value.</exception>
    public static Guid EmptyOf(GuidVersion version)
    {
        if (version > (GuidVersion)/*MaxValue*/15)
        {
            throw new ArgumentOutOfRangeException(nameof(version));
        }

        return new Guid(
            // 00000000-0000-x000-8000-000000000000
            0, 0, (short)((uint)version << (3 * 4)), 0x80, 0, 0, 0, 0, 0, 0, 0);
    }

#if NET7_0_OR_GREATER
    /// <summary>
    /// Creates a new <see cref="Guid"/> instance
    /// by using the specified 128-bit unsigned integer.
    /// </summary>
    /// <param name="value">A 128-bit unsigned integer
    /// containing the value of the GUID.</param>
    /// <returns>A new <see cref="Guid"/> instance
    /// of the specified 128-bit unsigned integer.</returns>
    [CLSCompliant(false)]
    public static Guid FromUInt128(UInt128 value)
    {
        return GuidExtensions.FromUInt128(value);
    }
#endif

    /// <summary>
    /// Creates a new <see cref="Guid"/> instance
    /// by using the specified byte array in big-endian order.
    /// </summary>
    /// <param name="bytes">A 16-element byte array
    /// containing the fields of the GUID in big-endian order.</param>
    /// <returns>A new <see cref="Guid"/> instance of the specified byte array.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="bytes"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="bytes"/> is not 16 bytes long.</exception>
    public static Guid FromByteArray(byte[] bytes)
    {
        return GuidExtensions.FromUuidByteArray(bytes);
    }

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
    /// <summary>
    /// Creates a new <see cref="Guid"/> instance
    /// by using the specified read-only byte span in big-endian order.
    /// </summary>
    /// <param name="bytes">A 16-element read-only span
    /// containing the bytes of the fields of the GUID in big-endian order.</param>
    /// <returns>A new <see cref="Guid"/> instance of the specified byte span.</returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="bytes"/> is not 16 bytes long.</exception>
    public static Guid FromBytes(ReadOnlySpan<byte> bytes)
    {
        return GuidExtensions.FromUuidBytes(bytes);
    }
#endif

#if NET7_0_OR_GREATER
    /// <summary>
    /// Returns a 128-bit unsigned integer
    /// that contains the value of the <see cref="Guid"/>.
    /// </summary>
    /// <param name="value">The <see cref="Guid"/> to convert.</param>
    /// <returns>A 128-bit unsigned integer
    /// that contains the value of the <see cref="Guid"/>.</returns>
    [CLSCompliant(false)]
    public static UInt128 ToUInt128(Guid value)
    {
        return GuidExtensions.ToUInt128(value);
    }
#endif

    /// <summary>
    /// Returns a 16-element byte array that contains the fields
    /// of the <see cref="Guid"/> in big-endian order.
    /// </summary>
    /// <param name="value">The <see cref="Guid"/> to convert.</param>
    /// <returns>A 16-element byte array that contains the fields
    /// of the <see cref="Guid"/> in big-endian order.</returns>
    public static byte[] ToByteArray(Guid value)
    {
        return GuidExtensions.ToUuidByteArray(value);
    }

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
    /// <summary>
    /// Tries to write the fields of the <see cref="Guid"/>
    /// into a span of bytes in big-endian order.
    /// </summary>
    /// <param name="value">The <see cref="Guid"/> to write.</param>
    /// <param name="destination">When this method returns <see langword="true"/>,
    /// contains the fields of the <see cref="Guid"/> in big-endian order.</param>
    /// <returns><see langword="true"/> if the <see cref="Guid"/> is successfully
    /// written to the specified span; otherwise, <see langword="false"/>.</returns>
    public static bool TryWriteBytes(Guid value, Span<byte> destination)
    {
        return GuidExtensions.TryWriteUuidBytes(value, destination);
    }
#endif
}
