using System;
using System.Security.Cryptography;
using XNetEx.Runtime.CompilerServices;

namespace XNetEx.Guids.Generators;

/// <summary>
/// Provides a mechanism for building <see cref="IGuidGenerator"/> using custom state providers.
/// </summary>
public readonly partial struct CustomStateGuidGeneratorBuilder
{
    /// <summary>
    /// Gets the version of the <see cref="IGuidGenerator"/> to build of this instance.
    /// </summary>
    /// <returns>The version of the <see cref="IGuidGenerator"/> to build of this instance.</returns>
    public GuidVersion Version { get; }

    /// <summary>
    /// Gets or initializes the ignored state check strategy used by this instance.
    /// </summary>
    /// <returns><see langword="true"/> to throw an exception
    /// on <see cref="CustomStateGuidGeneratorBuilder.ToGuidGenerator()"/>
    /// if this instance contains custom states ignored by this GUID version;
    /// otherwise, <see langword="false"/>.</returns>
    private bool ThrowOnIgnoredStates { get; init; }

    /// <summary>
    /// Gets or initializes the initial clock sequence to use
    /// of the <see cref="IGuidGenerator"/> building by this instance.
    /// </summary>
    /// <returns>The initial clock sequence to use
    /// of the <see cref="IGuidGenerator"/> building by this instance;
    /// or <see langword="null"/> to use the default clock sequence.</returns>
    private short? ClockSequence { get; init; }

    /// <summary>
    /// Gets or initializes the <see cref="NodeIdSource"/> type to use
    /// of the <see cref="IGuidGenerator"/> building by this instance.
    /// </summary>
    /// <returns>The <see cref="NodeIdSource"/> type to use
    /// of the <see cref="IGuidGenerator"/> building by this instance.</returns>
    private NodeIdSource NodeIdSourceType { get; init; }

    /// <summary>
    /// Gets or initializes the custom timestamp provider function to use
    /// of the <see cref="IGuidGenerator"/> building by this instance.
    /// </summary>
    /// <returns>The custom timestamp provider function to use
    /// of the <see cref="IGuidGenerator"/> building by this instance;
    /// or <see langword="null"/> to use the default timestamp provider.</returns>
    private Func<DateTime>? TimestampProvider { get; init; }

    /// <summary>
    /// Gets or initializes the custom node ID provider function to use
    /// of the <see cref="IGuidGenerator"/> building by this instance.
    /// </summary>
    /// <returns>The custom node ID provider function to use
    /// of the <see cref="IGuidGenerator"/> building by this instance;
    /// or <see langword="null"/> to use the default node ID provider.</returns>
    private Func<byte[]>? NodeIdProvider { get; init; }

    /// <summary>
    /// Gets or initializes the custom <see cref="RandomNumberGenerator"/> to use
    /// of the <see cref="IGuidGenerator"/> building by this instance.
    /// </summary>
    /// <returns>The custom <see cref="RandomNumberGenerator"/> to use
    /// of the <see cref="IGuidGenerator"/> building by this instance;
    /// or <see langword="null"/> to use the default random source.</returns>
    private RandomNumberGenerator? RandomSource { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomStateGuidGeneratorBuilder"/> structure
    /// of the specified <see cref="GuidVersion"/>.
    /// </summary>
    /// <param name="version">The version of the <see cref="Guid"/> to generate.</param>
    private CustomStateGuidGeneratorBuilder(GuidVersion version) : this()
    {
        this.Version = version;
    }

    /// <summary>
    /// Returns a new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using the specified custom timestamp provider function.
    /// </summary>
    /// <param name="timestampProvider">The custom timestamp provider function to use.</param>
    /// <returns>A new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using <paramref name="timestampProvider"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="timestampProvider"/> is <see langword="null"/>.</exception>
    public CustomStateGuidGeneratorBuilder UseTimestampProvider(Func<DateTime> timestampProvider)
    {
        return this with
        {
            TimestampProvider = timestampProvider ??
                throw new ArgumentNullException(nameof(timestampProvider)),
        };
    }

    /// <summary>
    /// Returns a new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using the specified custom timestamp provider function.
    /// </summary>
    /// <param name="timestampProvider">The custom timestamp provider function to use.</param>
    /// <returns>A new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using <paramref name="timestampProvider"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="timestampProvider"/> is <see langword="null"/>.</exception>
    public CustomStateGuidGeneratorBuilder UseTimestampProvider(Func<DateTimeOffset> timestampProvider)
    {
        return this.UseTimestampProvider((timestampProvider ??
            throw new ArgumentNullException(nameof(timestampProvider))).GetUtcDateTime);
    }

#if NET8_0_OR_GREATER
    /// <summary>
    /// Returns a new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using the specified custom <see cref="TimeProvider"/>.
    /// </summary>
    /// <param name="timeProvider">The custom <see cref="TimeProvider"/> to use.</param>
    /// <returns>A new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using <paramref name="timeProvider"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="timeProvider"/> is <see langword="null"/>.</exception>
    public CustomStateGuidGeneratorBuilder UseTimeProvider(TimeProvider timeProvider)
    {
        return this.UseTimestampProvider((timeProvider ??
            throw new ArgumentNullException(nameof(timeProvider))).GetUtcNow);
    }
#endif

    /// <summary>
    /// Returns a new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using the specified initial clock sequence.
    /// </summary>
    /// <param name="initClockSeq">The initial clock sequence to use.</param>
    /// <returns>A new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using <paramref name="initClockSeq"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="initClockSeq"/> is negative or greater than 0x3FFF.</exception>
    public CustomStateGuidGeneratorBuilder UseClockSequence(short initClockSeq)
    {
        if ((ushort)initClockSeq > 0x3FFF)
        {
            throw new ArgumentOutOfRangeException(nameof(initClockSeq),
                "Clock sequence for Guid must be between 0 and 0x3FFF.");
        }

        return this with { ClockSequence = initClockSeq };
    }

    /// <summary>
    /// Returns a new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using the specified <see cref="NodeIdSource"/>.
    /// </summary>
    /// <param name="nodeIdSource">The <see cref="NodeIdSource"/> to use.</param>
    /// <returns>A new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using <paramref name="nodeIdSource"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="nodeIdSource"/> is not a valid enum value.</exception>
    public CustomStateGuidGeneratorBuilder UseNodeIdSource(NodeIdSource nodeIdSource)
    {
        if (nodeIdSource is < NodeIdSource.None or > NodeIdSource.NonVolatileRandom)
        {
            throw new ArgumentOutOfRangeException(nameof(nodeIdSource));
        }

        return this with { NodeIdSourceType = nodeIdSource, NodeIdProvider = null };
    }

    /// <summary>
    /// Returns a new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using the specified custom node ID provider function.
    /// </summary>
    /// <param name="nodeIdProvider">The custom node ID provider function to use.</param>
    /// <returns>A new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using <paramref name="nodeIdProvider"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="nodeIdProvider"/> is <see langword="null"/>.</exception>
    public CustomStateGuidGeneratorBuilder UseNodeIdProvider(Func<byte[]> nodeIdProvider)
    {
        return this with
        {
            NodeIdSourceType = NodeIdSource.VolatileRandom,
            NodeIdProvider = nodeIdProvider ??
                throw new ArgumentNullException(nameof(nodeIdProvider)),
        };
    }

    /// <summary>
    /// Returns a new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using the specified custom node ID.
    /// </summary>
    /// <param name="nodeId">The custom node ID to use.</param>
    /// <returns>A new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using <paramref name="nodeId"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="nodeId"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="nodeId"/> is not 6 bytes long.</exception>
    public CustomStateGuidGeneratorBuilder UseNodeId(byte[] nodeId)
    {
        ArgumentNullException.ThrowIfNull(nodeId);
        if (nodeId.Length != 6)
        {
            throw new ArgumentException(
                "Node ID for Guid must be exactly 6 bytes long.", nameof(nodeId));
        }

        return this.UseNodeIdProvider(nodeId.Identity);
    }

    /// <summary>
    /// Returns a new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using the specified custom <see cref="RandomNumberGenerator"/>.
    /// </summary>
    /// <param name="random">The custom <see cref="RandomNumberGenerator"/> to use.</param>
    /// <returns>A new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using <paramref name="random"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="random"/> is <see langword="null"/>.</exception>
    public CustomStateGuidGeneratorBuilder UseRandom(RandomNumberGenerator random)
    {
        return this with
        {
            RandomSource = random ??
                throw new ArgumentNullException(nameof(random)),
        };
    }

    /// <summary>
    /// Returns a string representation of the current
    /// <see cref="CustomStateGuidGeneratorBuilder"/> instance.
    /// </summary>
    /// <returns>A string representation of the current
    /// <see cref="CustomStateGuidGeneratorBuilder"/> instance.</returns>
    public override string ToString() =>
        $"{nameof(CustomStateGuidGeneratorBuilder)} {{ {nameof(this.Version)} = {this.Version} }}";
}
