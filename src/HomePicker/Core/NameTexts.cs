using ExiledToolkit.Kit;

namespace HomePicker.Core;

/// <summary>What each home is called. The survivors' names are the ones the game shows.</summary>
public static class NameTexts
{
    private static readonly Phrase WageSlave = new("Wage Slave's home", "打工仔的家");
    private static readonly Phrase Student = new("Student's home", "大学生的家");
    private static readonly Phrase Warehouse = new("Warehouse", "仓库");
    private static readonly Phrase Barracks = new("Veteran's barracks", "退伍军人的营房");
    private static readonly Phrase Lighthouse = new("Lighthouse", "灯塔");

    public static Phrase Of(int home) => home switch
    {
        Homes.WageSlave => WageSlave,
        Homes.Student => Student,
        Homes.WarehouseManager => Warehouse,
        Homes.Veteran => Barracks,
        _ => Lighthouse,
    };
}
