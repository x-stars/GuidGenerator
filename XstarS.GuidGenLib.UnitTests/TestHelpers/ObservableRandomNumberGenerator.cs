using System;
using System.Security.Cryptography;

namespace XNetEx.Security.Cryptography;

internal sealed class ObservableRandomNumberGenerator() : RandomNumberGenerator
{
    private readonly RandomNumberGenerator Implementation =
        RandomNumberGenerator.Create();

    private volatile bool IsDisposed = false;

    public byte[] LastRandomData { get; private set; } = [];

    public override void GetBytes(byte[] data)
    {
        this.Implementation.GetBytes(data);
        this.LastRandomData = (byte[])data.Clone();
    }

    public override void GetBytes(byte[] data, int offset, int count)
    {
        this.Implementation.GetBytes(data, offset, count);
        this.LastRandomData = new byte[count];
        Array.Copy(data, offset, this.LastRandomData, 0, count);
    }

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
    public override void GetBytes(Span<byte> data)
    {
        this.Implementation.GetBytes(data);
        this.LastRandomData = data.ToArray();
    }
#endif

    protected override void Dispose(bool disposing)
    {
        if (!this.IsDisposed)
        {
            if (disposing)
            {
                this.Implementation.Dispose();
            }
            this.IsDisposed = true;
        }
    }
}
