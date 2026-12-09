using System;
using System.Security.Cryptography;
using Microsoft.VisualStudio.TestTools.UnitTesting;
#if !UUIDREV_DISABLE
using XNetEx.Security.Cryptography;
#endif

namespace XNetEx.Guids.Generators;

partial class CustomStateGuidGeneratorBuilderTest
{
#if !UUIDREV_DISABLE
    [TestMethod]
    public void Version6_UseDefaultProviders_GetDifferentNodeIds()
    {
        var guidGen = CustomStateGuidGeneratorBuilder.Version6.ToGuidGenerator();
        var guid0 = guidGen.NewGuid();
        _ = guid0.TryGetNodeId(out var nodeId0);
        var guid1 = guidGen.NewGuid();
        _ = guid1.TryGetNodeId(out var nodeId1);
        CollectionAssert.AreNotEqual(nodeId0, nodeId1);
    }

    [TestMethod]
    public void Version6_UsePhysicalNodeIdSource_GetPhysicalNodeId()
    {
        var guidGen = CustomStateGuidGeneratorBuilder.Version6
            .UseNodeIdSource(NodeIdSource.PhysicalAddress)
            .ToGuidGenerator();
        var guid = guidGen.NewGuid();
        _ = guid.TryGetNodeId(out var nodeId);
        _ = GuidGenerator.Version6P.NewGuid().TryGetNodeId(out var expected);
        CollectionAssert.AreEqual(expected, nodeId);
    }

    [TestMethod]
    public void Version6_UseBackwardTimestampProvider_GetIncClockSeq()
    {
        var startTime = DateTime.UtcNow;
        var guidGenV6R = CustomStateGuidGeneratorBuilder.Version6
            .UseNodeIdSource(NodeIdSource.NonVolatileRandom)
            .UseTimestampProvider(() => new DateTimeOffset(
                startTime - (DateTime.UtcNow - startTime), TimeSpan.Zero))
            .ToGuidGenerator();
        var guid0 = guidGenV6R.NewGuid();
        _ = guid0.TryGetClockSequence(out var clockSeq0);
        var guid1 = guidGenV6R.NewGuid();
        _ = guid1.TryGetClockSequence(out var clockSeq1);
        var expected = (short)((clockSeq0 + 1) & ~0xC000);
        Assert.AreEqual(expected, clockSeq1);
    }

    [TestMethod]
    public void Version7_UseCustomTimestampProvider_GetExpectedTimestamp()
    {
        var timestampMs = DateTime.UtcNow.Ticks / TimeSpan.TicksPerMillisecond;
        var guidGen = CustomStateGuidGeneratorBuilder.Version7
#if NET8_0_OR_GREATER
            .UseTimeProvider(new CustomTimeProvider(() => new DateTimeOffset(
                timestampMs++ * TimeSpan.TicksPerMillisecond, TimeSpan.Zero)))
#else
            .UseTimestampProvider(() => new DateTimeOffset(
                timestampMs++ * TimeSpan.TicksPerMillisecond, TimeSpan.Zero))
#endif
            .ToGuidGenerator();
        var guid0 = guidGen.NewGuid();
        _ = guid0.TryGetTimestamp(out var timestamp0);
        var guid1 = guidGen.NewGuid();
        _ = guid1.TryGetTimestamp(out var timestamp1);
        var expected = timestamp0 + TimeSpan.FromMilliseconds(1);
        Assert.AreEqual(expected, timestamp1);
    }

    [TestMethod]
    public void Version7_UseCustomRandomSource_GetLastRandomData()
    {
        using var randGen = new ObservableRandomNumberGenerator();
        var guidGen = CustomStateGuidGeneratorBuilder.Version7
            .UseRandom(randGen)
            .ToGuidGenerator();
        var guid = guidGen.NewGuid();
        Assert.AreEqual(GuidVersion.Version7, guid.GetVersion());
        var (_, _, _, guidLow) = guid;
        guidLow[0] = guidLow[1] = 0;
        var lastData = randGen.LastRandomData;
        Assert.AreEqual(16, lastData.Length);
        var expected = new byte[8];
        Array.Copy(lastData, 10, expected, 2, 6);
        CollectionAssert.AreEqual(expected, guidLow);
    }

