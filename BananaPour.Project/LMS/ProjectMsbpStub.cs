using Nindot;
using Nindot.LMS.Msbp;

using BananaPour.Project.Templates;

namespace BananaPour.Project;


internal static class ProjectMsbpStub
{
    public const string FileName = "ProjectData.msbp";


    private const string ArchiveFileName = "ProjectData.stub.sarc.zs";


    private static readonly (string Name, byte R, byte G, byte B, byte A)[] PlaceholderColors =
    [
        ("TEST_Color_0", 0xFF, 0x00, 0x00, 0xFF),
        ("TEST_Color_1", 0x00, 0xFF, 0x00, 0xFF),
        ("TEST_Color_2", 0x00, 0x80, 0xFF, 0xFF),
        ("TEST_Color_3", 0xFF, 0xFF, 0x00, 0xFF),
        ("TEST_Color_4", 0xFF, 0xFF, 0xFF, 0xFF),
    ];


    private static readonly string[] PlaceholderPublishList =
    [
        "TEST/StubMessage.mstxt",
        "TEST/StubMessageTwo.mstxt",
    ];

    public static SarcMsbpFile Create(string projectPath)
    {
        var archive = new SarcFile(new SarcLibrary.Sarc(), projectPath + ArchiveFileName);
        archive.Content[FileName] = LmsTemplates.EmptyMsbp;

        var msbp = archive.GetFileMSBP(FileName);

        foreach (var (name, r, g, b, a) in PlaceholderColors)
            msbp.Color_AddNew(name, r, g, b, a);

        foreach (var entry in PlaceholderPublishList)
            msbp.Project_AddElement(entry);

        return msbp;
    }
}
