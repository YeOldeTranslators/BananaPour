using System.IO;
using System.Linq;
using System.Text;

using static Nindot.Tests.PathUtility;

namespace Nindot.Tests;

public class SarcZstd
{
    private const string ExampleArchive = ResDirectory + "Example" + SarcArchiveName.ArchiveExtension;

    [Fact]
    public static void DecodeZstd()
    {
        var data = File.ReadAllBytes(ExampleArchive);
        NindotZstd.Decompress(data);
    }

    [Fact]
    public static void EncodeZstd()
    {
        var source = "Hello world, I am example text for the zstd compression algo!";
        var result = NindotZstd.Compress(Encoding.UTF8.GetBytes(source));

        Assert.Equal(source, Encoding.UTF8.GetString(NindotZstd.Decompress(result)));
    }

    [Fact]
    public static void ParseSarc()
    {
        SarcFile file = SarcFile.FromFilePath(ExampleArchive);

        // Ensure sarc content
        Assert.Single(file.Content);
        Assert.Equal("example.txt", file.Content.Keys.ElementAt(0));

        // Ensure txt validity
        var data = Encoding.UTF8.GetString(file.Content.Values.ElementAt(0));
        Assert.Equal("Hello World!", data);
    }

    [Fact]
    public static void WriteSarc()
    {
        SarcFile file = SarcFile.FromFilePath(ExampleArchive);
        var data = file.GetBytes();

        SarcFile reparse = SarcFile.FromBytes(data, "");

        Assert.Equal(file.Content.Count, reparse.Content.Count);
        Assert.Equal(file.Content.Keys.ElementAt(0), reparse.Content.Keys.ElementAt(0));
        Assert.Equal(file.Content.Values.ElementAt(0), reparse.Content.Values.ElementAt(0));
    }

    [Fact]
    public static void TrimArchiveName()
    {
        Assert.Equal("USen.Product.100", SarcArchiveName.Trim("USen.Product.100.sarc.zs"));
        Assert.Equal("LevelInfo", SarcArchiveName.Trim("LevelInfo.alsarc.zs"));
        Assert.Equal("Font.Nin_Ounce_NVN2", SarcArchiveName.Trim("Font.Nin_Ounce_NVN2.bfarc.zs"));

        // Names that aren't compressed come back untouched, so archive keys are safe to pass in
        Assert.Equal("Talk.msbt", SarcArchiveName.Trim("Talk.msbt"));
        Assert.Equal("project.msbp", SarcArchiveName.Trim("project.msbp"));
    }
}
