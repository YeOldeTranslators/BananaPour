using System;

namespace Nindot;
public static class SarcArchiveName
{
    public const string CompressionExtension = ".zs";
    public const string ArchiveExtension = ".sarc" + CompressionExtension;
    
    public static string Trim(string name)
    {
        if (!name.EndsWith(CompressionExtension, StringComparison.Ordinal))
            return name;

        name = name[..^CompressionExtension.Length];

        int container = name.LastIndexOf('.');
        if (container == -1)
            return name;

        return name[..container];
    }

    public static string EnsureArchiveExtension(string name)
    {
        if (name.EndsWith(CompressionExtension, StringComparison.Ordinal))
            return name;

        return name + ArchiveExtension;
    }
}
