using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace XNetEx.Guids;

[TestClass]
public class GuidUrnFormatTest
{
    [TestMethod]
    public void ParseUrn_RandomGuidUrnFormat_GetOriginalGuid()
    {
        var guid = Guid.NewGuid();
        var urnFormat = "urn:uuid:" + guid.ToString("D");
        var parsed = Uuid.ParseUrn(urnFormat);
        Assert.AreEqual(guid, parsed);
    }

    [TestMethod]
    public void ParseUrn_NullInput_CatchArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => Uuid.ParseUrn((string)null!));
    }

    [TestMethod]
    public void ParseUrn_InvalidUrnFormat_CatchFormatException()
    {
        Assert.ThrowsException<FormatException>(
            () => Uuid.ParseUrn(Guid.NewGuid().ToString("D")));
    }

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
    [TestMethod]
    public void ParseUrn_RandomGuidUrnFormatSpan_GetOriginalGuid()
    {
        var guid = Guid.NewGuid();
        var urnFormat = ("URN:UUID:" + guid.ToString("D")).AsSpan();
        var parsed = Uuid.ParseUrn(urnFormat);
        Assert.AreEqual(guid, parsed);
    }
#endif

#if NET10_0_OR_GREATER
    [TestMethod]
    public void ParseUrn_RandomGuidUrnFormatByteSpan_GetOriginalGuid()
    {
        const int urnFormatLength = 9 + 36;
        var guid = Guid.NewGuid();
        var urnFormat = (stackalloc byte[urnFormatLength]);
        "URN:UUID:"u8.CopyTo(urnFormat);
        guid.TryFormat(urnFormat[9..], out _, "D");
        var parsed = Uuid.ParseUrn(urnFormat);
        Assert.AreEqual(guid, parsed);
    }

    [TestMethod]
    public void ParseUrn_InvalidUrnFormatByteSpan_CatchFormatException()
    {
        Assert.ThrowsException<FormatException>(
            () => Uuid.ParseUrn(ReadOnlySpan<byte>.Empty));
        Assert.ThrowsException<FormatException>(
            () => Uuid.ParseUrn("urn:uuid:    00000000000000000000000000000000"u8));
        Assert.ThrowsException<FormatException>(
            () => Uuid.ParseUrn("urn:uuid:{00000000-0000-0000-0000-000000000000}"u8));
    }
