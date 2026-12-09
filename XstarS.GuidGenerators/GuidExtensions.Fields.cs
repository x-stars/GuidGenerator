using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using XNetEx.Guids.Components;

namespace XNetEx.Guids;

static partial class GuidExtensions
{
    /// <summary>
    /// Gets the version of the <see cref="Guid"/>.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <returns>The version of the <see cref="Guid"/>.</returns>
    public static GuidVersion GetVersion(this Guid guid)
    {
        var components = GuidComponents.Common;
        return components.GetVersion(ref guid);
    }

    /// <summary>
    /// Gets the variant of the <see cref="Guid"/>.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <returns>The variant of the <see cref="Guid"/>.</returns>
    public static GuidVariant GetVariant(this Guid guid)
    {
        var components = GuidComponents.Common;
        return components.GetVariant(ref guid);
    }

    /// <summary>
    /// Gets a value that indicates whether
    /// the <see cref="Guid"/> is of the RFC 4122 variant.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <returns><see langword="true"/> if the <see cref="Guid"/> is
    /// of the RFC 4122 variant; otherwise, <see langword="false"/>.</returns>
    internal static bool IsRfc4122Uuid(this Guid guid)
    {
        var components = GuidComponents.Common;
        return components.IsRfc4122Uuid(ref guid);
    }

    /// <summary>
    /// Gets the version of the <see cref="Guid"/>
    /// if the <see cref="Guid"/> is of the RFC 4122 variant.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <returns>The version of the <see cref="Guid"/>
    /// if the <see cref="Guid"/> is of the RFC 4122 variant;
    /// otherwise, an invalid <see cref="GuidVersion"/> value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static GuidVersion GetRfc4122Version(this Guid guid)
    {
        return guid.IsRfc4122Uuid() ? guid.GetVersion() : (GuidVersion)16;
    }

    /// <summary>
    /// Tries to get the timestamp represented by the <see cref="Guid"/>.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <param name="timestamp">When this method returns <see langword="true"/>,
    /// contains the timestamp represented by the <see cref="Guid"/>.</param>
    /// <returns><see langword="true"/> if the <see cref="Guid"/>
    /// is time-based; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetTimestamp(this Guid guid, out DateTime timestamp)
    {
        if (!guid.GetRfc4122Version().IsTimeBased())
        {
            timestamp = default(DateTime);
            return false;
        }

        var version = guid.GetVersion();
        var components = GuidComponents.OfVersion(version);
        var tsTicks = components.GetTimestamp(ref guid);
        Debug.Assert(tsTicks >= DateTime.MinValue.Ticks);
        if (tsTicks <= DateTime.MaxValue.Ticks)
        {
            timestamp = new DateTime(tsTicks, DateTimeKind.Utc);
        }
        else
        {
            const ulong utcFlag = 1UL << 62;
            const ulong flagsMask = 3UL << 62;
            var tsData = (ulong)tsTicks & ~flagsMask | utcFlag;
            unsafe { timestamp = *(DateTime*)&tsData; }
        }
        return true;
    }

    /// <summary>
    /// Tries to get the clock sequence represented by the <see cref="Guid"/>.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <param name="clockSeq">When this method returns <see langword="true"/>,
    /// contains the clock sequence represented by the <see cref="Guid"/>.</param>
    /// <returns><see langword="true"/> if the <see cref="Guid"/>
    /// contains a clock sequence; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetClockSequence(this Guid guid, out short clockSeq)
    {
        if (!guid.GetRfc4122Version().ContainsClockSequence())
        {
            clockSeq = default(int);
            return false;
        }

        var version = guid.GetVersion();
        var components = GuidComponents.OfVersion(version);
        clockSeq = components.GetClockSequence(ref guid);
        return true;
    }

    /// <summary>
    /// Tries to get the DCE Security domain and local ID represented by the <see cref="Guid"/>.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <param name="domain">When this method returns <see langword="true"/>,
    /// contains the DCE Security domain represented by the <see cref="Guid"/>.</param>
    /// <param name="localId">When this method returns <see langword="true"/>,
    /// contains the local ID represented by the <see cref="Guid"/>.</param>
    /// <returns><see langword="true"/> if the <see cref="Guid"/>
    /// is a DCE Security UUID; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetDomainAndLocalId(
        this Guid guid, out DceSecurityDomain domain, out int localId)
    {
        if (!guid.GetRfc4122Version().ContainsLocalId())
        {
            domain = default(DceSecurityDomain);
            localId = default(int);
            return false;
        }

        var components = GuidComponents.FixedFormat;
        domain = components.GetDomain(ref guid);
        localId = components.GetLocalId(ref guid);
        return true;
    }

    /// <summary>
    /// Tries to get the node ID represented by the <see cref="Guid"/>.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <param name="nodeId">When this method returns <see langword="true"/>,
    /// contains the node ID represented by the <see cref="Guid"/>.</param>
    /// <returns><see langword="true"/> if the <see cref="Guid"/>
    /// contains node ID data; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetNodeId(
        this Guid guid, [NotNullWhen(true)] out byte[]? nodeId)
    {
        if (!guid.GetRfc4122Version().ContainsNodeId())
        {
            nodeId = null;
            return false;
        }

        var components = GuidComponents.FixedFormat;
        nodeId = components.GetNodeId(ref guid);
        return true;
    }

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
    /// <summary>
    /// Tries to write the node ID represented by the <see cref="Guid"/> into a span of bytes.
    /// </summary>
    /// <param name="guid">The <see cref="Guid"/>.</param>
    /// <param name="destination">When this method returns <see langword="true"/>,
    /// contains the node ID represented by the <see cref="Guid"/>.</param>
    /// <returns><see langword="true"/> if the <see cref="Guid"/>
    /// contains node ID data and the node ID is successfully written to the specified span;
    /// otherwise, <see langword="false"/>.</returns>
    public static bool TryWriteNodeId(this Guid guid, Span<byte> destination)
    {
        if (destination.Length < 6) { return false; }
        if (!guid.GetRfc4122Version().ContainsNodeId())
        {
            return false;
        }

        var components = GuidComponents.FixedFormat;
        components.WriteNodeId(ref guid, destination);
        return true;
    }
#endif
}
