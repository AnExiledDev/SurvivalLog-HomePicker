using System.Collections.Generic;
using ExiledToolkit.Kit;

namespace HomePicker.Core;

/// <summary>One of the game's lines, and what a run in a picked home shows instead.</summary>
/// <param name="GameKey">The key the game asks for.</param>
/// <param name="Key">The mod's own key for the line.</param>
public sealed record HomeText(string GameKey, string Key, Phrase Phrase);

/// <summary>
/// The game has its own lines for the lighthouse, written for the challenge. The ones about the broken signal station
/// don't fit a normal run, and a few endless lines talk about a street the lighthouse doesn't have.
/// </summary>
public static class HomeTexts
{
    private static readonly Phrase MorningSky = new(
        "You've picked up a new habit: first thing every morning, you check the sky and the sea. You need to know what this house is up against today.",
        "你养成了个新习惯：每天早上先看一眼窗外的天色和海面。得提前知道，今天这屋子要对付什么。");

    private static readonly Phrase LastLight = new(
        "Looking out the window, there isn't a single light left on the far shore. Yours is the only one still lit.",
        "从窗户望出去，对岸一盏灯都没有了，只有你这儿还亮着。");

    private static readonly Phrase LastPlace = new(
        "The last place worth going fell off the map last week. Now there's only this island.",
        "地图上最后一个还能去的地方，上周也没了。现在只剩这座岛。");

    /// <summary>Lighthouse lines a normal run goes without, so the game's normal line shows. They all belong to "Station Down".</summary>
    public static readonly IReadOnlyList<string> NormalLines = new[]
    {
        "Event_Name_48000", "Event_EventDes_48000", "Event_Info_48000", "Event_OKDes_48000", "Event_EventDesTaskEnd_48000",
    };

    public static readonly IReadOnlyList<HomeText> Lines = new[]
    {
        Line("ConstantText_Text_UI_AwakeTips_E0",
            "You wake to the sound of waves. The calendar says it's that day again. In a few hours, everything goes wrong across the water.\nThis time you didn't stay in the city. You moved out to the island early, into the house below the lighthouse.\nStock up while you can still get into the city.",
            "你醒过来，先听见浪声。日历停在这一天，再过几个小时，对岸就会出事。\n这次你没留在城里，提前搬到了岛上，住在灯塔下面的屋子里。\n趁还能进城，把东西备齐。"),
        Line("ConstantText_Text_UI_AwakeTips_E0_2",
            "You wake to the sound of waves. The calendar says it's that day again. In a few hours, everything goes wrong across the water.\nThis time you didn't stay in the city. You moved out to the island early. The seeds you never got to plant last time are going in the ground.\nStock up while you can still get into the city.",
            "你醒过来，先听见浪声。日历停在这一天，再过几个小时，对岸就会出事。\n这次你没留在城里，提前搬到了岛上。上次没来得及种下去的种子，这次要种下去。\n趁还能进城，把东西备齐。"),
        Line("ConstantText_Text_UI_AwakeTips_E0_3",
            "You wake to the sound of waves. The calendar says it's that day again. In a few hours, everything goes wrong across the water.\nThis time you didn't stay in the city. You moved out to the island early. The house below the tower has room, so you can haul stock back one trip at a time.\nStock up while you can still get into the city.",
            "你醒过来，先听见浪声。日历停在这一天，再过几个小时，对岸就会出事。\n这次你没留在城里，提前搬到了岛上。塔下的屋子不小，货可以一趟一趟运回来。\n趁还能进城，把东西备齐。"),
        Line("BlackScreen_Voice_4802", "The lighthouse lamp flickers a few times and goes out.", "塔灯闪了几下就灭了。"),
        Line("BlackScreen_Voice_4805", "This island is home now. There's work to do at first light.", "从今天起，这座岛就是家了。天一亮就得忙起来。"),
        Line("BlackScreen_Voice_30105", "This isn't the warehouse. It's the house below the lighthouse. The calendar on the wall... the disaster, hasn't happened yet?", "这里不是仓库，是灯塔下面的屋子。墙上的日历……灾变，还没发生？"),
        Line("BlackScreen_Voice_31106", "I remember now... I remember everything. This time, I'm going to make this island an iron fortress.", "我记得了……全都记得。这一次，我要把这座岛备成铁桶。"),
        Line("BlackScreen_Voice_40104", "There's an old lighthouse on the island across the water. It's been empty for years. Thick walls, a yard, and the sea on every side.", "对岸的岛上有座旧灯塔，空了好些年。墙厚，有院子，四面都是海。"),
        Line("BlackScreen_Voice_40111", "In times of danger, you want water between you and the city.", "人在危险的时候，总想和城里隔着一片水。"),
        Line("BlackScreen_Voice_40112", "The old lighthouse on the island...", "岛上的旧灯塔……"),
        Line("Event_EventDes_48021", MorningSky.En, MorningSky.Zh),
        Line("Event_EventDesTaskEnd_48021", MorningSky.En, MorningSky.Zh),
        Line("Event_EventDes_48024", LastLight.En, LastLight.Zh),
        Line("Event_EventDesTaskEnd_48024", LastLight.En, LastLight.Zh),
        Line("Event_Info_48024", "There isn't a single light left on the far shore. Yours is the only one still lit.", "对岸一盏灯都没有了，只有你这儿还亮着。"),
        Line("Event_Name_48031", "Endless: Only This Island", "无尽·只剩这座岛"),
        Line("Event_EventDes_48031", LastPlace.En, LastPlace.Zh),
        Line("Event_EventDesTaskEnd_48031", LastPlace.En, LastPlace.Zh),
    };

