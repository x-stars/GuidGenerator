using System;

namespace XNetEx.Guids.Generators;

partial struct CustomStateGuidGeneratorBuilder
{
    /// <summary>
    /// Gets the <see cref="CustomStateGuidGeneratorBuilder"/> instance of RFC 4122 UUID version 1.
    /// </summary>
    /// <returns>The <see cref="CustomStateGuidGeneratorBuilder"/> instance of RFC 4122 UUID version 1.</returns>
    public static CustomStateGuidGeneratorBuilder Version1 =>
        new(GuidVersion.Version1) { NodeIdSourceType = NodeIdSource.PhysicalAddress };

    /// <summary>
    /// Gets the <see cref="CustomStateGuidGeneratorBuilder"/> instance of RFC 4122 UUID version 4.
    /// </summary>
    /// <returns>The <see cref="CustomStateGuidGeneratorBuilder"/> instance of RFC 4122 UUID version 4.</returns>
    public static CustomStateGuidGeneratorBuilder Version4 =>
        new(GuidVersion.Version4) { RandomSource = null };

#if !UUIDREV_DISABLE
    /// <summary>
    /// Gets the <see cref="CustomStateGuidGeneratorBuilder"/> instance of RFC 9562 UUID version 6.
    /// </summary>
    /// <returns>The <see cref="CustomStateGuidGeneratorBuilder"/> instance of RFC 9562 UUID version 6.</returns>
    public static CustomStateGuidGeneratorBuilder Version6 =>
        new(GuidVersion.Version6) { NodeIdSourceType = NodeIdSource.None };

    /// <summary>
    /// Gets the <see cref="CustomStateGuidGeneratorBuilder"/> instance of RFC 9562 UUID version 7.
    /// </summary>
    /// <returns>The <see cref="CustomStateGuidGeneratorBuilder"/> instance of RFC 9562 UUID version 7.</returns>
    public static CustomStateGuidGeneratorBuilder Version7 =>
        new(GuidVersion.Version7) { RandomSource = null };
#endif

    /// <summary>
    /// Creates a new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the specified <see cref="GuidVersion"/>.
    /// </summary>
    /// <param name="version">The version of the <see cref="Guid"/> to generate.</param>
    /// <returns>The <see cref="CustomStateGuidGeneratorBuilder"/>
    /// instance of <paramref name="version"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="version"/> does not support using custom states.</exception>
    public static CustomStateGuidGeneratorBuilder Create(GuidVersion version) => version switch
    {
        GuidVersion.Version1 => CustomStateGuidGeneratorBuilder.Version1,
        GuidVersion.Version4 => CustomStateGuidGeneratorBuilder.Version4,
#if !UUIDREV_DISABLE
        GuidVersion.Version6 => CustomStateGuidGeneratorBuilder.Version6,
        GuidVersion.Version7 => CustomStateGuidGeneratorBuilder.Version7,
#endif
        _ => throw new ArgumentOutOfRangeException(
            nameof(version), "This GUID version does not support using custom states."),
    };

    /// <summary>
    /// Returns a new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using the specified ignored state check strategy.
    /// </summary>
    /// <param name="throwOnIgnoredStates"><see langword="true"/> to throw an exception
    /// on <see cref="CustomStateGuidGeneratorBuilder.ToGuidGenerator()"/>
    /// if this instance contains custom states ignored by this GUID version;
    /// otherwise, <see langword="false"/>.</param>
    /// <returns>A new <see cref="CustomStateGuidGeneratorBuilder"/> instance
    /// of the current state and using the specified ignored state check strategy.</returns>
    public CustomStateGuidGeneratorBuilder CheckIgnoredStates(bool throwOnIgnoredStates)
    {
        return this with { ThrowOnIgnoredStates = throwOnIgnoredStates };
    }

    /// <summary>
    /// Creates a new <see cref="IGuidGenerator"/> instance
    /// based on custom state providers used in this instance.
    /// </summary>
    /// <returns>A new <see cref="IGuidGenerator"/> instance
    /// based on custom state providers used in this instance.</returns>
    /// <exception cref="InvalidOperationException">
    /// The provided builder parameters are not supported by this GUID version.</exception>
    public IGuidGenerator ToGuidGenerator()
    {
        if (this.NodeIdSourceType is < NodeIdSource.None or > NodeIdSource.NonVolatileRandom)
        {
            throw new InvalidOperationException("This instance is not initialized correctly.");
        }
        if ((this.ClockSequence is short clockSeqValue) && ((ushort)clockSeqValue > 0x3FFF))
        {
            throw new InvalidOperationException("This instance is not initialized correctly.");
        }
        if (this.ThrowOnIgnoredStates)
        {
            this.ThrowIfContainsIgnoredStates();
        }

        return this.Version switch
        {
            GuidVersion.Version1 => TimeBasedGuidGenerator.CreateCustomState(
                this.NodeIdSourceType, this.ClockSequence, this.TimestampProvider, this.NodeIdProvider),
            GuidVersion.Version4 => RandomGuidGenerator.CreateCustomState(this.RandomSource),
#if !UUIDREV_DISABLE
            GuidVersion.Version6 => TimeBasedGuidGenerator.Sequential.CreateCustomState(
                this.NodeIdSourceType, this.ClockSequence, this.TimestampProvider, this.NodeIdProvider),
            GuidVersion.Version7 => UnixTimeBasedGuidGenerator.CreateCustomState(
                this.TimestampProvider, this.RandomSource),
#endif
            _ => throw new InvalidOperationException("This instance is not initialized correctly."),
        };
    }

    private void ThrowIfContainsIgnoredStates()
    {
        var exceptionMessage = this switch
        {
            { Version: GuidVersion.Version1 } and not { RandomSource: null } =>
                "This GUID version does not support using state(s): random.",
            { Version: GuidVersion.Version4 } and not
            {
                TimestampProvider: null, ClockSequence: null,
                NodeIdSourceType: NodeIdSource.None, NodeIdProvider: null,
            } =>
                "This GUID version does not support using state(s): timestamp, clock sequence, node ID.",
#if !UUIDREV_DISABLE
            { Version: GuidVersion.Version6 } and not { RandomSource: null } =>
                "This GUID version does not support using state(s): random.",
            { Version: GuidVersion.Version7 } and not
            { ClockSequence: null, NodeIdSourceType: NodeIdSource.None, NodeIdProvider: null } =>
                "This GUID version does not support using state(s): clock sequence, node ID.",
#endif
            _ => null,
        };
        if (exceptionMessage is not null)
        {
            throw new InvalidOperationException(exceptionMessage);
        }
    }
}
