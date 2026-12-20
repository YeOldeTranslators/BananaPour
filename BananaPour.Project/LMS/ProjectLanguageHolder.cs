using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Godot;

using Nindot;
using Nindot.LMS.Msbt;
using Nindot.LMS.Msbt.TagLib.Smo;

namespace BananaPour.Project;

public partial class ProjectLanguageHolder
{
    public string LocalPath { get; private set; } = null;
    public string Path { get; private set; } = null;

    public SarcFile MessageArchive = null;

    private IEnumerable<string> BaseRomfsMsbtFileList = [];

    public ProjectIconResolver ProjectIconResolver { get; private set; } = null;

    public ProjectLanguageMetaFile Metadata { get; private set; } = null;

    public ProjectLanguageHolder(string projectPath, string lang)
    {
        // Create path to this set of sarc files
        LocalPath = "Mals/";
        Path = projectPath + LocalPath;

        // Ensure directory exis
        Directory.CreateDirectory(Path);

        // Init metadata
        Metadata = new(Path + ProjectLanguageMetaFile.FileExtension);

        // Init all archives from path
        InitArchive(ref MessageArchive, Path + lang + ".Product.100.sarc.zs");

        InitProjectIconResolver();

        // Ensure no duplicate entries in base file list
        BaseRomfsMsbtFileList = BaseRomfsMsbtFileList.Distinct();

        GD.Print(string.Format(" - {0} OK", lang));
    }

    private void InitArchive(ref SarcFile file, string filePath)
    {
        if (!RomfsAccessor.TryGetRomfsDirectory(out string romfs))
            throw new RomfsAccessException("Cannot clone msbt archive from romfs!");

        var romfsFilePath = romfs + LocalPath + filePath.Split(['/', '\\']).Last();
        if (!File.Exists(romfsFilePath))
            throw new RomfsAccessException("Romfs does not contain " + romfsFilePath);
        
        SarcFile romfsFile = SarcFile.FromFilePath(romfsFilePath);
        BaseRomfsMsbtFileList = BaseRomfsMsbtFileList.Concat(romfsFile.Content.Keys);

        // If a file does not exist at this directory, copy from romfs accessor
        if (!File.Exists(filePath))
        {
            file = romfsFile;

            file.FilePath = filePath;
            file.WriteArchive();
            return;
        }

        // Read archive from path
        file = SarcFile.FromFilePath(filePath);
    }

    private void InitProjectIconResolver()
    {
        /*
        const string style = "PadStyle.msbt";
        const string pair = "PadPair.msbt";

        if (!SystemMessage.Content.TryGetValue(style, out ArraySegment<byte> byteStyle))
            throw new SarcFileException("SystemMessage missing key " + style);

        if (!SystemMessage.Content.TryGetValue(pair, out ArraySegment<byte> bytePair))
            throw new SarcFileException("SystemMessage missing key " + pair);

        ProjectIconResolver = ProjectIconResolver.FromPadStyleAndPadPair([.. byteStyle], [.. bytePair]);
        */
    }

    #region Utility

    public void WriteArchives()
    {
        MessageArchive.WriteArchive();
    }

    public SarcFile GetArchiveByFileName(string name, bool throwOnInvalid = true)
    {
        return MessageArchive;
    }
    public SarcFile GetArchiveByFileNameFromBaseRomfsAccessor(string name)
    {
        name = SarcArchiveName.EnsureArchiveExtension(name);

        // Access sarc from romfs accessor
        if (!RomfsAccessor.TryGetRomfsDirectory(out string romDir))
            throw new Exception("RomfsAccessor is not ready!");

        var path = romDir + LocalPath + name;
        if (!File.Exists(path))
            throw new FileNotFoundException("Could not find " + path);

        return SarcFile.FromFilePath(path);
    }

    public MsbtFile GetMsbtInRomfsAccessor(SarcMsbtFile source)
    {
        SarcFile sarc = GetArchiveByFileNameFromBaseRomfsAccessor(source.Sarc.Name);
        if (sarc == null)
            return null;

        // Attempt to get corresponding msbt file
        if (!sarc.Content.ContainsKey(source.Name))
            return null;

        var romMsbt = sarc.GetFileMSBT(source.Name, new MsbtElementFactoryProjectSmo());
        return romMsbt;
    }

    public bool IsMsbtFileInBaseRomfs(string name)
    {
        return BaseRomfsMsbtFileList.Contains(name);
    }
    public bool IsMetadataOnDisk()
    {
        return File.Exists(Path + ProjectLanguageMetaFile.FileExtension);
    }

    #endregion
}