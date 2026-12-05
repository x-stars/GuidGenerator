#if !UUIDREV_DISABLE
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Threading;
using XNetEx.Guids.Components;
using XNetEx.Threading;

namespace XNetEx.Guids.Generators;

internal class UnixTimeBasedGuidGenerator : GuidGenerator, IGuidGenerator
{
    private readonly GuidComponents GuidComponents;

    private readonly TimestampProvider TimestampProvider;

    private readonly ClockResetCounter ClockResetCounter;

    private UnixTimeBasedGuidGenerator() : this(isGlobalMonotonic: true) { }

    private UnixTimeBasedGuidGenerator(bool isGlobalMonotonic)
    {
        this.GuidComponents = GuidComponents.OfVersion(this.Version);
        this.TimestampProvider = TimestampProvider.Instance;
        this.ClockResetCounter = ClockResetCounter.GetInstance(isGlobalMonotonic);
    }

    private UnixTimeBasedGuidGenerator(Func<DateTime>? timestampProvider = null)
        : this(isGlobalMonotonic: true)
    {
        this.TimestampProvider = (timestampProvider is not null) ?
            TimestampProvider.CreateCustom(timestampProvider) :
            TimestampProvider.Instance;
        this.ClockResetCounter = ClockResetCounter.CreateCustom();
    }

    internal static UnixTimeBasedGuidGenerator Instance
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            static UnixTimeBasedGuidGenerator Initialize()
            {
                lock (GuidGenerator.InitSyncRoot)
                {
                    return Volatile.Read(ref field) ?? Volatile.WriteValue(ref field,
                        new UnixTimeBasedGuidGenerator());
                }
            }

            return Volatile.Read(ref field) ?? Initialize();
        }
    }

    public sealed override GuidVersion Version => GuidVersion.Version7;

    private long CurrentTimestamp => this.TimestampProvider.CurrentTimestamp;

    internal static UnixTimeBasedGuidGenerator CreateCustomState(
        Func<DateTime>? timestampProvider = null,
        RandomNumberGenerator? randomSource = null)
    {
        return new UnixTimeBasedGuidGenerator.CustomRandom(
            timestampProvider, randomSource);
    }

    public sealed override Guid NewGuid()
    {
        var guid = this.NewRandomGuid();
        var spinner = new SpinWait();
        while (true)
        {
            var timestamp = this.CurrentTimestamp;
            var tsNoClock = this.DivideTimestamp(timestamp, out var clock);
            var initSeq = (short)((guid.ClkSeqHi_Var() << 8) | guid.ClkSeqLow());
            var counter = this.ClockResetCounter;
            if (counter.TryGetSequence(tsNoClock, clock, initSeq, out var sequence))
            {
                this.FillTimeFieldsChecked(ref guid, timestamp);
                this.FillMonotonicityFields(ref guid, clock, sequence);
                this.FillVersionFieldUnchecked(ref guid);
                Debug.Assert(guid.GetVariant() == this.Variant);
                return guid;
            }
            spinner.SpinOnce();
        }
    }

    protected virtual Guid NewRandomGuid() => Guid.NewGuid();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private long DivideTimestamp(long timestamp, out short clock)
    {
        var tsSubMs = timestamp % TimeSpan.TicksPerMillisecond;
        clock = (short)((tsSubMs << 12) / TimeSpan.TicksPerMillisecond);
        return timestamp / TimeSpan.TicksPerMillisecond;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void FillTimeFieldsChecked(ref Guid guid, long timestamp)
    {
        var components = this.GuidComponents;
        if (components.TrySetTimestamp(ref guid, timestamp) is string errorMessage)
        {
            throw new InvalidOperationException(errorMessage);
        }
    }

    private void FillMonotonicityFields(ref Guid guid, short clock, short sequence)
    {
        var clkField = (ushort)(clock & ~0xF000);
        ref var timeHi_Ver = ref guid.TimeHi_Ver();
        timeHi_Ver = (ushort)(timeHi_Ver & 0xF000 | clkField);
        var seqHi = (byte)((sequence >> 8) & ~0xC0);
        ref var clkSeqHi_Var = ref guid.ClkSeqHi_Var();
        clkSeqHi_Var = (byte)(clkSeqHi_Var & 0xC0 | seqHi);
        guid.ClkSeqLow() = (byte)(sequence >> 0);
    }

    private sealed class CustomRandom : UnixTimeBasedGuidGenerator, IDisposable
    {
        private readonly RandomNumberGenerator RandomSource;

        private volatile int DisposeState;

        internal CustomRandom(
            Func<DateTime>? timestampProvider = null,
            RandomNumberGenerator? randomSource = null)
            : base(timestampProvider)
        {
            this.RandomSource = randomSource ?? RandomNumberGenerator.Create();
            this.DisposeState = LatchStates.Initial;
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

#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
        private static class LocalBuffers
        {
            [ThreadStatic] private static byte[]? GuidBytesValue;

            internal static byte[] GuidBytes =>
                LocalBuffers.GuidBytesValue ??= new byte[16];
        }
#endif

        protected override Guid NewRandomGuid()
        {
            if (this.DisposeState != LatchStates.Initial)
            {
                throw new ObjectDisposedException(nameof(UnixTimeBasedGuidGenerator));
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
    }
}
#endif
