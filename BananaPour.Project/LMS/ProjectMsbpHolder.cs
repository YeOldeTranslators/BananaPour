using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Godot.Extension;

using Nindot;
using Nindot.LMS.Msbp;

namespace BananaPour.Project;

public class ProjectMsbpHolder
{
    private readonly SarcMsbpFile Project;
    public readonly ProjectColorResolver ColorResolver;

    public ProjectMsbpHolder(string projectPath, ProjectConfig info)
    {
        // STUB(msbp): Bananza keeps the project MSBP as project.msbp inside the language archive
        // under Mals, which is not read yet, so stand a placeholder in its place. Swap this line
        // for the archive read once the Mals layout lands. See ProjectMsbpStub.
        Project = ProjectMsbpStub.Create(projectPath);
        ColorResolver = new(Project, info);

        GD.Print("Created stub Project MSBP");
    }

    #region Saving

    public void ReloadProjectSources(ProjectLanguageHolder arcs)
    {
        var db = Project.Project.Content;
        var archive = arcs.MessageArchive;

        // Publish every msbt the archive holds, skipping the project file sat beside them
        foreach (var key in archive.Content.Keys)
        {
            if (!key.EndsWith(MsbtExtension))
                continue;

            PublishFile(key, db);
        }

        // Remove entries the archive no longer holds a file for
        db.RemoveAll(s => !archive.Content.ContainsKey(GetMsbtKey(s)));

        // Sort database alphabetically
        db.Sort();

        WriteProjectDataArchive();
    }

    public void WriteProjectDataArchive()
    {
        ColorResolver.TryWriteColorData();
        Project.WriteArchive();
    }

    #endregion

    #region Utilities

    // Odyssey built a publish entry out of the archive name and the file name, prefixing stage
    // files with the world they belonged to. Bananza's archive keys already carry that structure,
    // so an entry is just the key with the source extension on it: the archive key
    // "Glossary/LevelMsg/Develop/HillLevelStage/Bananamond.msbt" publishes as
    // "Glossary/LevelMsg/Develop/HillLevelStage/Bananamond.mstxt", which is the path the game's
    // own data tables quote for it.
    private const string MsbtExtension = ".msbt";
    private const string PublishExtension = ".mstxt";

    private static void PublishFile(string msbtKey, List<string> db)
    {
        var entry = msbtKey.RemoveFileExtension() + PublishExtension;

        if (!db.Contains(entry))
            db.Add(entry);
    }

    private static string GetMsbtKey(string publishKey)
    {
        return publishKey.RemoveFileExtension() + MsbtExtension;
    }

    public SarcMsbpFile GetRawMsbpFile() { return Project; }

    #endregion
}