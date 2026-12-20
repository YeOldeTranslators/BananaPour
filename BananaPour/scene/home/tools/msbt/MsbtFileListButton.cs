using Godot;
using System;

using Nindot;

using BananaPour.Project.Database;
using BananaPour.Project;

namespace BananaPour.Scene.Home;

public partial class MsbtFileListButton : DoubleClickButton
{
    public SarcFile FileArchive { get; private set; } = null;
    public string FileKey { get; private set; } = null;

    public void InitButton(SarcFile file, string key, Container box, WorldInfo world, string activeLanguage)
    {
        FileArchive = file;
        FileKey = key;

        ToggleMode = true;
		Name = key;
		Text = key;
		Alignment = HorizontalAlignment.Left;
        UpdateFileButtonModulation(activeLanguage);

        TooltipText = file.Name;
		if (world != null)
			TooltipText += '\n' + world.Display;

		if (box.IsInsideTree())
			FocusNeighborLeft = box.GetPath();
    }    
    public void InitFolderedButton(SarcFile file, string key, Container box, WorldInfo world, string activeLanguage)
    {
        FileArchive = file;
        FileKey = key;

        ToggleMode = true;
		Name = key;

		string[] buttonText = key.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
		Text = buttonText[buttonText.Length-1];
		Alignment = HorizontalAlignment.Left;
        UpdateFileButtonModulation(activeLanguage);

        TooltipText = file.Name;
		if (world != null)
			TooltipText += '\n' + world.Display;

		if (box.IsInsideTree())
			FocusNeighborLeft = box.GetPath();
    }

    public void UpdateFileButtonModulation(string activeLanguage)
	{
		var meta = ProjectManager.GetMSBTMetaHolder(activeLanguage);
		if (meta == null)
			return;

		bool isEpoch = meta.IsLastModifiedTimeAtEpoch(FileArchive, FileKey);

		if (isEpoch) SelfModulate = Colors.Gray;
		else SelfModulate = Colors.White;
	}

    public int GetFileSize()
    {
        return FileArchive.Content[FileKey].Count;
    }

    public DateTime GetLastModifiedTime(string activeLanguage)
    {
        var meta = ProjectManager.GetMSBTMetaHolder(activeLanguage) ?? throw new NullReferenceException();
        return meta.GetLastModifiedTime(FileArchive, FileKey);
    }
    public bool IsDateAtUnixEpoch(string activeLanguage)
    {
        var t = GetLastModifiedTime(activeLanguage);
		return t.ToFileTimeUtc() == DateTime.UnixEpoch.ToFileTimeUtc();
    }
}
