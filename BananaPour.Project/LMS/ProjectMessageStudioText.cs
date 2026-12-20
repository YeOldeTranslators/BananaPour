using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Godot;

namespace BananaPour.Project;

public class ProjectMessageStudioText : Dictionary<string, ProjectLanguageHolder>
{
    public string Path { get; private set; } = null;
    public ProjectLanguageHolder DefaultLanguage { get; private set; } = null;

    public ProjectMessageStudioText(string projectPath, string defaultLang, IProjectLoadingScene loadScene)
    {
        GD.Print("Reading MSBT Archives...");

        // Create path to LocalizedData folder in project
        Path = projectPath + "Mals/";
        Directory.CreateDirectory(Path);

        // Also create path to LocalizedData in the Romfs
        if (!RomfsAccessor.TryGetRomfsDirectory(out string romfsPath))
            throw new RomfsAccessException("RomfsAccessor does not have path");

        romfsPath += "Mals/";

        // For each directory (excluding Common) in the romfs localized data, create a new ProjectMsbtArchives
        var langs = new List<string>();
        langs.Add("EUde");
        langs.Add("EUfr");
        langs.Add("USfr");
        langs.Add("EUes");
        langs.Add("EUnl");
        langs.Add("EUit");
        langs.Add("USes");
        langs.Add("USen");
        langs.Add("EUen");
        langs.Add("USpt");
        langs.Add("EUru");
        langs.Add("JPja");
        langs.Add("TWzh");
        langs.Add("KRko");
        langs.Add("CNzh");
        
        foreach (var lang in langs)
        {
            loadScene.LoadingUpdateProgress("LOAD_MSBT", lang);
            Add(lang, new ProjectLanguageHolder(projectPath, lang));
        }

        // Assign DefaultLanguage reference to item with key defaultLang
        if (!ContainsKey(defaultLang))
        {
            if (!ContainsKey("USen"))
                throw new Exception("ProjectTextHolder doesn't have default language or USen!");

            DefaultLanguage = this["USen"];
            return;
        }

        DefaultLanguage = this[defaultLang];
    }
}