    [TestMethod]
    public void Version7_UseOutOfRangeTimestampProvider_CatchInvalidOperationException()
    {
        var startTime = new DateTime(1000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var guidGen = CustomStateGuidGeneratorBuilder.Version7
            .UseTimestampProvider(() => startTime = startTime.AddTicks(1))
            .ToGuidGenerator();
        Assert.ThrowsException<InvalidOperationException>(() => guidGen.NewGuid());
    }

    [TestMethod]
    public void Version7_UseNullRandomSource_CatchArgumentNullException()
    {
        var builder = CustomStateGuidGeneratorBuilder.Version7;
        Assert.ThrowsException<ArgumentNullException>(
            () => builder.UseRandom(null!));
    }
#endif

    [TestMethod]
    public void Create_ValidGuidVersion_GetExpectedInstance()
    {
        Assert.AreEqual(CustomStateGuidGeneratorBuilder.Version1,
                        CustomStateGuidGeneratorBuilder.Create(GuidVersion.Version1));
        Assert.AreEqual(CustomStateGuidGeneratorBuilder.Version4,
                        CustomStateGuidGeneratorBuilder.Create(GuidVersion.Version4));
#if !UUIDREV_DISABLE
        Assert.AreEqual(CustomStateGuidGeneratorBuilder.Version6,
                        CustomStateGuidGeneratorBuilder.Create(GuidVersion.Version6));
        Assert.AreEqual(CustomStateGuidGeneratorBuilder.Version7,
                        CustomStateGuidGeneratorBuilder.Create(GuidVersion.Version7));
#endif
        Assert.AreEqual(CustomStateGuidGeneratorBuilder.Version1,
                        GuidGenerator.CreateCustomStateBuilder(GuidVersion.Version1));
        Assert.AreEqual(CustomStateGuidGeneratorBuilder.Version4,
                        GuidGenerator.CreateCustomStateBuilder(GuidVersion.Version4));
#if !UUIDREV_DISABLE
        Assert.AreEqual(CustomStateGuidGeneratorBuilder.Version6,
                        GuidGenerator.CreateCustomStateBuilder(GuidVersion.Version6));
        Assert.AreEqual(CustomStateGuidGeneratorBuilder.Version7,
                        GuidGenerator.CreateCustomStateBuilder(GuidVersion.Version7));
#endif
    }

    [TestMethod]
    public void Create_InvalidGuidVersion_CatchOutOfRangeException()
    {
        foreach (var version in new[]
        {
            0, 2, 3, 5,
#if UUIDREV_DISABLE
            6, 7,
#endif
            8, 9, 10, 11, 12, 13, 14, 15,
        })
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => CustomStateGuidGeneratorBuilder.Create((GuidVersion)version));
        }
    }

    [TestMethod]
    public void ToGuidGenerator_CheckIgnoredStates_CatchInvalidOperationException()
    {
        using var random = RandomNumberGenerator.Create();
        var builderV1 = CustomStateGuidGeneratorBuilder.Version1.CheckIgnoredStates(true);
        Assert.ThrowsException<InvalidOperationException>(
            () => builderV1.UseRandom(random).ToGuidGenerator());
        var builderV4 = CustomStateGuidGeneratorBuilder.Version4.CheckIgnoredStates(true);
        Assert.ThrowsException<InvalidOperationException>(
            () => builderV4.UseTimestampProvider(() => DateTime.UtcNow).ToGuidGenerator());
        Assert.ThrowsException<InvalidOperationException>(
            () => builderV4.UseClockSequence(0).ToGuidGenerator());
        Assert.ThrowsException<InvalidOperationException>(
            () => builderV4.UseNodeIdSource(NodeIdSource.PhysicalAddress).ToGuidGenerator());
        Assert.ThrowsException<InvalidOperationException>(
            () => builderV4.UseNodeId(new byte[6]).ToGuidGenerator());
#if !UUIDREV_DISABLE
        var builderV6 = CustomStateGuidGeneratorBuilder.Version6.CheckIgnoredStates(true);
        Assert.ThrowsException<InvalidOperationException>(
            () => builderV6.UseRandom(random).ToGuidGenerator());
        var builderV7 = CustomStateGuidGeneratorBuilder.Version7.CheckIgnoredStates(true);
        Assert.ThrowsException<InvalidOperationException>(
            () => builderV7.UseClockSequence(0).ToGuidGenerator());
        Assert.ThrowsException<InvalidOperationException>(
            () => builderV7.UseNodeIdSource(NodeIdSource.PhysicalAddress).ToGuidGenerator());
        Assert.ThrowsException<InvalidOperationException>(
            () => builderV7.UseNodeId(new byte[6]).ToGuidGenerator());
#endif
    }
}