    /// <summary>
    /// The quests for the warehouse's cold storage and garage talk to the Warehouse Manager about his own keys. This is
    /// what anybody else who lives there reads.
    /// </summary>
    public static readonly IReadOnlyList<HomeText> WarehouseQuests = new[]
    {
        Line("Event_EventDes_61201",
            "The key to the cold storage door hangs on the driver's key ring. He never carried it on him, he stuffed it under the driver's seat. On the day of the disaster, someone drove the truck away. It was running the supermarket route and never came back, taking the key with it. The truck is probably still parked in the loading area. Go find the key.",
            "冷库门的钥匙挂在司机那串钥匙上。他从不揣在身上，总塞在驾驶座底下。灾难那天车让人开走了，跑的是超市那条线，就没再回来，钥匙也跟着走了。货车多半还停在卸货区。去把钥匙找回来。"),
        Line("Event_EventDesTaskEnd_61201",
            "The truck is parked at the very back of the loading dock, the touched-up paint on its fender still visible. The cab door isn't locked, and the key ring is under the seat. The cold storage key is easy to recognize, its plastic tag is worn white. You take it off and put it in your pocket. Now you can open the cold storage when you get back to the warehouse.",
            "车就停在卸货区最里面，挡泥板上还看得出补过漆的痕迹。驾驶室的门没锁，钥匙串就在座椅底下，冷库那把最好认，塑料牌都磨白了。你把它摘下来揣进口袋，回仓库就能开冷库了。"),
        Line("Event_EventDes_61202",
            "The cold storage door in the back room of the warehouse is locked tight. After the power outage, the access card on the hook became Waste Plastic. The spare key is probably still in that refrigerated truck outside the supermarket. Go look for it and open the cold storage door.",
            "仓库里间的冷库门锁得死死的，停电后挂在墙上的通行卡成了废塑料。备用钥匙多半还留在超市外那辆冷藏货车里，去找找看，把冷库门打开。"),
        Line("Event_EventDesTaskEnd_61202",
            "The cold storage door slowly gives way. The cold air has long since dissipated, but the items on the shelves are all still there. You take inventory, shelf by shelf. This entire \"stock\" is now yours. Every item you stockpile from now on is another layer of security.",
            "冷库门缓缓让开，冷气早就散尽了，架子上的东西倒还都在。你一层一层地清点过去，这批「库存」，现在全归你了。往后囤下的每一件，都是往铁桶里再添的一分底气。"),
        Line("Event_EventDes_61210",
            "Once the power died, the garage roller door became dead weight. It only lifts with the manual lock key. According to the delivery log, the last run went to the hospital on the east side, and the key was left in the duty room safe there. Nobody ever went back for it. The hospital is accessible now. Go get it.",
            "车库那道卷帘门断电后就成了死物，得靠手动锁的钥匙才能抬起来。照送货记录上写的，最后一趟货送去了城东医院，钥匙就留在那边值班室的保险柜里，再没人回去取过。医院现在能进了，去把它取回来。"),
        Line("Event_EventDesTaskEnd_61210",
            "The safe door hangs half open; the lock was pried long ago, and nothing left inside was worth taking. The garage key is still in the innermost slot, the marker writing on the red plastic tag faded almost past reading.",
            "保险柜的门虚掩着，锁早被人撬过，里面剩下的东西没人看得上。车库的钥匙还在最里侧那格，红塑料圈上用记号笔写的字已经淡得快看不清了。"),
        Line("Event_EventDes_48140",
            "The cold storage door in the warehouse's inner section is locked tight. After the power outage, the access card on the hook became Waste Plastic. The lock is a simple one, though, and a key for it can be made. Head to the Workbench, make one yourself, and get that cold storage door open.",
            "仓库里间的冷库门锁得死死的，停电后挂在墙上的通行卡成了废塑料。好在那把锁构造简单，钥匙自己就能做。去工作台做一把，把冷库门打开。"),
    };

    private static HomeText Line(string gameKey, string en, string zh) => new(gameKey, "LighthouseHome_" + gameKey, new Phrase(en, zh));
}
