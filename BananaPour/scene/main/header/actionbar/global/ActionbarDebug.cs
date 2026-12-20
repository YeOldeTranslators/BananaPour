using System;
using Godot;

using BananaPour.Project;
using BananaPour.Project.Database;
using BananaPour.Scene.Dev;
using BananaPour.Scene.EditorEvent;

namespace BananaPour.Scene.Main;

public partial class ActionbarDebug : ActionbarItemBase
{
	private enum MenuIds : int
	{
		TOGGLE_PROJECT_IS_DEBUG = 1000,
		TOGGLE_FS_FTP_LOGGING = 1001,

		OPEN_MSTXT_VIEWER = 10,
		OPEN_MSBP_TGG_VIEWER = 11,
		OPEN_MSBT_ENTRY_LOOKUP_POPUP = 12,
		OPEN_EVENT_FLOW_GRAPH_PROTOTYPE = 13,
		OPEN_MAP2D_VIEWER = 14,
		WRITE_TEXTURE2DMAP = 15,

		FORCE_EXCEPTION = 2000,
	}

	public override void _Ready()
	{
		if (!OS.IsDebugBuild())
		{
			QueueFree();
			return;
		}

		base._Ready();

		AssignFunction((int)MenuIds.TOGGLE_PROJECT_IS_DEBUG, OnToggleProjectIsDebug);
		AssignFunction((int)MenuIds.TOGGLE_FS_FTP_LOGGING, OnToggleFsFtpLogging);
		AssignFunction((int)MenuIds.OPEN_MSTXT_VIEWER, OnPressedOpenMstxtViewer);
		AssignFunction((int)MenuIds.OPEN_MSBP_TGG_VIEWER, OnPressedOpenMsbpTggViewer);
		AssignFunction((int)MenuIds.OPEN_MSBT_ENTRY_LOOKUP_POPUP, OnPressedOpenMsbtEntryLookup);
		AssignFunction((int)MenuIds.OPEN_EVENT_FLOW_GRAPH_PROTOTYPE, OnPressedOpenEventFlowPrototype);
		AssignFunction((int)MenuIds.OPEN_MAP2D_VIEWER, OnPressedOpenMap2dViewer);
		AssignFunction((int)MenuIds.WRITE_TEXTURE2DMAP, OnPressedWriteTexture2dMap);
		AssignFunction((int)MenuIds.FORCE_EXCEPTION, OnForceException);

		// Grey out the entries whose features still read Odyssey's data layout
		DisableItemIfUnported(MenuIds.OPEN_MSBP_TGG_VIEWER, PortedFeature.MessageTagLibrary);
		DisableItemIfUnported(MenuIds.OPEN_EVENT_FLOW_GRAPH_PROTOTYPE, PortedFeature.EventFlow);
		DisableItemIfUnported(MenuIds.OPEN_MAP2D_VIEWER, PortedFeature.MapTextures);
		DisableItemIfUnported(MenuIds.WRITE_TEXTURE2DMAP, PortedFeature.MapTextures);

		AboutToPopup += OnAboutToAppear;
	}

	private void DisableItemIfUnported(MenuIds id, PortedFeature feature)
	{
		if (PortStatus.IsAvailable(feature))
			return;

		SetItemDisabled(GetItemIndex((int)id), true);
	}

	private void OnAboutToAppear()
	{
		// Setup project debug state checkbox
		var idx = GetItemIndex((int)MenuIds.TOGGLE_PROJECT_IS_DEBUG);

		SetItemAsCheckable(idx, true);
		SetItemChecked(idx, ProjectManager.IsProjectDebug());

		// Setup ftp fs logging checkbox
		idx = GetItemIndex((int)MenuIds.TOGGLE_FS_FTP_LOGGING);

		SetItemAsCheckable(idx, true);
		SetItemChecked(idx, Global.DebugFsFtpLogging);
	}

	private async void OnToggleProjectIsDebug()
	{
		// Update config
		var config = ProjectManager.GetProject().Config;
		config.SetDebugState(!config.IsDebug());

		config.WriteFile();

		// Update checkbox
		var idx = GetItemIndex((int)MenuIds.TOGGLE_PROJECT_IS_DEBUG);
		SetItemChecked(idx, config.IsDebug());

		// Reload project
		var isValidReload = await AppSceneServer.TryCloseAllApps();
		if (!isValidReload)
			return;

		var path = ProjectManager.GetProject().Path;
		ProjectManager.TryOpenProject(ref path, out _);
	}

	private void OnToggleFsFtpLogging()
	{
		Global.DebugFsFtpLogging = !Global.DebugFsFtpLogging;
		EngineSettings.SetSetting("bananapour/debug/ftp_logging", Global.DebugFsFtpLogging);
		EngineSettings.Save();

		// Update checkbox
		var idx = GetItemIndex((int)MenuIds.TOGGLE_PROJECT_IS_DEBUG);
		SetItemChecked(idx, Global.DebugFsFtpLogging);
	}

	private static void OnPressedOpenMstxtViewer() { AppSceneServer.CreateApp<MstxtViewerApp>(); }
	private static void OnPressedOpenMsbpTggViewer() { AppSceneServer.CreateApp<MsbpTggViewerApp>(); }
	private void OnPressedOpenMsbtEntryLookup()
	{
		var popup = SceneCreator<PopupMsbtSelectEntry>.Create();
		GetTree().CurrentScene.AddChild(popup);
		popup.Popup();
	}
	private void OnPressedOpenEventFlowPrototype()
	{
		var eventFlowGraph = SceneCreator<EventFlowApp>.Create();
		ProjectManager.SceneRoot.NodeApps.AddChild(eventFlowGraph);
	}

	private void OnPressedOpenMap2dViewer() => AppSceneServer.CreateApp<Map2dViewer>();
	private async void OnPressedWriteTexture2dMap()
	{
		var db = ProjectManager.GetDB();
		var world = db.WorldList[0];

		_ = await db.TryCreateOrGetMap2d(world, -1);
		db.TrySaveMap2dDatabaseAndTextures(world);
	}

	private void OnForceException()
	{
		throw new BananaPourIntentionalException();
	}
}

public class BananaPourIntentionalException() : Exception();