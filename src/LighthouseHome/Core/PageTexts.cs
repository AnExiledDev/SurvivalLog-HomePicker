using ExiledToolkit.Kit;
using ExiledToolkit.Web;

namespace LighthouseHome.Core;

public static class PageTexts
{
    private static readonly (string Name, Phrase Phrase)[] Lines =
    {
        ("home", new Phrase("Home", "住处")),
        ("newRun", new Phrase("Home for a new run", "新存档的住处")),
        ("own", new Phrase("Own home", "自己家")),
        ("lighthouse", new Phrase("Lighthouse", "灯塔"))
    };

    public static readonly PageWords Words = new("w.__sllighthouseWords", Lines);
}
