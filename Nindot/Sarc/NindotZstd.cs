using System;
using System.IO;

using ZstdSharp;

namespace Nindot;

public static class NindotZstd
{
    private const int CompressionLevel = 19;
    
    private const ulong ContentSizeUnknown = ulong.MaxValue;
    private const ulong ContentSizeError = ulong.MaxValue - 1;

    public static byte[] Compress(byte[] source) { return Compress(source.AsSpan()); }
    public static byte[] Compress(Stream source)
    {
        using MemoryStream buffer = new();

        source.Position = 0;
        source.CopyTo(buffer);

        return Compress(buffer.ToArray());
    }
    public static byte[] Compress(ReadOnlySpan<byte> source)
    {
        using Compressor compressor = new(CompressionLevel);
        return compressor.Wrap(source).ToArray();
    }

    public static byte[] Decompress(byte[] source) { return Decompress(source.AsSpan()); }
    public static byte[] Decompress(ReadOnlySpan<byte> source)
    {
        var size = Decompressor.GetDecompressedSize(source);
        if (size == ContentSizeUnknown || size == ContentSizeError)
            return DecompressStreamed(source);

        using Decompressor decompressor = new();
        return decompressor.Unwrap(source).ToArray();
    }

    private static byte[] DecompressStreamed(ReadOnlySpan<byte> source)
    {
        using MemoryStream compressed = new(source.ToArray());
        using DecompressionStream stream = new(compressed);
        using MemoryStream result = new();

        stream.CopyTo(result);
        return result.ToArray();
    }
}
