using System.Collections.Generic;

namespace BananaPour.Project;

// A part of BananaPour that still reads Super Mario Odyssey's data layout and has not been moved
// over to Donkey Kong Bananza's yet.
//
// Nothing is deleted for an unported feature. The editors, archive holders and databases are all
// still in the tree, they just never get reached, and the note on each value says what is in the
// way. Turning one back on is a single edit in PortStatus.
public enum PortedFeature : int
{
    // Default for anything that doesn't read game specific data. Always available.
    None = 0,

    // Event flow graphs. Odyssey keeps them as BYML inside EventData/*.szs, Bananza ships BFEVFL
    // in Event/EventFlow/*.bfevfl.zs, which Nindot.Al.EventData cannot read at all.
    EventFlow = 1,

    // The world, shine and item databases under SystemData. Bananza replaces them with
    // Level.alsarc.zs, LevelInfo.alsarc.zs and BananamondInfoList.alsarc.zs, which hold the same
    // kind of information in a different shape.
    WorldDatabase = 2,

    // 2D kingdom maps out of ObjectData/Texture2dMap.szs. Bananza ships no equivalent archive, its
    // map is assembled at runtime from layout files and the camera fields in ss__LevelInfo.
    MapTextures = 3,

    // Tag group, tag and tag parameter tables out of the MSBP. Bananza's project.msbp carries only
    // CLR1 and CLB1, so there is nothing left for the tag viewer to list.
    MessageTagLibrary = 4,
}

public static class PortStatus
{
    #region Availability

    // Anything missing from this table is available. Flip a value to true to switch one back on.
    private static readonly Dictionary<PortedFeature, bool> Availability = new()
    {
        { PortedFeature.EventFlow, false },
        { PortedFeature.WorldDatabase, false },
        { PortedFeature.MapTextures, false },
        { PortedFeature.MessageTagLibrary, false },
    };

    public static bool IsAvailable(PortedFeature feature)
    {
        return !Availability.TryGetValue(feature, out bool isAvailable) || isAvailable;
    }

    #endregion

    #region Translation Keys

    public const string UnavailableTooltipKey = "PORT_UNAVAILABLE_TOOLTIP";

    public static string GetNameKey(PortedFeature feature)
    {
        return feature switch
        {
            PortedFeature.EventFlow => "PORT_FEATURE_EVENT_FLOW",
            PortedFeature.WorldDatabase => "PORT_FEATURE_WORLD_DATABASE",
            PortedFeature.MapTextures => "PORT_FEATURE_MAP_TEXTURES",
            PortedFeature.MessageTagLibrary => "PORT_FEATURE_MESSAGE_TAG_LIBRARY",

            _ => string.Empty,
        };
    }

    public static string GetReasonKey(PortedFeature feature)
    {
        var name = GetNameKey(feature);
        if (name == string.Empty)
            return string.Empty;

        return name + "_REASON";
    }

    #endregion
}
