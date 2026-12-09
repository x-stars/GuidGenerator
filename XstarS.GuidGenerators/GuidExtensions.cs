using System;
#if !UUIDREV_DISABLE
using System.ComponentModel;
#endif

namespace XNetEx.Guids;

/// <summary>
/// Provides extension methods for <see cref="Guid"/>.
/// </summary>
public static partial class GuidExtensions
{
    extension(Guid)
    {
#if !UUIDREV_DISABLE
        /// <summary>
        /// Gets a <see cref="Guid"/> structure whose value is all ones.
        /// </summary>
        /// <returns>A <see cref="Guid"/> structure whose value is all ones.</returns>
        public static Guid MaxValue
        {
            // Hide the `get_*` method from IntelliSense.
            [EditorBrowsable(EditorBrowsableState.Never)]
            get => Uuid.MaxValue;
        }
#endif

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
            return Uuid.EmptyOf(version);
        }
    }

    /// <summary>
    /// Deconstructs the <see cref="Guid"/> into fields of integers and bytes.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <param name="a">The first 4 bytes of the GUID.</param>
    /// <param name="b">The next 2 bytes of the GUID.</param>
    /// <param name="c">The next 2 bytes of the GUID.</param>
    /// <param name="d">The next byte of the GUID.</param>
    /// <param name="e">The next byte of the GUID.</param>
    /// <param name="f">The next byte of the GUID.</param>
    /// <param name="g">The next byte of the GUID.</param>
    /// <param name="h">The next byte of the GUID.</param>
    /// <param name="i">The next byte of the GUID.</param>
    /// <param name="j">The next byte of the GUID.</param>
    /// <param name="k">The next byte of the GUID.</param>
    public static unsafe void Deconstruct(this Guid guid,
        out int a, out short b, out short c, out byte d, out byte e,
        out byte f, out byte g, out byte h, out byte i, out byte j, out byte k)
    {
        var pGuid = (byte*)&guid;
        a = *(int*)&pGuid[0];
        b = *(short*)&pGuid[4];
        c = *(short*)&pGuid[6];
        d = pGuid[8]; e = pGuid[9];
        f = pGuid[10]; g = pGuid[11];
        h = pGuid[12]; i = pGuid[13];
        j = pGuid[14]; k = pGuid[15];
    }

    /// <summary>
    /// Deconstructs the <see cref="Guid"/> into fields of integers and a byte array.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <param name="a">The first 4 bytes of the GUID.</param>
    /// <param name="b">The next 2 bytes of the GUID.</param>
    /// <param name="c">The next 2 bytes of the GUID.</param>
    /// <param name="d">The remaining 8 bytes of the GUID.</param>
    public static void Deconstruct(this Guid guid,
        out int a, out short b, out short c, out byte[] d)
    {
        var ld = d = new byte[8];
        guid.Deconstruct(out a, out b, out c,
            out ld[0], out ld[1], out ld[2], out ld[3],
            out ld[4], out ld[5], out ld[6], out ld[7]);
    }
}
