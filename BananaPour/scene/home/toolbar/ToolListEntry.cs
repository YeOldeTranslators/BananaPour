using Godot;
using System;

using BananaPour.Project;
using BananaPour.Scene.Common;

namespace BananaPour.Scene.Home;

public partial class ToolListEntry : Button
{
    [Export]
    private PackedScene ToolScene = null;
    [Export]
    private Node ToolDestination = null;

    // Set on entries whose tool reads game data that hasn't been ported to Bananza yet. The entry
    // keeps its place in the list and stays clickable, it just opens FeatureUnavailable instead of
    // the tool. Clearing this back to None is all it takes to hand the tool its scene back.
    [Export]
    private PortedFeature RequiredFeature = PortedFeature.None;

    private static readonly Color UnavailableTint = new(1f, 1f, 1f, 0.5f);

    private bool IsToolAvailable = true;

    public override void _Ready()
    {
        Pressed += OnToolButtonSelected;

        IsToolAvailable = PortStatus.IsAvailable(RequiredFeature);
        if (!IsToolAvailable)
        {
            TooltipText = PortStatus.UnavailableTooltipKey;
            Modulate = UnavailableTint;
        }

        if (ButtonPressed)
            OnToolButtonSelected();
    }
    public override void _ExitTree()
    {
        Pressed -= OnToolButtonSelected;
    }

    private void OnToolButtonSelected()
    {
        // If button was deactivated (pressed while already active), reset state and return
        if (!ButtonPressed)
        {
            SetPressedNoSignal(true);
            return;
        }

        // Remove selection status of all neighboring ToolListEntry buttons
        foreach (var child in GetParent().GetChildren())
        {
            if (child is not ToolListEntry toolEntry)
                continue;

            if (toolEntry != this)
                toolEntry.SetPressedNoSignal(false);
        }

        // Instantiate the tool scene in the tool destination
        ToolDestination.QueueFreeAllChildren();

        var inst = IsToolAvailable ? ToolScene.Instantiate() : FeatureUnavailable.Create(RequiredFeature);
        ToolDestination.AddChild(inst);
    }
}
