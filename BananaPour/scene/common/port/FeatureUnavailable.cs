using Godot;

using BananaPour.Project;

namespace BananaPour.Scene.Common;

// Stands in for a tool whose feature hasn't been ported to Bananza yet. The tool list keeps every
// entry it had and the entry stays clickable, so selecting one explains what is missing instead of
// opening an editor against data that isn't there.
[SceneUid("uid://ctnx1mwyqe5p7")]
public partial class FeatureUnavailable : MarginContainer
{
	[Export]
	private Label LabelFeature = null;
	[Export]
	private Label LabelReason = null;

	private PortedFeature Feature = PortedFeature.None;

	public static FeatureUnavailable Create(PortedFeature feature)
	{
		var panel = SceneCreator<FeatureUnavailable>.Create();
		panel.Feature = feature;

		return panel;
	}

	public override void _Ready()
	{
		LabelFeature.Text = PortStatus.GetNameKey(Feature);
		LabelReason.Text = PortStatus.GetReasonKey(Feature);
	}
}
