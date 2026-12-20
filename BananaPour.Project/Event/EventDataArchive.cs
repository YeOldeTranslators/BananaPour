using System;
using System.IO;

using Nindot;

namespace BananaPour.Project;

public class EventDataArchive(SarcLibrary.Sarc file, string filePath) : SarcFile(file, filePath)
{
    public enum ArchiveSource
    {
        PROJECT,
        ROMFS
    }

    public ArchiveSource Source { get; private set; } = ArchiveSource.ROMFS;

    public static EventDataArchive FromFilePath(string path, ArchiveSource source)
    {
        byte[] data = File.ReadAllBytes(path);
        return FromBytes(data, path, source);
    }
    public static EventDataArchive FromBytes(byte[] fileCompressed, string path, ArchiveSource source)
    {
        byte[] file;

        // Decompress file using zstd, and return early if this fails
        try { file = NindotZstd.Decompress(fileCompressed); }
        catch { throw new SarcFileException("Zstd decompress failed!"); }

        // Convert this decompressed file into a sarc object, and return a failure if empty
        var output = new EventDataArchive(SarcLibrary.Sarc.FromBinary(file), path)
        {
            Source = source
        };
        
        return output;
    }

    public override Exception WriteArchive(string path)
    {
        Source = ArchiveSource.PROJECT;
        return base.WriteArchive(path);
    }
}