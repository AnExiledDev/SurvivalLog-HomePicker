using ExiledToolkit.Kit;
using ExiledToolkit.Web;

namespace HomePicker.Core;

public static class PageTexts
{
    private static readonly (string Name, Phrase Phrase)[] Lines =
    {
        ("title", new Phrase("Pick a home", "选择住处")),
        ("own", new Phrase("Own home", "自己家")),
        ("back", new Phrase("Back", "返回")),
        ("start", new Phrase("Start", "开始生存")),
        ("name1", NameTexts.Of(Homes.WageSlave)),
        ("name2", NameTexts.Of(Homes.Student)),
        ("name3", NameTexts.Of(Homes.WarehouseManager)),
        ("name4", NameTexts.Of(Homes.Veteran)),
        ("name101", NameTexts.Of(Homes.Lighthouse)),
        ("about1", new Phrase("A rented house. Repair the stairs, clear the basement and fence the yard to get more room.", "租来的小屋。修好楼梯、清出地下室、围起院子，就能多出不少地方。")),
        ("about2", new Phrase("A house with an upstairs terrace. Repair the stairs, clear the basement and fence the yard to get more room.", "楼上带露台的房子。修好楼梯、清出地下室、围起院子，就能多出不少地方。")),
        ("about3", new Phrase("One big hall. The cold storage, huts and garage open with keys. The west yard takes materials.", "一整间大厂房。冷库、小屋和车库要用钥匙打开，西边院子要交材料改造。")),
        ("about4", new Phrase("Barracks with an open second floor. The parade ground outside can be cleared for more room.", "二楼一开始就能用。外面的操场清空后还能多出一块地方。")),
        ("about101", new Phrase("An island by the sea. The basement and the terrace are open once the disaster starts.", "海边的小岛。灾难开始后，地下室和露台直接就能用。"))
    };

    public static readonly PageWords Words = new("w.__slhomeWords", Lines);
}
