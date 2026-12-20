using Godot;
using System;

using BananaPour.Async;
using BananaPour.Project;
using BananaPour.Project.Database;
using BananaPour.Scene.EditorMsbt;

namespace BananaPour.Scene.Home;

public partial class SubtabExtraTools : VBoxContainer
{
	public override void _Ready()
	{
		// The checkpoint database is generated out of the world database and the stage files, so
		// the button has nothing to read from until both are ported
		if (PortStatus.IsAvailable(PortedFeature.WorldDatabase))
			return;

		var button = GetNode<Button>("Button_CheckpointListTask");
		button.Disabled = true;
		button.TooltipText = PortStatus.UnavailableTooltipKey;
	}

    private void OnGenerateDatabaseCheckpointFlag()
	{
		AsyncRunner.Run(GenerateDatabaseCheckpointFlag, AsyncDisplay.Type.GenerateCheckpointDb, "dbgen_checkpoint_flag");
	}
	private void GenerateDatabaseCheckpointFlag(AsyncDisplay display)
	{
		var db = ProjectManager.GetDB();
		CheckpointFlagDbGenerator.Generate(db, display.UpdateProgress);
	}
}