#endif

    [TestMethod]
    public void TryParseUrn_RandomGuidUrnFormat_GetOriginalGuid()
    {
        var guid = Guid.NewGuid();
        var urnFormat = "URN:UUID:" + guid.ToString("D");
        var result = Uuid.TryParseUrn(urnFormat, out var parsed);
        Assert.IsTrue(result);
        Assert.AreEqual(guid, parsed);
    }

    [TestMethod]
    public void TryParseUrn_NullInput_GetFalseResult()
    {
        var result = Uuid.TryParseUrn((string?)null, out _);
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void TryParseUrn_InvalidUrnFormat_GetFalseResult()
    {
        var invalidFormat = Guid.NewGuid().ToString("D");
        var result = Uuid.TryParseUrn(invalidFormat, out _);
        Assert.IsFalse(result);
    }

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
    [TestMethod]
    public void TryParseUrn_RandomGuidUrnFormatSpan_GetOriginalGuid()
    {
        var guid = Guid.NewGuid();
        var urnFormat = ("urn:uuid:" + guid.ToString("D")).AsSpan();
        var result = Uuid.TryParseUrn(urnFormat, out var parsed);
        Assert.IsTrue(result);
        Assert.AreEqual(guid, parsed);
    }

    [TestMethod]
    public void TryParseUrn_EmptyFormatSpan_GetFalseResult()
    {
        var urnFormat = ReadOnlySpan<char>.Empty;
        var result = Uuid.TryParseUrn(urnFormat, out _);
        Assert.IsFalse(result);
    }
#endif

#if NET10_0_OR_GREATER
    [TestMethod]
    public void TryParseUrn_RandomGuidUrnFormatByteSpan_GetOriginalGuid()
    {
        const int urnFormatLength = 9 + 36;
        var guid = Guid.NewGuid();
        var urnFormat = (stackalloc byte[urnFormatLength]);
        "urn:uuid:"u8.CopyTo(urnFormat);
        guid.TryFormat(urnFormat[9..], out _, "D");
        var result = Uuid.TryParseUrn(urnFormat, out var parsed);
        Assert.IsTrue(result);
        Assert.AreEqual(guid, parsed);
    }

    [TestMethod]
    public void TryParseUrn_EmptyFormatByteSpan_GetFalseResult()
    {
        var urnFormat = ReadOnlySpan<byte>.Empty;
        var result = Uuid.TryParseUrn(urnFormat, out _);
        Assert.IsFalse(result);
    }
#endif

    [TestMethod]
    public void ToUrnString_EmptyGuid_GetUrnFormatString()
    {
        var guid = Guid.Empty;
        var urnFormat = guid.ToUrnString();
        var expected = "urn:uuid:00000000-0000-0000-0000-000000000000";
        Assert.AreEqual(expected, urnFormat);
    }

    [TestMethod]
    public void ToUrnString_RandomGuid_GetUrnFormatString()
    {
        var guid = Guid.NewGuid();
        var urnFormat = guid.ToUrnString();
        var expected = "urn:uuid:" + guid.ToString("D");
        Assert.AreEqual(expected, urnFormat);
    }

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
    [TestMethod]
    public void TryFormatUrn_EmptyGuidWithExactSizeSpan_GetUrnFormatString()
    {
        const int urnFormatLength = 9 + 36;
        var guid = Guid.Empty;
        var urnBuffer = (stackalloc char[urnFormatLength]);
        var result = guid.TryFormatUrn(urnBuffer, out int charsWritten);
        Assert.IsTrue(result);
        Assert.AreEqual(urnFormatLength, charsWritten);
        var expected = "urn:uuid:00000000-0000-0000-0000-000000000000".AsSpan();
        Assert.IsTrue(expected.SequenceEqual(urnBuffer));
    }

    [TestMethod]
    public void TryFormatUrn_EmptyGuidWithSizeTooSmallSpan_GetFalseResult()
    {
        const int guidFormatLength = 36;
        var guid = Guid.Empty;
        var urnBuffer = (stackalloc char[guidFormatLength]);
        var result = guid.TryFormatUrn(urnBuffer, out int charsWritten);
        Assert.IsFalse(result);
        Assert.AreEqual(0, charsWritten);
    }
#endif

#if NET8_0_OR_GREATER
    [TestMethod]
    public void TryFormatUrn_EmptyGuidWithExactSizeByteSpan_GetUrnFormatString()
    {
        const int urnFormatLength = 9 + 36;
        var guid = Guid.Empty;
        var urnBuffer = (stackalloc byte[urnFormatLength]);
        var result = guid.TryFormatUrn(urnBuffer, out int bytesWritten);
        Assert.IsTrue(result);
        Assert.AreEqual(urnFormatLength, bytesWritten);
        var expected = "urn:uuid:00000000-0000-0000-0000-000000000000"u8;
        Assert.IsTrue(expected.SequenceEqual(urnBuffer));
    }

    [TestMethod]
    public void TryFormatUrn_EmptyGuidWithSizeTooSmallByteSpan_GetFalseResult()
    {
        const int guidFormatLength = 36;
        var guid = Guid.Empty;
        var urnBuffer = (stackalloc byte[guidFormatLength]);
        var result = guid.TryFormatUrn(urnBuffer, out int bytesWritten);
        Assert.IsFalse(result);
        Assert.AreEqual(0, bytesWritten);
    }
#endif
}
