using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using XNetEx.Security.Cryptography;

namespace XNetEx.Guids.Generators;

[TestClass]
public partial class CustomStateGuidGeneratorBuilderTest
{
    [TestMethod]
    public void Version1_UseDefaultProviders_GetPhysicalNodeId()
    {
        var guidGen = CustomStateGuidGeneratorBuilder.Version1.ToGuidGenerator();
        var guid = guidGen.NewGuid();
        _ = guid.TryGetNodeId(out var nodeId);
        _ = GuidGenerator.Version1.NewGuid().TryGetNodeId(out var expected);
        CollectionAssert.AreEqual(expected, nodeId);
    }

    [TestMethod]
    public void Version1_UseNonVolatileNodeIdSource_GetRandomNodeId()
    {
        var guidGen = CustomStateGuidGeneratorBuilder.Version1
            .UseNodeIdSource(NodeIdSource.NonVolatileRandom)
            .ToGuidGenerator();
        var guid = guidGen.NewGuid();
        _ = guid.TryGetNodeId(out var nodeId);
        _ = GuidGenerator.Version1R.NewGuid().TryGetNodeId(out var expected);
        CollectionAssert.AreEqual(expected, nodeId);
    }

    [TestMethod]
    public void Version1_UseNoneNodeIdSource_CatchInvalidOperationException()
    {
        Assert.ThrowsException<InvalidOperationException>(
            () => CustomStateGuidGeneratorBuilder.Version1
                .UseNodeIdSource(NodeIdSource.None)
                .ToGuidGenerator());
    }

    [TestMethod]
    public void Version1_UseBackwardTimestampProvider_GetIncClockSeq()
    {
        var startTime = DateTime.UtcNow;
        var guidGen = CustomStateGuidGeneratorBuilder.Version1
            .UseTimestampProvider(() => startTime - (DateTime.UtcNow - startTime))
            .ToGuidGenerator();
        var guid0 = guidGen.NewGuid();
        _ = guid0.TryGetClockSequence(out var clockSeq0);
        var guid1 = guidGen.NewGuid();
        _ = guid1.TryGetClockSequence(out var clockSeq1);
        var expected = (short)((clockSeq0 + 1) & ~0xC000);
        Assert.AreEqual(expected, clockSeq1);
    }

    [TestMethod]
    public void Version1_UseOutOfRangeTimestampProvider_CatchInvalidOperationException()
    {
        var startTime = new DateTime(6000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var guidGen = CustomStateGuidGeneratorBuilder.Version1
            .UseTimestampProvider(() => startTime = startTime.AddTicks(1))
            .ToGuidGenerator();
        Assert.ThrowsException<InvalidOperationException>(() => guidGen.NewGuid());
    }

    [TestMethod]
    public void Version1_UseUserDefinedClockSequence_GetInputClockSequence()
    {
        var clockSeq = (short)0x1234;
        var guidGen = CustomStateGuidGeneratorBuilder.Version1
            .UseClockSequence(clockSeq)
            .ToGuidGenerator();
        var guid = guidGen.NewGuid();
        _ = guid.TryGetClockSequence(out var guidClockSeq);
        Assert.AreEqual(clockSeq, guidClockSeq);
    }

    [TestMethod]
    public void Version1_UseOutOfRangeClockSequence_CatchArgumentOutOfRangeException()
    {
        var clockSeq = (short)0x7FFF;
        var builder = CustomStateGuidGeneratorBuilder.Version1;
        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => builder.UseClockSequence(clockSeq));
    }

    [TestMethod]
    public void Version1_UseUserDefinedNodeId_GetInputNodeId()
    {
        var nodeId = new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05 };
        var guidGen = CustomStateGuidGeneratorBuilder.Version1
            .UseNodeId(nodeId)
            .ToGuidGenerator();
        var guid = guidGen.NewGuid();
        _ = guid.TryGetNodeId(out var guidNodeId);
        CollectionAssert.AreEqual(nodeId, guidNodeId);
    }

    [TestMethod]
    public void Version1_UseCustomNodeIdProvider_GetExpectedNodeId()
    {
        var nodeId = new byte[6];
        var randGen = new Random();
        var guidGen = CustomStateGuidGeneratorBuilder.Version1
            .UseNodeIdProvider(() => { randGen.NextBytes(nodeId); return nodeId; })
            .ToGuidGenerator();
        var guid = guidGen.NewGuid();
        _ = guid.TryGetNodeId(out var guidNodeId);
        CollectionAssert.AreEqual(nodeId, guidNodeId);
    }

    [TestMethod]
    public void Version1_UseRandomNodeIdProvider_GetDifferentClockSequence()
    {
        var nodeId = new byte[6];
        var randGen = new Random();
        var guidGen = CustomStateGuidGeneratorBuilder.Version1
            .UseNodeIdProvider(() => { randGen.NextBytes(nodeId); return nodeId; })
            .ToGuidGenerator();
        var guid0 = guidGen.NewGuid();
        _ = guid0.TryGetClockSequence(out var clockSeq0);
        var guid1 = guidGen.NewGuid();
        _ = guid1.TryGetClockSequence(out var clockSeq1);
        Assert.AreNotEqual(clockSeq0, clockSeq1);
    }

    [TestMethod]
    public void Version1_UseInvalidProviders_CatchArgumentExceptions()
    {
        var builder = CustomStateGuidGeneratorBuilder.Version1;
        Assert.ThrowsException<ArgumentNullException>(
            () => builder.UseTimestampProvider((Func<DateTime>)null!));
        Assert.ThrowsException<ArgumentNullException>(
            () => builder.UseTimestampProvider((Func<DateTimeOffset>)null!));
#if NET8_0_OR_GREATER
        Assert.ThrowsException<ArgumentNullException>(
            () => builder.UseTimeProvider(null!));
#endif
        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => builder.UseNodeIdSource((NodeIdSource)(-1)));
        Assert.ThrowsException<ArgumentNullException>(
            () => builder.UseNodeIdProvider(null!));
        Assert.ThrowsException<ArgumentNullException>(
            () => builder.UseNodeId(null!));
    }

    [TestMethod]
    public void Version4_UseCustomRandomSource_GetLastRandomData()
    {
        using var randGen = new ObservableRandomNumberGenerator();
        var guidGen = CustomStateGuidGeneratorBuilder.Version4
            .UseRandom(randGen)
            .ToGuidGenerator();
        var guid = guidGen.NewGuid();
        Assert.AreEqual(GuidVersion.Version4, guid.GetVersion());
        var lastData = randGen.LastRandomData;
        Assert.AreEqual(16, lastData.Length);
        var expected = Uuid.FromByteArray(lastData)
            .ReplaceVariant(GuidVariant.Rfc4122)
            .ReplaceVersion(GuidVersion.Version4);
        Assert.AreEqual(expected, guid);
    }
}
