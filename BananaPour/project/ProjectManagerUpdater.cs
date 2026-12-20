namespace BananaPour.Project;

public static partial class ProjectManager
{
    public static void UpdateMsbpProjectSources()
    {
        var lang = GetMSBTArchives();
        if (lang == null)
            return;

        GetMSBPHolder().ReloadProjectSources(lang);
    }

    public static void UpdateMsbtLabelCache()
    {
        GetProject()?.MsgLabelCache?.UpdateCache();
    }
}