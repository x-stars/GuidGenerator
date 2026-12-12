using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Threading;
using XNetEx.Threading;

namespace XNetEx.Guids.Generators;

internal class RandomGuidGenerator : GuidGenerator, IGuidGenerator
{
    private RandomGuidGenerator() { }

    internal static RandomGuidGenerator Instance
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            static RandomGuidGenerator Initialize()
            {
                lock (GuidGenerator.InitSyncRoot)
                {
                    return Volatile.Read(ref field) ?? Volatile.WriteValue(ref field,
                        new RandomGuidGenerator());
                }
            }

            return Volatile.Read(ref field) ?? Initialize();
        }
    }

    public sealed override GuidVersion Version => GuidVersion.Version4;

    internal static RandomGuidGenerator CreateCustomState(
        RandomNumberGenerator? randomSource = null)
    {
        return (randomSource is null) ?
            new RandomGuidGenerator() :
            new RandomGuidGenerator.CustomSource(randomSource);
    }

    public override Guid NewGuid()
    {
        var guid = Guid.NewGuid();
        Debug.Assert(guid.GetVersion() == this.Version);
        Debug.Assert(guid.GetVariant() == this.Variant);
        return guid;
    }

    private sealed class CustomSource : RandomGuidGenerator, IDisposable
    {
        private readonly RandomNumberGenerator RandomSource;

        private volatile int DisposeState;

        internal CustomSource(RandomNumberGenerator? randomSource = null)
        {
            this.RandomSource = randomSource ?? RandomNumberGenerator.Create();
            this.DisposeState = LatchStates.Initial;
        }

#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
        private static class LocalBuffers
        {
            [ThreadStatic] private static byte[]? GuidBytesValue;

            internal static byte[] GuidBytes =>
                LocalBuffers.GuidBytesValue ??= new byte[16];
        }
#endif

        public override Guid NewGuid()
        {
            if (this.DisposeState != LatchStates.Initial)
            {
                throw new ObjectDisposedException(nameof(RandomGuidGenerator));
            }

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            var guidBytes = (stackalloc byte[16]);
            this.RandomSource.GetBytes(guidBytes);
            var guid = Uuid.FromBytes(guidBytes);
#else
            var guidBytes = LocalBuffers.GuidBytes;
            this.RandomSource.GetBytes(guidBytes);
            var guid = Uuid.FromByteArray(guidBytes);
#endif
            this.FillVersionFieldUnchecked(ref guid);
            this.FillVariantFieldUnchecked(ref guid);
            return guid;
        }

#if UUIDREV_DISABLE
        public void Dispose()
#else
        protected override void Dispose(bool disposing)
#endif
        {
            if (Interlocked.CompareExchange(
                ref this.DisposeState, LatchStates.Entered,
                LatchStates.Initial) == LatchStates.Initial)
            {
                try
                {
#if UUIDREV_DISABLE
                    this.RandomSource.Dispose();
#else
                    if (disposing)
                    {
                        this.RandomSource.Dispose();
                    }
#endif
                    this.DisposeState = LatchStates.Exited;
                }
                catch (Exception)
                {
                    this.DisposeState = LatchStates.Failed;
                    throw;
                }
            }
#if !UUIDREV_DISABLE
            base.Dispose(disposing);
#endif
        }
    }
}
